using Com.Scm.Response;

namespace Com.Scm.Hubs
{
    public class ScmResultResponse<T> : ScmApiResponse
    {
        public T data { get; set; }

        public void SetSuccess(T data)
        {
            this.success = true;
            this.code = 0;
            this.data = data;
        }
    }
}
