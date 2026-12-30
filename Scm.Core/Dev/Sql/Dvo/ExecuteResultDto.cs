namespace Com.Scm.Dev.Sql.Dvo
{
    /// <summary>
    /// SQL 执行结果
    /// </summary>
    public class ExecuteResultDto
    {
        /// <summary>
        /// 执行类型
        /// </summary>
        public ExecuteTypeEnum type { get; set; }

        /// <summary>
        /// 执行成功数量（语句）
        /// </summary>
        public int qty { get; set; }

        /// <summary>
        /// 总页数
        /// </summary>
        public long total_pages { get; set; }

        /// <summary>
        /// 总记录数
        /// </summary>
        public long total_items { get; set; }

        /// <summary>
        /// 查询结果
        /// </summary>
        public System.Data.DataTable data { get; set; }
    }

    /// <summary>
    /// 执行类型
    /// </summary>
    public enum ExecuteTypeEnum
    {
        /// <summary>
        /// 
        /// </summary>
        None = 0,
        /// <summary>
        /// 
        /// </summary>
        Select = 1,
        /// <summary>
        /// 
        /// </summary>
        Insert = 2,
        /// <summary>
        /// 
        /// </summary>
        Update = 3,
        /// <summary>
        /// 
        /// </summary>
        Delete = 4,
        /// <summary>
        /// 
        /// </summary>
        Execute = 5
    }
}
