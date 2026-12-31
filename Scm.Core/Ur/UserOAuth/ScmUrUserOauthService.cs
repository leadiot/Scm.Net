using Com.Scm.Config;
using Com.Scm.Dsa;
using Com.Scm.Enums;
using Com.Scm.Exceptions;
using Com.Scm.Log;
using Com.Scm.Operator.Dvo;
using Com.Scm.Operator.Oidc;
using Com.Scm.Service;
using Com.Scm.Token;
using Com.Scm.Ur.UserOAuth.Dvo;
using Com.Scm.Utils;
using Microsoft.AspNetCore.Mvc;

namespace Com.Scm.Ur.UserOAuth
{
    /// <summary>
    /// 三方登录服务接口
    /// </summary>
    [ApiExplorerSettings(GroupName = "ur")]
    public class ScmUrUserOauthService : ApiService
    {
        private readonly IJwtTokenHolder _jwtHolder;
        private readonly SugarRepository<UserOAuthDao> _thisRepository;
        private readonly SugarRepository<UserDao> _userRepository;
        private readonly SugarRepository<LogOidcDao> _logOAuthRepository;
        private readonly OidcConfig _oidcConfig;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jwtHolder"></param>
        /// <param name="thisRepository"></param>
        /// <param name="userRepository"></param>
        /// <param name="oauthRepository"></param>
        /// <returns></returns>
        public ScmUrUserOauthService(IJwtTokenHolder jwtHolder,
            SugarRepository<UserOAuthDao> thisRepository, SugarRepository<UserDao> userRepository,
            SugarRepository<LogOidcDao> oauthRepository, OidcConfig oidcConfig)
        {
            _jwtHolder = jwtHolder;
            _thisRepository = thisRepository;
            _userRepository = userRepository;
            _logOAuthRepository = oauthRepository;
            _oidcConfig = oidcConfig;
        }

        /// <summary>
        /// 查询分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ScmPageResultDto<UserOAuthDvo>> GetPagesAsync(ScmSearchPageRequest request)
        {
            var result = await _thisRepository.AsQueryable()
                .WhereIF(!request.IsAllStatus(), a => a.row_status == request.row_status)
                //.WhereIF(IsValidId(request.option_id), a => a.option_id == request.option_id)
                //.WhereIF(!string.IsNullOrEmpty(request.key), a => a.text.Contains(request.key))
                .OrderBy(a => a.id)
                .Select<UserOAuthDvo>()
                .ToPageAsync(request.page, request.limit);

            Prepare(result.items);
            return result;
        }

