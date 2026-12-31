using Com.Scm.Enums;
using Com.Scm.Response;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

namespace Com.Scm.Extensions
{
    /// <summary>
    /// 统一响应扩展方法
    /// </summary>
    public static class UnifiedResponseExtensions
    {
        /// <summary>
        /// 添加 API 行为配置：模型校验失败时返回统一信封
        /// </summary>
        public static IServiceCollection AddApiBehavior(this IServiceCollection services)
        {
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(e => e.Value.Errors.Count > 0)
                        .SelectMany(e => e.Value.Errors)
                        .Select(e => e.ErrorMessage)
                        .Where(e => !string.IsNullOrEmpty(e))
                        .ToList();

                    // code 已弃用：仅为兼容旧客户端保留写入
#pragma warning disable CS0618
                    var result = new ScmApiResponse
                    {
                        success = false,
                        code = (int)ResultCodeEnum.ValidationError,
                        state = ScmApiState.RequestInvalid,
                        message = "参数验证失败：" + string.Join("; ", errors),
                        path = context.HttpContext.Request.Path,
                        trace_id = context.HttpContext.TraceIdentifier
                    };

#pragma warning restore CS0618
                    return new BadRequestObjectResult(result);
                };
            });

            return services;
        }

        /// <summary>
        /// 状态码信封化：认证/授权/路由等无响应体的错误统一输出 JSON
        /// </summary>
        public static IApplicationBuilder UseScmStatusCodePages(this IApplicationBuilder app)
        {
            return app.UseStatusCodePages(async context =>
            {
                var http = context.HttpContext;
                var path = http.Request.Path;

                // 静态资源、API 文档、SignalR 不处理
                if (path.StartsWithSegments("/data")
                    || path.StartsWithSegments("/scalar")
                    || path.StartsWithSegments("/openapi")
                    || path.StartsWithSegments("/scmhub"))
                {
                    return;
                }

                // code 已弃用：仅为兼容旧客户端保留写入
#pragma warning disable CS0618
                var result = new ScmApiResponse
                {
                    success = false,
                    code = http.Response.StatusCode,
                    path = path,
                    trace_id = http.TraceIdentifier
                };
#pragma warning restore CS0618

                switch (http.Response.StatusCode)
                {
                    case StatusCodes.Status401Unauthorized:
                        result.state = ScmApiState.AuthUnauthorized;
                        result.message = "未授权访问";
                        break;

                    case StatusCodes.Status403Forbidden:
                        result.state = ScmApiState.AuthForbidden;
                        result.message = "禁止访问";
                        break;

                    case StatusCodes.Status404NotFound:
                        result.state = ScmApiState.RequestNotFound;
                        result.message = "资源不存在";
                        break;

                    case StatusCodes.Status405MethodNotAllowed:
                        result.state = ScmApiState.RequestMethod;
                        result.message = "请求方法不允许";
                        break;

                    default:
                        result.state = ScmApiState.RequestFailed;
                        result.message = "请求处理失败";
                        break;
                }

                http.Response.ContentType = "application/json; charset=utf-8";
                await http.Response.WriteAsync(JsonConvert.SerializeObject(result));
            });
        }
    }
}