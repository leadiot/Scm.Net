#!/usr/bin/env bash
#
# Scm.Net 部署脚本（macOS / launchd）
#
# 功能：
#   1. 检测 .NET 11 运行时（Scm.Net 为 Web 应用，检测 ASP.NET Core Runtime，
#      它包含 .NET Runtime）
#   2. 未安装时询问用户，同意后使用官方 dotnet-install.sh 安装
#   3. 生成 /Library/LaunchDaemons/com.scm.plist 并注册系统服务、启用、启动
#
# 用法：
#   sudo ./install-scm-macos.sh
#
# 可选环境变量：
#   APP_DIR  发布文件目录（需包含 Scm.Net.dll），默认当前目录
#
# 说明：服务以 root 身份运行，开机自启、崩溃自动拉起，日志输出到
#       $APP_DIR/logs/scm.out.log 与 scm.err.log。
#       其他平台：Linux 用 install-scm-linux.sh，Windows 用 install-scm-windows.ps1。

set -euo pipefail

APP_DIR="${APP_DIR:-$(pwd)}"
LABEL="com.scm"
PLIST_PATH="/Library/LaunchDaemons/${LABEL}.plist"
DOTNET_MAJOR=11

info() { printf '\033[32m[信息]\033[0m %s\n' "$*"; }
warn() { printf '\033[33m[警告]\033[0m %s\n' "$*"; }
fail() { printf '\033[31m[错误]\033[0m %s\n' "$*" >&2; exit 1; }

xml_escape() {
    printf '%s' "$1" | sed -e 's/&/\&amp;/g' -e 's/</\&lt;/g' -e 's/>/\&gt;/g'
}

# ---------- 前置检查 ----------
[ "$(uname -s)" = "Darwin" ] || fail "本脚本仅适用于 macOS，Linux 请使用 install-scm-linux.sh"

if [ "$(id -u)" -eq 0 ]; then
    SUDO=""
elif command -v sudo >/dev/null 2>&1; then
    SUDO="sudo"
else
    fail "需要 root 权限运行本脚本（或先安装 sudo）"
fi

command -v launchctl >/dev/null 2>&1 || fail "未找到 launchctl：当前系统不支持 launchd 服务"

[ -f "${APP_DIR}/Scm.Net.dll" ] ||
    fail "未找到 ${APP_DIR}/Scm.Net.dll，请在发布目录下运行本脚本，或通过 APP_DIR=/path/to/app 指定"

