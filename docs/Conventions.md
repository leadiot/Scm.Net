# 全局开发约定

> 适用范围：`Scm.Net`、`Scm.Vue`、`Nas.Net`、`Nas.App` 四个仓库共用。
> 本文是**唯一通用约定来源**，由四个仓库的 `AGENTS.md` 汇总去重而成；各仓库 `AGENTS.md` 只保留仓库特有细节（见 §9）。
> 本文与仓库 `AGENTS.md` 冲突时以本文为准；条款细节文档见文末「延伸阅读」。

## 1. 协作流程：先讨论，确认后执行

- 非平凡改动（超过单点修复、涉及接口契约 / 数据模型 / 跨端行为 / 目录结构）**先给方案再动手**：说明要做什么、影响哪些文件、契约是否变化、怎么验证。
- 讨论阶段**只读不写**：可以查代码、列方案与选项，禁止顺手改代码或提交。
- 得到明确确认（如「直接开始」「按这个方案修改」）后才实施；实施中若方案前提不成立，停下来重新对齐，不自行扩大范围。
- **歧义先确认**：遇到口径、边界、行为不一致，列 2–4 个选项给出推荐项与取舍，不擅自拍板。
- **改动小而聚焦**：不顺手重构无关代码，不新增未使用的抽象。

## 2. 传输契约：统一信封 + snake_case

- 所有 HTTP 响应使用统一信封，字段一律 **snake_case**：

```json
{ "success": true, "code": 0, "state": null, "message": null, "data": {}, "path": "/api/...", "time": 1704067200000, "trace_id": "..." }
```

- `success` 只表达操作是否完成，业务结果看 `state`；`code` **已弃用**，禁止新增依赖（旧服务端 200 仅作兼容回退）。
- **信封不可嵌套**：`data` 只承载 Dto / Dvo / 标量 / 列表 / 分页体。
- 四层对象边界不得混淆：Request（入参）/ Dto（可回写契约）/ Dvo（只读视图）/ Response（仅框架信封，禁止添加业务字段）。
- 分页统一 `ScmPageResultDto<T>`：`items / total_items / total_pages`（客户端读取需兼容 snake_case）。
- 业务异常由框架统一出口抛出，**禁止手工拼装响应**；成功响应默认由框架包装。

### 2.1 跨端数据类型口径

| 类型 | 口径 |
|---|---|
| Long / 雪花 id | 服务端默认序列化为**字符串**传输；客户端反序列化必须同时兼容字符串与数字 |
| 布尔 | 服务端不使用 JSON `bool`，统一 `ScmBoolEnum` 数值（`0` None / `1` False / `2` True） |
| 时间 | 毫秒级 Long 时间戳（Unix 毫秒），不收发 ISO 日期字符串 |
| 空结果 | 需要跨端互通的接口成功响应 `data` 不为 `null`：写操作 `{}`、集合 `[]`、计数 `0`、单对象无匹配抛 `NotFound` |

### 2.2 客户端调用边界

- **只有 API 层发请求**（`src/api/` / `api.rs`）；视图不直接 `invoke`、不直接 `axios`。
- API 模型为**声明式**（只声明 `url` / `name` / `method` / `path` / `query`），由执行器包装成可直接调用的方法：`$API.x.y(param)`，**不写动词**（禁止 `.page.get(...)` 这类旧写法）。
- 跨端 HTTP（请求体、查询键、响应字段）一律 snake_case；Tauri Rust → JS 的 IPC 与 Vue 内部状态保留 camelCase；网络 DTO **禁止** `#[serde(rename_all = "camelCase")]`，兼容旧服务端只在反序列化侧加 `alias`。
- 查询参数键变更须前后端同批发布（服务端先加别名过渡）。

## 3. 多语言：服务端给 state，客户端做翻译

