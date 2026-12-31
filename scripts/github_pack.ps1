<#
.SYNOPSIS
    Scm.Net 发布打包脚本（本地与 GitHub Actions 共用）。

.DESCRIPTION
    完成以下工作：
      1. 从 Scm.Net/ScmServerEnv.cs 读取版本号（MAJOR.MINOR.PATCH.BUILD）及发行日期/代号；
      2. 按指定发布形态执行 dotnet publish（默认自包含，另支持依赖框架与跨平台通用包）；
      3. 将运行时所需的 data/ 与 init/ 目录并入发布目录；
      4. 打成 zip：顶层为升级器约定的 Scm.Web/ 应用目录，同时把仓库根目录的
         readme.txt 与 release/Scm.Net/ 下的 install-scm-* 安装脚本放在与 Scm.Web 平级的位置；
      5. 生成 SHA256 校验文件与 ScmVerInfo 兼容的 version.json 版本清单。

    产物命名：<产品>-<版本>-<平台>-<架构>-<分发形式>.zip，例如
      Scm.Net-11.0.1.104-win-x64-self-contained.zip
      Scm.Net-11.0.1.104-osx-arm64-framework-dependent.zip
      Scm.Net-11.0.1.104-any-any-portable.zip
    平台取自 RID 首段（win / linux / osx），架构取自末段（x64 / arm64），
    跨平台通用包用 any-any；分发形式为 self-contained / framework-dependent / portable。
    .version.json 与 .zip.sha256 沿用同一前缀。

    注意：自动升级流程（UpgradeController）只把 Scm.Web/ 移动到安装目录，
    平级的 readme 与安装脚本仅供全新安装 / 手工部署使用，升级后不会出现在安装目录。
    安装脚本会自动探测 Scm.Web/，无需先进入应用目录。

    三种发布形态（互不重叠，按参数选择）：
      - 默认                      : self-contained，按 RID 发布，自带 .NET 运行时，目标机零依赖；
      - -FrameworkDependent       : 按 RID 发布，带原生 apphost 启动器但不含运行时，目标机需装 .NET 11；
      - -Portable                 : 跨平台通用包，不指定 RID、无 apphost，仅有 IL dll，
                                    装了 .NET 11 的 Win/Linux/macOS 都能用（与升级器
                                    `dotnet Scm.Net.dll` 启动方式契合），体积最小。

    版本号优先级：-Version 参数 > 源码常量。CI 中由 workflow 从 tag 解析后显式传入，
    以保证「tag 版本」与「包内版本」严格一致。

.PARAMETER Runtime
    目标运行时标识。CI 使用的四个 RID：
      win-x64     Windows x64
      linux-x64   Linux x64
      osx-x64     macOS Intel（10.15+）
      osx-arm64   macOS Apple Silicon（M1/M2/M3，11.0+）
    也可传其他合法 RID（此时按「首段=平台、末段=架构」推导命名）。默认 win-x64。
    macOS/Linux 包内 apphost 为无扩展名的原生可执行文件，打包时已写入 Unix 0755
    权限，解压后可直接 ./Scm.Net；随包附带的 install-scm-*.sh 同样带 0755。
    若习惯 dotnet Scm.Net.dll 启动，可用 portable 通用包。

.PARAMETER Configuration
    构建配置，默认 Release。

.PARAMETER Version
    四段版本号，如 11.0.1.101。不传则读取源码常量。

.PARAMETER OutputDir
    产物输出目录，默认 <repo>/artifacts。

.PARAMETER DownloadBaseUrl
    下载基础 URL。提供时为 version.json 生成完整下载地址，
    例如 https://github.com/leadiot/Scm.Net/releases/download/v11.0.1.101

.PARAMETER NoZip
    仅发布到目录，不打 zip（调试用）。输出目录为 payload（含 Scm.Web/ 与辅助文件）。

.PARAMETER FrameworkDependent
    发布为「依赖框架」包：指定 RID 并生成原生 apphost（Scm.Net.exe / Scm.Net），
    但不打包 .NET 运行时，目标机须安装 .NET 11 运行时。与 -Portable 互斥。

