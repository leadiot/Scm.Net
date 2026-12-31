using Com.Scm.Enums;
using Com.Scm.Cfg;
using Com.Scm.Cfg.DateTheme;
using Com.Scm.Cfg.UserTheme;
using Com.Scm.Config;
using Com.Scm.Dev;
using Com.Scm.DynamicWebApi.Attributes;
using Com.Scm.Exceptions;
using Com.Scm.Log;
using Com.Scm.Login.Otp;
using Com.Scm.Login.Otp.Email;
using Com.Scm.Login.Otp.Phone;
using Com.Scm.Msg.Message;
using Com.Scm.Operator.Dvo;
using Com.Scm.Operator.Oidc;
using Com.Scm.Otp;
using Com.Scm.Service;
using Com.Scm.Sys.Config;
using Com.Scm.Sys.Menu;
using Com.Scm.Sys.Theme;
using Com.Scm.Token;
using Com.Scm.Ur;
using Com.Scm.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace Com.Scm.Operator;

/// <summary>
/// 操作人服务
/// 
/// 说明：
/// 用户登录时，前端务必确认所属机构信息。
/// 此机构信息可以是用户登录时选择，也可以是前端进行配置。
/// 2025-10-09
/// </summary>
[ApiExplorerSettings(GroupName = "scm")]
public class OperatorService : ApiService
{
    /// <summary>
    /// 指定机构下，新增用户时，默认参照的用户；
    /// </summary>
    private const string CFG_TEMPLATE_USER = "template_user";
    /// <summary>
    /// 指定机构下，新增用户时，默认分配的角色；
    /// </summary>
    private const string CFG_TEMPLATE_USER_ROLE = "template_user_role";
    /// <summary>
    /// 指定机构下，新增用户时，默认分配的权限；
    /// </summary>
    private const string CFG_TEMPLATE_USER_DATA = "template_user_data";

    private readonly IJwtTokenHolder _jwtHolder;
    private readonly ILogService _logService;
    private readonly OidcConfig _oidcConfig;
    private readonly OtpConfig _otpConfig;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="sqlClient"></param>
    /// <param name="envConfig"></param>
    /// <param name="cacheService"></param>
    /// <param name="jwtHolder"></param>
    /// <param name="logService"></param>
    /// <param name="smsService"></param>
    public OperatorService(ISqlSugarClient sqlClient
        , EnvConfig envConfig
        , Cache.ICacheService cacheService
        , IJwtTokenHolder jwtHolder
        , ILogService logService
        , OidcConfig oidcConfig
        , OtpConfig otpConfig)
    {
        _SqlClient = sqlClient;
        _EnvConfig = envConfig;
        _CacheService = cacheService;

        _jwtHolder = jwtHolder;
        _logService = logService;
        _oidcConfig = oidcConfig;
        _otpConfig = otpConfig;
    }

    /// <summary>
    /// 登录主题
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [AllowAnonymous]
    public async Task<DateThemeDvo> GetDateThemeAsync(DateThemeRequest request)
    {
        var date = request.GetDate();

        var dateDao = await _SqlClient.Queryable<DateThemeDao>()
            .Where(a => a.dates == date && a.row_status == ScmRowStatusEnum.Enabled)
            .FirstAsync();

        if (dateDao != null)
        {
            var theme1Dao = await _SqlClient.Queryable<ThemeDao>()
                .FirstAsync(a => a.id == dateDao.theme_id);

            if (theme1Dao != null)
            {
                var theme1 = theme1Dao.theme.AsJsonObject<DateThemeDvo>();
                return theme1;
            }

            return new DateThemeDvo();
        }

        var listDao = await _SqlClient.Queryable<ThemeDao>()
            .Where(a => a.row_status == ScmRowStatusEnum.Enabled)
            .ToListAsync();
        if (listDao.Count < 1)
        {
            return new DateThemeDvo();
        }

        var idx = new Random().Next(listDao.Count);
        var themeDao = listDao[idx];
        dateDao = new DateThemeDao();
        dateDao.dates = date;
        dateDao.theme_id = themeDao.id;
        await _SqlClient.Insertable(dateDao).ExecuteCommandAsync();

        var theme2 = themeDao.theme.AsJsonObject<DateThemeDvo>();
        return theme2;
    }

    #region 用户登录
    /// <summary>
    /// 用户登录
    /// 说明：
    /// 所有的用户都会默认从属于某个机构，用户登录时，必需携带机构信息。
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [AllowAnonymous]
    public async Task<LoginDvo> SignInAsync(LoginRequest request)
    {
        var response = new LoginDvo();

        UserDao userDao = null;

        if (request.mode == ScmLoginModeEnum.ByPass)
        {
            userDao = await SignInByPwdAsync(request);
        }
        else if (request.mode == ScmLoginModeEnum.ByPhone || request.mode == ScmLoginModeEnum.ByEmail)
        {
            userDao = await SignInByOtpAsync(request);
        }
        else if (request.mode == ScmLoginModeEnum.ByOauth)
        {
            userDao = await SignInByOidcAsync(request);
        }
        else
        {
            LogUtils.Info($"用户登录：无效的登录模式{request.mode}！");
            throw new BusinessException(ScmApiState.OperatorLoginModeInvalid, LoginErrorCode.ERROR_01);
        }

        if (userDao == null)
        {
            return response;
        }

        response.accessToken = GetToken(userDao, request.code);
        response.userInfo = GetUserInfo(userDao);
        response.userTheme = await GetTheme(userDao);

        #region 登录日志收集
        var userAgent = ServerUtils.GetUserAgent();
        var now = DateTime.Now;
        await _logService.LogAsync(new LogInfo()
        {
            level = ScmLogLevelEnum.Info,
            types = ScmLogTypesEnum.Login,
            module = "Login",
            method = "Login",
            operate_user = userDao.namec,
            operate_date = TimeUtils.FormatDate(now),
            operate_time = TimeUtils.GetUnixTime(now),
            parameters = request.ToJsonString(),
            ip = ServerUtils.GetIp(),
            url = "/api/login",
            browser = ServerUtils.GetBrowser(userAgent),
            agent = userAgent,
        });
        #endregion

        await LogUser(request, userDao, 0, "登录成功！");

        return response;
    }

