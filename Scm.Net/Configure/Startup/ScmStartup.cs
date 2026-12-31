using Com.Scm.Ai.Config;
using Com.Scm.Ai.Provider;
using Com.Scm.Config;
using Com.Scm.Configure.Filters;
using Com.Scm.Configure.Middleware;
using Com.Scm.Dsa;
using Com.Scm.Dsa.Dba.Sugar.UnitOfWork.Filters;
using Com.Scm.Email.Config;
using Com.Scm.Extensions;
using Com.Scm.Generator.Config;
using Com.Scm.Helper;
using Com.Scm.Holder;
using Com.Scm.Hubs;
using Com.Scm.Image.ImageSharp;
using Com.Scm.Login.Otp;
using Com.Scm.Mapper;
using Com.Scm.Mqtt;
using Com.Scm.Phone.Config;
using Com.Scm.Quartz;
using Com.Scm.Quartz.Config;
using Com.Scm.Samples.Helper;
using Com.Scm.Samples.Utils;
using Com.Scm.Server;
using Com.Scm.Service;
using Com.Scm.Uid.Config;
using Com.Scm.Utils;
using Microsoft.Extensions.FileProviders;
using Serilog;
using SqlSugar;

namespace Com.Scm.Configure.Startup
{
    public static class ScmStartup
    {
        public static WebApplicationBuilder ConfigureServices(this WebApplicationBuilder builder)
        {
            AppUtils.Init(builder.Configuration);

            // LOG配置
            Serilog.Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(builder.Configuration)
                .CreateLogger();

            LogUtils.Info("正在启动系统...");

            var services = builder.Services;

            // 环境变量
            LogUtils.Info("正在进行环境配置...");
            var envConfig = AppUtils.GetConfig<EnvConfig>(EnvConfig.NAME) ?? new EnvConfig();
            envConfig.Prepare(builder.Environment.ContentRootPath);
            services.AddSingleton(envConfig);

            // 单位配置
            RenameFile(envConfig, "unit-origin.json", "unit.json");

            // Uid配置
            LogUtils.Info("正在进行Uid配置...");
            RenameFile(envConfig, "uid-origin.db", "uid.db");
            var uidConfig = AppUtils.GetConfig<UidConfig>(UidConfig.NAME);
            UidUtils.InitConfig(uidConfig);

            // Sql配置
            LogUtils.Info("正在进行Sql配置...");
            RenameFile(envConfig, "scm-origin.db", "scm.db");
            var sqlConfig = AppUtils.GetConfig<SqlConfig>(SqlConfig.NAME) ?? new SqlConfig();
            sqlConfig.Prepare(envConfig);
            SqlSetup(services, envConfig, sqlConfig);

            // 字体配置
            LogUtils.Info("正在进行字体配置...");
            FontSetup(services, envConfig);

            // 缓存配置
            LogUtils.Info("正在进行缓存配置...");
            services.CacheSetup(envConfig);

            // 数据配置
            //var dataConfig = AppUtils.GetConfig<DataConfig>(DataConfig.NAME) ?? new DataConfig();
            //dataConfig.Prepare(builder.Environment);
            //services.AddSingleton(dataConfig);

            // 安全配置
            LogUtils.Info("正在进行安全配置...");
            var secConfig = AppUtils.GetConfig<SecurityConfig>(SecurityConfig.NAME);
            secConfig.Prepare(builder.Environment);
            services.AddSingleton(secConfig);

            // 代码生成
            LogUtils.Info("正在进行代码生成配置...");
            var genConfig = AppUtils.GetConfig<GeneratorConfig>(GeneratorConfig.NAME);
            genConfig.Prepare(envConfig);
            services.GeneratorSetup(genConfig);

            // EMail
            LogUtils.Info("正在进行Email配置...");
            var emailConfig = AppUtils.GetConfig<EmailConfig>(EmailConfig.NAME) ?? new EmailConfig();
            emailConfig.Prepare(envConfig);
            services.AddSingleton(emailConfig);

            // Phone
            LogUtils.Info("正在进行Phone配置...");
            var phoneConfig = AppUtils.GetConfig<PhoneConfig>(PhoneConfig.NAME) ?? new PhoneConfig();
            phoneConfig.Prepare(envConfig);
            services.AddSingleton(phoneConfig);

            // Aiml
            LogUtils.Info("正在进行AIML配置...");
            var aimlConfig = AppUtils.GetConfig<AimlConfig>(AimlConfig.NAME) ?? new AimlConfig();
            aimlConfig.Prepare(envConfig);
            services.AddSingleton(aimlConfig);

            // Ai大模型（DeepSeek、通义千问）
            LogUtils.Info("正在进行AI配置...");
            var aiConfig = AppUtils.GetConfig<AiConfig>(AiConfig.NAME) ?? new AiConfig();
            aiConfig.Prepare(envConfig);
            services.AddSingleton(aiConfig);
            services.AddSingleton<ScmAiClientManager>();

            // Oidc
            LogUtils.Info("正在进行OIDC配置...");
            var oidcConfig = AppUtils.GetConfig<OidcConfig>(OidcConfig.NAME) ?? new OidcConfig();
            oidcConfig.Prepare(envConfig);
            services.AddSingleton(oidcConfig);

            // Otp
            LogUtils.Info("正在进行OTP配置...");
            var otpConfig = AppUtils.GetConfig<OtpConfig>(OtpConfig.NAME) ?? new OtpConfig();
            otpConfig.Prepare(envConfig);
            services.AddSingleton(otpConfig);

            // Cors
            LogUtils.Info("正在进行CORS配置...");
            var corsConfig = AppUtils.GetConfig<CorsConfig>(CorsConfig.NAME);
            if (corsConfig != null)
            {
                corsConfig.Prepare(envConfig);
                services.CorsSetup(corsConfig);
            }

            LogUtils.Info("正在进行服务配置...");
            services.AddScoped<IResHolder, ScmResHolder>();
            services.AddScoped<ILogService, ScmLogService>();
            services.AddScoped<IDicService, ScmDicService>();
            services.AddScoped<ICfgService, ScmCfgService>();
            services.AddScoped<ISecService, ScmSecService>();
            services.AddScoped<ICatService, ScmCatService>();
            services.AddScoped<ITagService, ScmTagService>();
            services.AddScoped<I18nHolder, ScmI18nHolder>();
            services.AddScoped<IFlowService, ScmFlowService>();

            // MQTT Broker（必须在 SamplesServerUtils.Setup 之前，确保 Broker 先启动）
            LogUtils.Info("正在进行MQTT配置...");
            var mqttBrokerConfig = AppUtils.GetConfig<MqttBrokerConfig>(MqttBrokerConfig.NAME);
            mqttBrokerConfig?.Prepare(envConfig);

            // MQTT Client（依赖于 MQTT Broker 配置）
            var mqttClientConfig = AppUtils.GetConfig<MqttClientConfig>(MqttClientConfig.NAME) ?? new MqttClientConfig();
            mqttClientConfig?.Prepare(envConfig);
            services.SetupMqtt(mqttBrokerConfig, mqttClientConfig);

            // 自定义服务
            SamplesServerUtils.Setup(services);

            //// NAS 消息服务
            //services.AddNasMessageService();

            // Quartz
            LogUtils.Info("正在进行Quartz配置...");
            var quartzConfig = AppUtils.GetConfig<QuartzConfig>(QuartzConfig.NAME) ?? new QuartzConfig();
            quartzConfig.Prepare(envConfig);
            services.QuartzSetup(quartzConfig);
            services.AddQuartzClassJobs();

            // Mapper
            LogUtils.Info("正在进行Mapper配置...");
            services.AddMapperProfile();

            // SignalR
            LogUtils.Info("正在进行SignalR配置...");
            services.AddSignalR();

            // Jwt Config（必须先注册，Filters 和 Service 依赖 ScmContextHolder）
            LogUtils.Info("正在进行身份认证配置...");
            services.SetupJwt(envConfig);

            // 安全配置服务（支持环境变量和 User Secrets）
            LogUtils.Info("正在进行安全认证配置...");
            services.AddSecureConfiguration();

            // 全局过滤（依赖 ScmContextHolder，必须在 SetupJwt 之后）
            services.AddControllers(options =>
            {
                options.Filters.Add<AopActionFilter>();
                options.Filters.Add<GlobalExceptionFilter>();
                options.Filters.Add<UnitOfWorkFilter>();
                options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
            }).NewtonJsonSetup();

            // Swagger配置
            //LogUtils.Info("正在进行Swagger配置...");
            //var swaggerConfig = AppUtils.GetConfig<SwaggerConfig>(SwaggerConfig.NAME);
            //services.SwaggerSetup(swaggerConfig);

            // Scalar配置
            LogUtils.Info("正在进行Scalar配置...");
            var scalarConfig = AppUtils.GetConfig<ScalarConfig>(ScalarConfig.NAME) ?? new ScalarConfig();
            services.ScalarSetup(scalarConfig);

            // 统一响应和异常处理：模型校验失败返回统一信封
            services.AddApiBehavior();

            // 接口配置（依赖 AddControllers，必须在 MVC 注册之后）
            LogUtils.Info("正在进行接口配置...");
            var apiConfig = AppUtils.GetConfig<DllConfig>(DllConfig.NAME);
            apiConfig.Prepare(builder.Environment);
            services.RegisterServices(apiConfig);

            return builder;
        }