.PARAMETER Portable
    发布为「跨平台通用」包：不指定 RID、不生成 apphost（UseAppHost=false），
    仅含 IL dll，装了 .NET 11 运行时的任意平台均可运行。隐含依赖框架。

.EXAMPLE
    .\scripts\github_pack.ps1 -Runtime win-x64

.EXAMPLE
    .\scripts\github_pack.ps1 -Runtime win-x64 -FrameworkDependent

.EXAMPLE
    .\scripts\github_pack.ps1 -Runtime osx-arm64
    # Apple Silicon Mac 自包含包

.EXAMPLE
    .\scripts\github_pack.ps1 -Portable -Version 11.0.1.102 `
        -DownloadBaseUrl https://github.com/leadiot/Scm.Net/releases/download/v11.0.1.102
#>
[CmdletBinding()]
param(
    [string]$Runtime = 'win-x64',
    [string]$Configuration = 'Release',
    [string]$Version,
    [string]$OutputDir,
    [string]$DownloadBaseUrl,
    [switch]$NoZip,
    [switch]$FrameworkDependent,
    [switch]$Portable
)

$ErrorActionPreference = 'Stop'

# ---------------------------------------------------------------------------
# 工具函数
# ---------------------------------------------------------------------------
function Get-Const {
    param([string]$Text, [string]$Name, [switch]$AsString)
    if ($AsString) {
        $pattern = 'public\s+const\s+string\s+' + $Name + '\s*=\s*"([^"]*)"'
    } else {
        $pattern = 'public\s+const\s+int\s+' + $Name + '\s*=\s*(\d+)'
    }
    $m = [regex]::Match($Text, $pattern)
    if (-not $m.Success) { throw "无法从 ScmServerEnv.cs 读取常量 $Name" }
    return $m.Groups[1].Value
}

function Write-GithubOutput {
    param([hashtable]$Values)
    if (-not $env:GITHUB_OUTPUT) { return }
    foreach ($key in $Values.Keys) {
        "$key=$($Values[$key])" | Out-File -FilePath $env:GITHUB_OUTPUT -Append -Encoding utf8
    }
}

# ---------------------------------------------------------------------------
# 定位仓库根目录
# ---------------------------------------------------------------------------
$repoRoot = Split-Path -Parent $PSScriptRoot
$project = Join-Path $repoRoot 'Scm.Net/Scm.Net.csproj'
$envFile = Join-Path $repoRoot 'Scm.Net/ScmServerEnv.cs'
if (-not (Test-Path $project)) { throw "找不到项目文件：$project" }
if (-not (Test-Path $envFile)) { throw "找不到版本文件：$envFile" }

# ---------------------------------------------------------------------------
# 解析版本号
# ---------------------------------------------------------------------------
$source = Get-Content $envFile -Raw
$major = [int](Get-Const -Text $source -Name 'MAJOR')
$minor = [int](Get-Const -Text $source -Name 'MINOR')
$patch = [int](Get-Const -Text $source -Name 'PATCH')
$build = [int](Get-Const -Text $source -Name 'BUILD')
$verDate = Get-Const -Text $source -Name 'VER_DATE' -AsString
$verCode = Get-Const -Text $source -Name 'VER_CODE' -AsString

if (-not [string]::IsNullOrWhiteSpace($Version)) {
    if ($Version -notmatch '^\d+\.\d+\.\d+\.\d+$') {
        throw "版本号格式应为 MAJOR.MINOR.PATCH.BUILD（四段整数），收到：$Version"
    }
    $p = $Version.Split('.')
    $major = [int]$p[0]; $minor = [int]$p[1]; $patch = [int]$p[2]; $build = [int]$p[3]
}

$version = "$major.$minor.$patch.$build"

# ---------------------------------------------------------------------------
# 发布形态与产物命名
#   <产品>-<版本>-<平台>-<架构>-<分发形式>
# ---------------------------------------------------------------------------
if ($FrameworkDependent -and $Portable) {
    throw '-FrameworkDependent 与 -Portable 不能同时使用（-Portable 已隐含依赖框架）'
}
$isPortable = $Portable.IsPresent
$isSelfContained = -not ($FrameworkDependent.IsPresent -or $isPortable)

# 已知 RID -> (平台, 架构) 映射。这是产物命名契约，集中定义便于调整。
$ridMap = @{
    'win-x64'   = @('win',   'x64')
    'linux-x64' = @('linux', 'x64')
    'osx-x64'   = @('osx',   'x64')
    'osx-arm64' = @('osx',   'arm64')
}
$product = 'Scm.Net'

if ($isPortable) {
    $publishMode = 'portable'
    $safeRid = 'portable'
    $pkgId = 'portable'                       # 工作目录短标识
    $platform = 'any'
    $arch = 'any'
    $dist = 'portable'
} else {
    $publishMode = $(if ($isSelfContained) { 'self-contained' } else { 'framework-dependent' })
    $safeRid = $Runtime -replace '[^\w-]', '_'
    $pkgId = $safeRid + $(if ($isSelfContained) { '' } else { '-fdd' })
    if ($ridMap.ContainsKey($Runtime)) {
        $platform = $ridMap[$Runtime][0]
        $arch = $ridMap[$Runtime][1]
    } else {
        # 其他合法 RID（如 linux-musl-x64）：首段为平台、末段为架构
        $ridParts = $Runtime -split '-'
        $platform = $ridParts[0]
        $arch = $(if ($ridParts.Count -gt 1) { $ridParts[-1] } else { 'any' })
    }
    $dist = $publishMode
}

$pkgName = "$product-$version-$platform-$arch-$dist"

# ---------------------------------------------------------------------------
# 准备目录
#   payload 是 zip 的内容根（其自身不出现在 zip 内），Scm.Web 是其中的应用目录，
#   readme.txt（仓库根）与 install-scm-*（release/Scm.Net/）放在 payload 根，从而与 Scm.Web 平级。
# ---------------------------------------------------------------------------
if ([string]::IsNullOrWhiteSpace($OutputDir)) { $OutputDir = Join-Path $repoRoot 'artifacts' }
$OutputDir = [System.IO.Path]::GetFullPath($OutputDir)
New-Item -ItemType Directory -Path $OutputDir -Force | Out-Null

# 工作目录带上形态，避免本地连续打多种包时互相覆盖
$workDir = Join-Path $OutputDir ('.work-' + $pkgId)
$payload = Join-Path $workDir 'payload'
$staging = Join-Path $payload 'Scm.Web'          # 升级器约定的应用目录名
$publishDir = Join-Path $workDir 'publish'
if (Test-Path $workDir) { [System.IO.Directory]::Delete($workDir, $true) }
New-Item -ItemType Directory -Path $staging -Force | Out-Null

Write-Host "=== Scm.Net 打包 ==="
Write-Host "  产物名  : $pkgName"
Write-Host "  版本    : $version"
Write-Host "  形态    : $publishMode"
Write-Host "  平台架构: $platform / $arch"
Write-Host "  运行时  : $(if ($isPortable) { 'any（跨平台通用）' } else { $Runtime })"
Write-Host "  配置    : $Configuration"
Write-Host "  产物目录: $OutputDir"
Write-Host ""

# ---------------------------------------------------------------------------
# 发布
# ---------------------------------------------------------------------------
Write-Host "[1/5] dotnet publish ($publishMode) ..."
$publishArgs = @(
    'publish', $project,
    '-c', $Configuration,
    '-p:PublishSingleFile=false',
    '-p:EnableCompressionInSingleFile=false',
    '-o', $publishDir,
    '--nologo'
)
if ($isPortable) {
    # 不指定 RID、禁用 apphost：纯 IL 产物，任何 .NET 11 平台都能运行
    $publishArgs += '-p:UseAppHost=false'
} else {
    $publishArgs += @('-r', $Runtime)
    if ($isSelfContained) {
        $publishArgs += @('--self-contained', 'true')
    } else {
        # 指定 RID 生成原生 apphost，但不携带运行时
        $publishArgs += @('--self-contained', 'false')
    }
}
& dotnet @publishArgs
if ($LASTEXITCODE -ne 0) { throw "dotnet publish 失败，退出码 $LASTEXITCODE" }

# ---------------------------------------------------------------------------
# 并入运行时目录 data/ 与 init/
# ---------------------------------------------------------------------------
Write-Host "[2/5] 并入运行时目录 data/ 与 init/ ..."
$appDir = Join-Path $repoRoot 'Scm.Net'
foreach ($dirName in @('data', 'init')) {
    $src = Join-Path $appDir $dirName
    if (Test-Path $src) {
        $dst = Join-Path $staging $dirName
        # 排除运行时产生的数据库/日志，仅保留仓库内的初始数据与脚本
        Copy-Item -Path $src -Destination $dst -Recurse -Force
        # 用 .NET API 删除，避免管道式 Remove-Item 在无路径参数时的行为差异
        Get-ChildItem -Path $dst -Recurse -File |
            Where-Object { $_.Extension -in @('.db', '.db-wal', '.db-shm', '.log') -and $_.Name -ne 'uid-origin.db' } |
            ForEach-Object { [System.IO.File]::Delete($_.FullName) }
    }
}
# publish 产物（含 dll、appsettings.json、wwwroot 等）复制到 Scm.Web
Copy-Item -Path (Join-Path $publishDir '*') -Destination $staging -Recurse -Force

# 写入版本标记文件，便于部署后核对
$buildRuntime = $(if ($isPortable) { 'any' } else { $Runtime })
$buildInfo = @"
version=$version
runtime=$buildRuntime
publish_mode=$publishMode
platform=$platform
arch=$arch
pkg_name=$pkgName
ver_code=$verCode
ver_date=$verDate
built=$(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')
"@
Set-Content -Path (Join-Path $staging 'BUILD_INFO.txt') -Value $buildInfo -Encoding UTF8

# ---------------------------------------------------------------------------
# 附带部署说明与安装脚本（放在 payload 根，与 Scm.Web/ 平级）
# ---------------------------------------------------------------------------
Write-Host "[3/5] 附带 readme.txt 与 install-scm-* ..."
$extraFiles = @()
$rootReadme = Join-Path $repoRoot 'readme.txt'   # 面向部署用户的说明（非 Scm.Net/ 下的开发者说明）
if (Test-Path $rootReadme) {
    $extraFiles += $rootReadme
} else {
    # CI 的 checkout 只能拿到已提交的文件，未提交的 readme 会被静默漏掉，故显式告警
    Write-Warning "缺少 $rootReadme：本包不含部署说明。CI 环境请确认该文件已提交到仓库（git add readme.txt）。"
}
# 安装脚本随本地发布目录提交在 release/Scm.Net/；通配收集，日后新增平台脚本无需改脚本
$installDir = Join-Path $repoRoot 'release/Scm.Net'
$installScripts = @(Get-ChildItem -Path $installDir -Filter 'install-scm-*' -File |
    Select-Object -ExpandProperty FullName)
if ($installScripts.Count -eq 0) {
    Write-Warning "未找到 $installDir/install-scm-* 安装脚本：本包不含安装脚本。CI 环境请确认已提交到仓库（git add release/Scm.Net/install-scm-*）。"
}
$extraFiles += $installScripts
foreach ($extra in $extraFiles) {
    Copy-Item -Path $extra -Destination $payload -Force
    Write-Host "  + $(Split-Path -Leaf $extra)"
}

# ---------------------------------------------------------------------------
# 压缩与校验
# ---------------------------------------------------------------------------
$zipName = "$pkgName.zip"
$zipPath = Join-Path $OutputDir $zipName
$jsonName = "$pkgName.version.json"
$jsonPath = Join-Path $OutputDir $jsonName

if ($NoZip) {
    Write-Host "[4/5] 跳过压缩（-NoZip），目录：$payload"
    $zipPath = ''
    $hash = ''
    $size = 0
} else {
    Write-Host "[4/5] 压缩为 $zipName ..."
    if (Test-Path $zipPath) { [System.IO.File]::Delete($zipPath) }
    Add-Type -AssemblyName System.IO.Compression -ErrorAction SilentlyContinue
    Add-Type -AssemblyName System.IO.Compression.FileSystem -ErrorAction SilentlyContinue
    # payload 作为 zip 内容根（includeBaseDirectory=$false）：其内部子目录
    # Scm.Web/ 成为 zip 顶层应用目录，平级的 readme / 安装脚本也成为顶层文件。
    # 升级器 UpgradeController 中 MoveDirStep(temp/Scm.Web) 仍能正确定位。
    [System.IO.Compression.ZipFile]::CreateFromDirectory(
        $payload, $zipPath,
        [System.IO.Compression.CompressionLevel]::Optimal, $false)

    # 补写 Unix 0755 执行位（高 16 位存 Unix mode）。Windows 上创建 zip 不会
    # 写入权限位，解压后以下文件会是 0644，直接运行报 permission denied：
    #   - install-scm-*.sh：每个包都附带安装脚本
    #   - Scm.Web/Scm.Net  ：仅 osx/linux 的非 portable 包有原生 apphost
    # 注意 Windows PowerShell 5.1 用反斜杠作条目名，pwsh 7 用正斜杠，需两者兼容。
    $execNames = @('install-scm-linux.sh', 'install-scm-macos.sh')
    if (($Runtime -like 'osx-*' -or $Runtime -like 'linux-*') -and -not $isPortable) {
        $execNames += 'Scm.Web/Scm.Net'
    }
    $zip = [System.IO.Compression.ZipFile]::Open($zipPath, [System.IO.Compression.ZipArchiveMode]::Update)
    try {
        foreach ($name in $execNames) {
            $entry = $zip.GetEntry($name)
            if ($null -eq $entry) { $entry = $zip.GetEntry($name.Replace('/', '\')) }
            if ($null -ne $entry) {
                $entry.ExternalAttributes = [int](0x81ED0000)   # 0100755 << 16
            }
        }
    } finally { $zip.Dispose() }

    $hash = (Get-FileHash -Path $zipPath -Algorithm SHA256).Hash.ToLowerInvariant()
    $size = (Get-Item $zipPath).Length
    # 附带 .sha256 文件，方便用户校验
    Set-Content -Path ($zipPath + '.sha256') -Value "$hash  $zipName" -Encoding ASCII
}

# ---------------------------------------------------------------------------
# 生成版本清单（ScmVerInfo 兼容）
# ---------------------------------------------------------------------------
Write-Host "[5/5] 生成版本清单 $jsonName ..."
$downloadUrl = ''
if (-not [string]::IsNullOrWhiteSpace($DownloadBaseUrl)) {
    $base = $DownloadBaseUrl.TrimEnd('/')
    $downloadUrl = "$base/$zipName"
}
$remarkId = "$platform-$arch-$dist"
$verInfo = [ordered]@{
    major    = $major
    minor    = $minor
    patch    = $patch
    build    = $build
    ver_info = $version
    ver_code = $verCode
    ver_date = $verDate
    url      = $downloadUrl
    size     = [int]$size
    hash     = $hash
    phase    = 0
    forced   = $false
    current  = $true
    remark   = "Scm.Net $version ($remarkId)"
}
$verInfo | ConvertTo-Json -Depth 4 | Set-Content -Path $jsonPath -Encoding UTF8

# 清理中间目录；-NoZip 是调试模式，保留 payload 供人工检查
if (-not $NoZip -and (Test-Path $workDir)) { [System.IO.Directory]::Delete($workDir, $true) }

Write-Host ""
Write-Host "=== 打包完成 ==="
Write-Host "  产物名  : $pkgName"
Write-Host "  版本    : $version"
Write-Host "  形态    : $publishMode"
if ($zipPath) { Write-Host "  压缩包  : $zipPath" }
Write-Host "  版本清单: $jsonPath"
Write-Host "  SHA256  : $hash"
Write-Host ""

Write-GithubOutput @{
    version      = $version
    rid          = $safeRid
    pkg_id       = $pkgId
    pkg_name     = $pkgName
    platform     = $platform
    arch         = $arch
    publish_mode = $publishMode
    zip_name     = $zipName
    json_name    = $jsonName
    sha256       = $hash
    size         = $size
}
