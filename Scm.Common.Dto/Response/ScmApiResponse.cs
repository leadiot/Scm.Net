using System;

namespace Com.Scm.Response
{
    /// <summary>
    /// API 统一响应信封
    /// 字段名统一使用 snake_case，与 DTO / 数据库列名保持一致，避免跨语言序列化歧义。
    /// </summary>
    public class ScmApiResponse
    {
        /// <summary>
        /// 结果标识
        /// </summary>
        protected bool _rr;

        /// <summary>
        /// 返回代码
        /// </summary>
        protected int _rc;

        /// <summary>
        /// 返回消息
        /// </summary>
        protected string _rm;

        /// <summary>
        /// 处理结果
        /// </summary>
        public bool success { get { return _rr; } set { _rr = value; } }

        /// <summary>
        /// 返回代码：0 表示成功，非 0 为业务错误码（与 HTTP 状态码解耦）
        /// </summary>
        public int code { get { return _rc; } set { _rc = value; } }

        /// <summary>
        /// 返回消息：按请求语种渲染后的文本，未接入译文时可为空
        /// </summary>
        public string message { get { return _rm; } set { _rm = value; } }

        /// <summary>
        /// 机器可读的业务状态键（如 api.state.ur.user.notfound），不随语种变化
        /// </summary>
        public string state { get; set; }

        /// <summary>
        /// 请求路径
        /// </summary>
        public string path { get; set; }

        /// <summary>
        /// 响应时间（毫秒时间戳）
        /// </summary>
        public long time { get; set; }

        /// <summary>
        /// 链路跟踪标识
        /// </summary>
        public string trace_id { get; set; }

        public ScmApiResponse()
        {
            time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }

        /// <summary>
        /// 是否成功
        /// </summary>
        public virtual bool IsSuccess()
        {
            return _rr;
        }

        /// <summary>
        /// 获取返回消息
        /// </summary>
        public virtual string GetMessage()
        {
            return _rm;
        }

        /// <summary>
        /// 设置为成功
        /// </summary>
        public virtual void SetSuccess()
        {
            _rr = true;
        }

        /// <summary>
        /// 设置为成功，并指定返回代码
        /// </summary>
        public virtual void SetSuccess(int code)
        {
            _rr = true;
            _rc = code;
        }

        /// <summary>
        /// 设置为成功，并指定返回消息
        /// </summary>
        public virtual void SetSuccess(string message)
        {
            _rr = true;
            _rm = message;
        }

        /// <summary>
        /// 设置为成功，并指定返回代码和返回消息
        /// </summary>
        public virtual void SetSuccess(int code, string message)
        {
            _rr = true;
            _rc = code;
            _rm = message;
        }

        /// <summary>
        /// 设置为失败，并指定返回代码
        /// </summary>
        public virtual void SetFailure(int code)
        {
            _rr = false;
            _rc = code;
        }

        /// <summary>
        /// 设置为失败，并指定返回消息
        /// </summary>
        public virtual void SetFailure(string message)
        {
            _rr = false;
            _rm = message;
        }

        /// <summary>
        /// 设置为失败，并指定返回代码和返回消息
        /// </summary>
        public virtual void SetFailure(int code, string message)
        {
            _rr = false;
            _rc = code;
            _rm = message;
        }
    }
}
