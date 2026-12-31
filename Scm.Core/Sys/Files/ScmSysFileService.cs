using Com.Scm.Config;
using Com.Scm.Enums;
using Com.Scm.Exceptions;
using Com.Scm.Files;
using Com.Scm.Filters;
using Com.Scm.Image.ImageSharp;
using Com.Scm.Sys.Files.Dvo;
using Com.Scm.Sys.SysSafety;
using Com.Scm.Token;
using Com.Scm.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Com.Scm.Sys.Files;

/// <summary>
/// 
/// </summary>
[ApiExplorerSettings(GroupName = "sys")]
public class ScmSysFileService : IApiService
{
    private readonly EnvConfig _envConfig;
    private readonly IJwtTokenHolder _jwtHolder;
    private readonly ScmSysSafetyService _safetyService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="envConfig"></param>
    /// <param name="jwtHolder"></param>
    /// <param name="safetyService"></param>
    /// <param name="httpContextAccessor"></param>
    public ScmSysFileService(EnvConfig envConfig,
        IJwtTokenHolder jwtHolder,
        ScmSysSafetyService safetyService,
        IHttpContextAccessor httpContextAccessor)
    {
        _envConfig = envConfig;
        _jwtHolder = jwtHolder;
        _safetyService = safetyService;
        _httpContextAccessor = httpContextAccessor;
    }

    /// <summary>
    /// 添加目录
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public bool AddFolder(AddFileRequest request)
    {
        var basePath = _envConfig.GetDataPath(request.path);
        if (!FileUtils.ExistsDir(basePath))
        {
            throw new BusinessException(ScmApiState.SysFilePathNotFound);
        }
        var file = Path.Combine(basePath, request.name);
        if (FileUtils.ExistsDir(file))
        {
            throw new BusinessException(ScmApiState.SysFileDirExists);
        }

        FileUtils.CreateDir(file);

        return true;
    }

    /// <summary>
    /// 添加文件
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public bool AddFile(AddFileRequest request)
    {
        var basePath = _envConfig.GetDataPath(request.path);
        if (FileUtils.ExistsDir(basePath))
        {
            throw new BusinessException(ScmApiState.SysFilePathNotFound);
        }
        var file = Path.Combine(basePath, request.name);
        if (FileUtils.ExistsDoc(file))
        {
            throw new BusinessException(ScmApiState.SysFileExists);
        }

        FileUtils.CreateDoc(file);

        return true;
    }

    /// <summary>
    /// 查询目录-树形结构
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public List<ScmDirInfo> GetFolders(ListFileRequest request)
    {
        //var token = _contextHolder.GetToken();

        if (string.IsNullOrWhiteSpace(request.path))
        {
            request.path = "/";
        }

        //var root = new ScmDirInfo() { Name = "根目录", Uri = request.path };

        var basePath = _envConfig.GetDataPath(request.path);
        //root.Children = ScmUtils.GetFolders(basePath);

        return ScmUtils.GetFolders(basePath);
    }

    /// <summary>
    /// 根据目录查询文件
    /// </summary>
    /// <returns></returns>
    public List<ScmDocInfo> GetFiles(ListFileRequest request)
    {
        var basePath = _envConfig.GetDataPath(request.path);

        return ScmUtils.GetFiles(basePath, request.kind, _envConfig.DataDir);
    }

    #region 文件上传
    /// <summary>
    /// 上传文件
    /// </summary>
    /// <returns></returns>
    [HttpPost]
    public async Task<ScmUploadDvo> Upload([FromForm] ScmUploadRequest request)
    {
        if (request.type == UploadTypeEnum.ByFile)
        {
            return await ByFileAsync(request);
        }

        if (request.type == UploadTypeEnum.ByPart)
        {
            return await ByPartAsync(request);
        }

        if (request.type == UploadTypeEnum.ByHash)
        {
            return await ByHashAsync(request);
        }

        throw new BusinessException(ScmApiState.UploadTypeUnknown);
    }

