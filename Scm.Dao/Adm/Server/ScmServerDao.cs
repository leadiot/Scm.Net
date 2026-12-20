using Com.Scm.Dao;
using SqlSugar;
using System.ComponentModel.DataAnnotations;

namespace Com.Scm.Adm.Server
{
    /// <summary>
    /// 服务端实例标识（单例，id 固定为 1）
    /// 由 SQL 迁移脚本建表，不参与 CodeFirst 自动建表。
    /// </summary>
    [SugarTable("scm_server")]
    public class ScmServerDao : ScmDataDao
    {
        /// <summary>
        /// 服务端稳定标识（UUID），生成后不变；用于客户端识别是否为同一台服务端。
        /// </summary>
        [StringLength(32)]
        [SugarColumn(Length = 32)]
        public string server_id { get; set; }
    }
}
