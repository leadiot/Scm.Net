namespace Com.Scm.Sys.Contacts.Dvo
{
    /// <summary>
    /// 文件上传结果
    /// </summary>
    public class ContactsUploadDvo
    {
        /// <summary>
        /// 错误代码，0 表示成功
        /// </summary>
        public int errno { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string message { get; set; }
        /// <summary>
        /// 上传数据
        /// </summary>
        public ContactsUploadData data { get; set; }
    }

    /// <summary>
    /// 上传数据
    /// </summary>
    public class ContactsUploadData
    {
        /// <summary>
        /// 图片 src ，必须
        /// </summary>
        public string url { get; set; }
        /// <summary>
        /// 图片描述文字，非必须
        /// </summary>
        public string alt { get; set; }
        /// <summary>
        /// 图片的链接，非必须
        /// </summary>
        public string href { get; set; }
    }
}
