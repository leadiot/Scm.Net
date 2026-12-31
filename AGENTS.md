# AGENTS.md — Scm.Net

面向 AI 助手的精简指南，用于协作开发这个 .NET 11.0 企业级中后台快速开发框架。前端代码在独立仓库（`Scm.Vue`）。

---

## 运行 / 构建

| 命令 | 说明 |
|---------|---------|
| `cd Scm.Net && dotnet run` | 启动开发服务器（开发环境 Kestrel 监听 `:5000`，生产环境监听 `:9999`） |
| `dotnet build Scm.Net.sln` | 构建整个 32 个项目的解决方案 |
| `cd Scm.Net && dotnet publish -c Release -o ./Publish` | 生产环境发布 |
| `cd Test && dotnet run` | 运行测试控制台程序（非单元测试框架） |
| `cd WinForm && dotnet run` | 启动 WinForm 测试客户端（MQTT 温度模拟器 / HTTP 测试表单） |

- **未配置单元测试框架**。`Test/Test.csproj` 是一个普通的控制台可执行程序（`<OutputType>Exe</OutputType>`），并非 xUnit/NUnit/MSTest。
- **未配置 CI/CD**、Docker、`global.json`、`nuget.config` 或代码风格/格式化配置。
- **Scalar** 为 API 文档 UI（Swagger 配置已注释掉）。开发环境下可通过 `/scalar` 访问。

---

## 架构

