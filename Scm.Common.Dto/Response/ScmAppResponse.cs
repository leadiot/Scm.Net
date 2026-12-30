using System;

namespace Com.Scm.Response
{
    public class ScmAppResponse : ScmResponse
    {
        /// <summary>
        /// 处理结果
        /// </summary>
        public bool success { get { return _rr; } set { _rr = value; } }

        /// <summary>
        /// 返回代码：0 表示成功
        /// </summary>
        public int code { get { return _rc; } set { _rc = value; } }

        /// <summary>
        /// 返回消息
        /// </summary>
        public string message { get { return _rm; } set { _rm = value; } }

        /// <summary>
        /// 响应时间（毫秒时间戳）
        /// </summary>
        public long time { get; set; }

        public static ScmAppResponse SetSuccess<T>(T obj) where T : class
        {
            return new ScmAppDataResponse<T>
            {
                data = obj,
                success = true,
                code = 0,
                message = "success",
                time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            };
        }
    }
}