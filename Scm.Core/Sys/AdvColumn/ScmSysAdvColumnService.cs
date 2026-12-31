using Com.Scm.Dsa;
using Com.Scm.Enums;
using Com.Scm.Exceptions;
using Com.Scm.Sys.Adv;
using Com.Scm.Sys.SysAdvColumn.Dto;
using Com.Scm.Sys.SysAdvColumn.Dvo;
using Com.Scm.Utils;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace Com.Scm.Sys.SysAdvColumn;

/// <summary>
/// 服务接口
/// </summary>
[ApiExplorerSettings(GroupName = "sys")]
public class ScmSysAdvColumnService : IApiService
{
    private readonly SugarRepository<ScmAdvColumnDao> _thisRepository;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="thisRepository"></param>
    public ScmSysAdvColumnService(SugarRepository<ScmAdvColumnDao> thisRepository)
    {
        _thisRepository = thisRepository;
    }

    /// <summary>
    /// 查询所有——分页
    /// </summary>
    /// <param name="param"></param>
    /// <returns></returns>
    public async Task<ScmPageResultDto<SysAdvColumnDvo>> GetPagesAsync(ScmSearchPageRequest param)
    {
        return await _thisRepository.AsQueryable()
            .WhereIF(!string.IsNullOrEmpty(param.key), m => m.namec.Contains(param.key))
            .Select<SysAdvColumnDvo>()
            .ToPageAsync(param.page, param.limit);
    }

    /// <summary>
    /// 查询所有
    /// </summary>
    /// <returns></returns>
    public async Task<List<SysAdvColumnDvo>> GetListAsync(ScmSearchPageRequest param)
    {
        return await _thisRepository.AsQueryable()
            .OrderBy(m => m.id, OrderByType.Desc)
            .Select<SysAdvColumnDvo>()
            .ToListAsync();
    }

    /// <summary>
    /// 根据主键查询
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet("{id}")]
    public async Task<SysAdvColumnDvo> GetAsync(long id)
    {
        return await _thisRepository.AsQueryable()
            .Where(a => a.id == id)
            .Select<SysAdvColumnDvo>()
            .FirstAsync();
    }

    /// <summary>
    /// 添加
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    public async Task<bool> AddAsync(SysAdvColumnDto model)
    {
        if (model.pid > 0)
        {
            var parentDao = await _thisRepository.GetByIdAsync(model.pid);
            if (parentDao == null)
            {
                throw new BusinessException(ScmApiState.ParentInvalid);
            }
            model.layer = parentDao.layer + 1;
        }

        var upModel = await _thisRepository.GetFirstAsync(m => true, m => m.od);
        model.od = (upModel == null ? 0 : upModel.od) + 1;
        return await _thisRepository.InsertAsync(model.Adapt<ScmAdvColumnDao>());
    }

    /// <summary>
    /// 修改
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    public async Task<bool> UpdateAsync(SysAdvColumnDto model)
    {
        if (model.pid > 0)
        {
            var parentDao = await _thisRepository.GetByIdAsync(model.pid);
            if (parentDao == null)
            {
                throw new BusinessException(ScmApiState.ParentInvalid);
            }
            model.layer = parentDao.layer + 1;
        }

        var dao = await _thisRepository.GetByIdAsync(model.id);
        if (dao == null)
        {
            return false;
        }

        dao = model.Adapt(dao);
        return await _thisRepository.UpdateAsync(dao);
    }

    /// <summary>
    /// 删除,支持多个
    /// </summary>
    /// <param name="ids">逗号分隔</param>
    /// <returns></returns>
    [HttpDelete]
    public async Task<bool> DeleteAsync(string ids)
    {
        return await _thisRepository.DeleteAsync(m => ids.ToListLong().Contains(m.id));
    }
}