### 程序入口
`Scm.Net/Program.cs` 非常精简，通过流式管道完成引导：
```csharp
WebApplication.CreateBuilder(args)
    .ConfigureServices()   // ScmStartup.ConfigureServices()
    .Build()
    .ConfigureMiddleware() // ScmStartup.ConfigureMiddleware()
    .Run();
```
两个阶段均定义在 [ScmStartup.cs](file:///d:/workspace/Git/Scm.Net/Scm.Net/Configure/Startup/ScmStartup.cs)。`ConfigureServices` 按固定顺序串联所有模块（Env、Sql、Cache、MQTT、Quartz、Jwt、Scalar、Dynamic API）—— **顺序很重要**，因为后面的步骤依赖前面已注册的单例（例如过滤器依赖 `ScmContextHolder`）。

### 分层拓扑
解决方案文件夹对应运行时层次：

| 文件夹 | 项目 | 角色 |
|--------|----------|------|
| `Scm.App` | `Scm.Net`、`Scm.Core`、`Scm.Dao`、`Scm.Dto` | Web 宿主、业务逻辑、数据访问、DTO |
| `Scm.Common` | `Scm.Common`、`Scm.Common.Dto`、`Scm.Common.Log`、`Scm.Common.Os`、`Scm.Common.Excel` | 通用工具 |
| `Scm.Module` | `Scm.Dsa.Dba.Sugar`、`Scm.Generator`、`Scm.Email`、`Scm.Phone`、`Scm.Mqtt`、`Scm.Ai` | ORM 封装、代码生成、消息通知、AI 客户端 |
| `Scm.Server` | `Scm.Server`、`Scm.Server.*` | 服务端抽象与基础设施模块（API、Aiml、Cache、DAO、DVO、MQTT、Quartz、Scalar、Service、SignalR） |
| `Samples` | `Samples.Common`、`Samples.Server`、`Samples.Common.Dto`、`Samples.Server.Dao` | 示例扩展项目 |
| `Test` | `Test` | 控制台实验台 |
| `WinForm` | `WinForm` | 桌面测试客户端（MQTT 模拟器 + HTTP 表单） |

依赖关系（简化版）：
```
Scm.Net (host)
  → Scm.Core (业务服务)
    → Scm.Server (接口、基础服务)
      → Scm.Dao / Scm.Dto / Scm.Server.Dao / Scm.Server.Dvo
```

### 关键基类
- **`AppService`**（[Scm.Server/Service/AppService.cs](file:///d:/workspace/Git/Scm.Net/Scm.Server/Service/AppService.cs)）—— 轻量基类，提供 `EnvConfig`、`ISqlSugarClient`、`IResHolder`、`ICacheService` 以及搜索缓存辅助方法。
- **`ApiService`**（[Scm.Server/Service/ApiService.cs](file:///d:/workspace/Git/Scm.Net/Scm.Server/Service/ApiService.cs)）—— 功能更丰富的 CRUD 基类：`GetByIdAsync`、`UpdateStatus`、`DeleteRecord`、导出/导入任务辅助方法。
- 新增业务服务通常继承自 `ApiService`，并由动态 Web API 系统自动对外暴露。

---

## 约定

> 跨仓库总纲（方案先确认、统一信封 + snake_case、state 多语言、复用优先、禁硬编码）见 [docs/Conventions.md](file:///d:/workspace/Git/Scm.Net/docs/Conventions.md)，本节只列服务端实现细节。

### 项目设置（通用）
每个 `.csproj` 均使用：
- `<TargetFramework>net11.0</TargetFramework>`（`WinForm` 为 `net11.0-windows`；`Scm.Common`、`Scm.Common.Dto`、`Scm.Common.Log`、`Scm.Common.Os`、`Scm.Common.Excel` 五个公共库保持 `netstandard2.0`）
- `<ImplicitUsings>enable</ImplicitUsings>`
- `<Nullable>disable</Nullable>`
- `<RootNamespace>Com.Scm</RootNamespace>`（`Samples.*` 使用 `Com.Scm.Samples`）
- **包版本由根目录 `Directory.Packages.props` 中央管理**（`ManagePackageVersionsCentrally = true`）。新增或升级依赖时只改该文件，`.csproj` 中的 `<PackageReference>` 不要写 `Version`，否则报 `NU1008`。
- 已移出解决方案的未挂载模块：`Scm.Server.Bearer`、`Scm.Server.Swagger`、`Scm.Server.RabbitMQ`、`Scm.Dsa.Dfa.Json`（目录仍保留，启用时重新加入并补充包版本）。

### 服务自动发现
- 配置程序集中所有**名称以 `Service` 结尾**的类，会通过 [DllExtension.cs](file:///d:/workspace/Git/Scm.Net/Scm.Server/Extensions/DllExtension.cs) 自动以 `Scoped` 方式注册到 DI 容器（`Assembly.Load(name)` + `Name.EndsWith("Service")`）。
- 这些类同时会通过 `services.AddDynamicWebApi()`（来自 `Scm.Server.Api`）自动暴露为**动态 Web API 控制器**。
- **不要为标准 CRUD 编写显式的 Controller**；应直接实现 `*Service` 类。显式控制器仅用于非动态场景（如 `DbController`、`HbController`）。

### 数据库
- **ORM**：SqlSugarCore（在 `ScmStartup.SqlSetup` 中注册 `SqlSugarScope` 单例）。
- **默认数据库**：SQLite（`Data Source=data/scm.db;`）。
- **设计原则**：优先使用单表操作（最多 2 张表）。避免使用数据库特定的 SQL 特性。
- 在 SQLite 中枚举属性映射为 `INTEGER`，在其他引擎中映射为 `TINYINT`。
- 表结构初始化：启动时 `ScmDbHelper` + `SamplesDbHelper` 会执行 `InitDb()`——实体属性按 `DbType` 决定字段类型（参见 [ScmStartup.cs](file:///d:/workspace/Git/Scm.Net/Scm.Net/Configure/Startup/ScmStartup.cs) 中的 `EntityService` 回调）。

### DTO 命名
DTO 属性使用 **snake_case**（例如 `user_name`、`create_time`），而非 camelCase。JSON 序列化使用 Newtonsoft.Json（`Microsoft.AspNetCore.Mvc.NewtonsoftJson`）。

### 统一响应信封
所有 API 响应使用 `ScmApiResponse` / `ScmApiDataResponse<T>` 信封（字段 `success / code / state / message / data / path / time / trace_id`，全部 snake_case）。`code = 0` 表示成功，`state` 为机器可读的多语言状态键。异常由 `GlobalExceptionFilter` 统一出口，401/403/404/405 由 `UseScmStatusCodePages` 补齐，模型校验由 `AddApiBehavior` 处理。详见 [docs/UnifiedApiResponse.md](file:///d:/workspace/Git/Scm.Net/docs/UnifiedApiResponse.md)。**不要恢复响应包装中间件，也不要再新增 `ApiResult` 之类的第二套信封。**

### 对象映射
- 使用 **Mapster**（而非 AutoMapper）。通过 `MapperRegister : IRegister` 注册配置，并调用 `services.AddMapperProfile()` 启用。
- DVO（`*Dvo`）= 返回给前端的视图对象；DTO（`*Dto`）= 数据传输契约；DAO（`*Dao`）= 映射到数据库表的 SqlSugar 实体。

### 契约包职责划分

按「TFM + 消费方」判断类型归属，不按名称归堆：

| 包 | 职责 | TFM | 使用者 |
|----|------|-----|--------|
| `Scm.Common.Dto` | 公共契约包：DTO 基类（`ScmDto`/`ScmDataDto`）、请求契约（`Request/`）、统一信封（`Response/`）、分页体（`ScmPageResultDto<T>`）、工具型结构（`ScmFileDto`/`ScmVerInfo`/`I18nItem`） | `netstandard2.0` | 仅服务端项目（`Scm.Core`、`Scm.Dto`、`Scm.Generator`、`Scm.Server.Quartz`、`Scm.Dsa.Dba.Sugar`、`Samples.Common.Dto`） |
| `Scm.Server.Dvo` | DVO 基类宿主：`ScmDvo`（`id`）、`ScmDataDvo`（审计字段 + 只读格式化字段）、`ScmOptionDvo<T>`、`ScmResultDvo` | `net11.0` | 仅 `Scm.Server`（经其传递到全部业务服务） |
| 业务 `*Dvo` | 各模块自己的视图对象，随服务放在 `Scm.Core/<模块>/Dvo/`、`Samples.Server/<模块>/Dvo/` | 随宿主项目 | 所在模块自用 |

- **不要新建 `Scm.Common.Dvo`，也不要把 DVO 基类放到第三个包。** 当前 DTO/DVO 只有服务端消费方，前端（`Scm.Vue`）走 HTTP JSON，不需要共享程序集；将来若出现 C#/TS 客户端需要强类型契约，优先用 Scalar/OpenAPI 生成，而不是共享 `.dll`。
- 业务 `*Dvo` 一律留在所属模块内：它们引用业务枚举与 DAO 枚举，外移到公共包会让契约包反向依赖业务项目，形成循环引用。
- DTO 与 DVO 的区分判据是「是否可回写」：可回写 → `*Dto`；只读展示 → `*Dvo`。出参用 `*Dto` 合法，但不得添加只读展示字段。
- **历史遗留**：`ScmDto` 与 `ScmDvo` 字段重复（都只有 `id`），`ScmDataDto` 与 `ScmDataDvo` 的审计字段重叠。新增代码不要再复制基类字段；也不要为此批量重构现有的 `*Dvo`。

---

## 认证与授权

共存三种 JWT 方案（参见 [ScmToken.cs](file:///d:/workspace/Git/Scm.Net/Scm.Server/Token/ScmToken.cs)）：

| Scheme | 前缀 | 用途 |
|--------|--------|----------|
| `Bearer` | `Bearer ` | 标准 Web 用户 JWT（支持通过 `X-Refresh-Token` 无感续期） |
| `Operator` | `Operator ` | 操作员/会话登录 |
| `Terminal` | `Terminal ` | 终端绑定令牌（Base64 编码的 `terminal_id:user_id:time:digest`） |

- [ScmAuthHandler.cs](file:///d:/workspace/Git/Scm.Net/Scm.Server/Token/ScmAuthHandler.cs) 是抽象分发器：它按 scheme 前缀拆分 `Authorization` 头，并交给匹配的处理器处理。
- `JwtMiddleware` 在 `UseAuthentication`/`UseAuthorization` **之后**解析 Claims 并填充 `IJwtTokenHolder`。
- **令牌持有者使用 `AsyncLocal<ScmToken>`**（而非 `ThreadLocal`），因此当前用户上下文在 ASP.NET Core 的 `await` 线程切换后依然保留。切勿改回 `ThreadLocal`——异步执行流程会丢失令牌。
- 在后台服务（`IHostedService`、Quartz 任务）中访问 `SugarRepository` 前必须自行设置令牌，因为不存在 HTTP 上下文。

---

## MQTT

两个相互配合的项目：
- **`Scm.Mqtt`** —— 可移植客户端/契约（`BrokerConfig`、`ClientConfig`、`IMqttPublisher`、`IMqttSubscriber`）。任何程序集都可以安全引用（`WinForm` 测试客户端即如此）。
- **`Scm.Server.MQTT`** —— 宿主侧实现，包括 `MqttBrokerService` + `MqttClientService` + DI 扩展方法。

注册统一在 `ScmStartup` 中完成：
```csharp
services.SetupMqtt(mqttBrokerConfig, mqttClientConfig);
```

配置（`appsettings.json`）：
```json
"MqttBroker": { "Enabled": true, "Port": 1883, "RequireAuthentication": false },
"MqttClient": { "Enabled": true, "Host": "localhost", "Port": 1883 }
```

**关键默认值**：`BrokerConfig.Enabled` 默认值为 `false`。仅当配置节显式设置 `"Enabled": true` 时才启动 Broker。客户端无论如何都会注册（因此也可连接外部 Broker）。

**启动顺序陷阱**：Broker 是一个 `IHostedService`；客户端（在 `SamplesMqttHostedService` 中）可能在 Broker 尚未开始监听前就运行了。客户端侧的 HostedService 务必实现重试/指数退避循环。

---

## Quartz（定时任务）

- 依赖 **Quartz.NET 4.7.3**（4.x 为 API 重写版，`Quartz.Spi` 命名空间已移除）。
- 配置：`appsettings.json → Quartz`（`BaseDir`、`JobFile`、`LogsDir`、`DataDir`）。
- 由 `QuartzConfig.Type` 选择两种存储模式之一：
  - `"file"`（默认）→ `DfQuartzJobService` + `QuartzFileHelper`（任务定义于 `quartz/settings/jobs.json`）。
  - 其他任意值 → `DbQuartzJobService`（任务持久化到数据库表）。
- 调度器在 `QuartzSetup()` 中装配：`services.AddQuartz(q => q.UseInMemoryStore())`。**不要注册自定义 `IJobFactory`**——4.x 的 `IScheduler` 没有 `JobFactory` 属性，DI 感知的作业工厂由 `AddQuartz` 内置提供，且每次触发都会创建 Scope。
- **自定义任务契约**：实现 `ICustomJob`（`string ExecuteService(string parameter)`）。所有加载 DLL 中的 `ICustomJob` 实现会通过 `AddQuartzClassJobs()` 自动以 Scoped 注册（扫描 `BaseDirectory` 下的 `*.dll`）。
- 内置任务：`ApiClientJob`（HTTP 回调）、`DllMethodJob`（反射调用方法）。`VersionCheckJob` 当前被 `<Compile Remove>` 排除编译，待适配 Quartz 4.x 后再恢复。
- 作业实现签名：`ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken = default)`；名称与分组取自 `context.Trigger.Key` / `context.Trigger.JobKey`，**不要**强转 `JobExecutionContextImpl` 或 `AbstractTrigger`。
- 列表查询使用 `QueryJobs` / `QueryTriggers`（返回 `JobHeader` / `TriggerHeader`，不反序列化 `JobDataMap`）；`GetJobKeys` / `GetTriggersOfJob` 等旧 API 已不存在。
- `UseQuartz()` 在应用启动时调用 `IQuartzService.InitJobs()` 加载并注册任务。

---

## 升级 / 版本检测

- `appsettings.json` 中的 `Env.CheckUpgradeUrl` 是版本信息源地址，返回 `ScmVerInfo`（版本号 + 下载地址）。
- `VersionCheckJob`（Quartz 任务，当前被 `<Compile Remove>` 排除编译）每日轮询该 URL；发现新版本时将一行记录写入 `scm_sys_upgrade_info`（`ScmUpgradeInfoDao`）。
- [UpgradeController](file:///d:/workspace/Git/Scm.Net/Scm.Net/Controllers/UpgradeController.cs) 对外暴露 `CheckUpdateAsync` / `HasNewVersionAsync` / `GetVersionHistoryAsync` / `DownloadUpdate`，供前端提示 + 升级流程使用。
- 升级启动器为 `Upgrade.Net.dll`（位于 `Libs/netstandard2.0/`）；路径可通过 `Env.UpgradeFilePath` / `Env.UpgradeJsonPath` 配置。
- **升级过程中切勿调用 `Environment.Exit(0)`** 来终止宿主——应使用 `IHostApplicationLifetime.StopApplication()`，以保证 HostedService 与数据库连接能优雅关闭。

---

## AI / RAG 集成

- 配置：`appsettings.json → Ai`（默认服务商：`deepseek`、`qwen`）。
- `Scm.Ai` 包含请求/响应 DVO（`AiChatRequest`、`AiChatResponse`、`AiEmbeddingResult` 等）。
- `Scm.Core/Ai` 实现 `ScmAiDocService`（知识库 CRUD）与 `AiRagCore`（分块 + 检索）。
- `Ai.Rag` 下的 RAG 参数：`DocDir`、`ChunkSize`、`ChunkOverlap`、`TopK`、`MinScore`、`EmbedBatch`。
- **API Key 为敏感信息**——在 `appsettings.json` 中将 `ApiKey` 留空，并通过环境变量 `SCM__AI__PROVIDERS__<index>__APIKEY` 注入（双下划线分隔层级，index 为数组下标）。
- 完整流程参见 [docs/AiIntegration.md](file:///d:/workspace/Git/Scm.Net/docs/AiIntegration.md)。

---

## 配置与密钥

### 配置文件
- `Scm.Net/appsettings.json` —— 已提交的默认配置（Kestrel `:9999`、SQLite、Redis 缓存、MQTT 开启、Quartz 文件模式）。
- `Scm.Net/appsettings.Development.json` —— 开发环境覆盖（Kestrel `:5000`、Scalar 开启）。
- `Scm.Net/Properties/launchSettings.json` —— 启动配置。
- `env.example` —— 示例环境变量（已提交）。

### 敏感值（永远不要提交）
以下内容均已加入 **.gitignore**：
- `appsettings.local.json`、`appsettings.development.json`、`appsettings.production.json`
- `.env`、`.env.local`、`**/secrets.json`
- `data/`、`upload/`、`images/`、`logs/`、`generator/`

开发环境使用 **User Secrets**：
```bash
cd Scm.Net
dotnet user-secrets init --project Scm.Net
dotnet user-secrets set "Sql:Text" "..." --project Scm.Net
```

生产环境使用**环境变量**：
```bash
export SCM__SQL__TEXT="..."
export SCM__JWT__SECURITY="..."
export SCM__AI__PROVIDERS__0__APIKEY="..."
```
（前缀 `SCM__`，层级之间用双下划线；数组索引用数字。）

完整密钥策略参见 [docs/SecureConfiguration.md](file:///d:/workspace/Git/Scm.Net/docs/SecureConfiguration.md)。

---

## 预编译库

`Libs/` 目录包含闭源 DLL，通过 HintPath 直接引用。目录名对应编译时所用的 TFM，引用时按工程的目标框架选择：
- `Libs/net11.0/` —— `Scm.Aiml.dll`、`Scm.Cache.dll`、`Scm.Cache.Dictionary.dll`、缓存 Provider（`Scm.Cache.Redis/Memory/Garnet.dll`）、`Scm.Plugin.dll`、`Scm.Plugin.Image.dll`、`Scm.Plugin.Image.ImageSharp.dll`、`Scm.Plugin.Image.SkiaSharp.dll`、`Scm.Uid.dll`、`Scm.View.dll`、`Scm.Workflow.dll`。
- `Libs/netstandard2.0/` —— `Scm.Common.File.dll`、`Scm.Common.Http.dll`、`Scm.Common.Otp.dll`、`Scm.Common.Text.dll`、`Scm.Common.Time.dll`、`Renamer.Net.dll`、`Scm.Oidc.Client.dll`、`Upgrade.Net.dll`。
- `Libs/net10.0/` —— 上一代预编译库，仅保留用于回退，`net11.0` 工程不要引用。

`net11.0` 工程引用 `Libs/net11.0`，`netstandard2.0` 工程引用 `Libs/netstandard2.0`，不要混用。不要删除这些文件，也不要期望获取其源代码。所有 `Libs/` 引用已集中到根目录 `Directory.Build.props` 中按 `$(MSBuildProjectName)` 条件声明——新增或调整依赖时只改该文件，不要在各 `.csproj` 中重复写 `<Reference>` / `<HintPath>`。

---

## 动态 API / 插件加载

- [DllExtension.cs](file:///d:/workspace/Git/Scm.Net/Scm.Server/Extensions/DllExtension.cs) 加载 `DllConfig`（来自 `appsettings.json → Project:Service`）中列出的程序集，并自动将 `*Service` 类注册为 Scoped。
- 默认配置的服务程序集：`["Scm.Core"]`。
- 新增插件/模块 DLL 时，将其程序集名称追加到 `appsettings.json` 的 `Project:Service` 中。运行时该 DLL 必须位于宿主的 `BaseDirectory` 下。
- `AddDynamicWebApi()` 将这些服务暴露为 REST 端点。API 文档分组由每个服务上的 `[ApiExplorerSettings(GroupName = "...")]` 决定——group 代码必须与 `Scalar.ApiDocs` 中的条目匹配（如 `scm`、`samples`、`test`）。

---

## 缓存

- 抽象接口：`Com.Scm.Cache.ICacheService`（在 `Scm.Cache.dll` 中）。
- Provider 由 `appsettings.json` 的 `Cache.Type` 选择：
  - `"Redis"`（默认）—— `Scm.Cache.Redis.dll`；`Cache.Text` 为 StackExchange Redis 连接字符串。
  - `"Memory"` —— `Scm.Cache.Memory.dll`。
  - `"Garnet"` —— `Scm.Cache.Garnet.dll`。
- 在 `ScmStartup` 中通过 `services.CacheSetup(envConfig)` 接入。`ApiService` 使用它实现 `SaveSearch`/`ReadSearch` 查询条件缓存。

---

## SignalR

- Hub 端点：`app.MapHub<ScmHub>("/scmhub")`（定义于 `Scm.Server.SignalR`）。
- `JwtMiddleware` 确保已认证的连接携带 `ScmToken`；后台推送应通过 `Scm.Core/Msg` 下的 `SignalRUtil` 调用。

---

## 日志

- **Serilog** 从 `appsettings.json → Serilog` 读取配置。
- Enrichers（增强器）：`FromLogContext`、`WithMachineName`、`WithThreadId`（在 `OutputTemplate` 中使用 `{ThreadId}` 与 `{SourceContext}` 即可追踪线程与来源类）。
- Sinks（输出目标）：`File`（按天滚动，写入 `Logs/` 目录）和 `Console`。
- 调用入口：`LogUtils.Info/Debug/Error/Warning`（来自 `Scm.Common.Log`）。生产代码路径始终使用 `LogUtils`，不要使用 `Console.WriteLine`。
- SQL 日志：在 Debug 级别，`SqlSugarScope` 的 AOP `OnLogExecuting` 会记录每条已参数替换的 SQL（分类为 `"db"`）。

---

## 数据目录

运行时创建的目录（均已加入 .gitignore）。路径相对于 `Env.dataDir`（默认为 `data/`）解析：

| 路径 | Env 配置键 | 内容 |
|------|---------|----------|
| `data/` | `dataDir` | SQLite 数据库、SQL 脚本、字体、uid.db |
| `data/upload/` | `upload` | 上传的文件 |
| `data/images/` | `images` | 图片资源 |
| `logs/` | `logs` | Serilog 滚动日志 |
| `generator/` | `Generator.GeneratorDir` | 代码生成输出 |
| `quartz/settings/` | `Quartz.BaseDir` | Quartz 任务定义 |
| `data/ai/docs/` | `Ai.Rag.DocDir` | RAG 知识库 |

---

## 常见陷阱

1. **不要为领域 CRUD 编写显式的 API Controller**。应在 `Scm.Core` 中写 `*Service` 类，交由动态 Web API 系统暴露。
2. **Nullable 全局禁用**。不要假设可空引用类型会被编译器校验。
3. **Test 项目不是测试套件**。它只是一个控制台实验台，没有配置 `dotnet test` 运行器。
4. **前端代码在独立仓库**。不要在这里找 Vue/Vite 源码；前端项目在另一仓库 `Scm.Vue` 中。
5. **新增项目引用后请重新构建**。整个解决方案共 32 个项目；陈旧的构建产物会导致运行时报找不到程序集的错误。
6. **`BrokerConfig` 中 MQTT Broker 默认为 `Enabled = false`**。仅当配置节显式启用时才会启动 Broker。客户端注册不受限制——可以指向外部 Broker。
7. **MQTT 启动顺序**：客户端 HostedService 可能在 Broker 开始监听前就运行。应在客户端的 `StartAsync`/`ExecuteAsync` 中实现重试/退避机制。
8. **对每请求上下文使用 `AsyncLocal`，而非 `ThreadLocal`**。`ThreadLocal<ScmToken>` 在 ASP.NET Core 中的 `await` 线程切换后会丢失状态。
9. **`multipart/form-data` 上传必须加 `[FromForm]`**。否则 `path`/`file` 等字段会绑定为 `null`。若要同时支持 URL 参数与表单绑定，可在代码中从 `HttpContext.Request.Query[...]` 读取回退值。
10. **`Enabled` 之类的默认值往往是陷阱**。许多配置类（如 `BrokerConfig`）的 C# 默认值并非零值；总是在 `appsettings.json` 中显式设置，不要依赖 C# 默认。
11. **后台服务没有 `HttpContext`**。Quartz 任务与 `IHostedService` 实现在使用 `SugarRepository` 之前，必须自行调用 `IJwtTokenHolder.SetToken(...)`，否则数据权限过滤会基于空令牌执行。
12. **生成器前端模板与前端执行器强绑定**。`data/templates/foreground/api.txt` 产出「声明式接口模型」（只声明 `url`/`name`/`method`/`path`，不写请求函数），`foreground/edit.txt` 也改为无动词调用（如 `$API.{TableName}.edit(row.id)`）。请求动词由前端 `Scm.Vue` 的 `src/api/executor.js` 统一执行；给尚未升级该执行器的老前端项目出代码前，须先在目标项目补齐 `src/api/executor.js`，否则生成的模型不会被 `$API` 包装成可调用方法。
12. **不要从请求处理器中调用 `Environment.Exit()`**。升级流程中应使用 `IHostApplicationLifetime.StopApplication()` 进行优雅关闭。
13. **Quartz 4.x 不要再用 `Quartz.Spi` 或自定义 `IJobFactory`**。调度器由 `AddQuartz` 装配，列表查询用 `QueryJobs`/`QueryTriggers`，作业实现返回 `ValueTask` 并接收 `CancellationToken`。
14. **CsvHelper 34 与 MailKit 5 的 API 已重写**。导出使用 `CsvWriter.Create(writer, CsvWriterOptions.Default)` + `EndRecord()`；邮件发送使用 `client.Send(new SendRequest(message))`。详见 [docs/UpgradeToNet11.md](file:///d:/workspace/Git/Scm.Net/docs/UpgradeToNet11.md)。

---

## 延伸阅读

- [docs/AiIntegration.md](file:///d:/workspace/Git/Scm.Net/docs/AiIntegration.md) —— AI 服务商 + RAG 管线详情。
- [docs/SecureConfiguration.md](file:///d:/workspace/Git/Scm.Net/docs/SecureConfiguration.md) —— User Secrets / 环境变量策略。
- [docs/Conventions.md](file:///d:/workspace/Git/Scm.Net/docs/Conventions.md) —— **全局开发约定总纲**（四个仓库共用）。
- [docs/UnifiedApiResponse.md](file:///d:/workspace/Git/Scm.Net/docs/UnifiedApiResponse.md) —— 统一响应封装约定。
- [docs/UpgradeToNet11.md](file:///d:/workspace/Git/Scm.Net/docs/UpgradeToNet11.md) —— .NET 11.0 升级实录（Quartz 4.x / CsvHelper 34 / MailKit 5 破坏性变更）。
