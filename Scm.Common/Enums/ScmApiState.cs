namespace Com.Scm.Enums
{
    /// <summary>
    /// 面向多语言场景的 API 业务状态键。
    /// 命名约定：api.state.{模块}.{对象}.{原因}，全小写、下划线分词，不随语种变化。
    /// 服务端只下发 state（可选附带兜底 message），由客户端按当前语种翻译展示；
    /// 业务代码禁止新增面向用户的中文异常文案。
    /// </summary>
    public static class ScmApiState
    {
        // ===== 框架级：请求与鉴权 =====
        /// <summary>请求参数验证失败</summary>
        public const string RequestInvalid = "api.state.request.invalid";
        /// <summary>无效的时间戳</summary>
        public const string RequestTimestamp = "api.state.request.timestamp";
        /// <summary>请求签名不合法</summary>
        public const string RequestSign = "api.state.request.sign";
        /// <summary>请求参数不能为空</summary>
        public const string RequestParamEmpty = "api.state.request.param_empty";
        /// <summary>资源不存在</summary>
        public const string RequestNotFound = "api.state.request.notfound";
        /// <summary>请求方法不允许</summary>
        public const string RequestMethod = "api.state.request.method";
        /// <summary>请求处理失败</summary>
        public const string RequestFailed = "api.state.request.failed";
        /// <summary>未授权访问</summary>
        public const string AuthUnauthorized = "api.state.auth.unauthorized";
        /// <summary>禁止访问</summary>
        public const string AuthForbidden = "api.state.auth.forbidden";

        // ===== 通用业务（common） =====
        /// <summary>无效的数据信息，更新失败</summary>
        public const string InvalidData = "api.state.common.invalid_data";
        /// <summary>无效的子项信息</summary>
        public const string InvalidItem = "api.state.common.invalid_item";
        /// <summary>无效的上级节点</summary>
        public const string ParentInvalid = "api.state.common.parent_invalid";
        /// <summary>页面已过期，请刷新后重试</summary>
        public const string PageExpired = "api.state.common.page_expired";
        /// <summary>编码已存在</summary>
        public const string DuplicateCode = "api.state.common.duplicate.code";
        /// <summary>名称已存在</summary>
        public const string DuplicateName = "api.state.common.duplicate.name";
        /// <summary>值已存在</summary>
        public const string DuplicateValue = "api.state.common.duplicate.value";
        /// <summary>上传内容不能为空</summary>
        public const string UploadEmpty = "api.state.common.upload.empty";
        /// <summary>不支持的文件类型</summary>
        public const string UploadTypeUnsupported = "api.state.common.upload.type_unsupported";
        /// <summary>未知的上传类型</summary>
        public const string UploadTypeUnknown = "api.state.common.upload.type_unknown";

        // ===== 联合登录（oauth） =====
        /// <summary>无效的联合登录信息</summary>
        public const string OAuthInvalid = "api.state.oauth.invalid";
        /// <summary>OIDC 服务访问异常</summary>
        public const string OAuthOidcFailed = "api.state.oauth.oidc_failed";
        /// <summary>联合登录已绑定多个账户</summary>
        public const string OAuthMultiBound = "api.state.oauth.multi_bound";
        /// <summary>联合登录已绑定其它账户</summary>
        public const string OAuthOtherBound = "api.state.oauth.other_bound";
        /// <summary>联合登录不存在关联账户</summary>
        public const string OAuthUnbound = "api.state.oauth.unbound";
        /// <summary>联合登录存在多个关联账户</summary>
        public const string OAuthMultiple = "api.state.oauth.multiple";
        /// <summary>联合登录授权已过期</summary>
        public const string OAuthExpired = "api.state.oauth.expired";

        // ===== 用户组织权限（ur） =====
        /// <summary>用户编码已存在</summary>
        public const string UrUserCodeDuplicate = "api.state.ur.user.code_duplicate";
        /// <summary>用户名称已存在</summary>
        public const string UrUserNameDuplicate = "api.state.ur.user.name_duplicate";
        /// <summary>无效的用户信息</summary>
        public const string UrUserInvalid = "api.state.ur.user.invalid";
        /// <summary>用户不存在</summary>
        public const string UrUserNotFound = "api.state.ur.user.notfound";
        /// <summary>角色存在互斥关系</summary>
        public const string UrUserRoleConflict = "api.state.ur.user.role_conflict";
        /// <summary>已达到角色设置最大边界值</summary>
        public const string UrUserRoleLimit = "api.state.ur.user.role_limit";
        /// <summary>角色名称已存在</summary>
        public const string UrRoleNameDuplicate = "api.state.ur.role.name_duplicate";
        /// <summary>无效的角色信息</summary>
        public const string UrRoleInvalid = "api.state.ur.role.invalid";
        /// <summary>已存在相同的互斥规则</summary>
        public const string UrRoleConflictDuplicate = "api.state.ur.role_conflict.duplicate";
        /// <summary>角色存在互斥关系，无法授权</summary>
        public const string UrRoleAuthConflict = "api.state.ur.role_auth.conflict";
        /// <summary>组织编码已存在</summary>
        public const string UrOrganizeCodeDuplicate = "api.state.ur.organize.code_duplicate";
        /// <summary>组织名称已存在</summary>
        public const string UrOrganizeNameDuplicate = "api.state.ur.organize.name_duplicate";
        /// <summary>无效的组织信息</summary>
        public const string UrOrganizeInvalid = "api.state.ur.organize.invalid";
        /// <summary>无效的人员信息</summary>
        public const string UrOrganizeUserInvalid = "api.state.ur.organize.user_invalid";
        /// <summary>群组编码已存在</summary>
        public const string UrGroupCodeDuplicate = "api.state.ur.group.code_duplicate";
        /// <summary>群组名称已存在</summary>
        public const string UrGroupNameDuplicate = "api.state.ur.group.name_duplicate";
        /// <summary>无效的群组信息</summary>
        public const string UrGroupInvalid = "api.state.ur.group.invalid";
        /// <summary>岗位名称已存在</summary>
        public const string UrPositionNameDuplicate = "api.state.ur.position.name_duplicate";
        /// <summary>终端名称已存在</summary>
        public const string UrTerminalNameDuplicate = "api.state.ur.terminal.name_duplicate";
        /// <summary>无效的终端</summary>
        public const string UrTerminalInvalid = "api.state.ur.terminal.invalid";
        /// <summary>无效的终端代码</summary>
        public const string UrTerminalCodeInvalid = "api.state.ur.terminal.code_invalid";
        /// <summary>输入口令不能为空</summary>
        public const string UrOtpCodeRequired = "api.state.ur.otp.code_required";
        /// <summary>无效的口令格式</summary>
        public const string UrOtpCodeInvalid = "api.state.ur.otp.code_invalid";

        // ===== 设备终端（terminal） =====
        /// <summary>无效的终端信息</summary>
        public const string TerminalInvalid = "api.state.terminal.invalid";
        /// <summary>无效的终端类型</summary>
        public const string TerminalTypeInvalid = "api.state.terminal.type_invalid";
        /// <summary>无效的终端代码或口令</summary>
        public const string TerminalCodeInvalid = "api.state.terminal.code_invalid";
        /// <summary>设备已绑定到其它终端</summary>
        public const string TerminalDeviceBound = "api.state.terminal.device_bound";

        // ===== 系统（sys） =====
        /// <summary>投票规则名称已存在</summary>
        public const string SysVoteNameDuplicate = "api.state.sys.vote.name_duplicate";
        /// <summary>计量单位编码已存在</summary>
        public const string SysUomCodeDuplicate = "api.state.sys.uom.code_duplicate";
        /// <summary>计量单位名称已存在</summary>
        public const string SysUomNameDuplicate = "api.state.sys.uom.name_duplicate";
        /// <summary>无效的计量单位</summary>
        public const string SysUomInvalid = "api.state.sys.uom.invalid";
        /// <summary>无效的参照单位</summary>
        public const string SysUomRefInvalid = "api.state.sys.uom.ref_invalid";
        /// <summary>主题名称已存在</summary>
        public const string SysThemeNameDuplicate = "api.state.sys.theme.name_duplicate";
        /// <summary>待办标题不能为空</summary>
        public const string SysGtdTitleRequired = "api.state.sys.gtd.title_required";
        /// <summary>待办不存在</summary>
        public const string SysGtdNotFound = "api.state.sys.gtd.not_found";
        /// <summary>待办明细标题不能为空</summary>
        public const string SysGtdDetailTitleRequired = "api.state.sys.gtd_detail.title_required";
        /// <summary>待办明细必须归属一个待办</summary>
        public const string SysGtdDetailHeaderRequired = "api.state.sys.gtd_detail.header_required";
        /// <summary>待办明细不存在</summary>
        public const string SysGtdDetailNotFound = "api.state.sys.gtd_detail.not_found";
        /// <summary>单据编码已存在</summary>
        public const string SysFlowOrderCodeDuplicate = "api.state.sys.flow_order.code_duplicate";
        /// <summary>单据名称已存在</summary>
        public const string SysFlowOrderNameDuplicate = "api.state.sys.flow_order.name_duplicate";
        /// <summary>无效的单据</summary>
        public const string SysFlowOrderInvalid = "api.state.sys.flow_order.invalid";
        /// <summary>流程名称已存在</summary>
        public const string SysFlowInfoNameDuplicate = "api.state.sys.flow_info.name_duplicate";
        /// <summary>路径不存在</summary>
        public const string SysFilePathNotFound = "api.state.sys.file.path_not_found";
        /// <summary>目录已存在</summary>
        public const string SysFileDirExists = "api.state.sys.file.dir_exists";
        /// <summary>文件已存在</summary>
        public const string SysFileExists = "api.state.sys.file.exists";

        // ===== 资源（res） =====
        /// <summary>组织编码已存在</summary>
        public const string ResOrgCodeDuplicate = "api.state.res.org.code_duplicate";
        /// <summary>组织名称已存在</summary>
        public const string ResOrgNameDuplicate = "api.state.res.org.name_duplicate";
        /// <summary>无效的组织</summary>
        public const string ResOrgInvalid = "api.state.res.org.invalid";
        /// <summary>后缀代码长度不合法</summary>
        public const string ResExtCodeInvalid = "api.state.res.ext.code_invalid";
        /// <summary>无效的文件类型</summary>
        public const string ResExtTypeInvalid = "api.state.res.ext.type_invalid";
        /// <summary>后缀编码已存在</summary>
        public const string ResExtCodeDuplicate = "api.state.res.ext.code_duplicate";
        /// <summary>无效的后缀</summary>
        public const string ResExtInvalid = "api.state.res.ext.invalid";
        /// <summary>应用编码已存在</summary>
        public const string ResAppCodeDuplicate = "api.state.res.app.code_duplicate";
        /// <summary>应用名称已存在</summary>
        public const string ResAppNameDuplicate = "api.state.res.app.name_duplicate";
        /// <summary>无效的应用</summary>
        public const string ResAppInvalid = "api.state.res.app.invalid";

        // ===== 消息（msg） =====
        /// <summary>发件人不能为空</summary>
        public const string MsgNoticeSenderRequired = "api.state.msg.notice.sender_required";
        /// <summary>无效的评论对象</summary>
        public const string MsgCommentTargetInvalid = "api.state.msg.comment.target_invalid";
        /// <summary>无效的回复对象</summary>
        public const string MsgCommentReplyInvalid = "api.state.msg.comment.reply_invalid";

        // ===== 开发（dev） =====
        /// <summary>无效的来源节点</summary>
        public const string DevMenuSourceInvalid = "api.state.dev.menu.source_invalid";
        /// <summary>无效的目的节点</summary>
        public const string DevMenuTargetInvalid = "api.state.dev.menu.target_invalid";
        /// <summary>无效的排序方式</summary>
        public const string DevMenuSortInvalid = "api.state.dev.menu.sort_invalid";
        /// <summary>应用编码已存在</summary>
        public const string DevAppCodeDuplicate = "api.state.dev.app.code_duplicate";
        /// <summary>应用名称已存在</summary>
        public const string DevAppNameDuplicate = "api.state.dev.app.name_duplicate";
        /// <summary>数据库连接失败</summary>
        public const string DevSqlConnectFailed = "api.state.dev.sql.connect_failed";
        /// <summary>待执行语句为空</summary>
        public const string DevSqlStatementEmpty = "api.state.dev.sql.statement_empty";

        // ===== 配置（cfg） =====
        /// <summary>菜单编码已存在</summary>
        public const string CfgMenuCodeDuplicate = "api.state.cfg.menu.code_duplicate";
        /// <summary>无效的菜单</summary>
        public const string CfgMenuInvalid = "api.state.cfg.menu.invalid";
        /// <summary>无效的菜单信息</summary>
        public const string CfgMenuInfoInvalid = "api.state.cfg.menu.info_invalid";

        // ===== AI 知识库（ai） =====
        /// <summary>文档不存在</summary>
        public const string AiDocNotFound = "api.state.ai.doc.not_found";
        /// <summary>文档内容为空，无法建立索引</summary>
        public const string AiDocContentEmpty = "api.state.ai.doc.content_empty";
        /// <summary>问题内容不能为空</summary>
        public const string AiChatQuestionRequired = "api.state.ai.chat.question_required";
        /// <summary>对话消息不能为空</summary>
        public const string AiChatMessageRequired = "api.state.ai.chat.message_required";
        /// <summary>问题向量化失败</summary>
        public const string AiChatEmbeddingFailed = "api.state.ai.chat.embedding_failed";
        /// <summary>知识库暂无已索引的文档</summary>
        public const string AiChatNoDocument = "api.state.ai.chat.no_document";

        // ===== 登录 / 注册（operator） =====
        /// <summary>无效的登录模式</summary>
        public const string OperatorLoginModeInvalid = "api.state.operator.login.mode_invalid";
        /// <summary>验证码输入错误</summary>
        public const string OperatorLoginCaptchaInvalid = "api.state.operator.login.captcha_invalid";
        /// <summary>无效的登录用户</summary>
        public const string OperatorLoginUserInvalid = "api.state.operator.login.user_invalid";
        /// <summary>无效的登录密码</summary>
        public const string OperatorLoginPasswordInvalid = "api.state.operator.login.password_invalid";
        /// <summary>账号或密码输入错误</summary>
        public const string OperatorLoginCredentialInvalid = "api.state.operator.login.credential_invalid";
        /// <summary>无效的手机号码</summary>
        public const string OperatorLoginMobileInvalid = "api.state.operator.login.mobile_invalid";
        /// <summary>无效的电子邮件</summary>
        public const string OperatorLoginEmailInvalid = "api.state.operator.login.email_invalid";
        /// <summary>不支持的登录方式</summary>
        public const string OperatorLoginMethodUnsupported = "api.state.operator.login.method_unsupported";
        /// <summary>无效的用户账户</summary>
        public const string OperatorLoginAccountInvalid = "api.state.operator.login.account_invalid";
        /// <summary>用户注册失败，请重试</summary>
        public const string OperatorLoginRegisterFailed = "api.state.operator.login.register_failed";
        /// <summary>不存在已注册账户</summary>
        public const string OperatorLoginAccountMissing = "api.state.operator.login.account_missing";
        /// <summary>登录用户不能为空</summary>
        public const string OperatorLoginUserRequired = "api.state.operator.login.user_required";
        /// <summary>登录口令不能为空</summary>
        public const string OperatorLoginPasswordRequired = "api.state.operator.login.password_required";
        /// <summary>用户已存在</summary>
        public const string OperatorSignonUserDuplicate = "api.state.operator.signon.user_duplicate";
        /// <summary>用户信息注册失败，请修改名称后重试</summary>
        public const string OperatorSignonRegisterFailed = "api.state.operator.signon.register_failed";
        /// <summary>无效的登录用户，请重新输入</summary>
        public const string OperatorSignonUserInvalid = "api.state.operator.signon.user_invalid";
        /// <summary>无效的登录密码，请重新输入</summary>
        public const string OperatorSignonPasswordInvalid = "api.state.operator.signon.password_invalid";
        /// <summary>账户或密码输入错误，请重试</summary>
        public const string OperatorSignonCredentialInvalid = "api.state.operator.signon.credential_invalid";
        /// <summary>账号被冻结，请联系管理员</summary>
        public const string OperatorSignonAccountFrozen = "api.state.operator.signon.account_frozen";
        /// <summary>登录失败次数过多，请稍后重试</summary>
        public const string OperatorSignonRetryLater = "api.state.operator.signon.retry_later";
        /// <summary>用户注册失败，请联系网站管理员</summary>
        public const string OperatorSignonRegisterFailedFinal = "api.state.operator.signon.register_failed_final";
        /// <summary>原密码输入错误</summary>
        public const string OperatorPasswordOldInvalid = "api.state.operator.password.old_invalid";
        /// <summary>不支持的验证码方式</summary>
        public const string OperatorOtpMethodUnsupported = "api.state.operator.otp.method_unsupported";

        // ===== 数据库 / 升级（运维） =====
        /// <summary>不支持的数据库类型</summary>
        public const string DbTypeUnsupported = "api.state.db.type_unsupported";
        /// <summary>示例业务异常</summary>
        public const string DemoBusiness = "api.state.demo.business";

        // ===== 导出任务（export） =====
        /// <summary>查询条件为空</summary>
        public const string ExportQueryEmpty = "api.state.export.query_empty";
        /// <summary>查询条件无效</summary>
        public const string ExportQueryInvalid = "api.state.export.query_invalid";
        /// <summary>无效的导出任务</summary>
        public const string ExportTaskInvalid = "api.state.export.task_invalid";
        /// <summary>下载路径为空</summary>
        public const string UpgradePathEmpty = "api.state.upgrade.path_empty";
        /// <summary>指定的版本不存在</summary>
        public const string UpgradeVersionNotFound = "api.state.upgrade.version_not_found";
        /// <summary>升级文件下载中</summary>
        public const string UpgradeDownloading = "api.state.upgrade.downloading";
        /// <summary>升级文件下载失败</summary>
        public const string UpgradeDownloadFailed = "api.state.upgrade.download_failed";
        /// <summary>升级文件不存在</summary>
        public const string UpgradeFileMissing = "api.state.upgrade.file_missing";
        /// <summary>升级程序不存在，无法执行升级</summary>
        public const string UpgradeProgramMissing = "api.state.upgrade.program_missing";
    }
}
