<#
.SYNOPSIS
    Scm.Net 发版脚本：更新版本号 -> 提交并推送 -> 打 tag 并推送 -> 触发 GitHub Actions 打包发布。

.DESCRIPTION
    版本号格式：MAJOR.MINOR.PATCH.BUILD（四段），与 Scm.Net/ScmServerEnv.cs 中的常量一一对应。
    不传 -Version 时，沿用源码当前前三段，仅将 BUILD + 1。
    推送后由 .github/workflows/build.yml 的 on.push.tags: ['v*'] 触发构建与 Release：
    自动产出 9 个包（win-x64 / linux-x64 / osx-x64 / osx-arm64 四个平台的
    自包含与依赖框架包，外加一份 portable 跨平台通用包）并上传到 GitHub Release。
    产物命名为 Scm.Net-<版本>-<平台>-<架构>-<分发形式>.zip。

    前置条件：
    - 存在名为 github 的 remote（git remote add github https://github.com/leadiot/Scm.Net.git）
    - 本地 git 已配置可向 GitHub 推送的凭据（本机凭据，不能用 GITHUB_TOKEN）
    - PowerShell 5.1 或 7.x 均可

.EXAMPLE
    .\scripts\release.ps1
    # 自动 BUILD + 1，例如 1.9.45.95 -> 1.9.45.96

.EXAMPLE
    .\scripts\release.ps1 -Version 2.0.0.1
    # 显式指定版本号

.EXAMPLE
    .\scripts\release.ps1 -Version 1.9.45.96 -Force
    # 跳过交互确认
#>
[CmdletBinding()]
param(
    [string]$Version,
    [switch]$Force
)

$ErrorActionPreference = 'Stop'

function Invoke-Git {
    param([Parameter(ValueFromRemainingArguments = $true)][string[]]$GitArgs)
    & git @GitArgs
    if ($LASTEXITCODE -ne 0) {
        throw "git $($GitArgs -join ' ') 执行失败，退出码 $LASTEXITCODE"
    }
}

function Get-IntConst {
    param([string]$Text, [string]$Name)
    $match = [regex]::Match($Text, "public\s+const\s+int\s+$Name\s*=\s*(\d+)")
    if (-not $match.Success) { throw "无法从 ScmServerEnv.cs 读取常量 $Name" }
    return [int]$match.Groups[1].Value
}

# 定位仓库根目录（脚本位于 scripts/ 下）
$repoRoot = Split-Path -Parent $PSScriptRoot
Set-Location $repoRoot

$envFile = Join-Path $repoRoot 'Scm.Net/ScmServerEnv.cs'
if (-not (Test-Path $envFile)) { throw "找不到 $envFile，请确认脚本位于仓库的 scripts/ 目录下" }

$githubUrl = git remote get-url github 2>$null
if (-not $githubUrl) {
    throw "未找到名为 'github' 的 remote。请先执行：git remote add github https://github.com/leadiot/Scm.Net.git"
}

# 确定当前分支，推送时使用明确的 refspec，避免依赖 push.default 配置
$branch = git rev-parse --abbrev-ref HEAD
if ($LASTEXITCODE -ne 0 -or $branch -eq 'HEAD') {
    throw "当前处于 detached HEAD 状态，无法发版。请先切换到 master 等业务分支。"
}

# 读取当前版本号
$source = Get-Content $envFile -Raw
$major = Get-IntConst -Text $source -Name 'MAJOR'
$minor = Get-IntConst -Text $source -Name 'MINOR'
$patch = Get-IntConst -Text $source -Name 'PATCH'
$build = Get-IntConst -Text $source -Name 'BUILD'

