<#
.SYNOPSIS
    Scm.Net 发布打包脚本（本地与 GitHub Actions 共用）。

.DESCRIPTION
    完成以下工作：
      1. 从 Scm.Net/ScmServerEnv.cs 读取版本号（MAJOR.MINOR.PATCH.BUILD）及发行日期/代号；
      2. 按指定 RID 执行自包含（self-contained）发布，目标机无需安装 .NET 运行时；
      3. 将运行时所需的 data/ 与 init/ 目录并入发布目录；
      4. 按升级器约定的 Scm.Web/ 目录结构打成 zip（解压后UpgradeController 会把 Scm.Web 移动到安装目录）；
      5. 生成 SHA256 校验文件与 ScmVerInfo 兼容的 version.json 版本清单。

    版本号优先级：-Version 参数 > 源码常量。CI 中由 workflow 从 tag 解析后显式传入，
    以保证「tag 版本」与「包内版本」严格一致。

.PARAMETER Runtime
    目标运行时标识，支持 win-x64 / linux-x64（可传其他合法 RID）。默认 win-x64。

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
    仅发布到目录，不打 zip（调试用）。

.EXAMPLE
    .\scripts\pack.ps1 -Runtime win-x64

.EXAMPLE
    .\scripts\pack.ps1 -Runtime linux-x64 -Version 11.0.1.102 `
        -DownloadBaseUrl https://github.com/leadiot/Scm.Net/releases/download/v11.0.1.102
#>
[CmdletBinding()]
param(
    [string]$Runtime = 'win-x64',
    [string]$Configuration = 'Release',
    [string]$Version,
    [string]$OutputDir,
    [string]$DownloadBaseUrl,
    [switch]$NoZip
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
# 准备目录
# ---------------------------------------------------------------------------
if ([string]::IsNullOrWhiteSpace($OutputDir)) { $OutputDir = Join-Path $repoRoot 'artifacts' }
$OutputDir = [System.IO.Path]::GetFullPath($OutputDir)
New-Item -ItemType Directory -Path $OutputDir -Force | Out-Null

$safeRid = $Runtime -replace '[^\w-]', '_'
$workDir = Join-Path $OutputDir ('.work-' + $safeRid)
$staging = Join-Path $workDir 'Scm.Web'          # 升级器约定的顶层目录名
$publishDir = Join-Path $workDir 'publish'
if (Test-Path $workDir) { [System.IO.Directory]::Delete($workDir, $true) }
New-Item -ItemType Directory -Path $staging -Force | Out-Null

Write-Host "=== Scm.Net 打包 ==="
Write-Host "  版本    : $version"
Write-Host "  运行时  : $Runtime (self-contained)"
Write-Host "  配置    : $Configuration"
Write-Host "  产物目录: $OutputDir"
Write-Host ""

# ---------------------------------------------------------------------------
# 发布
# ---------------------------------------------------------------------------
Write-Host "[1/4] dotnet publish ..."
$publishArgs = @(
    'publish', $project,
    '-c', $Configuration,
    '-r', $Runtime,
    '--self-contained', 'true',
    '-p:PublishSingleFile=false',
    '-p:EnableCompressionInSingleFile=false',
    '-o', $publishDir,
    '--nologo'
)
& dotnet @publishArgs
if ($LASTEXITCODE -ne 0) { throw "dotnet publish 失败，退出码 $LASTEXITCODE" }

# ---------------------------------------------------------------------------
# 并入运行时目录 data/ 与 init/
# ---------------------------------------------------------------------------
Write-Host "[2/4] 并入运行时目录 data/ 与 init/ ..."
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
$buildInfo = @"
version=$version
runtime=$Runtime
ver_code=$verCode
ver_date=$verDate
built=$(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')
"@
Set-Content -Path (Join-Path $staging 'BUILD_INFO.txt') -Value $buildInfo -Encoding UTF8

# ---------------------------------------------------------------------------
# 压缩与校验
# ---------------------------------------------------------------------------
$zipName = "Scm.Net-$version-$safeRid.zip"
$zipPath = Join-Path $OutputDir $zipName
$jsonName = "Scm.Net-$version-$safeRid.version.json"
$jsonPath = Join-Path $OutputDir $jsonName

if ($NoZip) {
    Write-Host "[3/4] 跳过压缩（-NoZip），目录：$staging"
    $zipPath = ''
    $hash = ''
    $size = 0
} else {
    Write-Host "[3/4] 压缩为 $zipName ..."
    if (Test-Path $zipPath) { [System.IO.File]::Delete($zipPath) }
    Add-Type -AssemblyName System.IO.Compression.FileSystem -ErrorAction SilentlyContinue
    # includeBaseDirectory=$true：让 zip 顶层为 Scm.Web/，与升级器
    # UpgradeController 中 MoveDirStep(temp/Scm.Web) 的约定保持一致
    [System.IO.Compression.ZipFile]::CreateFromDirectory(
        $staging, $zipPath,
        [System.IO.Compression.CompressionLevel]::Optimal, $true)

    $hash = (Get-FileHash -Path $zipPath -Algorithm SHA256).Hash.ToLowerInvariant()
    $size = (Get-Item $zipPath).Length
    # 附带 .sha256 文件，方便用户校验
    Set-Content -Path ($zipPath + '.sha256') -Value "$hash  $zipName" -Encoding ASCII
}

# ---------------------------------------------------------------------------
# 生成版本清单（ScmVerInfo 兼容）
# ---------------------------------------------------------------------------
Write-Host "[4/4] 生成版本清单 $jsonName ..."
$downloadUrl = ''
if (-not [string]::IsNullOrWhiteSpace($DownloadBaseUrl)) {
    $base = $DownloadBaseUrl.TrimEnd('/')
    $downloadUrl = "$base/$zipName"
}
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
    remark   = "Scm.Net $version ($Runtime)"
}
$verInfo | ConvertTo-Json -Depth 4 | Set-Content -Path $jsonPath -Encoding UTF8

# 清理中间目录
if (Test-Path $workDir) { [System.IO.Directory]::Delete($workDir, $true) }

Write-Host ""
Write-Host "=== 打包完成 ==="
Write-Host "  版本    : $version"
if ($zipPath) { Write-Host "  压缩包  : $zipPath" }
Write-Host "  版本清单: $jsonPath"
Write-Host "  SHA256  : $hash"
Write-Host ""

Write-GithubOutput @{
    version   = $version
    rid       = $safeRid
    zip_name  = $zipName
    json_name = $jsonName
    sha256    = $hash
    size      = $size
}
