using Com.Scm.Config;
using Com.Scm.Token;
using Com.Scm.Utils;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Com.Scm
{
    public static class JwtExtension
    {
        public static void SetupJwt(this IServiceCollection services, EnvConfig envConfig)
        {
            services.AddScoped<IJwtTokenHolder, ScmJwtTokenHolder>();

            var section = AppUtils.GetConfig(JwtConfig.Name);
            services.Configure<JwtConfig>(section);
            var jwtConfig = section.Get<JwtConfig>();
            jwtConfig.Prepare(envConfig);

            // 构建统一的令牌验证参数（三个 JWT 类方案共用）
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtConfig.Issuer,
                ValidateAudience = true,
                ValidAudience = jwtConfig.Audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtConfig.Security)),
                ValidateLifetime = true,
                RequireExpirationTime = true,
            };

            // 三种方案统一使用 Authorization 请求头，通过 scheme 前缀区分（RFC 7235）
            // Authorization: Bearer <jwt>  → 方案1（标准 JWT，第三方集成 / OpenAPI）
            // Authorization: Operator <jwt>     → 方案2（自定义 JWT，Web 前端）
            // Authorization: Terminal <base64>  → 方案3（设备绑定令牌，IoT / 移动端）
            // 认证链按 Bearer → Api → Terminal 顺序依次尝试，任一成功即放行
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            // ── 方案 1: Bearer — ASP.NET Core 内置 JwtBearerHandler，天然识别 "Bearer" scheme ──
            .AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = tokenValidationParameters;
                // SignalR：浏览器无法为 WebSocket / SSE 设置 Authorization 头，
                // 客户端改以 access_token 查询参数传递令牌，此处统一提取后交给 JwtBearer 校验
                x.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];
                        if (!string.IsNullOrEmpty(accessToken)
                            && context.HttpContext.Request.Path.StartsWithSegments("/scmhub"))
                        {
                            context.Token = accessToken;
                        }
                        return Task.CompletedTask;
                    }
                };
            })
            // ── 方案 2: Operator — 自定义 Handler，识别 "Operator" scheme ──
            .AddScheme<AuthenticationSchemeOptions, ScmAuthOperatorHandler>(ScmAuthOperatorHandler.SchemeName, null)
            // ── 方案 3: Terminal — 自定义 Handler，识别 "Terminal" scheme ──
            .AddScheme<AuthenticationSchemeOptions, ScmAuthTerminalHandler>(ScmAuthTerminalHandler.SchemeName, null);

            services.AddAuthorization(options =>
            {
                // 默认策略接受三种认证方案，依次尝试：Bearer → Operator → Terminal
                // RequireAuthorization() 全局生效时，任一方案通过即可访问
                options.DefaultPolicy = new AuthorizationPolicyBuilder()
                    .AddAuthenticationSchemes(
                        JwtBearerDefaults.AuthenticationScheme,
                        ScmAuthOperatorHandler.SchemeName,
                        ScmAuthTerminalHandler.SchemeName)
                    .RequireAuthenticatedUser()
                    .Build();

                // 以下暂未使用
                options.AddPolicy("App", policy => policy.RequireRole("App").Build());
                options.AddPolicy("Admin", policy => policy.RequireRole("Admin").Build());
            });
        }
    }
}