if ([string]::IsNullOrWhiteSpace($Version)) {
    $build++
} else {
    if ($Version -notmatch '^\d+\.\d+\.\d+\.\d+$') {
        throw "版本号格式应为 MAJOR.MINOR.PATCH.BUILD（四段整数），例如 1.9.45.96；收到：$Version"
    }
    $parts = $Version.Split('.')
    $major = [int]$parts[0]
    $minor = [int]$parts[1]
    $patch = [int]$parts[2]
    $build = [int]$parts[3]
}

$version = "$major.$minor.$patch.$build"
$tag = "v$version"

# 前置校验：必须在改动源码之前完成
$dirty = git status --porcelain
if ($dirty) { throw "工作区有未提交改动，请先提交或暂存：`n$dirty" }

if (git rev-parse -q --verify "refs/tags/$tag" 2>$null) {
    throw "本地已存在 tag $tag。请勿删除后重推，以免重复打包。"
}
if (git ls-remote --exit-code --tags github "refs/tags/$tag" 2>$null) {
    throw "远端已存在 tag $tag。"
}

$today = Get-Date -Format 'yyyy-MM-dd'
$verCode = (Get-Date -Format 'yyyyMMdd') + '01'

# 更新版本号常量（显式写入 UTF-8 BOM，与仓库文件现有编码保持一致）
$source = $source -replace 'public\s+const\s+int\s+MAJOR\s*=\s*\d+', "public const int MAJOR = $major"
$source = $source -replace 'public\s+const\s+int\s+MINOR\s*=\s*\d+', "public const int MINOR = $minor"
$source = $source -replace 'public\s+const\s+int\s+PATCH\s*=\s*\d+', "public const int PATCH = $patch"
$source = $source -replace 'public\s+const\s+int\s+BUILD\s*=\s*\d+', "public const int BUILD = $build"
$source = $source -replace 'public\s+const\s+string\s+VER_DATE\s*=\s*"[^"]*"', "public const string VER_DATE = `"$today`""
$source = $source -replace 'public\s+const\s+string\s+VER_CODE\s*=\s*"[^"]*"', "public const string VER_CODE = `"$verCode`""

$encoding = New-Object -TypeName System.Text.UTF8Encoding -ArgumentList $true
[System.IO.File]::WriteAllText($envFile, $source, $encoding)

Write-Host "版本号已更新：$version"
Write-Host "  文件：$envFile"
Write-Host "  VER_DATE：$today"
Write-Host "  VER_CODE：$verCode"
Write-Host ""

# commit message 带 [bump release] 标记，workflow 中 verify job 据此跳过该次分支 push，
# 避免发版时「分支 push + tag push」触发两次流水线（tag push 才是唯一的发布入口）。
$commitMessage = "chore: bump version to $version [bump release]"

if (-not $Force) {
    Write-Host "即将执行以下操作："
    Write-Host "  git commit -m `"$commitMessage`""
    Write-Host "  git tag -a $tag -m `"Release $version`""
    Write-Host "  git push github HEAD:refs/heads/$branch   （携带版本号，不触发 CI）"
    Write-Host "  git push github $tag                     （唯一触发打包发布的入口）"
    $answer = Read-Host "确认继续？[y/N]"
    if ($answer -notmatch '^[Yy]$') {
        git checkout -- $envFile
        Write-Host "已取消，源码已还原。"
        exit 0
    }
}

Invoke-Git add $envFile
Invoke-Git commit -m $commitMessage
Invoke-Git tag -a $tag -m "Release $version" --no-sign

Write-Host "推送分支与 tag 到 GitHub..."
Invoke-Git push github "HEAD:refs/heads/$branch"
Invoke-Git push github $tag

Write-Host ""
Write-Host "完成。分支 $branch 与 tag $tag 均已推送到 GitHub。"
Write-Host "GitHub Actions 将自动构建 9 个发布包（自包含 x4 / 依赖框架 x4 / 通用 x1）并创建 Release。"
Write-Host "可通过以下命令查看状态：gh run list --limit 3"
Write-Host "Release 地址：https://github.com/leadiot/Scm.Net/releases/tag/$tag"
