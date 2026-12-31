using Com.Scm.Config;
using Com.Scm.Dto;
using Com.Scm.Enums;
using Com.Scm.Exceptions;
using Com.Scm.Response;
using Com.Scm.Sys.AppInfo;
using Com.Scm.Sys.VerInfo;
using Com.Scm.Upgrade.Config;
using Com.Scm.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System.Data;

namespace Com.Scm.Controllers
{
    /// <summary>
    /// 自我升级服务
    /// </summary>
    [AllowAnonymous]
    [ApiExplorerSettings(GroupName = "scm")]
    public class UpgradeController : ApiController
    {
        private EnvConfig _EnvConfig;
        private ISqlSugarClient _SqlClient;
        private IHostApplicationLifetime _hostLifetime;

        public UpgradeController(EnvConfig envConfig, ISqlSugarClient sqlClient, IHostApplicationLifetime hostLifetime)
        {
            _EnvConfig = envConfig;
            _SqlClient = sqlClient;
            _hostLifetime = hostLifetime;
        }

        /// <summary>
        /// 应用信息
        /// </summary>
        /// <returns></returns>
        [HttpGet("appInfo")]
        public async Task<ScmAppInfo> GetAppInfoAsync()
        {
            var appInfo = new ScmAppInfo();

            // TODO：此处需要调整，ScmDevApp代表的是系统支持的三方应用的信息，而非本应用的信息；
            var dao = await _SqlClient.Queryable<ScmSysAppInfoDao>()
                .FirstAsync(a => a.code == ScmServerEnv.APP_CODE);
            if (dao == null)
            {
                appInfo = new ScmAppInfo();
                appInfo.code = ScmServerEnv.APP_CODE;
                appInfo.name = ScmServerEnv.APP_NAME;
                appInfo.slogan = ScmServerEnv.APP_SLOGAN;
                appInfo.homepage = ScmServerEnv.APP_HOMEPAGE;
                appInfo.helppage = ScmServerEnv.APP_HELPPAGE;
                appInfo.content = "";
            }
            else
            {
                appInfo = dao.Adapt<ScmAppInfo>();
            }

            return appInfo;
        }

        /// <summary>
        /// 版本信息
        /// </summary>
        /// <returns></returns>
        [HttpGet("verInfo")]
        public async Task<ScmVerInfo> GetVerInfoAsync()
        {
            var latestUpgrade = await _SqlClient.Queryable<ScmSysVerInfoDao>()
                .FirstAsync(a => a.build == ScmServerEnv.BUILD);

            ScmVerInfo verInfo = null;
            if (latestUpgrade == null)
            {
                verInfo = new ScmVerInfo();
                verInfo.major = ScmServerEnv.MAJOR;
                verInfo.minor = ScmServerEnv.MINOR;
                verInfo.patch = ScmServerEnv.PATCH;
                verInfo.build = ScmServerEnv.BUILD;
                verInfo.ver_code = ScmServerEnv.VER_CODE;
                verInfo.ver_date = ScmServerEnv.VER_DATE;
                verInfo.ver_info = ScmServerEnv.VER_INFO;
                verInfo.content = "";
            }
            else
            {
                verInfo = MapToVerInfo(latestUpgrade);
            }

            return verInfo;
        }

