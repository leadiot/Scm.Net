<#
.SYNOPSIS
    Scm.Net 本地发布脚本：更新版本号、发布程序并生成 ZIP。

.DESCRIPTION
    执行流程：
      1. 更新 Scm.Net/ScmServerEnv.cs 中的 VER_DATE、VER_CODE、BUILD、PATCH；
      2. 提交版本文件到 Git，并创建 v{MAJOR.MINOR.PATCH} 格式的附注 TAG；
      3. 执行 dotnet publish，输出到 release/Scm.Net/Scm.Web/；
      4. dotnet publish 成功后，将 release/Scm.Web/ 下的静态资源（data/init/Upgrade/wwwroot）
         复制到 release/Scm.Net/Scm.Web/；
      5. 删除 .pdb、.xml、.mdb 等调试/文档文件及 appsettings.Development.json；
      6. 复制 Scm.Net/init/sql 初始化脚本到 release/Scm.Net/Scm.Web/init/sql/；
      7. 将 release/Scm.Net 目录打包为 Scm.Web_{MAJOR.MINOR.PATCH}.zip，
         压缩包顶层为 Scm.Net/，其下为 Scm.Web/、安装脚本与 readme.txt。

    VER_CODE 使用“当前日期 + 递增后的 BUILD”，BUILD 固定保留四位数字。
    例如 BUILD=152 时 VER_CODE=202612240152。

.PARAMETER Configuration
    构建配置，默认 Release。

.PARAMETER ScmInitSqlDir
    Scm.Net 的 init/sql 目录。默认：<仓库根目录>\Scm.Net\init\sql。

.EXAMPLE
    .\scripts\release.ps1

.EXAMPLE
    .\scripts\release.ps1 -Configuration Debug