    /// <summary>
    /// 文件上传
    /// </summary>
    /// <returns></returns>
    public async Task<ScmUploadDvo> ByFileAsync([FromForm] ScmUploadRequest request)
    {
        var response = new ScmUploadDvo();

        var files = _httpContextAccessor.HttpContext?.Request.Form.Files;
        if (files.Count == 0)
        {
            throw new BusinessException(ScmApiState.UploadEmpty);
        }

        var dstPath = _envConfig.GetDataPath(request.path);
        FileUtils.CreateDir(dstPath);

        var qty = 0;
        var now = DateTime.Now.ToFileTimeUtc();
        foreach (var file in files)
        {
            var name = file.Name;

            var exts = Path.GetExtension(file.FileName).ToLower();
            if (!IsAcceptExts(exts))
            {
                response.AddResult(new ScmUploadResult { name = name, message = "不支持的文件扩展名：" + exts });
                continue;
            }

            var dstFile = Path.Combine(dstPath, (now++) + exts);
            using (var stream = System.IO.File.OpenWrite(dstFile))
            {
                await file.CopyToAsync(stream);
            }
            response.AddResult(new ScmUploadResult { name = name, path = _envConfig.ToUri(dstFile), success = true });

            qty += 1;
        }

        return response;
    }

    /// <summary>
    /// 分段上传
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public async Task<ScmUploadDvo> ByPartAsync(ScmUploadRequest request)
    {
        var files = _httpContextAccessor.HttpContext?.Request.Form.Files;
        if (files.Count == 0)
        {
            throw new BusinessException(ScmApiState.UploadEmpty);
        }

        foreach (var file in files)
        {
            var exts = Path.GetExtension(file.FileName).ToLower();
            if (!IsAcceptExts(exts))
            {
                throw new BusinessException(ScmApiState.UploadTypeUnsupported);
            }

            var dstFile = "";
            using (var stream = System.IO.File.OpenWrite(dstFile))
            {
                await file.CopyToAsync(stream);
            }
        }

        return new ScmUploadDvo();
    }

    /// <summary>
    /// 摘要上传
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public async Task<ScmUploadDvo> ByHashAsync(ScmUploadRequest request)
    {
        var files = _httpContextAccessor.HttpContext?.Request.Form.Files;
        if (files.Count == 0)
        {
            throw new BusinessException(ScmApiState.UploadEmpty);
        }

        foreach (var file in files)
        {
            var exts = Path.GetExtension(file.FileName).ToLower();
            if (!IsAcceptExts(exts))
            {
                throw new BusinessException(ScmApiState.UploadTypeUnsupported);
            }

            var dstFile = "";
            using (var stream = System.IO.File.OpenWrite(dstFile))
            {
                await file.CopyToAsync(stream);
            }
        }

        return new ScmUploadDvo();
    }
    #endregion

    /// <summary>
    /// 删除文件
    /// </summary>
    /// <returns></returns>
    public void DeleteFile(string path)
    {
        if (string.IsNullOrEmpty(path))
        {
            return;
        }

        var basePath = _envConfig.GetDataPath(path);
        FileUtils.DeleteDoc(basePath);
    }

    /// <summary>
    /// 删除目录及目录下文件
    /// </summary>
    /// <returns></returns>
    public void DeleteFolder(string path)
    {
        if (string.IsNullOrEmpty(path))
        {
            return;
        }

        var basePath = _envConfig.GetDataPath(path);
        FileUtils.DeleteDir(basePath);
    }

    private bool IsAcceptExts(string exts)
    {
        var safety = _safetyService.Get();
        if (string.IsNullOrWhiteSpace(safety.UploadWhite))
        {
            return true;
        }

        var arr = safety.UploadWhite.Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
        return arr.Contains(exts);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    [AllowAnonymous, NoJsonResult, NoAuditLog]
    public async Task<IActionResult> GetViewAsync(string file)
    {
        var path = _envConfig.GetDataPath(file);
        if (!System.IO.File.Exists(path))
        {
            var result = new ImageEngine().GenAvatar();
            return new FileContentResult(result.Image, "image/png");
        }

        var exts = Path.GetExtension(path);
        using (var stream = System.IO.File.OpenRead(path))
        {
            var bytes = new byte[stream.Length];
            await stream.ReadAsync(bytes, 0, bytes.Length);
            return new FileContentResult(bytes, FileUtils.GetMimeByExt(exts));
        }
    }

    /// <summary>
    /// 用户头像
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    [HttpGet("{file}"), AllowAnonymous, NoJsonResult, NoAuditLog]
    public async Task<IActionResult> AvatarAsync(string file)
    {
        var path = _envConfig.GetAvatarPath(file);
        if (!System.IO.File.Exists(path))
        {
            var result = new ImageEngine().GenAvatar();
            return new FileContentResult(result.Image, "image/png");
        }

        using (var stream = System.IO.File.OpenRead(path))
        {
            var bytes = new byte[stream.Length];
            await stream.ReadAsync(bytes, 0, bytes.Length);
            return new FileContentResult(bytes, "image/png");
        }
    }
}
