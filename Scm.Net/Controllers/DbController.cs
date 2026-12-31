using Com.Scm.Config;
using Com.Scm.Enums;
using Com.Scm.Exceptions;
using Com.Scm.Filters;
using Com.Scm.Helper;
using Com.Scm.Response;
using Com.Scm.Samples.Helper;
using Com.Scm.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace Com.Scm.Controllers
{
    /// <summary>
    /// 数据库服务
    /// </summary>
    [NoAuditLog]
    [AllowAnonymous]
    [ApiExplorerSettings(GroupName = "scm")]
    public class DbController : ApiController
    {
        private EnvConfig _EnvConfig;
        private ISqlSugarClient _SqlClient;

        public DbController(EnvConfig envConfig, ISqlSugarClient sqlClient)
        {
            _EnvConfig = envConfig;
            _SqlClient = sqlClient;
        }

        [HttpGet("test")]
        public ScmApiResponse TestAsync(DbConfig config)
        {
            if (config == null)
            {
                Error("参数不能为空！");
            }

            DbType dbType = 0;
            string dbString = "";
            switch (config.DbType.ToLower())
            {
                case "mariadb":
                case "mysql":
                    dbType = DbType.MySql;
                    if (string.IsNullOrWhiteSpace(config.Host))
                    {
                        Error("数据库主机地址不能为空！");
                    }
                    if (!TextUtils.IsInteger(config.Port))
                    {
                        Error("无效的数据库主机端口！");
                    }
                    if (string.IsNullOrEmpty(config.Username))
                    {
                        Error("数据库登录用户不能为空！");
                    }
                    if (string.IsNullOrEmpty(config.Database))
                    {
                        Error("数据库名称不能为空！");
                    }
                    //dbString = $"server={config.Host};port={config.Port};database={config.Database};uid={config.Username};pwd={config.Password};charset=utf8mb4;sslmode=None;allow user variables=true;max pool size=100;min pool size=10;connection timeout=30;";
                    dbString = $"server={config.Host};port={config.Port};database={config.Database};uid={config.Username};pwd={config.Password};charset=utf8mb4;sslmode=None;";
                    break;
                case "sqlserver":
                    dbType = DbType.SqlServer;
                    if (string.IsNullOrWhiteSpace(config.Host))
                    {
                        Error("数据库主机地址不能为空！");
                    }
                    if (!TextUtils.IsInteger(config.Port))
                    {
                        Error("无效的数据库主机端口！");
                    }
                    if (string.IsNullOrEmpty(config.Username))
                    {
                        Error("数据库登录用户不能为空！");
                    }
                    if (string.IsNullOrEmpty(config.Database))
                    {
                        Error("数据库名称不能为空！");
                    }
                    //dbString = $"Server={config.Host};Database={config.Database};Trusted_Connection=True;";
                    //dbString = $"Data Source={config.Host};Initial Catalog={config.Database};User ID={config.Username};Password={config.Password};TrustServerCertificate=True;Connect Timeout=30;Max Pool Size=100;Min Pool Size=10;";
                    dbString = $"Data Source={config.Host},{config.Port};Initial Catalog={config.Database};User ID={config.Username};Password={config.Password};TrustServerCertificate=True;";
                    break;
                case "sqlite":
                    dbType = DbType.Sqlite;
                    if (string.IsNullOrEmpty(config.Database))
                    {
                        Error("数据库名称不能为空！");
                    }
                    //dbString = $"Data Source={config.Database};Version=3;Pooling=true;Max Pool Size=100;Journal Mode=WAL;";
                    dbString = $"Data Source={config.Database};";
                    break;
                case "oracle":
                    dbType = DbType.Oracle;
                    if (string.IsNullOrWhiteSpace(config.Host))
                    {
                        Error("数据库主机地址不能为空！");
                    }
                    if (!TextUtils.IsInteger(config.Port))
                    {
                        Error("无效的数据库主机端口！");
                    }
                    if (string.IsNullOrEmpty(config.Username))
                    {
                        Error("数据库登录用户不能为空！");
                    }
                    if (string.IsNullOrEmpty(config.Database))
                    {
                        Error("数据库名称不能为空！");
                    }
                    //dbString = $"Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST={config.Host})(PORT={config.Port})))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME={config.Database})));User Id={config.Username};Password={config.Password};";
                    //dbString = $"User Id={config.Username};Password={config.Password};Data Source={config.Host}:{config.Port}/{config.Database};Connect Timeout=30;Pooling=true;";
                    dbString = $"User Id={config.Username};Password={config.Password};Data Source={config.Host}:{config.Port}/{config.Database};Pooling=true;";
                    break;
                case "postgresql":
                    dbType = DbType.PostgreSQL;
                    if (string.IsNullOrWhiteSpace(config.Host))
                    {
                        Error("数据库主机地址不能为空！");
                    }
                    if (!TextUtils.IsInteger(config.Port))
                    {
                        Error("无效的数据库主机端口！");
                    }
                    if (string.IsNullOrEmpty(config.Username))
                    {
                        Error("数据库登录用户不能为空！");
                    }
                    if (string.IsNullOrEmpty(config.Database))
                    {
                        Error("数据库名称不能为空！");
                    }
                    //dbString = $"Host={config.Host};Port={config.Port};Database={config.Database};Username={config.Username};Password={config.Password};Timeout=30;Pooling=true;MaxPoolSize=100;MinPoolSize=10;SSL Mode=Require;Trust Server Certificate=true;";
                    dbString = $"Host={config.Host};Port={config.Port};Database={config.Database};Username={config.Username};Password={config.Password};";
                    break;
                case "db2":
                    dbType = DbType.DB2;
                    //dbString = $"Server={config.Host}:{config.Port};Database={config.Database};Uid={config.Username};Pwd={config.Password};Connect Timeout=30;Pooling=true;Max Pool Size=100;Min Pool Size=10;CharSet=UTF-8;";
                    dbString = $"Server={config.Host}:{config.Port};Database={config.Database};UID={config.Username};PWD={config.Password};CharSet=UTF-8;";
                    break;
                case "dm":
                    dbType = DbType.Dm;
                    if (string.IsNullOrWhiteSpace(config.Host))
                    {
                        Error("数据库主机地址不能为空！");
                    }
                    if (!TextUtils.IsInteger(config.Port))
                    {
                        Error("无效的数据库主机端口！");
                    }
                    if (string.IsNullOrEmpty(config.Username))
                    {
                        Error("数据库登录用户不能为空！");
                    }
                    if (string.IsNullOrEmpty(config.Database))
                    {
                        Error("数据库名称不能为空！");
                    }
                    //dbString = $"Server={config.Host};Port={config.Port};Database={config.Database};Uid={config.Username};Pwd={config.Password};Connect Timeout=30;Pooling=true;";
                    dbString = $"Server={config.Host};Port={config.Port};Database={config.Database};Uid={config.Username};Pwd={config.Password};Pooling=true;";
                    break;
                default:
                    throw new BusinessException(ScmApiState.DbTypeUnsupported);
            }

            var sqlConfig = new ConnectionConfig()
            {
                DbType = dbType,
                ConnectionString = dbString,
                IsAutoCloseConnection = true,
                InitKeyType = InitKeyType.Attribute
            };

            try
            {
                using (var sqlClient = new SqlSugarClient(sqlConfig))
                {
                    sqlClient.Open();
                    sqlClient.CodeFirst.InitTables(typeof(ScmVerDao));
                }
            }
            catch (Exception exp)
            {
                throw new BusinessException(exp.Message);
            }

            return new ScmApiResponse { success = true, message = "数据库连接成功！" };
        }

        [HttpGet("drop")]
        public ScmApiResponse GetDropAsync()
        {
            try
            {
                var baseDir = _EnvConfig.GetInitPath("sql");

                IModelDbHelper helper = new ScmDbHelper();
                helper.Init(_SqlClient, baseDir);
                helper.DropDb();

                helper = new SamplesDbHelper();
                helper.Init(_SqlClient, baseDir);
                helper.DropDb();
            }
            catch (Exception ex)
            {
                throw new BusinessException(ex.Message);
            }

            return new ScmApiResponse { success = true };
        }

        /// <summary>
        /// 数据库初始化
        /// </summary>
        [HttpGet("init")]
        public ScmApiResponse GetInitAsync()
        {
            try
            {
                var baseDir = _EnvConfig.GetInitPath("sql");

                IModelDbHelper helper = new ScmDbHelper();
                helper.Init(_SqlClient, baseDir);
                helper.InitDb();

                helper = new SamplesDbHelper();
                helper.Init(_SqlClient, baseDir);
                helper.InitDb();
            }
            catch (Exception ex)
            {
                throw new BusinessException(ex.Message);
            }

            return new ScmApiResponse { success = true };
        }
    }

    public class DbConfig
    {
        public string DbType { get; set; }
        public string Host { get; set; }
        public string Port { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Database { get; set; }
    }
}