#>
[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release',

    [string]$ScmInitSqlDir
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

function Get-Const {
    param(
        [string]$Text,
        [string]$Name,
        [switch]$AsString
    )

    if ($AsString) {
        $pattern = 'public\s+const\s+string\s+' + $Name + '\s*=\s*"([^"]*)"'
    }
    else {
        $pattern = 'public\s+const\s+int\s+' + $Name + '\s*=\s*(\d+)'
    }

    $match = [regex]::Match($Text, $pattern)
    if (-not $match.Success) {
        throw "无法从 ScmServerEnv.cs 读取常量 $Name"
    }

    return $match.Groups[1].Value
}

function Set-Const {
    param(
        [string]$Text,
        [string]$Name,
        [string]$Value,
        [switch]$AsString
    )

    if ($AsString) {
        $pattern = 'public\s+const\s+string\s+' + $Name + '\s*=\s*"[^"]*"'
        $replacement = "public const string $Name = `"$Value`""
    }
    else {
        $pattern = 'public\s+const\s+int\s+' + $Name + '\s*=\s*\d+'
        $replacement = "public const int $Name = $Value"
    }

    return [regex]::Replace($Text, $pattern, $replacement)
}

function New-ReleaseZip {
    param(
        [string]$SourceRoot,
        [string]$DestinationPath
    )

    # 直接压缩目录本身，使压缩包顶层为 Scm.Net/，其下包含 Scm.Web/、安装脚本与 readme.txt。
    if (@(Get-ChildItem -LiteralPath $SourceRoot -Force).Count -eq 0) {
        throw "发布目录为空，无法打包：$SourceRoot"
    }

    Compress-Archive -LiteralPath $SourceRoot -DestinationPath $DestinationPath -CompressionLevel Optimal -Force
}

function Invoke-Git {
    param(
        [string]$RepoRoot,
        [string[]]$Arguments
    )

    & git -C $RepoRoot @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "git $($Arguments -join ' ') 执行失败，退出码 $LASTEXITCODE"
    }
}

# 定位仓库根目录（脚本位于 scripts/ 下）。
$repoRoot = Split-Path -Parent $PSScriptRoot
$project = Join-Path $repoRoot 'Scm.Net/Scm.Net.csproj'
$envFile = Join-Path $repoRoot 'Scm.Net/ScmServerEnv.cs'
$releaseDir = Join-Path $repoRoot 'release'
# 打包内容根：Scm.Web/ 应用目录与平级的安装脚本、readme.txt
$payloadDir = Join-Path $releaseDir 'Scm.Net'
# dotnet publish 输出目录（最终应用目录）
$publishDir = Join-Path $payloadDir 'Scm.Web'
# 静态资源目录：data/init/Upgrade/wwwroot，publish 成功后并入 $publishDir
$staticDir = Join-Path $releaseDir 'Scm.Web'
$sqlTargetDir = Join-Path $publishDir 'init/sql'
if ([string]::IsNullOrWhiteSpace($ScmInitSqlDir)) {
    $ScmInitSqlDir = Join-Path $repoRoot 'Scm.Net/init/sql'
}

# 所有校验均在修改版本文件之前完成。
if (-not (Test-Path -LiteralPath $project -PathType Leaf)) {
    throw "找不到项目文件：$project"
}
if (-not (Test-Path -LiteralPath $envFile -PathType Leaf)) {
    throw "找不到版本文件：$envFile"
}
if (-not (Test-Path -LiteralPath $ScmInitSqlDir -PathType Container)) {
    throw "找不到 Scm.Net SQL 目录：$ScmInitSqlDir"
}
if (-not (Test-Path -LiteralPath $payloadDir -PathType Container)) {
    throw "找不到打包内容目录：$payloadDir"
}
if (-not (Test-Path -LiteralPath $staticDir -PathType Container)) {
    throw "找不到静态资源目录：$staticDir"
}
if ($null -eq (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw '未找到 dotnet 命令，请先安装 .NET SDK 并将其加入 PATH。'
}

$source = [IO.File]::ReadAllText($envFile)
$major = [int](Get-Const -Text $source -Name 'MAJOR')
$minor = [int](Get-Const -Text $source -Name 'MINOR')
$build = [int](Get-Const -Text $source -Name 'BUILD') + 1
$patch = [int](Get-Const -Text $source -Name 'PATCH') + 1
$version = "$major.$minor.$patch"
$verDate = Get-Date -Format 'yyyy-MM-dd'
$dateCode = Get-Date -Format 'yyyyMMdd'
$buildCode = $build.ToString('D4', [Globalization.CultureInfo]::InvariantCulture)
$verCode = "$dateCode$buildCode"
$tag = "v$version"
$commitMessage = "chore: release $version [bump release]"

# Git 校验同样在修改版本文件之前完成，避免构建后才发现无法提交或 TAG 已存在。
& git -C $repoRoot rev-parse --is-inside-work-tree | Out-Null
if ($LASTEXITCODE -ne 0) {
    throw '当前目录不是 Git 仓库，无法提交版本文件或创建 TAG。'
}

$gitUserName = & git -C $repoRoot config user.name
if ($LASTEXITCODE -ne 0 -or [string]::IsNullOrWhiteSpace($gitUserName)) {
    throw 'Git user.name 未配置，请先执行 git config user.name "你的名字"。'
}
$gitUserEmail = & git -C $repoRoot config user.email
if ($LASTEXITCODE -ne 0 -or [string]::IsNullOrWhiteSpace($gitUserEmail)) {
    throw 'Git user.email 未配置，请先执行 git config user.email "你的邮箱"。'
}

& git -C $repoRoot rev-parse --verify --quiet "refs/tags/$tag" | Out-Null
$tagCheckExitCode = $LASTEXITCODE
if ($tagCheckExitCode -eq 0) {
    throw "本地已存在 TAG $tag，请使用新的版本号或处理已有 TAG。"
}
if ($tagCheckExitCode -gt 1) {
    throw "检查 TAG $tag 失败，退出码 $tagCheckExitCode。"
}

$source = Set-Const -Text $source -Name 'VER_DATE' -Value $verDate -AsString
$source = Set-Const -Text $source -Name 'VER_CODE' -Value $verCode -AsString
$source = Set-Const -Text $source -Name 'BUILD' -Value $build.ToString([Globalization.CultureInfo]::InvariantCulture)
$source = Set-Const -Text $source -Name 'PATCH' -Value $patch.ToString([Globalization.CultureInfo]::InvariantCulture)

Write-Host '[1/7] 更新版本号 ...'
# .gitattributes 要求该文件使用 LF；统一行尾，避免 git add/commit 反复提示 CRLF 转换。
$source = $source.Replace("`r`n", "`n")
$utf8Bom = New-Object -TypeName System.Text.UTF8Encoding -ArgumentList $true
[IO.File]::WriteAllText($envFile, $source, $utf8Bom)

Write-Host '[2/7] 提交 Git 并创建 TAG ...'
Invoke-Git -RepoRoot $repoRoot -Arguments @('add', '--', $envFile)
Invoke-Git -RepoRoot $repoRoot -Arguments @('commit', '-m', $commitMessage, '--', $envFile)
Invoke-Git -RepoRoot $repoRoot -Arguments @('tag', '-a', $tag, '-m', "Release $version", '--no-sign')
$commitHash = & git -C $repoRoot rev-parse --short HEAD
if ($LASTEXITCODE -ne 0) {
    throw "读取 Git 提交号失败，退出码 $LASTEXITCODE"
}

Write-Host '=== Scm.Net 本地发布 ==='
Write-Host "  版本号  : $version"
Write-Host "  VER_DATE: $verDate"
Write-Host "  VER_CODE: $verCode"
Write-Host "  Git提交 : $commitHash"
Write-Host "  TAG     : $tag"
Write-Host "  构建配置: $Configuration"
Write-Host "  发布目录: $publishDir"
Write-Host ''

# 清理上次发布产物，避免残留文件进入新包。
New-Item -ItemType Directory -Path $releaseDir -Force | Out-Null
if (Test-Path -LiteralPath $publishDir) {
    [IO.Directory]::Delete($publishDir, $true)
}
New-Item -ItemType Directory -Path $publishDir -Force | Out-Null

Write-Host '[3/7] 执行 dotnet publish ...'
$publishArgs = @(
    'publish',
    $project,
    '--configuration', $Configuration,
    '--output', $publishDir,
    '--nologo'
)
& dotnet @publishArgs
if ($LASTEXITCODE -ne 0) {
    throw "dotnet publish 失败，退出码 $LASTEXITCODE"
}

Write-Host '[4/7] 将 release/Scm.Web 静态资源复制到发布目录 ...'
Copy-Item -Path (Join-Path $staticDir '*') -Destination $publishDir -Recurse -Force

Write-Host '[5/7] 清理调试文件和开发环境配置 ...'
Get-ChildItem -LiteralPath $publishDir -File -Recurse -Force |
    Where-Object {
        $_.Extension -in @('.pdb', '.xml', '.mdb') -or
        $_.Name -eq 'appsettings.Development.json'
    } |
    ForEach-Object {
        Write-Host "  删除 $($_.FullName.Substring($publishDir.Length).TrimStart('\', '/'))"
        [IO.File]::Delete($_.FullName)
    }

Write-Host '[6/7] 复制 Scm.Net SQL 初始化脚本 ...'
New-Item -ItemType Directory -Path $sqlTargetDir -Force | Out-Null
Copy-Item -Path (Join-Path $ScmInitSqlDir '*') -Destination $sqlTargetDir -Recurse -Force

Write-Host '[7/7] 打包 release/Scm.Net 目录 ...'
$zipName = "Scm.Web_$version.zip"
$zipPath = Join-Path $releaseDir $zipName
# 临时 ZIP 放在 release 同目录，避免跨盘复制；位于打包内容根之外，不会被打入自身。
$tempZipPath = Join-Path $releaseDir ("Scm.Web_" + [guid]::NewGuid().ToString('N') + '.zip')

try {
    New-ReleaseZip -SourceRoot $payloadDir -DestinationPath $tempZipPath

    # 仅覆盖本次生成的同名发布包；其他历史发布包保留在 release 目录中。
    if (Test-Path -LiteralPath $zipPath) {
        [IO.File]::Delete($zipPath)
    }
    Move-Item -LiteralPath $tempZipPath -Destination $zipPath -Force
}
finally {
    if (Test-Path -LiteralPath $tempZipPath) {
        [IO.File]::Delete($tempZipPath)
    }
}

$zipSize = (Get-Item -LiteralPath $zipPath).Length
Write-Host ''
Write-Host '=== 发布完成 ==='
Write-Host "  版本号: $version"
Write-Host "  Git提交: $commitHash"
Write-Host "  TAG    : $tag"
Write-Host "  压缩包: $zipPath"
Write-Host "  大小  : $([math]::Round($zipSize / 1MB, 2)) MB"
