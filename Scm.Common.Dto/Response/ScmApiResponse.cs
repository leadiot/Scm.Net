namespace Com.Scm.Response
{
    public class ScmApiResponse : ScmResponse
    {
        /// <summary>
        /// 处理结果
        /// </summary>
        public bool Success { get { return _rr; } set { _rr = value; } }

        /// <summary>
        /// 返回代码
        /// </summary>
        public int Code { get { return _rc; } set { _rc = value; } }

        /// <summary>
        /// 返回消息
        /// </summary>
        public string Message { get { return _rm; } set { _rm = value; } }

        /// <summary>
        /// 机器可读的业务状态键（多语言场景优先使用，避免返回本地化文本）
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// 请求路径
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// 响应时间
        /// </summary>
        public long Time { get; set; }
    }
}
