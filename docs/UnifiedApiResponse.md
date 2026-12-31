# 统一 API 响应格式

## 概述

Scm.Net 的 API 响应遵循统一信封约定：**信封字段使用 snake_case**，与 DTO 属性、数据库列名保持一致，避免跨语言序列化歧义（同一响应体内不再混用 PascalCase / camelCase / snake_case）。

信封由**服务返回值**承载，不使用响应包装中间件——动态 API 的返回值原样序列化，避免破坏文件下载、流式响应与既有前端契约。

## 响应格式

```json
{
  "success": true,
  "code": 0,
  "state": null,
  "message": null,
  "data": { },
  "path": "/api/ur/user/get",
  "time": 1704067200000,
  "trace_id": "0HN7GK2..."
}
```

| 字段 | 类型 | 说明 |
|------|------|------|
| `success` | bool | 是否成功。只表达操作是否完成，不承担错误分类 |
| `code` | int | **已弃用**：`0` 成功、非 `0` 失败，仅为兼容旧客户端保留；业务结果一律看 `state` |
| `state` | string | 机器可读的业务状态键（如 `api.state.ur.user.notfound`），**不随语种变化** |
| `message` | string | 按请求语种渲染的文案；带 `state` 时可为空，由客户端按 `state` 渲染 |
| `data` | any | 业务数据；分页为 `{ items, total_items, total_pages }` |
| `path` | string | 请求路径 |
| `time` | long | 响应时间（毫秒时间戳） |
| `trace_id` | string | 链路跟踪标识，便于前后端联查日志 |

空值字段不输出（`NullValueHandling.Ignore`）。

## 类型

| 类型 | 用途 |
|------|------|
| `ScmApiResponse` | 无数据响应 |
| `ScmApiDataResponse<T>` | 带数据的响应（推荐新接口使用） |
| `ScmPageResultDto<T>` | 分页数据体（`items / total_items / total_pages`） |

> 成功路径通常**直接返回业务 Dvo / Dto**（如 `ScmUploadDvo`、`ScmExportDvo`、`ScmPageResultDto<T>`），
> 由 `AopActionFilter` 统一包进 `data`；显式信封（`ScmApiResponse` / `ScmApiDataResponse<T>`）用于无数据应答。
> 信封类型不再提供 `SetSuccess` / `SetFailure` 方法：成功直接给字段赋值，失败一律抛异常。

```csharp
public ScmApiDataResponse<UserDvo> GetUser(long id)
{
    return new ScmApiDataResponse<UserDvo>
    {
        success = true,
        code = 0,
        data = dvo
    };
}
```

## 异常处理

所有 API 异常由 `GlobalExceptionFilter`（MVC 过滤器）统一处理；MVC 之外的异常由 `ExceptionMiddleware` 兜底，两者输出同一信封。**不要在 Controller / Service 中 try-catch 后自行拼装错误响应。**

```csharp
if (user == null)
{
    throw new NotFoundException("api.state.ur.user.notfound");
}
```

| 异常 | HTTP | code |
|------|------|------|
| `ValidationException` | 400 | 1001 |
| `NotFoundException` | 404 | 1002 |
| `UnauthorizedException` | 401 | 401 |
| `ForbiddenException` | 403 | 403 |
| `BusinessException` | 200（业务拒绝，非传输失败） | 1000 或自定义 |
| 其它异常 | 500 | 500（生产环境隐藏原始消息） |

模型校验失败（`AddApiBehavior`）返回 HTTP 400，`state = "api.state.request.invalid"`，`code = 1001`。

认证/授权/路由产生的无响应体状态码（401/403/404/405）由 `UseScmStatusCodePages` 补齐同一信封。

### 多语言

- 业务代码只抛状态键：`throw new BusinessException("api.state.<module>.<error>")`，**禁止硬编码提示文案**。
- `BusinessException` 自动把 `api.state.` 前缀解析进 `state`，`message` 留空，由客户端按语种词典渲染。
- 状态键命名：`api.state.{module}.{error}`，全小写，点分。

## code 弃用与移除路线

`ScmApiResponse.code` 已标记 `[Obsolete]`（编译期警告），语义收敛为「0 成功 / 非 0 失败」，不再承载错误分类：

| 阶段 | 服务端 | 客户端 |
|------|--------|--------|
| 当前（兼容期） | 异常出口照常写入 `code`，成功响应默认 0 | 一律按 `success` + `state` 判定，禁止按 `code` 分支 |
| 过渡期 | 新接口不再设置 `code`（保持默认 0） | 清理残留的 `code` 判断逻辑 |
| 移除 | 从信封中删除 `code` 字段 | 无依赖，无需改动 |

> 判定失败必须用 `success === false`，分类提示必须用 `state`；`code` 只用于识别历史上的 200/401/403 旧契约。

## 不要这样做

1. **不要**重新引入响应包装中间件（读取响应流再包一层）：会破坏文件下载与既有前端契约。
2. **不要**在接口里手写 `{ success = false, message = ... }` 却不抛异常：错误分类应交给异常出口。
3. **不要**新增 PascalCase / camelCase 的响应字段：统一 snake_case。
4. **不要**在新代码里读取 `code` 做业务判定：该字段已弃用，后续版本移除。