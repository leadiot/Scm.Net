using Com.Scm.Enums;
using System;

namespace Com.Scm.Exceptions
{
    /// <summary>
    /// API 异常基类
    /// </summary>
    public class ApiException : Exception
    {
        /// <summary>
        /// 状态码
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ApiException(string message, int code = 500) : base(message)
        {
            Code = code;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ApiException(string message, ResultCodeEnum code) : base(message)
        {
            Code = (int)code;
        }
    }

    /// <summary>
    /// 业务异常。code 只表达业务成功/失败（200 成功，默认 1000 失败），
    /// 具体业务结果由机器可读状态键承载：message 以 api.state. 开头时视为状态键，
    /// 自动填充 State，响应不下发中文文本，由客户端按语种渲染。
    /// </summary>
    public class BusinessException : ApiException
    {
        private const string StatePrefix = "api.state.";

        /// <summary>机器可读业务状态键（如 api.state.photo.album.duplicate）；普通中文异常为 null。</summary>
        public string State { get; }

        public BusinessException(string message) : base(message, ResultCodeEnum.BusinessError)
        {
            State = ExtractState(message);
        }

        public BusinessException(string message, int code) : base(message, code)
        {
            State = ExtractState(message);
        }

        private static string ExtractState(string message)
        {
            var text = message?.Trim();
            return !string.IsNullOrEmpty(text) && text.StartsWith(StatePrefix, StringComparison.Ordinal)
                ? text.Split(' ')[0]
                : null;
        }
    }

    /// <summary>
    /// 数据验证异常
    /// </summary>
    public class ValidationException : ApiException
    {
        public ValidationException(string message) : base(message, ResultCodeEnum.ValidationError)
        {
        }
    }

    /// <summary>
    /// 数据不存在异常
    /// </summary>
    public class NotFoundException : ApiException
    {
        public NotFoundException(string message = "数据不存在") : base(message, ResultCodeEnum.DataNotFound)
        {
        }
    }

    /// <summary>
    /// 未授权异常
    /// </summary>
    public class UnauthorizedException : ApiException
    {
        public UnauthorizedException(string message = "未授权访问") : base(message, ResultCodeEnum.Unauthorized)
        {
        }
    }

    /// <summary>
    /// 禁止访问异常
    /// </summary>
    public class ForbiddenException : ApiException
    {
        public ForbiddenException(string message = "禁止访问") : base(message, ResultCodeEnum.Forbidden)
        {
        }
    }
}
