using Com.Scm.Dto;
using Com.Scm.Exceptions;
using Com.Scm.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Com.Scm.Controllers
{
    /// <summary>
    /// API 统一响应格式演示控制器
    /// </summary>
    [AllowAnonymous]
    [ApiExplorerSettings(GroupName = "test")]
    public class DemoController : ApiController
    {
        /// <summary>
        /// 成功响应示例（返回简单数据）
        /// </summary>
        [HttpGet("success")]
        public ScmApiDataResponse<string> GetSuccess()
        {
            return new ScmApiDataResponse<string>
            {
                success = true,
                code = 0,
                data = "Hello, World!"
            };
        }

        /// <summary>
        /// 成功响应示例（返回对象）
        /// </summary>
        [HttpGet("object")]
        public ScmApiDataResponse<DemoData> GetObject()
        {
            return new ScmApiDataResponse<DemoData>
            {
                success = true,
                code = 0,
                data = new DemoData
                {
                    id = 1,
                    name = "测试数据",
                    description = "这是一个演示对象"
                }
            };
        }

        /// <summary>
        /// 成功响应示例（返回列表）
        /// </summary>
        [HttpGet("list")]
        public ScmApiDataResponse<List<DemoData>> GetList()
        {
            return new ScmApiDataResponse<List<DemoData>>
            {
                success = true,
                code = 0,
                data = new List<DemoData>
                {
                    new DemoData { id = 1, name = "数据1", description = "描述1" },
                    new DemoData { id = 2, name = "数据2", description = "描述2" },
                    new DemoData { id = 3, name = "数据3", description = "描述3" }
                }
            };
        }

        /// <summary>
        /// 分页数据响应示例
        /// </summary>
        [HttpGet("paged")]
        public ScmApiDataResponse<ScmPageResultDto<DemoData>> GetPaged(int page = 1, int pageSize = 10)
        {
            var allData = new List<DemoData>
            {
                new DemoData { id = 1, name = "数据1", description = "描述1" },
                new DemoData { id = 2, name = "数据2", description = "描述2" },
                new DemoData { id = 3, name = "数据3", description = "描述3" },
                new DemoData { id = 4, name = "数据4", description = "描述4" },
                new DemoData { id = 5, name = "数据5", description = "描述5" }
            };

            var pagedData = allData.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return new ScmApiDataResponse<ScmPageResultDto<DemoData>>
            {
                success = true,
                code = 0,
                data = new ScmPageResultDto<DemoData>
                {
                    items = pagedData,
                    total_items = allData.Count,
                    total_pages = (long)Math.Ceiling((double)allData.Count / pageSize)
                }
            };
        }

        /// <summary>
        /// 业务异常示例
        /// </summary>
        [HttpGet("business-error")]
        public IActionResult GetBusinessError()
        {
            throw new BusinessException("这是一个业务逻辑错误示例");
        }

        /// <summary>
        /// 带状态键的业务异常示例（多语言场景由客户端按 state 渲染）
        /// </summary>
        [HttpGet("state-error")]
        public IActionResult GetStateError()
        {
            throw new BusinessException("api.state.demo.business");
        }

        /// <summary>
        /// 数据不存在异常示例
        /// </summary>
        [HttpGet("not-found")]
        public IActionResult GetNotFound()
        {
            throw new NotFoundException("请求的数据不存在");
        }

        /// <summary>
        /// 验证异常示例
        /// </summary>
        [HttpGet("validation-error")]
        public IActionResult GetValidationError()
        {
            throw new ValidationException("参数验证失败：ID 必须大于 0");
        }

        /// <summary>
        /// 未授权异常示例
        /// </summary>
        [HttpGet("unauthorized")]
        public IActionResult GetUnauthorized()
        {
            throw new UnauthorizedException("请先登录系统");
        }

        /// <summary>
        /// 禁止访问异常示例
        /// </summary>
        [HttpGet("forbidden")]
        public IActionResult GetForbidden()
        {
            throw new ForbiddenException("您没有权限执行此操作");
        }

        /// <summary>
        /// 服务器内部错误示例
        /// </summary>
        [HttpGet("server-error")]
        public IActionResult GetServerError()
        {
            throw new Exception("服务器内部错误示例");
        }

        /// <summary>
        /// 创建数据示例
        /// </summary>
        [HttpPost("create")]
        public ScmApiDataResponse<DemoData> Create([FromBody] CreateDemoRequest request)
        {
            if (string.IsNullOrEmpty(request.name))
            {
                throw new ValidationException("名称不能为空");
            }

            return new ScmApiDataResponse<DemoData>
            {
                success = true,
                code = 0,
                data = new DemoData
                {
                    id = new Random().Next(1, 1000),
                    name = request.name,
                    description = request.description
                }
            };
        }
    }

    /// <summary>
    /// 演示数据模型
    /// </summary>
    public class DemoData
    {
        public int id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
    }

    /// <summary>
    /// 创建演示请求
    /// </summary>
    public class CreateDemoRequest
    {
        public string name { get; set; }
        public string description { get; set; }
    }
}