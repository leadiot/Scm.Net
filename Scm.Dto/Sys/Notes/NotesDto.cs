using Com.Scm.Dto;
using Com.Scm.Enums;
using System.ComponentModel.DataAnnotations;

namespace Com.Scm.Sys.Notes
{
    public class NotesDto : ScmDataDto
    {
        public const long SYS_ID = 1000000000000000001;

        public const int SUMMARY_SIZE = 512;
        public const int CONTENT_SIZE = 2048;

        /// <summary>
        /// 键
        /// </summary>
        [StringLength(32)]
        public string key { get; set; }

        /// <summary>
        /// 来源平台
        /// </summary>
        public ScmClientTypeEnum client { get; set; }

        /// <summary>
        /// 便签类型
        /// </summary>
        [Required]
        public ScmNotesTypeEnum types { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        [Required]
        [StringLength(256)]
        public string title { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [StringLength(256)]
        public string sub_title { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int qty { get; set; }

        /// <summary>
        /// 收藏数量
        /// </summary>
        public int fav_qty { get; set; }

        /// <summary>
        /// 留言数量
        /// </summary>
        public int msg_qty { get; set; }

        /// <summary>
        /// 分类
        /// </summary>
        public long cat_id { get; set; }

        /// <summary>
        /// 文件
        /// </summary>
        public int files { get; set; }

        /// <summary>
        /// 内容摘要
        /// </summary>
        [StringLength(SUMMARY_SIZE)]
        public string summary { get; set; }

        /// <summary>
        /// 便签内容
        /// </summary>
        public string content { get; set; }

        /// <summary>
        /// 预览内容
        /// </summary>
        public string preview { get; set; }

        /// <summary>
        /// 便签颜色
        /// </summary>
        public int color { get; set; }

        #region 外部引用
        /// <summary>
        /// 便签唯一ID
        /// </summary>
        public string note_id { get; set; }

        /// <summary>
        /// 外部创建时间
        /// </summary>
        public long note_create_time { get; set; }

        /// <summary>
        /// 外部更新时间
        /// </summary>
        public long note_update_time { get; set; }

        /// <summary>
        /// 标签列表
        /// </summary>
        public List<string> tags { get; set; }

        /// <summary>
        /// 来源品牌代码（nas / xiaomi / oppo 等，默认 nas）
        /// </summary>
        public string source { get; set; }

        /// <summary>
        /// 来源终端
        /// </summary>
        public long terminal_id { get; set; }
        #endregion

        /// <summary>
        /// 修改时间
        /// </summary>
        public long modify_time { get; set; }

        /// <summary>
        /// 版本信息
        /// </summary>
        public int ver { get; set; }
    }
}