        public static WebApplication ConfigureMiddleware(this WebApplication app)
        {
            var envConfig = app.Services.GetRequiredService<EnvConfig>();
            var corsConfig = AppUtils.GetConfig<CorsConfig>(CorsConfig.NAME);
            //var swaggerConfig = AppUtils.GetConfig<SwaggerConfig>(SwaggerConfig.NAME);
            var scalarConfig = AppUtils.GetConfig<ScalarConfig>(ScalarConfig.NAME);

            AppUtils.ServiceProvider = app.Services;

            LogUtils.Info("正在进行静态文件设置...");
            app.UseHttpsRedirection();
            app.UseDefaultFiles(new DefaultFilesOptions
            {
                DefaultFileNames = new List<string> { "index.html" }
            });
            app.UseStaticFiles();

            if (!string.IsNullOrEmpty(envConfig.DataUri))
            {
                app.UseFileServer(new FileServerOptions
                {
                    FileProvider = new PhysicalFileProvider(envConfig.DataDir),
                    RequestPath = envConfig.DataUri,
                });
            }

            // WebSockets：SignalR 的 WS 传输依赖该中间件显式注册，需在路由之前
            app.UseWebSockets();

            app.UseRouting();

            // 跨域设置
            LogUtils.Info("正在进行跨域设置...");
            if (corsConfig != null)
            {
                if (corsConfig.GlobalCors)
                {
                    app.UseCors(ScmEnv.CORS_NAME);
                }
                else
                {
                    app.UseCors();
                }
            }

            app.Use(next => async context =>
            {
                context.Request.EnableBuffering();
                await next(context);
            });

            // 异常处理：放在认证/授权之前，确保能捕获整个业务管道的异常
            app.UseMiddleware<ExceptionMiddleware>();

            // 状态码信封化：401/403/404/405 等无响应体的错误统一输出 JSON
            app.UseScmStatusCodePages();

            // 认证：验证 Authorization 头的令牌（Bearer / Api / App 三种方案）
            app.UseAuthentication();
            // 授权：基于已认证用户检查权限策略
            app.UseAuthorization();

            if (app.Environment.IsDevelopment() || (scalarConfig?.ShowInProduction ?? false))
            {
                app.UseScalarSetup(scalarConfig);
            }
            //if (app.Environment.IsDevelopment() || (swaggerConfig?.ShowInProduction ?? false))
            //{
            //    app.UseSwaggerSetup(swaggerConfig);
            //}

            // Jwt 中间件：解析 Claims 注入 ScmContextHolder，必须在 UseAuthentication 之后
            app.UseMiddleware<JwtMiddleware>();

            app.UseQuartz();

            app.MapControllers().RequireAuthorization();
            // Hub 与业务接口一致要求认证：令牌由 JwtBearer 的 OnMessageReceived 从 access_token 查询参数读取
            app.MapHub<ScmHub>("/scmhub").RequireAuthorization();

            LogUtils.Info("正在进行启动服务...");
            var kestrelConfig = AppUtils.GetConfig<KestrelConfig>(KestrelConfig.NAME);
            if (kestrelConfig != null)
            {
                var url = kestrelConfig.Endpoints?.Http?.Url;
                if (url == null)
                {
                    url = "http://*:9999";
                }
                url = url.Replace("*", "localhost");
                LogUtils.Info("系统启动完成，您可以通过以下地址访问系统：" + url);
            }
            else
            {
                LogUtils.Info("系统启动完成！");
            }

            LogUtils.Info("===========");

            app.Run();

            return app;
        }