        /// <summary>
        /// 查询所有
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<UserOAuthDvo>> GetListAsync(ScmSearchRequest request)
        {
            var token = _jwtHolder.GetToken();

            var result = await _thisRepository.AsQueryable()
                .Where(a => a.user_id == token.user_id && a.row_status == ScmRowStatusEnum.Enabled)
                //.WhereIF(!string.IsNullOrEmpty(request.key), a => a.text.Contains(request.key))
                .OrderBy(a => a.od)
                .Select<UserOAuthDvo>()
                .ToListAsync();

            Prepare(result);
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="list"></param>
        private void Prepare(List<UserOAuthDvo> list)
        {
            foreach (var item in list)
            {
                var updateDao = _userRepository.GetById(item.update_user);
                item.update_names = updateDao?.names;

                var createDao = _userRepository.GetById(item.create_user);
                item.create_names = createDao?.names;
            }
        }

        /// <summary>
        /// 根据主键查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<UserOAuthDto> GetAsync(long id)
        {
            return await _thisRepository
                .AsQueryable()
                .Where(a => a.id == id)
                .Select<UserOAuthDto>()
                .FirstAsync();
        }

        /// <summary>
        /// 编辑读取
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<UserOAuthDto> GetEditAsync(long id)
        {
            return await _thisRepository
                .AsQueryable()
                .Where(a => a.id == id)
                .Select<UserOAuthDto>()
                .FirstAsync();
        }

        /// <summary>
        /// 查看读取
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<UserOAuthDvo> GetViewAsync(long id)
        {
            return await _thisRepository
                .AsQueryable()
                .Where(a => a.id == id)
                .Select<UserOAuthDvo>()
                .FirstAsync();
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> AddAsync(UserOAuthDto model)
        {
            //var dao = await _thisRepository.GetFirstAsync(a => a.codec == model.codec);
            //if (dao != null)
            //{
            //    throw new BusinessException($"已存在编码为{model.codec}的三方登录！");
            //}

            //if (string.IsNullOrWhiteSpace(model.names))
            //{
            //    model.names = model.namec;
            //}
            //dao = await _thisRepository.GetFirstAsync(a => a.names == model.names);
            //if (dao != null)
            //{
            //    throw new BusinessException($"已存在简称为{model.names}的三方登录！");
            //}

            return await _thisRepository.InsertAsync(model.Adapt<UserOAuthDao>());
        }

        /// <summary>
        /// 绑定
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<bool> DoBindAsync(BindRequest request)
        {
            var token = _jwtHolder.GetToken();

            if (string.IsNullOrWhiteSpace(request.code))
            {
                throw new BusinessException(ScmApiState.OAuthInvalid);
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
                    throw new BusinessException(ScmApiState.OAuthOidcFailed);
                }
                if (!oidcResponse.IsSuccess())
                {
                    throw new BusinessException(oidcResponse.GetMessage());
                }

                oidcUser = oidcResponse.User;
                if (oidcUser == null)
                {
                    throw new BusinessException(ScmApiState.OAuthInvalid);
                }

                //var logOAuthDao = new LogOAuthDao();
                //logOAuthDao.provider = "oidc:" + oidcUser.Osp;
                //logOAuthDao.code = request.code;
                //logOAuthDao.state = request.state;
                //logOAuthDao.scope = "openid";
                //logOAuthDao.user = oidcUser.Code;
                //logOAuthDao.name = oidcUser.Name;
                //logOAuthDao.avatar = oidcUser.GetAvatarUrl();
                //logOAuthDao.access_token = oidcResponse.access_token;
                //logOAuthDao.refresh_token = oidcResponse.refresh_token;
                //logOAuthDao.expires_in = oidcResponse.expires_in;
                //await _SqlClient.Insertable(logOAuthDao).ExecuteCommandAsync();
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception exp)
            {
                throw new BusinessException(exp.Message);
            }

            var userOAuthListDao = await _thisRepository.GetListAsync(a => a.oauth_id == oidcUser.Code && a.row_status == ScmRowStatusEnum.Enabled);
            if (userOAuthListDao != null && userOAuthListDao.Count > 0)
            {
                if (userOAuthListDao.Count > 1)
                {
                    throw new BusinessException(ScmApiState.OAuthMultiBound);
                }
                if (userOAuthListDao[0].user_id != token.user_id)
                {
                    throw new BusinessException(ScmApiState.OAuthOtherBound);
                }

                return true;
            }

            userOAuthListDao = await _thisRepository.GetListAsync(a => a.user_id == token.user_id);

            var userOAuthDao = new UserOAuthDao();
            userOAuthDao.od = userOAuthListDao.Count;
            userOAuthDao.user_id = token.user_id;
            userOAuthDao.provider = request.osp_name;
            userOAuthDao.oauth_id = oidcUser.Code;
            userOAuthDao.user = oidcUser.Code;
            userOAuthDao.name = oidcUser.Name;
            userOAuthDao.avatar = "http://www.oidc.org.cn" + request.avatar;
            await _thisRepository.InsertAsync(userOAuthDao);

            return true;
        }

        /// <summary>
        /// 解绑
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<bool> UnBindAsync(BindRequest request)
        {
            var token = _jwtHolder.GetToken();

            var time = TimeUtils.GetUnixTime();

            var result = await _thisRepository.AsUpdateable()
                .SetColumns(a => a.row_status == ScmRowStatusEnum.Disabled)
                .SetColumns(a => a.update_time == time)
                .Where(a => a.id == request.id)
                .ExecuteCommandAsync();

            return true;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task UpdateAsync(UserOAuthDto model)
        {
            //var dao = await _thisRepository.GetFirstAsync(a => a.codec == model.codec && a.id != model.id);
            //if (dao != null)
            //{
            //    throw new BusinessException($"已存在编码为{model.codec}的三方登录！");
            //}

            //if (string.IsNullOrWhiteSpace(model.names))
            //{
            //    model.names = model.namec;
            //}
            //dao = await _thisRepository.GetFirstAsync(a => a.names == model.names && a.id != model.id);
            //if (dao != null)
            //{
            //    throw new BusinessException($"已存在简称为{model.names}的三方登录！");
            //}

            var dao = await _thisRepository.GetByIdAsync(model.id);
            if (dao == null)
            {
                throw new BusinessException(ScmApiState.InvalidData);
            }

            dao = model.Adapt(dao);
            await _thisRepository.UpdateAsync(dao);
        }

        /// <summary>
        /// 批量更新状态
        /// </summary>
        /// <param name="param">逗号分隔</param>
        /// <returns></returns>
        public async Task<int> StatusAsync(ScmChangeStatusRequest param)
        {
            return await UpdateStatusAsync(_thisRepository, param.ids, param.status);
        }

        /// <summary>
        /// 批量删除记录
        /// </summary>
        /// <param name="ids">逗号分隔</param>
        /// <returns></returns>
        [HttpDelete]
        public async Task<int> DeleteAsync(string ids)
        {
            return await DeleteRecordAsync(_thisRepository, ids.ToListLong());
        }
    }
}