using Com.Scm.Dsa;
using Com.Scm.Enums;
using Com.Scm.Exceptions;
using Com.Scm.Login.Otp;
using Com.Scm.Otp.Totp;
using Com.Scm.Service;
using Com.Scm.Token;
using Com.Scm.Ur.UserOtp.Dvo;
using Com.Scm.Utils;
using Microsoft.AspNetCore.Mvc;

namespace Com.Scm.Ur.UserOtp
{
    /// <summary>
    /// Otp服务接口
    /// </summary>
    [ApiExplorerSettings(GroupName = "ur")]
    public class ScmUrUserOtpService : ApiService
    {
        private readonly IJwtTokenHolder _jwtHolder;
        private readonly SugarRepository<UserDao> _thisRepository;
        private readonly OtpConfig _otpConfig;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userRepository"></param>
        /// <returns></returns>
        public ScmUrUserOtpService(IJwtTokenHolder jwtHolder,
            SugarRepository<UserDao> userRepository,
            OtpConfig otpConfig)
        {
            _jwtHolder = jwtHolder;
            _thisRepository = userRepository;
            _otpConfig = otpConfig;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<UserOtpDvo> GetAsync()
        {
            var token = _jwtHolder.GetToken();

            var userDao = await _thisRepository.GetByIdAsync(token.user_id);

            var dvo = new UserOtpDvo();
            dvo.status = userDao.otp_status;
            dvo.time = userDao.otp_time;

            return dvo;
        }

        [HttpGet]
        public async Task<UserOtpDvo> GetViewAsync()
        {
            var token = _jwtHolder.GetToken();

            var userDao = await _thisRepository.GetByIdAsync(token.user_id);
            return ConvertToDvo(userDao);
        }

        /// <summary>
        /// 更新密钥
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<UserOtpDvo> UpdateAsync()
        {
            var token = _jwtHolder.GetToken();

            var userDao = await _thisRepository.GetByIdAsync(token.user_id);
            userDao.GenerateSecret();
            userDao.otp_time = TimeUtils.GetUnixTime();

            await _thisRepository.UpdateAsync(userDao);

            var dvo = new UserOtpDvo();
            dvo.status = userDao.otp_status;
            dvo.time = userDao.otp_time;

            return dvo;
        }

        private UserOtpDvo ConvertToDvo(UserDao userDao)
        {
            var totpConfig = _otpConfig.Totp;
            if (totpConfig == null)
            {
                totpConfig = new Login.Otp.Totp.TotpConfig();
                totpConfig.LoadDef();
            }

            var dvo = new UserOtpDvo();
            dvo.issuer = totpConfig.Issuer;
            dvo.digits = _otpConfig.Digits;
            dvo.algorithm = Enum.GetName(totpConfig.Algorithm);
            dvo.codec = userDao.codec;
            dvo.namec = userDao.namec;
            dvo.avatar = userDao.avatar;
            dvo.status = userDao.otp_status;
            dvo.time = userDao.otp_time;

            var bytes = userDao.DecodeSecret();
            if (bytes != null)
            {
                dvo.secret = TextUtils.Base32Encode(bytes);
            }

            var template = totpConfig.Template ?? "";
            dvo.uri = template.Replace("{issuer}", Uri.UnescapeDataString(totpConfig.Issuer))
                .Replace("{account}", Uri.UnescapeDataString(userDao.codec))
                .Replace("{secret}", Uri.UnescapeDataString(dvo.secret))
                .Replace("{algorithm}", Enum.GetName(totpConfig.Algorithm))
                .Replace("{digits}", _otpConfig.Digits.ToString())
                .Replace("{period}", totpConfig.Period.ToString());

            return dvo;
        }

        /// <summary>
        /// 口令校验
        /// </summary>
        /// <returns></returns>
        public async Task<bool> VerifyAsync(VerifyRequest request)
        {
            if (request == null)
            {
                return false;
            }
            if (string.IsNullOrEmpty(request.code))
            {
                throw new BusinessException(ScmApiState.UrOtpCodeRequired);
            }
            if (!TextUtils.IsNumberic(request.code, 6))
            {
                throw new BusinessException(ScmApiState.UrOtpCodeInvalid);
            }

            var token = _jwtHolder.GetToken();

            var userDao = await _thisRepository.GetByIdAsync(token.user_id);
            var secret = userDao.DecodeSecret();

            var totp = new TotpAuth(null);
            totp.Init(null);
            var result = totp.VerifyCode("0", request.code);
            return result.success;
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="param">逗号分隔</param>
        /// <returns></returns>
        public async Task<UserOtpDvo> StatusAsync(ScmChangeStatusRequest param)
        {
            var token = _jwtHolder.GetToken();

            var otpDvo = new UserOtpDvo();

            var userDao = await _thisRepository.GetByIdAsync(token.user_id);
            if (userDao != null)
            {
                userDao.otp_status = param.status;
                if (param.status == Enums.ScmRowStatusEnum.Enabled)
                {
                    if (string.IsNullOrWhiteSpace(userDao.otp_secret))
                    {
                        userDao.GenerateSecret();
                    }
                    userDao.otp_time = TimeUtils.GetUnixTime();
                }

                await _thisRepository.UpdateAsync(userDao);

                otpDvo.status = param.status;
                otpDvo.time = userDao.otp_time;
            }

            return otpDvo;
        }
    }
}