using Com.Scm.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace Com.Scm.Controllers
{
    [AllowAnonymous]
    [ApiExplorerSettings(GroupName = "scm")]
    public class ServerController : ApiController
    {
        private ISqlSugarClient _SqlClient;

        public ServerController(ISqlSugarClient sqlClient)
        {
            _SqlClient = sqlClient;
        }


        [HttpGet("info")]
        public IdentityResult GetInfo()
        {
            var dao = ServerUtils.GetServerDao(_SqlClient);

            var result = new IdentityResult
            {
                server_id = dao.server_id,
                name = ScmServerEnv.APP_CODE,
                version = ScmServerEnv.VER_FULL,
                protocol = 1
            };

            return result;
        }
    }

    /// <summary>
    /// 服务端身份标识（免鉴权，供局域网扫描发现与客户端切换校验）。
    /// 只含标识类信息，不含令牌、路径或用户数据。
    /// </summary>
    public class IdentityResult
    {
        /// <summary>
        /// 服务端稳定标识（UUID），重启后不变。
        /// </summary>
        public string server_id { get; set; }

        /// <summary>
        /// 应用名称，供扫描列表展示。
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 服务端版本，供展示。
        /// </summary>
        public string version { get; set; }

        /// <summary>
        /// 身份协议版本，客户端按 >= 1 接受。
        /// </summary>
        public int protocol { get; set; }
    }
}