        private static void RenameFile(EnvConfig envConfig, string src, string dst)
        {
            var dstFile = envConfig.GetDataPath(dst);
            if (File.Exists(dstFile))
            {
                return;
            }

            var srcFile = envConfig.GetDataPath(src);
            if (!File.Exists(srcFile))
            {
                return;
            }

            File.Copy(srcFile, dstFile);
        }

        private static void SqlSetup(IServiceCollection services, EnvConfig envConfig, SqlConfig sqlConfig)
        {
            //LogUtils.Info("正在初始化数据库...");

            var dbType = SqlSugarUtils.GetDbType(sqlConfig.Type);
            var sugarScope = new SqlSugarScope(new ConnectionConfig()
            {
                ConnectionString = sqlConfig.Text,
                DbType = dbType,
                InitKeyType = InitKeyType.Attribute,
                IsAutoCloseConnection = true,
                ConfigureExternalServices = new ConfigureExternalServices
                {
                    EntityService = (p, c) =>
                    {
                        if (p.PropertyType.IsGenericType && p.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>))
                        {
                            c.IsNullable = true;
                            return;
                        }

                        if (dbType == DbType.Sqlite)
                        {
                            if (p.PropertyType.IsEnum)
                            {
                                c.DataType = "INTEGER";
                                c.IsNullable = false;
                                c.DefaultValue = "0";
                                return;
                            }
                            if (p.PropertyType == typeof(bool))
                            {
                                c.DataType = "INTEGER";
                                c.IsNullable = false;
                                c.DefaultValue = "0";
                                return;
                            }
                            if (p.PropertyType == typeof(int))
                            {
                                c.DataType = "INTEGER";
                                c.IsNullable = false;
                                c.DefaultValue = "0";
                                return;
                            }
                            if (p.PropertyType == typeof(long))
                            {
                                c.DataType = "INTEGER";
                                c.IsNullable = false;
                                c.DefaultValue = "0";
                                return;
                            }
                            return;
                        }

                        if (dbType == DbType.MySql)
                        {
                            if (p.PropertyType.IsEnum)
                            {
                                c.DataType = "TINYINT";
                                c.IsNullable = false;
                                c.DefaultValue = "0";
                                return;
                            }
                            if (p.PropertyType == typeof(bool))
                            {
                                c.DataType = "TINYINT(1)";
                                c.IsNullable = false;
                                c.DefaultValue = "0";
                                return;
                            }
                            if (p.PropertyType == typeof(int))
                            {
                                c.DataType = "INT";
                                c.IsNullable = false;
                                c.DefaultValue = "0";
                                return;
                            }
                            if (p.PropertyType == typeof(long))
                            {
                                c.DataType = "BIGINT";
                                c.IsNullable = false;
                                c.DefaultValue = "0";
                                return;
                            }
                            return;
                        }

                        if (dbType == DbType.PostgreSQL)
                        {
                            if (p.PropertyType.IsEnum)
                            {
                                c.DataType = "SMALLINT";
                                c.IsNullable = false;
                                c.DefaultValue = "0";
                                return;
                            }
                            if (p.PropertyType == typeof(bool))
                            {
                                c.DataType = "SMALLINT";
                                c.IsNullable = false;
                                c.DefaultValue = "0";
                                return;
                            }
                            //else if (p.PropertyType == typeof(int))
                            //{
                            //    c.DataType = "INT";
                            //    c.IsNullable = false;
                            //}
                            //else if (p.PropertyType == typeof(long))
                            //{
                            //    c.DataType = "BIGINT";
                            //    c.IsNullable = false;
                            //}

                            //if (c.IsJson)
                            //{
                            //    c.DataType = "jsonb";
                            //}
                            return;
                        }

                        if (dbType == DbType.Oracle)
                        {
                            if (p.PropertyType.IsEnum)
                            {
                                c.DataType = "NUMBER";
                                c.IsNullable = false;
                                c.DefaultValue = "0";
                                return;
                            }
                            if (p.PropertyType == typeof(bool))
                            {
                                c.DataType = "Number(1)";
                                c.IsNullable = false;
                                c.DefaultValue = "0";
                                return;
                            }
                            //else if (p.PropertyType == typeof(int))
                            //{
                            //    c.DataType = "Number(10)";
                            //    c.IsNullable = false;
                            //}
                            //else if (p.PropertyType == typeof(long))
                            //{
                            //    c.DataType = "Number(19)";
                            //    c.IsNullable = false;
                            //}
                            return;
                        }

                        if (p.PropertyType.IsEnum)
                        {
                            c.DataType = "INT";
                            c.IsNullable = false;
                            c.DefaultValue = "0";
                            return;
                        }
                        if (p.PropertyType == typeof(bool))
                        {
                            c.DataType = "INT";
                            c.IsNullable = false;
                            c.DefaultValue = "0";
                            return;
                        }
                        //if (p.PropertyType == typeof(int))
                        //{
                        //    c.DataType = "INT";
                        //    c.IsNullable = false;
                        //    c.DefaultValue = "0";
                        //    return;
                        //}
                        //if (p.PropertyType == typeof(long))
                        //{
                        //    c.DataType = "BIGINT";
                        //    c.IsNullable = false;
                        //    c.DefaultValue = "0";
                        //    return;
                        //}
                    }
                }
            },
            db =>
            {
                //每次Sql执行前事件
                db.Aop.OnLogExecuting = (s, p) =>
                {
                    //var sqlValue = string.Empty;
                    var sql = s;
                    foreach (var item in p)
                    {
                        sql = sql.Replace(item.ParameterName, "'" + item.Value + "'");
                    }
                    LogUtils.Debug("Sql脚本：" + sql, "db");
                };
            });

            var sqlDir = envConfig.GetInitPath("sql");
            IModelDbHelper dbHelper = new ScmDbHelper();
            dbHelper.Init(sugarScope, sqlDir);
            dbHelper.InitDb();

            dbHelper = new SamplesDbHelper();
            dbHelper.Init(sugarScope, sqlDir);
            dbHelper.InitDb();

            // 单例注册SqlSugar
            services.AddSingleton<ISqlSugarClient>(sugarScope);
            //注册仓储
            services.AddScoped(typeof(SugarRepository<>));
        }

        private static void FontSetup(IServiceCollection services, EnvConfig envConfig)
        {
            LogUtils.Info("字体目录：" + envConfig.Fonts);
            ImageEngine.LoadFont(envConfig.Fonts);

            if (!string.IsNullOrWhiteSpace(envConfig.DefaultFont))
            {
                LogUtils.Info("默认字体：" + envConfig.DefaultFont);
                ImageEngine.SetDefaultFontName(envConfig.DefaultFont);
            }
        }
    }
}
