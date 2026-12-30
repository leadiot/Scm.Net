namespace Com.Scm.Response
{
    public class ScmApiDataResponse<T> : ScmApiResponse
    {
        /// <summary>
        /// 返回数据
        /// </summary>
        public T data { get; set; }
    }
}
