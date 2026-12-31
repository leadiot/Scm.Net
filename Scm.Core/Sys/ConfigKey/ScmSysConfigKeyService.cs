using Com.Scm.Enums;
using Com.Scm.Dsa;
using Com.Scm.Exceptions;
using Com.Scm.Service;
using Com.Scm.Sys.Config;
using Com.Scm.Sys.ConfigKey.Dvo;
using Com.Scm.Token;
using Com.Scm.Utils;
using Microsoft.AspNetCore.Mvc;

namespace Com.Scm.Sys.ConfigKey
{
    /// <summary>
    /// 
    /// </summary>
    public class ScmSysConfigKeyService : ApiService
    {
        private readonly SugarRepository<ConfigKeyDao> _thisRepository;
        private readonly IJwtTokenHolder _jwtHolder;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="thisRepository"></param>
        /// <param name="jwtHolder"></param>
        public ScmSysConfigKeyService(SugarRepository<ConfigKeyDao> thisRepository, IJwtTokenHolder jwtHolder)
        {
            _thisRepository = thisRepository;
            _jwtHolder = jwtHolder;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<ScmPageResultDto<ConfigKeyDvo>> GetPagesAsync(SearchRequest request)
        {
            return await _thisRepository
                .AsQueryable()
                .Where(a => a.row_status == ScmRowStatusEnum.Enabled)
                .WhereIF(IsNormalId(request.cat_id), a => a.cat_id == request.cat_id)
                .WhereIF(request.client != ScmClientTypeEnum.None, a => a.client == request.client)
                .WhereIF(!string.IsNullOrEmpty(request.key), a => a.ToString().Contains(request.key))
                .Select<ConfigKeyDvo>()
                .ToPageAsync(request.page, request.limit);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<List<ConfigKeyDto>> GetListAsync(SearchRequest request)
        {
            return await _thisRepository
                .AsQueryable()
                .Where(a => a.row_status == ScmRowStatusEnum.Enabled)
                .WhereIF(IsNormalId(request.cat_id), a => a.cat_id == request.cat_id)
                .WhereIF(request.client != ScmClientTypeEnum.None, a => a.client == request.client)
                .WhereIF(!string.IsNullOrEmpty(request.key), a => a.ToString().Contains(request.key))
                .Select<ConfigKeyDto>()
                .ToListAsync();
        }

        /// <summary>
        /// 根据主键查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<ConfigKeyDto> GetAsync(long id)
        {
            var model = await _thisRepository.GetByIdAsync(id);
            return model.Adapt<ConfigKeyDto>();
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> AddAsync(ConfigKeyDto model)
        {
            var isAny = await _thisRepository.IsAnyAsync(m => m.key == model.key);
            if (isAny)
            {
                throw new BusinessException(ScmApiState.DuplicateCode);
            }

            var dao = await _thisRepository.GetFirstAsync(m => true, m => m.od);
            model.od = dao.od + 1;
            dao = model.Adapt<ConfigKeyDao>();
            return await _thisRepository.InsertAsync(dao);
        }

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(ConfigKeyDto model)
        {
            var isAny = await _thisRepository.IsAnyAsync(m => m.key == model.key && m.id != model.id);
            if (isAny)
            {
                throw new BusinessException(ScmApiState.DuplicateCode);
            }

            var dao = await _thisRepository.GetByIdAsync(model.id);
            dao = CommonUtils.Adapt(model, dao);
            return await _thisRepository.UpdateAsync(dao);
        }

        /// <summary>
        /// 更新记录状态
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<int> StatusAsync(ScmChangeStatusRequest param)
        {
            return await UpdateStatusAsync(_thisRepository, param.ids, param.status);
        }

        /// <summary>
        /// 删除记录,支持多个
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
