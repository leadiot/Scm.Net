using Com.Scm.Response;
using Com.Scm.Utils;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Com.Scm.Configure.Middleware
{
    /// <summary>
    /// 异常兜底中间件
    /// 负责捕获 MVC 过滤器覆盖不到的异常（认证中间件、静态文件等），输出与 GlobalExceptionFilter 一致的信封
    /// </summary>
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next
            , IWebHostEnvironment hostEnvironment
            , ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _hostEnvironment = hostEnvironment;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await ExceptionHandlerAsync(context, ex);
            }
        }

        private async Task ExceptionHandlerAsync(HttpContext context, Exception ex)
        {
            _logger.LogError(ex, "请求处理发生未捕获异常：{Method} {Path}", context.Request.Method, context.Request.Path);

            if (context.Response.HasStarted)
            {
                return;
            }

            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json; charset=utf-8";

            // code 已弃用：仅为兼容旧客户端保留写入
#pragma warning disable CS0618
            var result = new ScmApiResponse
            {
                success = false,
                code = StatusCodes.Status500InternalServerError,
                path = context.Request.Path,
                trace_id = context.TraceIdentifier,
                message = _hostEnvironment.IsProduction()
                    ? "服务器内部错误，请稍后重试"
                    : $"[{ex.GetType().Name}] {ex.Message}"
            };
#pragma warning restore CS0618

            await context.Response.WriteAsync(result.ToJsonString());
        }
    }
}