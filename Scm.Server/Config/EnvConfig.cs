using Com.Scm.Utils;

namespace Com.Scm.Config
{
    public partial class EnvConfig
    {
        public const string NAME = "Env";

        /// <summary>
        /// 应用跟目录，通常是应用程序的根目录，包含应用程序的所有文件和子目录。
        /// </summary>
        public string RootDir { get; private set; }

        /// <summary>
        /// 初始化数据目录，用于数据初始化及数据升级
        /// </summary>
        public string InitDir { get; private set; }

        /// <summary>
        /// 数据目录物理路径，可以是相对或绝对路径。
        /// </summary>
        public string DataDir { get; set; }
        /// <summary>
        /// 数据目录映射路径
        /// </summary>
        public string DataUri { get; set; }

        /// <summary>
        /// 日志目录，相对于dataDir
        /// </summary>
        public string Logs { get; set; }

        /// <summary>
        /// 临时目录，相对于dataDir
        /// </summary>
        public string Temp { get; set; }
        /// <summary>
        /// 上传目录，相对于dataDir
        /// </summary>
        public string Upload { get; set; }
        /// <summary>
        /// 图像目录，相对于dataDir
        /// </summary>
        public string Images { get; set; }
        /// <summary>
        /// 头像目录，相对于dataDir
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        /// 字体目录，相对于dataDir
        /// </summary>
        public string Fonts { get; set; }
        /// <summary>
        /// 默认字体
        /// </summary>
        public string DefaultFont { get; set; }

        /// <summary>
        /// 语言资源路径
        /// </summary>
        public string ResourcesPath { get; set; }
        /// <summary>
        /// 默认语言
        /// </summary>
        public string DefaultCulture { get; set; }
        /// <summary>
        /// 支持语言
        /// </summary>
        public string[] SupportedCultures { get; set; }

        /// <summary>
        /// 默认密码模式，支持Fixed，Random等
        /// </summary>
        public string DefaultPassMode { get; set; }
        /// <summary>
        /// 默认密码
        /// </summary>
        public string DefaultPassWord { get; set; }

        /// <summary>
        /// 检测更新路径
        /// </summary>
        public string CheckUpgradeUrl { get; set; }

        /// <summary>
        /// 升级程序路径
        /// </summary>
        public string UpgradeFilePath { get; set; }
        /// <summary>
        /// 升级配置路径
        /// </summary>
        public string UpgradeJsonPath { get; set; }

        public virtual void Prepare(string rootDir)
        {
            RootDir = rootDir;

            InitDir = Path.Combine(RootDir, "init");

            if (string.IsNullOrEmpty(DataUri))
            {
                DataUri = "/data";
            }

            #region Data目录处理
            var path = DataDir;
            if (string.IsNullOrWhiteSpace(path))
            {
                path = "data";
            }
            path = ScmUtils.ToMachinePath(path);
            if (!Path.IsPathRooted(path))
            {
                path = Path.Combine(RootDir, path);
            }
            if (!Directory.Exists(path))
            {
                var baseDir = Path.Combine(RootDir, "data");
                FileUtils.CopyDir(baseDir, path);
            }
            if (path.EndsWith(ScmEnv.DirSeparator))
            {
                path = path.Substring(0, path.Length - 1);
            }
            DataDir = path;
            #endregion

            Upload = GetPath(DataDir, Upload, "upload");

            Images = GetPath(DataDir, Images, "images");

            Avatar = GetPath(DataDir, Avatar, "avatar");

            Logs = GetPath(DataDir, Logs, "logs");

            Temp = GetPath(DataDir, Temp, "temp");

            Fonts = GetPath(DataDir, Fonts, "fonts");

            ResourcesPath = "Resources";

            if (DefaultPassMode != "Random")
            {
                DefaultPassMode = "Fixed";
                if (string.IsNullOrWhiteSpace(DefaultPassWord))
                {
                    DefaultPassWord = ScmEnv.DEFAULT_PASS;
                }
            }
        }

