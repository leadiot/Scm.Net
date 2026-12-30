using Com.Scm.Dvo;
using Com.Scm.Enums;

namespace Com.Scm.Adm.Config.Dvo
{
    /// <summary>
    /// 用户配置
    /// </summary>
    public class AdmConfigDvo : ScmDataDvo
    {
        /// <summary>
        /// 分类
        /// </summary>
        public long cat_id { get; set; }
        /// <summary>
        /// 用户
        /// </summary>
        public long user_id { get; set; }
        /// <summary>
        /// 配置类型
        /// </summary>
        public ScmClientTypeEnum client { get; set; }
        /// <summary>
        /// 键
        /// </summary>
        public string key { get; set; }
        /// <summary>
        /// 值
        /// </summary>
        public string value { get; set; }
        /// <summary>
        /// 数据
        /// </summary>
        public ScmDataTypeEnum data { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string remark { get; set; }
    }
}
