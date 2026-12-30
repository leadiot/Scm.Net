using System.Collections.Generic;

namespace Com.Scm.Dto
{
    public class ScmPageResultDto<T> : ScmDto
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