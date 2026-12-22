using Com.Scm.Config;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Com.Scm.Controllers
{
    [AllowAnonymous]
    [ApiExplorerSettings(GroupName = "scm")]
    public class AboutController : ApiController
    {
        private EnvConfig _EnvConfig;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="envConfig"></param>
        public AboutController(EnvConfig envConfig)
        {
            _EnvConfig = envConfig;
        }

        /// <summary>
        /// 获取其它信息
        /// </summary>
        /// <param name="code"></param>
        /// <param name="section"></param>
        /// <returns></returns>
        [HttpGet("info")]
        public async Task<string> GetAsync(string section, string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                code = ScmServerEnv.APP_CODE;
            }
            if (string.IsNullOrEmpty(section))
            {
                section = "index";
            }

            var name = section + ".txt";
            var path = _EnvConfig.GetDataPath($"about/{code}");
            var file = Path.Combine(path, name);
            if (!System.IO.File.Exists(file))
            {
                path = _EnvConfig.GetDataPath($"about");
                file = Path.Combine(path, name);
                if (!System.IO.File.Exists(file))
                {
                    name = "default.txt";
                }
            }

            return await _EnvConfig.ReadFileAsync(path, name);
        }
    }
}
