namespace Com.Scm
{
    /// <summary>
    /// 导出任务视图对象
    /// </summary>
    public class ScmExportDvo
    {
        /// <summary>
        /// 导出任务标识
        /// </summary>
        public long task { get; set; }

        /// <summary>
        /// 导出文件地址
        /// </summary>
        public string file { get; set; }
    }
}
