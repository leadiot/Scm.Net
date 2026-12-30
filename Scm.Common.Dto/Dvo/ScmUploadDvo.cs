using System.Collections.Generic;

namespace Com.Scm
{
    /// <summary>
    /// 文件上传视图对象
    /// </summary>
    public class ScmUploadDvo
    {
        /// <summary>
        /// 上传结果明细
        /// </summary>
        public List<ScmUploadResult> results { get; set; }

        /// <summary>
        /// 追加一条上传结果
        /// </summary>
        /// <param name="result"></param>
        public void AddResult(ScmUploadResult result)
        {
            if (results == null)
            {
                results = new List<ScmUploadResult>();
            }
            results.Add(result);
        }
    }

    /// <summary>
    /// 单个文件的处理结果
    /// </summary>
    public class ScmUploadResult
    {
        /// <summary>
        /// 表单字段名称
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 文件访问地址
        /// </summary>
        public string path { get; set; }

        /// <summary>
        /// 文件大小
        /// </summary>
        public string size { get; set; }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool success { get; set; }

        /// <summary>
        /// 处理说明
        /// </summary>
        public string message { get; set; }
    }
}
