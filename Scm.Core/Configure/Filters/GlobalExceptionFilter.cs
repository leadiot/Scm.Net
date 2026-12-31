using Com.Scm.Enums;
using Com.Scm.Exceptions;
using Com.Scm.Response;
using Com.Scm.Token;
using Com.Scm.Utils;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Hosting;

namespace Com.Scm.Configure.Filters
{
    /// <summary>
    /// 全局异常过滤器
    /// 所有 API 异常的唯一出口：统一信封、统一 HTTP 状态码、统一日志
    /// </summary>
    public class GlobalExceptionFilter : IAsyncExceptionFilter
    {
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly ILogService _logService;
        private readonly IJwtTokenHolder _jwtHolder;

        public GlobalExceptionFilter(IWebHostEnvironment hostEnvironment
            , ILogService logService
            , IJwtTokenHolder jwtHolder)
        {
            _hostEnvironment = hostEnvironment;
            _logService = logService;
            _jwtHolder = jwtHolder;
        }

        public async Task OnExceptionAsync(ExceptionContext context)
        {
            if (context.ExceptionHandled)
            {
                return;
            }

            var exception = context.Exception;
            var request = context.HttpContext.Request;

            var result = BuildResponse(exception, context.HttpContext);
            await SaveLogAsync(context, exception);

            context.Result = new JsonResult(result)
            {
                StatusCode = GetHttpStatusCode(exception)
            };
            context.ExceptionHandled = true;
        }

        /// <summary>
        /// 构建统一错误响应
        /// </summary>
        private ScmApiResponse BuildResponse(Exception exception, HttpContext httpContext)
        {
            var result = new ScmApiResponse
            {
                success = false,
                path = httpContext.Request.Path,
                trace_id = httpContext.TraceIdentifier
            };

            // code 已弃用但仍需写入：旧客户端据此判断失败，新客户端只看 state
#pragma warning disable CS0618
            switch (exception)
            {
                case BusinessException ex:
                    result.code = ex.Code;
                    result.state = ex.State;
                    // 带状态键的异常由客户端按 state 渲染，不下发状态键文本
                    result.message = ex.State == null ? ex.Message : null;
                    break;

                case ApiException ex:
                    result.code = ex.Code;
                    result.message = ex.Message;
                    break;

                default:
                    result.code = (int)ResultCodeEnum.InternalServerError;
                    // 生产环境隐藏详细错误信息
                    result.message = _hostEnvironment.IsProduction()
                        ? "服务器内部错误，请稍后重试"
                        : $"[{exception.GetType().Name}] {exception.Message}";
                    break;
            }
#pragma warning restore CS0618

            return result;
        }

        /// <summary>
        /// 获取 HTTP 状态码：业务拒绝返回 200，传输/鉴权类错误按语义返回
        /// </summary>
        private static int GetHttpStatusCode(Exception exception)
        {
            return exception switch
            {
                ValidationException => StatusCodes.Status400BadRequest,
                NotFoundException => StatusCodes.Status404NotFound,
                UnauthorizedException => StatusCodes.Status401Unauthorized,
                ForbiddenException => StatusCodes.Status403Forbidden,
                BusinessException => StatusCodes.Status200OK,
                ApiException => StatusCodes.Status200OK,
                _ => StatusCodes.Status500InternalServerError
            };
        }

        /// <summary>
        /// 保存异常日志
        /// </summary>
        private async Task SaveLogAsync(ExceptionContext context, Exception exception)
        {
            var type = (context.ActionDescriptor as ControllerActionDescriptor)?.ControllerTypeInfo.AsType();
            if (type == null)
            {
                return;
            }

            var token = _jwtHolder.GetToken();
            var userAgent = context.HttpContext.Request.Headers["User-Agent"].ToString();
            var now = DateTime.Now;
            var logInfo = new LogInfo
            {
                level = ScmLogLevelEnum.Error,
                types = ScmLogTypesEnum.Operate,
                module = type.FullName,
                method = context.HttpContext.Request.Method,
                operate_user = token.user_name,
                ip = context.HttpContext.Connection.RemoteIpAddress?.ToString(),
                url = context.HttpContext.Request.Path + context.HttpContext.Request.QueryString,
                browser = ServerUtils.GetBrowser(userAgent),
                agent = userAgent,
                message = exception.Message,
                operate_date = TimeUtils.FormatDate(now),
                operate_time = TimeUtils.GetUnixTime(now),
            };

            await _logService.LogAsync(logInfo);
        }
    }
}