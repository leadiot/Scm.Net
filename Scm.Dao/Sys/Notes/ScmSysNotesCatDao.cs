using Com.Scm.Dao.Sync;
using Com.Scm.Dao.User;
using Com.Scm.Enums;
using SqlSugar;

namespace Com.Scm.Sys.Notes
{
    /// <summary>
    /// 便签目录主档（跨设备同步，含目录颜色）
    /// </summary>
    [SugarTable("scm_sys_notes_cat")]
    public class ScmSysNotesCatDao : ScmUserDataDao, ISyncDao
    {
        /// <summary>
        /// 目录名称
        /// </summary>
        [SugarColumn(Length = 64, IsNullable = false)]
        public string namec { get; set; }

        /// <summary>
        /// 目录颜色（预设色板十六进制，如 #6BA8A0；空表示无色）
        /// </summary>
        [SugarColumn(Length = 16, IsNullable = true)]
        public string color { get; set; }

        /// <summary>
        /// 展示排序（order of display）
        /// </summary>
        public int od { get; set; }

        /// <summary>
        /// 终端 ID
        /// </summary>
        public long terminal_id { get; set; }

        /// <summary>
        /// 删除标记
        /// </summary>
        public ScmRowDeleteEnum row_delete { get; set; }

        /// <summary>
        /// 修改时间（便签目录的实际修改时间）
        /// </summary>
        public long modify_time { get; set; }

        /// <summary>
        /// 同步时间
        /// </summary>
        public long sync_time { get; set; }
    }
}