        private string GetPath(string root, string path, string def)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                path = def;
            }
            path = ScmUtils.ToMachinePath(path);
            if (!Path.IsPathRooted(path))
            {
                path = Path.Combine(root, path);
            }
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            return path;
        }

        #region 系统相关
        /// <summary>
        /// 应用根目录（和应用程序相关）
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public string GetRootPath(string path)
        {
            return Combine(RootDir, path);
        }

        /// <summary>
        /// 数据目录（和升级相关）
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public string GetInitPath(string path)
        {
            return Combine(InitDir, path);
        }

        /// <summary>
        /// 数据目录（和用户相关）
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public string GetDataPath(string path)
        {
            return Combine(DataDir, path);
        }

        public string GetTempPath(string path)
        {
            return Combine(Temp, path);
        }

        public string GetLogsPath(string path)
        {
            return Combine(Logs, path);
        }

        public string GetUploadPath(string path)
        {
            return Combine(Upload, path);
        }

        public string GetImagesPath(string path)
        {
            return Combine(Images, path);
        }

        public string GetAvatarPath(string path)
        {
            return Combine(Avatar, path);
        }

        private string Combine(string basePath, string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return basePath;
            }

            path = ScmUtils.ToMachinePath(path);
            if (path[0] == ScmEnv.DirSeparator)
            {
                path = path.Substring(1);
            }

            if (Path.IsPathRooted(path))
            {
                return path;
            }
            return Path.Combine(basePath, path);
        }
        #endregion

        public string ToUri(string path)
        {
            return ScmUtils.ToWebPath(path.Replace(DataDir, DataUri));
        }

        #region 文件相关
        /// <summary>
        /// 保存文件到用户指定路径
        /// </summary>
        /// <param name="path"></param>
        /// <param name="name"></param>
        /// <param name="content"></param>
        public void SaveFile(string path, string name, string content)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            // 先写临时文件
            var tmpFile = Path.Combine(path, Guid.NewGuid().ToString() + ".tmp");
            using (var writer = new StreamWriter(tmpFile))
            {
                writer.Write(content);
            }

            // 再更名文件
            var file = Path.Combine(path, name);
            File.Move(tmpFile, file, true);
        }

        /// <summary>
        /// 保存文件到Data目录下的路径
        /// </summary>
        /// <param name="path">相对于Data的路径</param>
        /// <param name="name"></param>
        /// <param name="content"></param>
        public void SaveDataFile(string path, string name, string content)
        {
            SaveFile(GetDataPath(path), name, content);
        }

        /// <summary>
        /// 保存文件到用户指定路径
        /// </summary>
        /// <param name="path">相对于Data目录的路径</param>
        /// <param name="name">文件名称</param>
        /// <param name="content">文件内容</param>
        /// <returns></returns>
        public async Task SaveFileAsync(string path, string name, string content)
        {
            var tmp = GetDataPath(path);
            if (!Directory.Exists(tmp))
            {
                Directory.CreateDirectory(tmp);
            }

            // 先写临时文件
            var tmpFile = Path.Combine(path, Guid.NewGuid().ToString() + ".tmp");
            using (var writer = new StreamWriter(tmpFile))
            {
                await writer.WriteAsync(content);
            }

            // 再更名文件
            var file = Path.Combine(path, name);
            File.Move(tmpFile, file, true);
        }

        /// <summary>
        /// 保存文件到Data目录下的路径
        /// </summary>
        /// <param name="path">相对于Data目录的路径</param>
        /// <param name="name">文件名称</param>
        /// <param name="content">文件内容</param>
        /// <returns></returns>
        public async Task SaveDataFileAsync(string path, string name, string content)
        {
            await SaveFileAsync(GetDataPath(path), name, content);
        }

        /// <summary>
        /// 读取绝对路径下的文件
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public string ReadFile(string path, string name)
        {
            var file = Path.Combine(path, name);
            if (!File.Exists(file))
            {
                return null;
            }

            using (var reader = new StreamReader(file))
            {
                return reader.ReadToEnd();
            }
        }

        /// <summary>
        /// 读取Data目录下文件
        /// </summary>
        /// <param name="path">相对于Data目录的路径</param>
        /// <param name="name"></param>
        /// <returns></returns>
        public string ReadDataFile(string path, string name)
        {
            return ReadFile(GetDataPath(path), name);
        }

        /// <summary>
        /// 读取绝对路径下的文件
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public async Task<string> ReadFileAsync(string path, string name)
        {
            var file = Path.Combine(path, name);
            if (!File.Exists(file))
            {
                return null;
            }

            using (var reader = new StreamReader(file))
            {
                return await reader.ReadToEndAsync();
            }
        }

        /// <summary>
        /// 读取Data目录下的文件
        /// </summary>
        /// <param name="path">相对于Data目录的路径</param>
        /// <param name="name">文件名</param>
        /// <returns></returns>
        public async Task<string> ReadDataFileAsync(string path, string name)
        {
            return await ReadFileAsync(GetDataPath(path), name);
        }
        #endregion

        public string GetPassword()
        {
            if (DefaultPassMode == "Random")
            {
                return TextUtils.RandomString(6);
            }
            if (DefaultPassMode == "Fixed")
            {
                return DefaultPassWord;
            }
            return null;
        }
    }
}
