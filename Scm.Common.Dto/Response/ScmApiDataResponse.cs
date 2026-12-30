namespace Com.Scm.Response
{
    public class ScmApiDataResponse<T> : ScmApiResponse
    {
        /// <summary>
        /// 返回数据
        /// </summary>
        public T data { get; set; }

        public void SetSuccess(T value)
        {
            _rr = true;
            _rc = 0;
            _rm = "";
            data = value;
        }
    }
}