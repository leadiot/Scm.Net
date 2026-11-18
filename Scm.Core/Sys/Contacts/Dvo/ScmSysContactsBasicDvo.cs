using Com.Scm.Dvo;

namespace Com.Scm.Sys.Contacts.Dvo
{
    public class ScmSysContactsBasicDvo : ScmDataDvo
    {
        /// <summary>
        /// 姓名
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 抬头
        /// </summary>
        public string title { get; set; }

        /// <summary>
        /// 部门
        /// </summary>
        public string department { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        public long modify_time { get; set; }

        /// <summary>
        /// 电话列表
        /// </summary>
        public List<Dictionary<string, string>> phones { get; set; }
    }
}
