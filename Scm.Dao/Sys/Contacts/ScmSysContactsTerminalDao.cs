using Com.Scm.Dao.Sync;
using Com.Scm.Dao.Terminal;
using SqlSugar;

namespace Com.Scm.Nas.App
{
    /// <summary>
    /// 设备通讯录表
    /// </summary>
    [SugarTable("scm_sys_contacts_terminal")]
    public class ScmSysContactsTerminalDao : ScmTerminalDataDao, ISyncDao
    {
        /// <summary>
        /// 通讯录ID
        /// </summary>
        public long sys_id { get; set; }

        /// <summary>
        /// 来源系统真实 ID（配合 source 用于恢复时更新指定系统记录）
        /// </summary>
        [SugarColumn(Length = 64, IsNullable = true)]
        public string source_id { get; set; }

        /// <summary>
        /// 其它附加参数
        /// </summary>
        [SugarColumn(Length = 1024, IsNullable = true, IsJson = true)]
        public Dictionary<string, string> os_params { get; set; }

        /// <summary>
        /// 同步时间
        /// </summary>
        public long sync_time { get; set; }
    }
}