        /// <summary>
        /// 检测更新
        /// </summary>
        /// <returns></returns>
        [HttpGet("check")]
        public async Task<ScmVerInfo> CheckUpdateAsync()
        {
            // 先检查本地缓存信息
            var dao = await _SqlClient.Queryable<ScmSysVerInfoDao>()
                .Where(a => a.build > ScmServerEnv.BUILD)
                .FirstAsync();
            if (dao != null)
            {
                return dao.Adapt<ScmVerInfo>();
            }

            var url = _EnvConfig.CheckUpgradeUrl;
            if (string.IsNullOrWhiteSpace(url))
            {
                //url = "http://api.c-scm.com/api/Ver/{0}_{1}_{2}";
                url = "http://www.c-scm.com/api/ScmSysApp/Ver?code={0}&client={1}&build={2}";
            }
            url = string.Format(url, ScmServerEnv.APP_CODE, ScmClientTypeEnum.Web, ScmServerEnv.BUILD);

            var response = await HttpUtils.GetObjectAsync<ScmApiDataResponse<ScmVerInfo>>(url);
            if (response == null)
            {
                return null;
            }

            if (!response.IsSuccess())
            {
                throw new BusinessException(response.GetMessage());
            }

            var dto = response.data;
            dao = await _SqlClient.Queryable<ScmSysVerInfoDao>()
                .Where(a => a.build == dto.build)
                .FirstAsync();
            if (dao == null)
            {
                dao = dto.Adapt<ScmSysVerInfoDao>();
                await _SqlClient.Insertable(dao).ExecuteCommandAsync();
            }

            return dto;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("download")]
        public async Task<bool> DownloadUpdate(long id)
        {
            var dao = await _SqlClient.Queryable<ScmSysVerInfoDao>()
                .FirstAsync(a => a.id == id);
            if (dao == null)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(dao.url))
            {
                throw new BusinessException(ScmApiState.UpgradePathEmpty);
            }

            if (dao.handle == ScmHandleEnum.Doing || dao.result == ScmResultEnum.Success)
            {
                return true;
            }

            if (string.IsNullOrWhiteSpace(dao.file))
            {
                dao.file = _EnvConfig.GetTempPath($"upgrade_{dao.ver_code}.zip");
            }
            dao.handle = ScmHandleEnum.Doing;

            await HttpUtils.DownloadFileAsync(dao.url, dao.file);
            await _SqlClient.Updateable(dao).ExecuteCommandAsync();

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("upgrade")]
        public async Task<bool> UpgradeAsync(long id)
        {
            var dao = await _SqlClient.Queryable<ScmSysVerInfoDao>()
                .FirstAsync(a => a.id == id);
            if (dao == null)
            {
                throw new BusinessException(ScmApiState.UpgradeVersionNotFound);
            }

            if (dao.handle == ScmHandleEnum.Doing)
            {
                throw new BusinessException(ScmApiState.UpgradeDownloading);
            }
            if (dao.result != ScmResultEnum.Success)
            {
                throw new BusinessException(ScmApiState.UpgradeDownloadFailed);
            }

            if (!System.IO.File.Exists(dao.file))
            {
                throw new BusinessException(ScmApiState.UpgradeFileMissing);
            }

            var installPath = AppContext.BaseDirectory;

            var upgradeFile = _EnvConfig.UpgradeFilePath ?? ScmServerEnv.UpgradeFilePath;
            upgradeFile = System.IO.Path.Combine(installPath, upgradeFile);
            if (!System.IO.File.Exists(upgradeFile))
            {
                throw new BusinessException(ScmApiState.UpgradeProgramMissing);
            }

            var launchFile = Path.Combine("dotnet Scm.Net.dll");

            SaveUpgradeJson(installPath, launchFile, dao);

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(upgradeFile)
            {
                //CreateNoWindow = true,
                UseShellExecute = true,
                WorkingDirectory = System.IO.Path.GetDirectoryName(upgradeFile)
            });