    /// <summary>
    /// 记录登录日志
    /// </summary>
    private async Task LogUser(LoginRequest request, UserDao userDao, int code, string remark)
    {
        var logDao = new LogUserDao();
        logDao.user_id = userDao.id;
        logDao.client = ScmClientTypeEnum.Web;
        logDao.mode = request.mode;
        logDao.time = TimeUtils.GetUnixTime();
        logDao.ip = ServerUtils.GetIp();
        logDao.result = code == 0 ? ScmBoolEnum.True : ScmBoolEnum.False;
        logDao.code = code;
        logDao.remark = remark;
        await _SqlClient.Insertable(logDao).ExecuteCommandAsync();
    }

    /// <summary>
    /// 口令登录
    /// </summary>
    /// <param name="request"></param>
    /// <param name="response"></param>
    /// <returns></returns>
    [NonDynamicMethod]
    private async Task<UserDao> SignInByPwdAsync(LoginRequest request)
    {
        var config = AppUtils.GetConfig<OperatorConfig>("Operator");
        if (config == null || !config.IgnoreCaptcha)
        {
            var code = _CacheService.GetCache(KeyUtils.CAPTCHACODE + request.key);
            if (!string.Equals(code, request.code, StringComparison.CurrentCultureIgnoreCase))
            {
                throw new BusinessException(ScmApiState.OperatorLoginCaptchaInvalid, LoginErrorCode.ERROR_11);
            }
        }

        var user = request.user;
        if (!ScmUtils.IsValidUser(user))
        {
            throw new BusinessException(ScmApiState.OperatorLoginUserInvalid, LoginErrorCode.ERROR_12);
        }
        var pass = request.pass;
        if (!ScmUtils.IsValidPass(request.pass))
        {
            throw new BusinessException(ScmApiState.OperatorLoginPasswordInvalid, LoginErrorCode.ERROR_13);
        }

        var userDao = await _SqlClient.Queryable<UserDao>()
            .Where(a => a.codec == user && a.row_status == ScmRowStatusEnum.Enabled)
            .FirstAsync();
        // 检测用户信息
        if (userDao == null)
        {
            throw new BusinessException(ScmApiState.OperatorLoginCredentialInvalid, LoginErrorCode.ERROR_14);
        }

        // 检测账户状态
        if (!userDao.IsEnabled())
        {
            var msg = ScmApiState.OperatorSignonAccountFrozen;
            await LogUser(request, userDao, LoginErrorCode.ERROR_04, msg);
            throw new BusinessException(msg, LoginErrorCode.ERROR_04);
        }

        var time = TimeUtils.GetUnixTime();

        // 检测是否限制登录
        if (userDao.next_time > time)
        {
            var msg = ScmApiState.OperatorSignonRetryLater;
            await LogUser(request, userDao, LoginErrorCode.ERROR_05, msg);
            throw new BusinessException(msg, LoginErrorCode.ERROR_05);
        }

        userDao.DecodePass();
        if (pass != SecUtils.Sha256(userDao.pass + "@" + request.time))
        {
            await LoginPassError(userDao, time);
            var msg = ScmApiState.OperatorLoginCredentialInvalid;
            await LogUser(request, userDao, LoginErrorCode.ERROR_14, msg);
            throw new BusinessException(msg, LoginErrorCode.ERROR_14);
        }

        userDao.login_count += 1;
        userDao.last_time = userDao.login_time;
        userDao.login_time = time;
        userDao.error_count = 0;
        userDao.PrepareUpdate(UserDto.SYS_ID);
        await _SqlClient.Updateable(userDao)
            .UpdateColumns(a => new { a.login_count, a.login_time, a.last_time, a.error_count })
            .ExecuteCommandAsync();

        return userDao;
    }

