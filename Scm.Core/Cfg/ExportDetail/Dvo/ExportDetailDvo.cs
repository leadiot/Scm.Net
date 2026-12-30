using Com.Scm.Dvo;

namespace Com.Scm.Cfg.ExportDetail.Dvo
{
    /// <summary>
    /// 导出表体
    /// </summary>
    public class ExportDetailDvo : ScmDataDvo
    {
        /// <summary>
        /// 表头编号
        /// </summary>
        public long export_id { get; set; }
        /// <summary>
        /// 显示排序
        /// </summary>
        public int od { get; set; }
        /// <summary>
        /// 列名称
        /// </summary>
        public string col { get; set; }
        /// <summary>
        /// 展示名称
        /// </summary>
        public string namec { get; set; }
        /// <summary>
        /// 默认值
        /// </summary>
        public string def { get; set; }
        /// <summary>
        /// 公式
        /// </summary>
        public string fun { get; set; }
    }
}