- 服务端**不返回硬编码业务文案**：抛业务异常时传状态键，统一使用各项目状态键常量类（`ScmApiState`、`NasApiState`）；Rust 侧返回 `AppError::Api("api.state.xxx")`。
- 状态键命名：`api.state.{模块}.{对象}.{原因}`；无明确业务模块归属的统一放 `api.state.common.*`。动态值（文件名、数量、秒数）**不拼进状态键**，需要时走 `data` 或前端文案插值。
- 客户端按当前显示语言渲染 `state`，`message` 仅作兜底；禁止依赖 `code` 判断业务分支。
- 新增状态键必须**三处同步**：服务端常量 + 全部语种译文（`zh-CN / zh-TW / en`）+ 契约文档 / 权限矩阵；缺任一处视为未完成。
- 界面文案一律走 i18n 键（`messages/` 按「模块.功能.资源」组织，支持 `{name}` 插值），不在代码里写中文常量。
- 允许保留的自然语言：日志、代码注释、运维告警（不面向终端用户）。

## 4. 复用：同一口径只保留一份实现

- **同构逻辑出现第二次就抽取**：服务端抽公共基类 / 工具 / 策略表，客户端抽 composable、公共组件或常量表。
- **禁止跨视图 / 跨控制器复制粘贴**同类逻辑（同一套上传 / 移动入口、路径判断、鉴权校验、端点 URL 都只能有一份）。
- **禁止按空间 / 模块横向复制视图**：差异由能力表驱动，按能力纵向抽 composable（如 `useRemoteCapabilities` + `useRemoteToolbarActions`）。
- **组件与骨架统一**：新页面一律用既有组件体系与该框架的全局注册表（Nas.App 的 `Sc*` 组件、Scm.Vue 的 `scui.js` 全局组件）；同类交互（弹层、菜单、选项卡、选择器、提示）只用约定的那一个组件，不手写骨架。
- 页面专属子组件直接并入页面，不为单页 props/emit 转接建一层；可跨页复用的交互原语才抽成标准组件。
- 复用要有边界：只服务一次性场景的逻辑不包装成"通用工具"，避免过度抽象。

## 5. 常量与枚举：禁止硬编码

- 服务端：状态键、路径、空间标识、操作名、端点、上限值、并发 / 重试次数、分片参数一律走常量类或枚举（`ScmApiState`、`NasApiState`、`NasEnv`、`NasUploadConst`、`NasResSpacePolicy.Operation` 等）。
- 客户端：状态键走 `API_STATE`，文件类型 / 工具栏 / 左滑动作走 `FILE_TYPE`、`TOOLBAR_ACTION`、`SWIPE_ACTION`，空间标识走 `REMOTE_SPACES`；禁止字符串字面量比较。
- **魔法数字必须命名**：超时、分页大小、分片大小、上传上限、层级阈值、并发数等（分页统一 `PAGE.SIZE`）。
- 样式同样禁止硬编码：颜色 / 间距 / 圆角 / 字号只用设计令牌与 CSS 变量（`--sc-*`、`--taskbar-height` 等），不写死色值。
- 依赖版本集中管理（`Directory.Packages.props`），不在单个项目文件里写 `Version`。
- 例外：仅用于日志 / 注释的字面量、一次性脚本。

## 6. 分层与命名（通用）

- 服务端不为领域 CRUD 写显式 Controller，写 `*Service` 由动态 Web API 暴露；显式 Controller 只用于非动态场景。
- 客户端统一 `<script setup>` + Composition API，`@/` 指向 `src/`；组件名与样式变量/类名统一前缀（`ScXxx` / `sc-*` / `--sc-*`）。
- 页面注册、导航、菜单 key 集中定义（`pageKeys.js` / `desktopNav.js` / `mobileNav.js`），不在视图里写死页面 key。
- 注释与提交说明使用**中文**；只为不直观的逻辑写注释，不复述代码。

## 7. 文档同步

