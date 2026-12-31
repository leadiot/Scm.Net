【说明】
1、有关软件的介绍及部署文档，请访问：https://gitee.com/leadiot/Scm.Net或https://github.com/leadiot/Scm.Net。
2、本压缩包为服务端应用；部署运行并登录系统后，可在「下载中心」菜单下载各平台客户端。
3、默认登录方式：
     用户：admin
     口令：123456
     端口：9999（生产环境）
4、基于 .NET 11。除「自包含包」外，目标机需要 ASP.NET Core Runtime 11。

【压缩包内容】
  Scm.Web/                    应用本体：Scm.Net.dll、appsettings.json、data/、init/
  readme.txt                  本说明
  install-scm-linux.sh        Linux（systemd）注册系统服务
  install-scm-macos.sh        macOS（launchd）注册系统服务
  install-scm-windows.ps1     Windows 注册系统服务
  注意：data/ 与 init/ 必须与 Scm.Net.dll 保持在同一目录，不要单独拷贝 dll。

【选择哪个发布包】
  文件名：Scm.Net-<版本>-<平台>-<架构>-<分发形式>.zip
    平台-架构：win-x64 / linux-x64 / osx-x64（Intel Mac）/ osx-arm64（Apple Silicon）
    分发形式：
      -self-contained        自带 .NET 11 运行时，目标机零依赖；体积最大（约 65~71MB）
      -framework-dependent   不含运行时，需装 ASP.NET Core Runtime 11；带原生启动器
      -any-any-portable      跨平台通用，纯 IL dll，需装 ASP.NET Core Runtime 11；
                             Win/Linux/macOS 均可，统一用 dotnet Scm.Net.dll 启动

【快速启动（不注册系统服务）】
  1、解压并进入应用目录：
       unzip Scm.Net-<版本>-<平台>-<架构>-<分发形式>.zip -d ./scm
       cd ./scm/Scm.Web
  2、启动（按包形态三选一）：
       Windows        双击 Scm.Net.exe        或  dotnet Scm.Net.dll
       Linux / macOS  ./Scm.Net              或  dotnet Scm.Net.dll
       portable       只能用 dotnet Scm.Net.dll
  3、浏览器访问 http://<服务器IP>:9999
  首次启动会自动初始化 data/scm.db；请放行防火墙 9999 端口。
  Linux/macOS 若提示 Permission denied：chmod +x Scm.Net