            _hostLifetime.StopApplication();

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet("new")]
        public async Task<bool> HasNewVersionAsync()
        {
            var latestVersion = await CheckUpdateAsync();
            if (latestVersion == null)
            {
                return false;
            }

            return latestVersion.IsNewer(ScmServerEnv.BUILD);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet("verList")]
        public async Task<List<ScmVerInfo>> GetVersionHistoryAsync()
        {
            var upgrades = await _SqlClient.Queryable<ScmSysVerInfoDao>()
                .OrderByDescending(u => u.id)
                .ToListAsync();

            return upgrades.Select(MapToVerInfo).ToList();
        }

        private ScmVerInfo MapToVerInfo(ScmSysVerInfoDao upgradeInfo)
        {
            return new ScmVerInfo
            {
                major = upgradeInfo.major,
                minor = upgradeInfo.minor,
                patch = upgradeInfo.patch,
                ver_info = upgradeInfo.ver_info,
                ver_code = upgradeInfo.ver_code,
                ver_date = upgradeInfo.ver_date,
                phase = upgradeInfo.phase,
                forced = upgradeInfo.forced,
                url = upgradeInfo.url,
                size = upgradeInfo.size,
                hash = upgradeInfo.hash,
                remark = upgradeInfo.remark,
                ver_min = upgradeInfo.ver_min,
                ver_max = upgradeInfo.ver_max
            };
        }

        private void SaveUpgradeJson(string installPath, string launchFile, ScmSysVerInfoDao verInfo)
        {
            var config = new UpgradeConfig();
            config.Title = "Scm.Net";
            config.AppInfo = "";
            config.VerInfo = verInfo.remark;
            config.OldVersion = ScmServerEnv.VER_INFO;
            config.NewVersion = verInfo.ver_info;
            config.AutoStart = true;
            config.AutoClose = true;
            config.LogToFile = true;

            var backupPath = Path.Combine(installPath, "backup");
            var tempPath = Path.Combine(installPath, "temp");

            var time = DateTime.Now.ToString("yyyyMMddHHmmss");
            var dataFile = Path.Combine(installPath, "data", "scm.db");
            var dataBackupFile = Path.Combine(backupPath, $"scm-{time}.db");
            var settingsFile = Path.Combine(installPath, "appsettings.json");
            var settingsBackupFile = Path.Combine(backupPath, $"appsettings-{time}.json");

            // 1、创建备份目录
            var stepConfig = StepConfig.NewCreateDirStep("创建备份目录", backupPath);
            config.AddStep(stepConfig);

            // 2、创建临时目录
            stepConfig = StepConfig.NewCreateDirStep("创建临时目录", tempPath);
            config.AddStep(stepConfig);

            // 升级文件下载
            //var downloadFile = Path.Combine(tempPath, "upgrade.zip");
            //stepConfig = StepConfig.NewDownloadStep("升级文件下载", verInfo.url, downloadFile);
            //config.AddStep(stepConfig);

            // 3、数据备份
            stepConfig = StepConfig.NewMoveDocStep("数据备份", dataFile, dataBackupFile);
            stepConfig.ContinueOnError = true;
            config.AddStep(stepConfig);

            // 4、配置备份
            stepConfig = StepConfig.NewMoveDocStep("配置备份", settingsFile, settingsBackupFile);
            stepConfig.ContinueOnError = true;
            config.AddStep(stepConfig);

            // 5、升级包解压
            stepConfig = StepConfig.NewUnzipStep("升级包解压", verInfo.file, tempPath);
            config.AddStep(stepConfig);

            // 6、应用更新
            stepConfig = StepConfig.NewMoveDirStep("应用更新", Path.Combine(tempPath, "Scm.Web"), installPath);
            config.AddStep(stepConfig);

            // 7、配置恢复
            stepConfig = StepConfig.NewCopyDocStep("配置恢复", settingsBackupFile, settingsFile);
            config.AddStep(stepConfig);

            // 8、数据恢复
            stepConfig = StepConfig.NewCopyDocStep("数据恢复", dataBackupFile, dataFile);
            stepConfig.ContinueOnError = true;
            config.AddStep(stepConfig);

            // 9、启用应用
            stepConfig = StepConfig.NewLaunchStep("启用应用", launchFile, installPath);
            config.AddStep(stepConfig);

            // 10、临时文件清理
            stepConfig = StepConfig.NewDeleteDirStep("临时文件清理", tempPath);
            config.AddStep(stepConfig);

            var jsonFile = Path.Combine(installPath, _EnvConfig.UpgradeJsonPath ?? ScmServerEnv.UpgradeJsonPath);
            var jsonDir = Path.GetDirectoryName(jsonFile);
            if (!Directory.Exists(jsonDir))
            {
                Directory.CreateDirectory(jsonDir);
            }

            var json = config.ToJsonString();
            System.IO.File.WriteAllText(jsonFile, json);
        }
    }
}