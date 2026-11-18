using Com.Scm.Dvo;
using Com.Scm.Enums;
using System.ComponentModel.DataAnnotations;

namespace Com.Scm.Sys.Sms.Dvo
{
    public class ScmSysSmsBasicDvo : ScmDataDvo
    {

        /// <summary>
        /// 短信类型
        /// </summary>
        public ScmSmsTypeEnum type { get; set; }

        /// <summary>
        /// 电话号码
        /// </summary>
        [Required]
        [StringLength(64)]
        public string address { get; set; }

        /// <summary>
        /// 联系人姓名
        /// </summary>
        [StringLength(32)]
        public string name { get; set; }

        /// <summary>
        /// 短信内容，此处不做限制，超长则存入文件
        /// </summary>
        [Required]
        public string body { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        public long modify_time { get; set; }
    }
}