【安装为系统服务（推荐用于生产环境）】
  三个脚本把应用注册为「开机自启 + 崩溃自动重启」的系统服务，统一以
  dotnet Scm.Net.dll 方式启动，并设 ASPNETCORE_ENVIRONMENT=Production。

  ■ 共同前置条件
    1、需要管理员 / root 权限（Windows 脚本会自动弹 UAC 提权）。
    2、需要 ASP.NET Core Runtime 11：脚本检测不到时会询问是否联网自动安装
       （使用微软官方 dotnet-install 脚本）。
       注意：脚本一律用 dotnet 启动，因此即使下载的是「自包含包」也会做这项检查。
       若不想安装运行时，请改用上面的「快速启动」直接运行 ./Scm.Net / Scm.Net.exe。
    3、三个安装脚本与 Scm.Web/ 平级，脚本会自动定位应用目录，无需先 cd 进去：
       优先使用显式 APP_DIR；否则依次探测「当前目录 / 脚本旁的 Scm.Web/
       / 当前目录下的 Scm.Web/」，取第一个含 Scm.Net.dll 的目录。
       因此可在解压根目录直接执行：
         sudo ./install-scm-linux.sh
       也可以显式指定应用目录（推荐写绝对路径）：
         sudo APP_DIR=/opt/scm/Scm.Web ./install-scm-linux.sh
    4、请先把 Scm.Web 放到最终安装位置再注册服务。系统自动升级是「原地替换
       Scm.Web 内的文件」，只要目录路径不变，服务就不会失效。

  ■ Linux（systemd）
       在解压根目录（install-scm-linux.sh 所在目录）直接执行：
       sudo ./install-scm-linux.sh
     服务名：scm      配置文件：/etc/systemd/system/scm.service      运行身份：root
     适用：带 systemd 的物理机 / 虚拟机；容器、WSL 环境不支持（脚本会报错退出）。
     常用命令：
       systemctl status scm
       systemctl restart scm
       systemctl stop scm
       journalctl -u scm -f          # 实时日志
     卸载：
       sudo systemctl disable --now scm
       sudo rm /etc/systemd/system/scm.service
       sudo systemctl daemon-reload
     脚本会自动建立 /usr/bin/dotnet 软链接，避免 "dotnet: command not found"。

  ■ macOS（launchd）
       在解压根目录（install-scm-macos.sh 所在目录）直接执行：
       sudo ./install-scm-macos.sh
     服务标识：com.scm      配置文件：/Library/LaunchDaemons/com.scm.plist
     日志：<应用目录>/logs/scm.out.log 与 scm.err.log（脚本自动创建 logs 目录）
     常用命令：
       sudo launchctl print system/com.scm           # 查看状态
       sudo launchctl kickstart -k system/com.scm    # 重启
       sudo launchctl bootout system/com.scm         # 停止并卸载
       tail -f ./logs/scm.err.log
     从浏览器下载的脚本若被 Gatekeeper 拦截，先执行：
       xattr -d com.apple.quarantine ./install-scm-macos.sh
     卸载（bootout 后删除 plist）：
       sudo launchctl bootout system/com.scm
       sudo rm /Library/LaunchDaemons/com.scm.plist

  ■ Windows（服务）
     在解压根目录打开 PowerShell 直接执行（普通权限运行会自动 UAC 提权）：
       powershell -NoProfile -ExecutionPolicy Bypass -File .\install-scm-windows.ps1
     或先显式指定应用目录再执行：
       $env:APP_DIR = 'C:\scm\Scm.Web'
       powershell -NoProfile -ExecutionPolicy Bypass -File .\install-scm-windows.ps1
     服务名：Scm.Net      启动类型：自动      运行身份：LocalSystem
     常用命令：
       Get-Service Scm.Net
       Restart-Service Scm.Net
       Stop-Service Scm.Net
       sc.exe query Scm.Net
     日志：<应用目录>\Logs 或「事件查看器 → Windows 日志 → 应用程序」
     卸载：
       Stop-Service Scm.Net
       sc.exe delete Scm.Net

  ■ 重复安装与升级
     - 脚本可重复执行：Linux / macOS 覆盖服务配置，Windows 先删除同名旧服务再重建。
     - 系统内「下载中心」触发的自动升级只替换 Scm.Web 内的文件，不改动服务注册；
       升级后若服务未自动恢复，执行对应平台的 restart / kickstart 命令即可。
     - 升级器会自动把 data/ 与 appsettings.json 备份到 backup/ 目录，建议另行手工备份。

【常见问题】
  1、访问不到 9999 端口：确认 appsettings.json 的端口配置、防火墙放行，
     以及服务是否处于 running 状态（见各平台的 status / print 命令）。
  2、服务起不来：先看日志（journalctl / logs/*.log / 事件查看器），并确认应用
     目录内存在 Scm.Net.dll、appsettings.json、data/、init/。
  3、Linux 提示 "dotnet: command not found"：安装脚本已自动创建 /usr/bin/dotnet
     软链接；如仍缺失，可手工建立：
       sudo ln -s <dotnet 实际路径> /usr/bin/dotnet
  4、macOS 运行 ./Scm.Net 报权限错误或被拦截：
       chmod +x Scm.Net
       xattr -d com.apple.quarantine Scm.Net
     也可改用 dotnet Scm.Net.dll 启动，绕开原生启动器的系统校验。
  5、Windows 执行 .\install-scm-windows.ps1 报「未对文件进行数字签名 / 无法加载
     文件 / UnauthorizedAccess」：这是 PowerShell 执行策略拦截了从网络下载且未
     签名的脚本，不是脚本错误（常见有效策略为 RemoteSigned）。任选一种处理：
       a) 临时放行启动（推荐，不改系统设置）：
            powershell -NoProfile -ExecutionPolicy Bypass -File .\install-scm-windows.ps1
       b) 解除脚本的「来自网络」标记，之后即可直接运行：
            Unblock-File .\install-scm-windows.ps1
      也可先对 zip 执行 Unblock-File 再解压，避免包内文件都带上该标记。