    /// <summary>
    /// 验证码登录
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    private async Task<UserDao> SignInByOtpAsync(LoginRequest request)
    {
        var code = "";
        OtpAuth otpAuth;
        if (request.mode == ScmLoginModeEnum.ByPhone)
        {
            if (!TextUtils.IsCellphone(request.phone))
            {
                throw new BusinessException(ScmApiState.OperatorLoginMobileInvalid, LoginErrorCode.ERROR_21);
            }
            code = request.phone;
            otpAuth = new PhoneAuth(_otpConfig, _SqlClient);
        }
        else if (request.mode == ScmLoginModeEnum.ByEmail)
        {
            if (!TextUtils.IsEmail(request.email))
            {
                throw new BusinessException(ScmApiState.OperatorLoginEmailInvalid, LoginErrorCode.ERROR_31);
            }
            code = request.email;
            otpAuth = new EmailAuth(_otpConfig, _SqlClient);
        }
        else
        {
            throw new BusinessException(ScmApiState.OperatorLoginMethodUnsupported, LoginErrorCode.ERROR_06);
        }

        var result = await otpAuth.VerifyCodeAsync(request.key, request.code);
        if (!result.success)
        {
            throw new BusinessException(result.error_message, LoginErrorCode.ERROR_22);
        }

        var userDao = await _SqlClient.Queryable<UserDao>()
            .Where(a => a.row_status == ScmRowStatusEnum.Enabled)
            .WhereIF(request.mode == ScmLoginModeEnum.ByPhone, a => a.cellphone == code)
            .WhereIF(request.mode == ScmLoginModeEnum.ByEmail, a => a.email == code)
            .FirstAsync();

        // 用户已存在
        if (userDao != null)
        {
            // 检测账户状态
            if (!userDao.IsEnabled())
            {
                var msg = ScmApiState.OperatorSignonAccountFrozen;
                await LogUser(request, userDao, LoginErrorCode.ERROR_04, msg);
                throw new BusinessException(msg, LoginErrorCode.ERROR_04);
            }

            var time = TimeUtils.GetUnixTime();

            // 检测是否限制登录
            if (userDao.next_time > time)
            {
                var msg = ScmApiState.OperatorSignonRetryLater;
                await LogUser(request, userDao, LoginErrorCode.ERROR_05, msg);
                throw new BusinessException(msg, LoginErrorCode.ERROR_05);
            }

            userDao.login_count += 1;
            userDao.last_time = userDao.login_time;
            userDao.login_time = time;
            userDao.error_count = 0;
            await _SqlClient.Updateable(userDao)
                .UpdateColumns(a => new { a.login_count, a.login_time, a.last_time, a.error_count })
                .ExecuteCommandAsync();

            return userDao;
        }

        if (!request.auto)
        {
            LogUtils.Info($"用户登录：无效的用户账户{request.user}！");
            throw new BusinessException(ScmApiState.OperatorLoginAccountInvalid, LoginErrorCode.ERROR_01);
        }

        // 创建新用户
        var temp = TimeUtils.GetUnixTime().ToString();
        var name = "user-" + temp;

        userDao = new UserDao();
        userDao.codec = temp;
        userDao.names = name;
        userDao.namec = name;
        //userDao.pass = CryptoUtils.Sha(request.pass);
        userDao.email = request.email;
        userDao.cellphone = request.phone;
        userDao.UseDefaultPass();
        userDao.UseDefaultAvatar();
        var qty = await _SqlClient.Insertable(userDao).ExecuteCommandAsync();
        if (qty < 1)
        {
            LogUtils.Info($"用户注册：用户{userDao.codec}数据库插入异常！");
            throw new BusinessException(ScmApiState.OperatorLoginRegisterFailed, LoginErrorCode.ERROR_23);
        }

        await SaveUserRoleFromUser(userDao);
        await SaveUserRoleFromRole(userDao);

        return userDao;
    }