# ---------- 解析 dotnet 路径（兼容 macOS 无 readlink -f） ----------
resolve_path() {
    local p="$1"
    while [ -L "$p" ]; do
        local dir
        dir="$(cd "$(dirname "$p")" && pwd -P)"
        p="$(readlink "$p")"
        case "$p" in
            /*) ;;
            *) p="${dir}/${p}" ;;
        esac
    done
    printf '%s/%s\n' "$(cd "$(dirname "$p")" && pwd -P)" "$(basename "$p")"
}

if command -v dotnet >/dev/null 2>&1; then
    DOTNET_BIN="$(resolve_path "$(command -v dotnet)")"
    DOTNET_ROOT_DIR="$(dirname "$DOTNET_BIN")"
else
    DOTNET_ROOT_DIR="/usr/local/share/dotnet"
    DOTNET_BIN="${DOTNET_ROOT_DIR}/dotnet"
fi

has_runtime() {
    [ -x "$DOTNET_BIN" ] || return 1
    "$DOTNET_BIN" --list-runtimes 2>/dev/null | grep -qE "^Microsoft\.AspNetCore\.App ${DOTNET_MAJOR}\."
}

ensure_dotnet_symlink() {
    [ -e /usr/local/bin/dotnet ] && return 0
    [ -x "$DOTNET_BIN" ] || return 1
    $SUDO ln -s "$DOTNET_BIN" /usr/local/bin/dotnet
    info "已创建软链接 /usr/local/bin/dotnet -> $DOTNET_BIN"
}

install_runtime() {
    info "开始安装 ASP.NET Core Runtime ${DOTNET_MAJOR}.0（包含 .NET Runtime）..."
    command -v curl >/dev/null 2>&1 ||
        fail "未找到 curl（macOS 自带），请检查系统环境"

    local installer
    installer="$(mktemp "${TMPDIR:-/tmp}/dotnet-install.XXXXXX")"

    curl -fsSL https://dot.net/v1/dotnet-install.sh -o "$installer" ||
        { rm -f "$installer"; fail "下载 .NET 安装脚本失败，请检查网络或代理"; }

    chmod +x "$installer"
    if ! $SUDO "$installer" --channel "${DOTNET_MAJOR}.0" --runtime aspnetcore \
        --install-dir "$DOTNET_ROOT_DIR" --no-path; then
        rm -f "$installer"
        fail "ASP.NET Core Runtime ${DOTNET_MAJOR}.0 安装失败"
    fi
    rm -f "$installer"
}

if has_runtime; then
    info "已检测到 ASP.NET Core Runtime ${DOTNET_MAJOR}.0，无需安装"
else
    warn "未检测到 .NET ${DOTNET_MAJOR} 运行时"
    answer=""
    read -r -p "是否现在安装 ASP.NET Core Runtime ${DOTNET_MAJOR}.0？[y/N] " answer || true
    case "$answer" in
        [yY] | [yY][eE][sS])
            install_runtime
            has_runtime || fail "安装完成后仍未检测到 ASP.NET Core Runtime ${DOTNET_MAJOR}.0，请手动检查"
            info "ASP.NET Core Runtime ${DOTNET_MAJOR}.0 安装完成"
            ;;
        *)
            info "已选择不安装，退出。"
            exit 0
            ;;
    esac
fi

ensure_dotnet_symlink || fail "系统中找不到可用的 dotnet 可执行文件"

# ---------- 注册并启动 launchd 守护进程 ----------
info "注册系统服务 ${LABEL} ..."

mkdir -p "${APP_DIR}/logs" 2>/dev/null || $SUDO mkdir -p "${APP_DIR}/logs"

APP_DIR_XML="$(xml_escape "$APP_DIR")"
DOTNET_BIN_XML="$(xml_escape "$DOTNET_BIN")"
DOTNET_ROOT_XML="$(xml_escape "$DOTNET_ROOT_DIR")"

cat <<EOF | $SUDO tee "$PLIST_PATH" >/dev/null
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
	<key>Label</key>
	<string>${LABEL}</string>
	<key>ProgramArguments</key>
	<array>
		<string>${DOTNET_BIN_XML}</string>
		<string>${APP_DIR_XML}/Scm.Net.dll</string>
	</array>
	<key>WorkingDirectory</key>
	<string>${APP_DIR_XML}</string>
	<key>RunAtLoad</key>
	<true/>
	<key>KeepAlive</key>
	<true/>
	<key>ThrottleInterval</key>
	<integer>10</integer>
	<key>StandardOutPath</key>
	<string>${APP_DIR_XML}/logs/scm.out.log</string>
	<key>StandardErrorPath</key>
	<string>${APP_DIR_XML}/logs/scm.err.log</string>
	<key>EnvironmentVariables</key>
	<dict>
		<key>ASPNETCORE_ENVIRONMENT</key>
		<string>Production</string>
		<key>DOTNET_ROOT</key>
		<string>${DOTNET_ROOT_XML}</string>
	</dict>
</dict>
</plist>
EOF
$SUDO chown root:wheel "$PLIST_PATH"
$SUDO chmod 0644 "$PLIST_PATH"
$SUDO plutil -lint "$PLIST_PATH" >/dev/null || fail "plist 校验失败：$PLIST_PATH"

$SUDO launchctl bootout "system/${LABEL}" 2>/dev/null || true
$SUDO launchctl bootstrap system "$PLIST_PATH"
$SUDO launchctl enable "system/${LABEL}"
$SUDO launchctl kickstart -k "system/${LABEL}"

sleep 2
if $SUDO launchctl print "system/${LABEL}" 2>/dev/null | grep -q 'state = running'; then
    info "服务 ${LABEL} 已启动"
else
    warn "服务未能保持运行，请查看日志：tail -n 50 ${APP_DIR}/logs/scm.err.log"
fi

$SUDO launchctl print "system/${LABEL}" 2>/dev/null |
    grep -E '^[[:space:]]*(state|pid|program|last exit code)' || true

echo
info "完成。常用命令："
echo "    sudo launchctl print system/${LABEL}"
echo "    sudo launchctl kickstart -k system/${LABEL}"
echo "    sudo launchctl bootout system/${LABEL}   # 停止并卸载"
echo "    tail -f ${APP_DIR}/logs/scm.out.log"
