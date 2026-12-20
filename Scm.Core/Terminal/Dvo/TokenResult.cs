namespace Com.Scm.Terminal.Dvo
{
    public class TokenResult
    {
        public long terminal_id { get; set; }

        public string terminal_codes { get; set; }

        public string terminal_names { get; set; }

        public long user_id { get; set; }

        public string user_codes { get; set; }

        public string user_names { get; set; }

        public string avatar { get; set; }

        public string access_token { get; set; }

        public string refresh_token { get; set; }

        /// <summary>
        /// 将要过期的时长，单位：秒
        /// </summary>
        public long expires { get; set; }

        /// <summary>
        /// 服务端稳定标识（UUID），供客户端识别是否为同一台服务端。
        /// 读取失败时留空，不阻断绑定/刷新主流程。
        /// </summary>
        public string server_id { get; set; }
    }
}