    /// <summary>
    /// OAuth登录
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    private async Task<UserDao> SignInByOidcAsync(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.code))
        {
            throw new BusinessException(ScmApiState.OAuthInvalid, LoginErrorCode.ERROR_42);
        }

        OidcUserInfo oidcUser = null;
        try
        {
            var body = new Dictionary<string, string>()
            {
                ["grant_type"] = "authorization_code",
                ["code"] = request.code,
                ["client_id"] = _oidcConfig.app_key,
                ["client_secret"] = _oidcConfig.app_secret,
                ["redirect_uri"] = _oidcConfig.redirect_uri
            };
            var oidcResponse = await HttpUtils.PostFormObjectAsync<OidcAccessTokenResponse>(_oidcConfig.token_uri, body);
            if (oidcResponse == null)
            {
                throw new BusinessException(ScmApiState.OAuthOidcFailed, LoginErrorCode.ERROR_41);
            }
            if (!oidcResponse.IsSuccess())
            {
                throw new BusinessException(oidcResponse.GetMessage(), LoginErrorCode.ERROR_44);
            }

            oidcUser = oidcResponse.User;
            if (oidcUser == null)
            {
                throw new BusinessException(ScmApiState.OAuthInvalid, LoginErrorCode.ERROR_42);
            }

            var logOAuthDao = new LogOidcDao();
            logOAuthDao.provider = "oidc:" + oidcUser.Osp;
            logOAuthDao.code = request.code;
            logOAuthDao.state = request.state;
            logOAuthDao.scope = "openid";
            logOAuthDao.user = oidcUser.Code;
            logOAuthDao.name = oidcUser.Name;
            logOAuthDao.avatar = oidcUser.GetAvatarUrl();
            logOAuthDao.access_token = oidcResponse.access_token;
            logOAuthDao.refresh_token = oidcResponse.refresh_token;
            logOAuthDao.expires_in = oidcResponse.expires_in;
            await _SqlClient.Insertable(logOAuthDao).ExecuteCommandAsync();
        }
        catch (BusinessException)
        {
            throw;
        }
        catch (Exception exp)
        {
            throw new BusinessException(exp.Message, LoginErrorCode.ERROR_41);
        }

        var userOAuthListDao = await _SqlClient.Queryable<UserOAuthDao>()
            .ClearFilter()
            .Where(a => a.oauth_id == oidcUser.Code && a.row_status == ScmRowStatusEnum.Enabled)
            .ToListAsync();
        if (userOAuthListDao == null || userOAuthListDao.Count < 1)
        {
            throw new BusinessException(ScmApiState.OAuthUnbound, LoginErrorCode.ERROR_45);
        }
        if (userOAuthListDao.Count > 1)
        {
            throw new BusinessException(ScmApiState.OAuthMultiple, LoginErrorCode.ERROR_46);
        }

        var userOAuthDao = userOAuthListDao[0];
        var userDao = await _SqlClient.Queryable<UserDao>()
            .Where(a => a.id == userOAuthDao.user_id)
            .FirstAsync();

        if (userDao != null)
        {
            // 检测账户状态
            if (!userDao.IsEnabled())
            {
                var msg = ScmApiState.OperatorSignonAccountFrozen;
                await LogUser(request, userDao, LoginErrorCode.ERROR_04, msg);
                throw new BusinessException(msg, LoginErrorCode.ERROR_04);
            }

            var time = TimeUtils.GetUnixTime();

            // 检测是否限制登录
            if (userDao.next_time > time)
            {
                var msg = ScmApiState.OperatorSignonRetryLater;
                await LogUser(request, userDao, LoginErrorCode.ERROR_05, msg);
                throw new BusinessException(msg, LoginErrorCode.ERROR_05);
            }

            userDao.login_count += 1;
            userDao.last_time = userDao.login_time;
            userDao.login_time = time;
            userDao.error_count = 0;
            await _SqlClient.Updateable(userDao)
                .UpdateColumns(a => new { a.login_count, a.login_time, a.last_time, a.error_count })
                .ExecuteCommandAsync();

            return userDao;
        }

        // 用户不存在

        if (!request.auto)
        {
            throw new BusinessException(ScmApiState.OperatorLoginAccountMissing, LoginErrorCode.ERROR_03);
        }

        // TODO 自动注册

        return userDao;
    }

    /// <summary>
    /// API测试
    /// </summary>
    /// <returns></returns>
    [AllowAnonymous]
    public async Task<LoginDvo> GetSwaggerAsync(string user, string pass)
    {
        if (string.IsNullOrEmpty(user))
        {
            throw new BusinessException(ScmApiState.OperatorLoginUserRequired);
        }
        if (string.IsNullOrEmpty(pass))
        {
            throw new BusinessException(ScmApiState.OperatorLoginPasswordRequired);
        }

        pass = SecUtils.Sha256(pass);
        var time = TimeUtils.GetUnixTime();
        pass = SecUtils.Sha256(pass += "@" + time);
        return await SignInAsync(new LoginRequest { mode = ScmLoginModeEnum.ByPass, user = user, pass = pass, time = time });
    }
    #endregion

    #region 用户登出
    /// <summary>
    /// 退出
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public bool Logout()
    {
        _jwtHolder.Clear();
        return true;
    }
    #endregion

    #region 机构信息
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public OperatorUnitDvo GetUnitInfo()
    {
        OperatorUnitDvo dvo = null;

        var file = _EnvConfig.GetDataPath("unit.json");
        if (File.Exists(file))
        {
            var json = FileUtils.ReadText(file);
            if (!string.IsNullOrEmpty(json))
            {
                dvo = json.AsJsonObject<OperatorUnitDvo>();
            }
        }

        return dvo;
    }

    /// <summary>
    /// 工作台机构信息
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public OperatorUnitWorkDvo GetUnitWorkAsync()
    {
        OperatorUnitWorkDvo dvo = null;

        var file = _EnvConfig.GetDataPath("unit.json");
        if (File.Exists(file))
        {
            var json = FileUtils.ReadText(file);
            if (!string.IsNullOrEmpty(json))
            {
                dvo = json.AsJsonObject<OperatorUnitWorkDvo>();
            }
        }

        return dvo;
    }

    /// <summary>
    /// 修改机构基本信息
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    public void UpdateUnitBasicAsync(UnitBasicRequest model)
    {
        var file = _EnvConfig.GetDataPath("unit.json");

        var json = model.ToJsonString();
        using (var stream = File.OpenWrite(file))
        {
            using (var writer = new StreamWriter(stream))
            {
                writer.Write(json);
            }
        }
    }
    #endregion

    #region 用户信息
    /// <summary>
    /// 用户主题
    /// </summary>
    /// <returns></returns>
    public async Task<UserThemeDto> GetUserThemeAsync()
    {
        var themeDto = await _SqlClient.Queryable<UserThemeDao>()
            .Where(a => a.row_status == ScmRowStatusEnum.Enabled)
            .Select<UserThemeDto>()
            .FirstAsync();

        return themeDto;
    }

    /// <summary>
    /// 查询登录人信息
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public async Task<OperatorInfo> GetUserInfoAsync()
    {
        //var paramToken = _httpContextAccessor.HttpContext?.Request.Headers[JwtToken.TokenName].ToString();
        //if (string.IsNullOrEmpty(paramToken))
        //{
        //    return new OperatorUserDvo();
        //}
        var token = _jwtHolder.GetToken();
        var userDao = await _SqlClient.Queryable<UserDao>().Where(a => a.id == token.user_id).FirstAsync();
        return new OperatorInfo()
        {
            id = userDao.id,
            UserId = userDao.id,
            UserName = userDao.namec,
            Avatar = userDao.avatar
        };
    }

    /// <summary>
    /// 工作台用户信息
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public async Task<OperatorUserWorkDvo> GetUserWorkAsync()
    {
        var token = _jwtHolder.GetToken();
        if (token.IsEmpty())
        {
            return new OperatorUserWorkDvo();
        }

        var userDao = await _SqlClient.Queryable<UserDao>().Where(a => a.id == token.user_id).FirstAsync();
        var userOrganizeList = await _SqlClient.Queryable<UserOrganizeDao>().Where(a => a.user_id == token.user_id).ToListAsync();
        var organizeIds = userOrganizeList.Select(a => a.organize_id).ToList();
        var organizeList = await _SqlClient.Queryable<OrganizeDao>().Where(a => organizeIds.Contains(a.id)).ToListAsync();

        var userPositionList = await _SqlClient.Queryable<UserPositionDao>().Where(a => a.user_id == token.user_id).ToListAsync();
        var positionIds = userPositionList.Select(a => a.position_id).ToList();
        var positionList = await _SqlClient.Queryable<PositionDao>().Where(a => positionIds.Contains(a.id)).ToListAsync();

        var userGroupList = await _SqlClient.Queryable<UserGroupDao>().Where(a => a.user_id == token.user_id).ToListAsync();
        var groupIds = userGroupList.Select(a => a.group_id).ToList();
        var groupList = await _SqlClient.Queryable<GroupDao>().Where(a => groupIds.Contains(a.id)).ToListAsync();

        var userRoleList = await _SqlClient.Queryable<UserRoleDao>().Where(a => a.user_id == token.user_id).ToListAsync();
        var roleIds = userRoleList.Select(a => a.role_id).ToList();
        var roleList = await _SqlClient.Queryable<RoleDao>().Where(a => roleIds.Contains(a.id)).ToListAsync();

        var messageCount = await _SqlClient.Queryable<MessageDao>().CountAsync(m => true);
        var agencyCount = await _SqlClient.Queryable<MessageDao>().CountAsync(m => !m.isread);
        return new OperatorUserWorkDvo()
        {
            id = userDao.id,
            codec = userDao.codec,
            names = userDao.names,
            namec = userDao.namec,
            sex = userDao.sex,
            cellphone = userDao.cellphone,
            email = userDao.email,
            avatar = userDao.avatar,
            organize_list = organizeList.Select(a => a.namec).ToList(),
            position_list = positionList.Select(a => a.namec).ToList(),
            group_list = groupList.Select(a => a.names).ToList(),
            role_list = roleList.Select(a => a.names).ToList(),
            remark = userDao.remark,
            lastTime = userDao.last_time.ToString(ScmEnv.FORMAT_DATETIME),
            loginSum = userDao.login_count,
            messageSum = messageCount,
            agencySum = agencyCount
        };
    }
    #endregion

    #region 公共方法
    /// <summary>
    /// 读取配置
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    private async Task<ConfigDao> GetConfig(string key)
    {
        return await _SqlClient.Queryable<ConfigDao>().FirstAsync(a => a.key == key);
    }

    private async Task<LogOidcDao> GetLogOAuth(string code)
    {
        return await _SqlClient.Queryable<LogOidcDao>().FirstAsync(a => a.code == code);
    }
    #endregion

    #region 用户注册
    /// <summary>
    /// 用户注册
    /// </summary>
    /// <returns></returns>
    [AllowAnonymous]
    public async Task<SignonDvo> SignUpAsync(SignonRequest request)
    {
        var response = new SignonDvo();

        if (request.mode == ScmLoginModeEnum.ByPass)
        {
            await SignUpByPwdAsync(request);
        }
        else if (request.mode == ScmLoginModeEnum.ByOauth)
        {
            await SignUpByOauthAsync(request, response);
        }

        return response;
    }

    /// <summary>
    /// 口令注册
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    /// <exception cref="BusinessException"></exception>
    private async Task<bool> SignUpByPwdAsync(SignonRequest request)
    {
        return await SignUpByPwdAsUserAsync(request);
    }

    /// <summary>
    /// 个人注册
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    private async Task<bool> SignUpByPwdAsUserAsync(SignonRequest request)
    {
        var user = request.user;
        var userDao = await _SqlClient.Queryable<UserDao>()
            .Where(a => a.codec == user)
            .FirstAsync();
        if (userDao != null)
        {
            LogUtils.Info($"个人注册：已存在相同的用户{request.user}！");
            throw new BusinessException(ScmApiState.OperatorSignonUserDuplicate, SignonErrorCode.ERROR_13);
        }

        userDao = new UserDao();
        userDao.codec = request.user;
        userDao.names = request.user;
        userDao.namec = request.user_name;
        userDao.pass = request.pass;
        userDao.email = request.email;
        userDao.cellphone = request.phone;
        userDao.PrepareCreate(UserDto.SYS_ID);
        var result = await _SqlClient.Insertable(userDao).ExecuteCommandAsync();
        if (result < 1)
        {
            LogUtils.Info($"用户注册：用户{userDao.codec}数据库插入异常！");
            throw new BusinessException(ScmApiState.OperatorSignonRegisterFailed, SignonErrorCode.ERROR_15);
        }

        await SaveUserRoleFromUser(userDao);
        await SaveUserRoleFromRole(userDao);

        return true;
    }

    #region OAuth注册
    /// <summary>
    /// 联合注册
    /// </summary>
    /// <param name="request"></param>
    /// <param name="response"></param>
    /// <returns></returns>
    private async Task<bool> SignUpByOauthAsync(SignonRequest request, SignonDvo response)
    {
        var time = TimeUtils.GetUnixTime();

        var logOAuthDao = await GetLogOAuth(request.code);

        if (logOAuthDao == null)
        {
            throw new BusinessException(ScmApiState.OAuthInvalid, SignonErrorCode.ERROR_41);
        }

        if (logOAuthDao.expires_in <= time)
        {
            throw new BusinessException(ScmApiState.OAuthExpired, SignonErrorCode.ERROR_42);
        }

        // 直接创建
        if (request.opt == SignonOptEnum.Create)
        {
            return await CreateUserWithOAuthAsync(request, response, logOAuthDao);
        }

        var user = request.user;
        if (!ScmUtils.IsValidUser(user))
        {
            throw new BusinessException(ScmApiState.OperatorSignonUserInvalid, SignonErrorCode.ERROR_14);
        }
        var pass = request.pass;
        if (!ScmUtils.IsValidPass(request.pass))
        {
            throw new BusinessException(ScmApiState.OperatorSignonPasswordInvalid, SignonErrorCode.ERROR_16);
        }

        var userDao = await _SqlClient.Queryable<UserDao>()
              .Where(a => a.codec == user && a.row_status == ScmRowStatusEnum.Enabled)
              .FirstAsync();
        // 检测用户信息
        if (userDao == null)
        {
            throw new BusinessException(ScmApiState.OperatorSignonCredentialInvalid, SignonErrorCode.ERROR_03);
        }

        // 检测账户状态
        if (!userDao.IsEnabled())
        {
            throw new BusinessException(ScmApiState.OperatorSignonAccountFrozen, SignonErrorCode.ERROR_04);
        }

        // 检测是否限制登录
        if (userDao.next_time > time)
        {
            throw new BusinessException(ScmApiState.OperatorSignonRetryLater, SignonErrorCode.ERROR_05);
        }

        userDao.DecodePass();
        if (pass != userDao.pass)
        {
            await LoginPassError(userDao, time);
            throw new BusinessException(ScmApiState.OperatorSignonCredentialInvalid, SignonErrorCode.ERROR_03);
        }

        var userOauthDaoList = await _SqlClient.Queryable<UserOAuthDao>()
            .Where(a => a.user_id == userDao.id)
            .ToListAsync();
        if (userOauthDaoList == null)
        {
            userOauthDaoList = new List<UserOAuthDao>();
        }

        var userOauthDao = userOauthDaoList.Find(a => a.oauth_id == logOAuthDao.code);
        if (userOauthDao == null)
        {
            await CreateUserOAuthAsync(userDao.id, logOAuthDao, userOauthDaoList.Count);
        }
        else
        {
            userOauthDao.qty += 1;
            await _SqlClient.Updateable(userOauthDao).ExecuteCommandAsync();
        }

        response.accessToken = GetToken(userDao, "");
        response.userInfo = GetUserInfo(userDao);
        response.userTheme = await GetTheme(userDao);

        return true;
    }

    /// <summary>
    /// 根据OAuth信息创建用户
    /// </summary>
    /// <param name="request"></param>
    /// <param name="response"></param>
    /// <param name="logOAuthDao"></param>
    /// <returns></returns>
    private async Task<bool> CreateUserWithOAuthAsync(SignonRequest request, SignonDvo response, LogOidcDao logOAuthDao)
    {
        var userDao = new UserDao();
        userDao.codec = logOAuthDao.code;
        userDao.names = logOAuthDao.name;
        userDao.namec = logOAuthDao.name;
        userDao.pass = SecUtils.Sha256(_EnvConfig.GetPassword());
        userDao.email = "";
        userDao.cellphone = "";
        userDao.UseDefaultAvatar();
        userDao.PrepareCreate(UserDto.SYS_ID);
        userDao.EncodePass();
        await _SqlClient.Insertable(userDao).ExecuteCommandAsync();

        await CreateUserOAuthAsync(userDao.id, logOAuthDao);
        await SaveUserRoleFromUser(userDao);
        await SaveUserRoleFromRole(userDao);

        response.accessToken = GetToken(userDao, "");
        response.userInfo = GetUserInfo(userDao);
        response.userTheme = await GetTheme(userDao);

        return true;
    }

    /// <summary>
    /// 记录联合授权信息
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="logOAuthDao"></param>
    /// <param name="od"></param>
    /// <returns></returns>
    private async Task<UserOAuthDao> CreateUserOAuthAsync(long userId, LogOidcDao logOAuthDao, int od = 0)
    {
        var userOauthDao = new UserOAuthDao();
        userOauthDao.user_id = userId;
        userOauthDao.od = od;
        userOauthDao.provider = logOAuthDao.provider;
        userOauthDao.oauth_id = logOAuthDao.user;
        userOauthDao.user = logOAuthDao.user;
        userOauthDao.name = logOAuthDao.name;
        //userOauthDao.avatar = logOAuthDao.avatar;
        userOauthDao.qty += 1;
        userOauthDao.PrepareCreate(userId);
        await _SqlClient.Insertable(userOauthDao).ExecuteCommandAsync();

        return userOauthDao;
    }

    /// <summary>
    /// 给用户添加角色
    /// 以系统配置的用户为参照依据
    /// </summary>
    /// <param name="userDao"></param>
    /// <param name="oldUserId"></param>
    /// <returns></returns>
    private async Task<bool> SaveUserRoleFromUser(UserDao userDao)
    {
        var configDao = await GetConfig(CFG_TEMPLATE_USER);
        if (configDao == null)
        {
            LogUtils.Info($"用户注册：SaveUserRoleFromUser找不到对应的模板角色！");
            throw new BusinessException(ScmApiState.OperatorSignonRegisterFailedFinal, SignonErrorCode.ERROR_01);
        }
        if (!ScmUtils.IsValidId(configDao.value))
        {
            LogUtils.Info($"用户注册：SaveUserRoleFromUser模板角色数值异常！");
            throw new BusinessException(ScmApiState.OperatorSignonRegisterFailedFinal, SignonErrorCode.ERROR_01);
        }

        var templateUserId = long.Parse(configDao.value);

        // 更新数据权限
        var templateUserDao = await _SqlClient.Queryable<UserDao>().FirstAsync(a => a.id == templateUserId);
        if (templateUserDao == null)
        {
            LogUtils.Info($"用户注册：SaveUserRoleFromUser模板角色数值异常！");
            throw new BusinessException(ScmApiState.OperatorSignonRegisterFailedFinal, SignonErrorCode.ERROR_01);
        }
        userDao.data = templateUserDao.data;
        await _SqlClient.UpdateAsync(userDao);

        var roleDaoList = await _SqlClient.Queryable<UserRoleDao>()
            .Where(a => a.user_id == templateUserId && a.row_status == ScmRowStatusEnum.Enabled)
            .OrderBy(a => a.id, OrderByType.Asc)
            .ToListAsync();

        if (roleDaoList.Count < 1)
        {
            LogUtils.Info($"用户注册：角色信息初始化为空！");
            throw new BusinessException(ScmApiState.OperatorSignonRegisterFailedFinal, SignonErrorCode.ERROR_01);
        }

        var daoList = new List<UserRoleDao>();
        foreach (var roleDao in roleDaoList)
        {
            var userRole = new UserRoleDao();
            userRole.user_id = userDao.id;
            userRole.role_id = roleDao.role_id;
            daoList.Add(userRole);
        }
        await _SqlClient.Insertable(daoList).ExecuteCommandAsync();

        return true;
    }

    /// <summary>
    /// 给用户添加角色
    /// 直接以系统配置的角色为依据
    /// </summary>
    /// <param name="userDao"></param>
    /// <param name="oldUserId"></param>
    /// <returns></returns>
    private async Task<bool> SaveUserRoleFromRole(UserDao userDao)
    {
        var configDao = await GetConfig(CFG_TEMPLATE_USER_ROLE);
        if (configDao == null)
        {
            LogUtils.Info($"用户注册：SaveUserRoleFromRole找不到对应的模板角色！");
            throw new BusinessException(ScmApiState.OperatorSignonRegisterFailedFinal, SignonErrorCode.ERROR_01);
        }
        if (string.IsNullOrEmpty(configDao.value))
        {
            LogUtils.Info($"用户注册：SaveUserRoleFromRole模板角色数值异常！");
            throw new BusinessException(ScmApiState.OperatorSignonRegisterFailedFinal, SignonErrorCode.ERROR_01);
        }

        var roleIdList = configDao.value.Split(',');
        if (roleIdList.Length < 1)
        {
            LogUtils.Info($"用户注册：SaveUserRoleFromRole模板角色数值异常！");
            throw new BusinessException(ScmApiState.OperatorSignonRegisterFailedFinal, SignonErrorCode.ERROR_01);
        }

        // 更新数据权限
        var data = ScmUserDataEnum.None;
        configDao = await GetConfig(CFG_TEMPLATE_USER_DATA);
        if (configDao != null)
        {
            if (TextUtils.IsInteger(configDao.value))
            {
                data = (ScmUserDataEnum)int.Parse(configDao.value);
            }
            await _SqlClient.UpdateAsync(userDao);
        }

        var daoList = new List<UserRoleDao>();
        foreach (var roleId in roleIdList)
        {
            var userRole = new UserRoleDao();
            userRole.user_id = userDao.id;
            userRole.role_id = long.Parse(roleId);
            daoList.Add(userRole);
        }
        await _SqlClient.Insertable(daoList).ExecuteCommandAsync();

        return true;
    }

    private async Task SaveUserRole(UserDao userDao, long roleId)
    {
        var userRole = new UserRoleDao();
        userRole.user_id = userDao.id;
        userRole.role_id = roleId;
        await _SqlClient.Insertable(userRole).ExecuteCommandAsync();
    }

    /// <summary>
    /// 密码错误
    /// </summary>
    /// <param name="userDao"></param>
    /// <param name="now"></param>
    /// <returns></returns>
    private async Task LoginPassError(UserDao userDao, long now)
    {
        userDao.error_count += 1;
        if (userDao.error_count > 3)
        {
            var nextTime = Math.Pow(2, userDao.error_count - 3) * 5;
            userDao.next_time = (now + (int)nextTime * 60 * 1000);
        }

        userDao.PrepareUpdate(UserDto.SYS_ID);
        await _SqlClient.Updateable(userDao)
            .UpdateColumns(a => new { a.error_count, a.next_time, a.update_time })
            .ExecuteCommandAsync();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="cacheId">缓存ID</param>
    /// <param name="userDao"></param>
    /// <returns></returns>
    private string GetToken(UserDao userDao, string code)
    {
        var cacheId = TextUtils.GuidString();
        _CacheService.SetCache(cacheId, code);

        return JwtUtils.IssueJwt(new ScmToken()
        {
            id = cacheId,
            user_id = userDao.id,
            user_codes = userDao.codes,
            user_name = userDao.namec,
            time = TimeUtils.GetUnixTime(true),
            data = userDao.data
        });
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="userDao"></param>
    /// <returns></returns>
    private OperatorInfo GetUserInfo(UserDao userDao)
    {
        return new OperatorInfo()
        {
            id = userDao.id,
            UserId = userDao.id,
            UserCode = userDao.codec,
            UserName = userDao.namec,
            Avatar = userDao.avatar
        };
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="userDao"></param>
    /// <returns></returns>
    private async Task<UserThemeDto> GetTheme(UserDao userDao)
    {
        var themeDto = await _SqlClient.Queryable<UserThemeDao>()
            .Where(a => a.user_id == userDao.id)
            .Select<UserThemeDto>().FirstAsync();
        return themeDto;
    }
    #endregion
    #endregion

    #region 信息修改
    /// <summary>
    /// 修改个人基本信息
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    public async Task UpdateUserBasicAsync(UserBasicRequest model)
    {
        if (string.IsNullOrWhiteSpace(model.names))
        {
            model.names = model.namec;
        }
        var dao = await _SqlClient.Queryable<UserDao>().Where(a => a.id == model.id).FirstAsync();
        if (dao == null)
        {
            return;
        }

        dao = CommonUtils.Adapt(model, dao);
        dao.PrepareUpdate(UserDto.SYS_ID);
        await _SqlClient.Updateable(dao).ExecuteCommandAsync();
    }

    /// <summary>
    /// 修改用户配置
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    public async Task UpdateUserThemeAsync(UserThemeRequest model)
    {
        var userId = _jwtHolder.GetToken().user_id;

        var dao = await _SqlClient.Queryable<UserThemeDao>().Where(a => a.user_id == userId).FirstAsync();
        if (dao == null)
        {
            dao = model.Adapt<UserThemeDao>();
            await _SqlClient.Insertable(dao).ExecuteCommandAsync();
        }

        dao = model.Adapt(dao);
        await _SqlClient.Updateable(dao).ExecuteCommandAsync();
    }

    /// <summary>
    /// 设置新密码
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    public async Task UpdateUserPassAsync(UserPassRequest model)
    {
        var userId = _jwtHolder.GetToken().user_id;

        var userDao = await _SqlClient.Queryable<UserDao>().Where(a => a.id == userId).FirstAsync();
        if (userDao == null)
        {
            throw new BusinessException(ScmApiState.OperatorPasswordOldInvalid);
        }
        userDao.DecodePass();
        if (userDao.pass != model.OldPass)
        {
            throw new BusinessException(ScmApiState.OperatorPasswordOldInvalid);
        }

        userDao.pass = model.NewPass;
        userDao.EncodePass();
        userDao.PrepareUpdate(userDao.id);

        await _SqlClient.Updateable(userDao)
            .UpdateColumns(a => new { a.pass, a.update_time })
            .ExecuteCommandAsync();
    }
    #endregion

    #region 发送验证码
    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [AllowAnonymous]
    public async Task<SendSmsDvo> SendOtpAsync(SendSmsRequest request)
    {
        OtpAuth otpAuth;
        if (request.mode == ScmLoginModeEnum.ByPhone)
        {
            if (!TextUtils.IsCellphone(request.code))
            {
                throw new BusinessException(ScmApiState.OperatorLoginMobileInvalid);
            }

            otpAuth = new PhoneAuth(_otpConfig, _SqlClient);
            otpAuth.Init(new PhoneParam { phone = request.code, template = "sms_login" });
        }
        else if (request.mode == ScmLoginModeEnum.ByEmail)
        {
            if (!TextUtils.IsEmail(request.code))
            {
                throw new BusinessException(ScmApiState.OperatorLoginEmailInvalid);
            }

            otpAuth = new EmailAuth(_otpConfig, _SqlClient);
            otpAuth.Init(new EmailParam { email = request.code, template = "sms_login" });
        }
        else
        {
            throw new BusinessException(ScmApiState.OperatorOtpMethodUnsupported);
        }

        var result = await otpAuth.GenerateCodeAsync(request.req);
        if (!result.success)
        {
            throw new BusinessException(result.error_message);
        }

        var response = new SendSmsDvo();
        response.key = result.data;
        return response;
    }
    #endregion
}
