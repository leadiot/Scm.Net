#requires -Version 5.1
#
# Scm.Net 部署脚本（Windows / SCM 服务）
#
# 功能：
#   1. 检测 .NET 11 运行时（Scm.Net 为 Web 应用，检测 ASP.NET Core Runtime，
#      它包含 .NET Runtime）
#   2. 未安装时询问用户，同意后使用官方 dotnet-install.ps1 安装
#   3. 生成并注册 Windows 服务 Scm.Net，设置自动启动并启动
#
# 用法（管理员 PowerShell，权限不足会自动提权）：
#   powershell -NoProfile -ExecutionPolicy Bypass -File .\install-scm-windows.ps1
#
# 可选环境变量：
#   APP_DIR  应用目录（需包含 Scm.Net.dll）。不设置时脚本会自动探测：
#            当前目录 -> 脚本旁的 Scm.Web/ -> 当前目录下的 Scm.Web/
#
# 说明：发布包里安装脚本与 Scm.Web/ 平级，因此不能假设当前目录就是应用目录；
#       脚本会自动定位，可在解压根目录直接运行。
#       服务以 LocalSystem 身份运行，崩溃后自动重启；服务名与 Program.cs 中
#       AddWindowsService 的 ServiceName（Scm.Net）一致。
#       其他平台：Linux 用 install-scm-linux.sh，macOS 用 install-scm-macos.sh。

$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'

function Write-Info { param([string]$Message) Write-Host "[信息] $Message" -ForegroundColor Green }
function Write-Warn { param([string]$Message) Write-Host "[警告] $Message" -ForegroundColor Yellow }

$ServiceName = 'Scm.Net'
$DotnetMajor = 11

# ---------- 管理员权限（不足则自动提权） ----------
$identity = [Security.Principal.WindowsIdentity]::GetCurrent()
$principal = New-Object Security.Principal.WindowsPrincipal($identity)
if (-not $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
    if (-not $PSCommandPath) {
        Write-Host '[错误] 无法自动提权，请以管理员身份打开 PowerShell 后重新运行本脚本' -ForegroundColor Red
        exit 1
    }
    Write-Info '需要管理员权限，正在请求提权...'
    Start-Process -FilePath 'powershell.exe' -Verb RunAs `
        -ArgumentList @('-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', ('"{0}"' -f $PSCommandPath)) `
        -WorkingDirectory (Get-Location).Path
    exit 0
}

