using System.Collections.Generic;

namespace Com.Scm
{
    /// <summary>
    /// 分页数据体：仅承载数据集与统计，由框架包一层 ScmApiResponse 信封
    /// </summary>
    public class ScmPageResultDto<T>
    {
        /// <summary>
        /// 总页数
        /// </summary>
        public long total_pages { get; set; }

        /// <summary>
        /// 总记录数
        /// </summary>
        public long total_items { get; set; }

        /// <summary>
        /// 数据集
        /// </summary>
        public List<T> items { get; set; }
    }
}
