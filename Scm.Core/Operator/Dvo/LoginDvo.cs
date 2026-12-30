using Com.Scm.Cfg.UserTheme;

namespace Com.Scm.Operator.Dvo;

/// <summary>
/// 登录结果
/// </summary>
public class LoginDvo
{
    /// <summary>
    /// 访问令牌
    /// </summary>
    public string accessToken { get; set; }

    /// <summary>
    /// 登录用户信息
    /// </summary>
    public OperatorInfo userInfo { get; set; }

    /// <summary>
    /// 用户主题
    /// </summary>
    public UserThemeDto userTheme { get; set; }
}