- `README.md`（中文）与 `README.en.md`（英文）内容一一对应，功能 / 命令 / 链接变更时两份一起改。
- 契约类改动（信封、状态键、权限矩阵、命令注册）必须同批更新对应 `docs/spec/**` 或契约文档，不允许"代码先行、文档后补"。
- 仓库 `AGENTS.md` 只写仓库特有内容；通用条款统一维护在本文。

## 8. 提交前检查

| 检查项 | 判定 |
|---|---|
| 方案已确认，改动范围与方案一致，无顺手重构 | 必须 |
| 接口仍为统一信封 + snake_case，无信封嵌套、无新增业务字段 | 必须 |
| 新增提示只给 `state`（`message` 可选），`zh-CN / zh-TW / en` 译文齐全 | 必须 |
| 同类逻辑已复用既有抽象，未横向复制视图或控制器 | 必须 |
| 无新增魔法字符串 / 数字 / 硬编码色值，常量与枚举齐备 | 必须 |
| 构建与测试通过（见下表命令） | 必须 |
| 文档 / spec / 三语包与实现同批更新 | 必须 |
| 提交信息与改动范围相符；不提交无关格式化、本地调试文件与敏感值 | 必须 |

| 仓库 | 构建 / 检查命令 |
|---|---|
| Scm.Net | `dotnet build Scm.Net.sln -c Release` |
| Scm.Vue | `npm run build` |
| Nas.Net | `dotnet build` |
| Nas.App | `npm run build` + `cd src-tauri; cargo check`（改动 Rust 时 `cargo test`） |

## 9. 各仓库特有条款（只在这些仓库生效，不上升为通用）

| 仓库 | 特有内容 | 出处 |
|---|---|---|
| Scm.Net | `net11.0` / `netstandard2.0` TFM 划分、中央包版本、服务自动发现、SqlSugar 单表优先、Mapster、契约包职责（`Scm.Common.Dto` / `Scm.Server.Dvo`）、MQTT / Quartz / SignalR / 缓存 / 升级检测、常见陷阱清单 | [AGENTS.md](file:///d:/workspace/Git/Scm.Net/AGENTS.md) |
| Scm.Vue | Vue 3 + Vite + Element Plus、Hash 路由与后端下发菜单、三种布局、云桌面主题（`theme-*` / `--xp-*`）、`scui.js` 全局注册、`v-auth`/`v-role` 指令、Pinia store 划分 | [AGENTS.md](file:///d:/workspace/Git/Scm.Vue/AGENTS.md) |
| Nas.Net | Scm 预编译 `Libs` 同步规则、服务 / 控制器边界、空间权限策略表与校验点、软删除口径、私密票据与上传约束、发布脚本 | [AGENTS.md](file:///d:/workspace/Git/Nas.Net/AGENTS.md) |
| Nas.App | Tauri 2 + Rust 命令注册、`Sc*` 组件体系与页面范式、双端界面隔离、图标 snake_case 名、令牌与主题、同步引擎（路径 / 副本 / 清理 / 台账）、CSP 与内联样式、本地优先同步表约定 | [AGENTS.md](file:///d:/workspace/Git/Nas.App/AGENTS.md) |

## 10. 维护规则

- 新增通用条款先在本文登记，再按需在仓库 `AGENTS.md` 留一行指针，避免同一句话抄四份。
- 只在一个仓库成立的条款留在该仓库 `AGENTS.md`（或升格为通用时同步删掉仓库内重复表述）。
- 删除或放宽条款需在提交说明里写明原因与影响面。

## 延伸阅读

- [docs/UnifiedApiResponse.md](file:///d:/workspace/Git/Scm.Net/docs/UnifiedApiResponse.md) —— 统一信封字段、类型与异常出口。
- [docs/SecureConfiguration.md](file:///d:/workspace/Git/Scm.Net/docs/SecureConfiguration.md) —— 配置与敏感值策略。
- Nas.App `docs/spec/api-snake-case-contract.md` / `api-state-contract.md` / `api-non-null-contract.md` —— 跨端命名、状态键与非空返回契约。