try {
    # ---------- 定位应用目录 ----------
    # 发布包结构：<解压根>\Scm.Web\Scm.Net.dll，安装脚本与 Scm.Web\ 平级。
    # 按以下顺序探测第一个含 Scm.Net.dll 的目录：
    #   1) 显式 APP_DIR；2) 当前目录（兼容已 cd 进 Scm.Web 的用法）；
    #   3) 脚本所在目录\Scm.Web；4) 当前目录\Scm.Web。
    $scriptDir = if ($PSCommandPath) { Split-Path -Parent $PSCommandPath } else { (Get-Location).Path }
    if ($env:APP_DIR) {
        $candidates = @($env:APP_DIR)
    } else {
        $cwd = (Get-Location).Path
        $candidates = @($cwd, (Join-Path $scriptDir 'Scm.Web'),
                        (Join-Path $cwd 'Scm.Web'))
    }
    $AppDir = $null
    foreach ($candidate in $candidates) {
        if (Test-Path (Join-Path $candidate 'Scm.Net.dll')) { $AppDir = $candidate; break }
    }
    if (-not $AppDir) {
        throw "未找到 Scm.Net.dll：请进入 Scm.Web\ 目录后重试，或用环境变量 APP_DIR 显式指定应用目录"
    }
    $AppDir = [IO.Path]::GetFullPath($AppDir)
    Write-Info "应用目录：$AppDir"

    # ---------- 应用文件检查 ----------
    $dllPath = Join-Path $AppDir 'Scm.Net.dll'

    # ---------- dotnet / 运行时检测 ----------
    $dotnetExe = $null
    $cmd = Get-Command 'dotnet.exe' -CommandType Application -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($cmd) { $dotnetExe = $cmd.Source }
    if (-not $dotnetExe) {
        $candidate = Join-Path $env:ProgramFiles 'dotnet\dotnet.exe'
        if (Test-Path $candidate) { $dotnetExe = $candidate }
    }
    $installDir = if ($dotnetExe) { Split-Path -Parent $dotnetExe } else { Join-Path $env:ProgramFiles 'dotnet' }

    function Test-Runtime {
        param([string]$DotnetExe)
        if (-not $DotnetExe -or -not (Test-Path $DotnetExe)) { return $false }
        $runtimes = & $DotnetExe --list-runtimes 2>$null
        return [bool]($runtimes -match "^Microsoft\.AspNetCore\.App $DotnetMajor\.")
    }

    if (Test-Runtime -DotnetExe $dotnetExe) {
        Write-Info "已检测到 ASP.NET Core Runtime $DotnetMajor.0，无需安装"
    }
    else {
        Write-Warn "未检测到 .NET $DotnetMajor 运行时"
        $answer = Read-Host "是否现在安装 ASP.NET Core Runtime $DotnetMajor.0？[y/N]"
        if (("$answer").Trim() -notmatch '^(y|yes)$') {
            Write-Info '已选择不安装，退出。'
            exit 0
        }

        Write-Info "开始安装 ASP.NET Core Runtime $DotnetMajor.0（包含 .NET Runtime）..."
        $installer = Join-Path ([IO.Path]::GetTempPath()) ("dotnet-install-{0}.ps1" -f [guid]::NewGuid().ToString('N'))
        try {
            [Net.ServicePointManager]::SecurityProtocol = [Net.ServicePointManager]::SecurityProtocol -bor [Net.SecurityProtocolType]::Tls12
            Invoke-WebRequest -UseBasicParsing -Uri 'https://dot.net/v1/dotnet-install.ps1' -OutFile $installer
            & powershell.exe -NoProfile -ExecutionPolicy Bypass -File $installer -Channel "$DotnetMajor.0" -Runtime aspnetcore -InstallDir $installDir -NoPath
            if ($LASTEXITCODE -ne 0) { throw "安装脚本返回错误码 $LASTEXITCODE" }
        }
        finally {
            if (Test-Path $installer) { Remove-Item $installer -Force -ErrorAction SilentlyContinue }
        }

        $dotnetExe = Join-Path $installDir 'dotnet.exe'
        if (-not (Test-Runtime -DotnetExe $dotnetExe)) {
            throw "安装完成后仍未检测到 ASP.NET Core Runtime $DotnetMajor.0，请手动检查"
        }
        Write-Info "ASP.NET Core Runtime $DotnetMajor.0 安装完成"
    }

    # ---------- 注册并启动 Windows 服务 ----------
    Write-Info "注册系统服务 $ServiceName ..."

    $existing = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
    if ($existing) {
        if ($existing.Status -ne 'Stopped') {
            Stop-Service -Name $ServiceName -Force
        }
        $null = sc.exe delete $ServiceName
        for ($i = 0; $i -lt 20; $i++) {
            Start-Sleep -Milliseconds 500
            if (-not (Get-Service -Name $ServiceName -ErrorAction SilentlyContinue)) { break }
        }
        if (Get-Service -Name $ServiceName -ErrorAction SilentlyContinue) {
            throw "旧服务 $ServiceName 无法删除，请手动执行 sc.exe delete $ServiceName 后重试"
        }
    }

    $binPath = '"{0}" "{1}"' -f $dotnetExe, $dllPath
    New-Service -Name $ServiceName -BinaryPathName $binPath -DisplayName $ServiceName -StartupType Automatic | Out-Null
    $null = sc.exe description $ServiceName 'Scm.Net Web Application'
    $null = sc.exe failure $ServiceName 'reset=' 86400 'actions=' 'restart/5000/restart/5000/restart/5000'
    $null = sc.exe failureflag $ServiceName 1

    Start-Service -Name $ServiceName

    Start-Sleep -Seconds 2
    $service = Get-Service -Name $ServiceName
    if ($service.Status -eq 'Running') {
        Write-Info "服务 $ServiceName 已启动"
    }
    else {
        Write-Warn "服务未能保持运行，请查看 $AppDir\Logs 下的日志，或事件查看器（来源：$ServiceName）"
    }
    $service | Format-List Name, DisplayName, Status, StartType

    Write-Host ''
    Write-Info '完成。常用命令：'
    Write-Host "    Get-Service '$ServiceName'"
    Write-Host "    Restart-Service '$ServiceName'"
    Write-Host "    Stop-Service '$ServiceName'"
    Write-Host "    sc.exe query $ServiceName"
}
catch {
    Write-Host "[错误] $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}
