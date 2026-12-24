#!/usr/bin/env bash
#
# Scm.Net 部署脚本（Linux / systemd）
#
# 功能：
#   1. 检测 .NET 11 运行时（Scm.Net 为 Web 应用，检测 ASP.NET Core Runtime，
#      它包含 .NET Runtime）
#   2. 未安装时询问用户，同意后使用官方 dotnet-install.sh 安装
#   3. 生成 /etc/systemd/system/scm.service 并注册系统服务、启用、启动
#
# 用法：
#   sudo ./install-scm-linux.sh
#
# 可选环境变量：
#   APP_DIR  应用目录（需包含 Scm.Net.dll）。不设置时脚本会自动探测：
#            当前目录 -> 脚本旁的 Scm.Web/ -> 当前目录下的 Scm.Web/
#
# 说明：发布包里安装脚本与 Scm.Web/ 平级，因此不能假设当前目录就是应用目录；
#       脚本会自动定位，可在解压根目录直接运行。
#       服务以 root 身份运行，崩溃后自动重启；unit 文件由脚本生成，
#       重复执行会覆盖 /etc/systemd/system/scm.service。
#       其他平台：macOS 用 install-scm-macos.sh，Windows 用 install-scm-windows.ps1。

set -euo pipefail

info() { printf '\033[32m[信息]\033[0m %s\n' "$*"; }
warn() { printf '\033[33m[警告]\033[0m %s\n' "$*"; }
fail() { printf '\033[31m[错误]\033[0m %s\n' "$*" >&2; exit 1; }

# ---------- 定位应用目录 ----------
# 发布包结构：<解压根>/Scm.Web/Scm.Net.dll，安装脚本与 Scm.Web/ 平级，
# 因此不能假设「当前工作目录就是应用目录」。按以下顺序探测：
#   1) 显式 APP_DIR 环境变量；2) 当前工作目录（兼容已 cd 进 Scm.Web 的用法）；
#   3) 脚本所在目录/Scm.Web；4) 当前工作目录/Scm.Web。
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
resolve_app_dir() {
    local candidates=() d
    if [ -n "${APP_DIR:-}" ]; then
        candidates+=("${APP_DIR}")
    else
        candidates+=("$(pwd)" "${SCRIPT_DIR}/Scm.Web" "$(pwd)/Scm.Web")
    fi
    for d in "${candidates[@]}"; do
        if [ -f "${d}/Scm.Net.dll" ]; then printf '%s\n' "$d"; return 0; fi
    done
    return 1
}
if ! APP_DIR="$(resolve_app_dir)"; then
    fail "未找到 Scm.Net.dll：请进入 Scm.Web/ 目录后重试，或用 APP_DIR=/path/to/Scm.Web 显式指定应用目录"
fi
APP_DIR="$(cd "$APP_DIR" && pwd)"
SERVICE_NAME="scm"
SERVICE_PATH="/etc/systemd/system/${SERVICE_NAME}.service"
DOTNET_MAJOR=11

# ---------- 前置检查 ----------
if [ "$(id -u)" -eq 0 ]; then
    SUDO=""
elif command -v sudo >/dev/null 2>&1; then
    SUDO="sudo"
else
    fail "需要 root 权限运行本脚本（或先安装 sudo）"
fi

command -v systemctl >/dev/null 2>&1 || fail "未找到 systemctl：当前系统不支持 systemd 服务"
[ -d /run/systemd/system ] || fail "systemd 未运行（如容器/WSL 环境），无法注册系统服务"

info "应用目录：${APP_DIR}"

# ---------- .NET 运行时检测 ----------
if command -v dotnet >/dev/null 2>&1; then
    DOTNET_ROOT_DIR="$(dirname "$(readlink -f "$(command -v dotnet)")")"
else
    DOTNET_ROOT_DIR="/usr/share/dotnet"
fi

has_runtime() {
    local bin
    if command -v dotnet >/dev/null 2>&1; then
        bin="$(command -v dotnet)"
    elif [ -x "${DOTNET_ROOT_DIR}/dotnet" ]; then
        bin="${DOTNET_ROOT_DIR}/dotnet"
    else
        return 1
    fi
    "$bin" --list-runtimes 2>/dev/null | grep -qE "^Microsoft\.AspNetCore\.App ${DOTNET_MAJOR}\."
}

ensure_dotnet_symlink() {
    [ -e /usr/bin/dotnet ] && return 0
    local bin
    if command -v dotnet >/dev/null 2>&1; then
        bin="$(command -v dotnet)"
    else
        bin="${DOTNET_ROOT_DIR}/dotnet"
    fi
    [ -x "$bin" ] || return 1
    $SUDO ln -s "$bin" /usr/bin/dotnet
    info "已创建软链接 /usr/bin/dotnet -> $bin"
}

install_runtime() {
    info "开始安装 ASP.NET Core Runtime ${DOTNET_MAJOR}.0（包含 .NET Runtime）..."
    command -v curl >/dev/null 2>&1 || command -v wget >/dev/null 2>&1 ||
        fail "需要 curl 或 wget 下载安装脚本，请先安装其中之一"

    local installer
    installer="$(mktemp /tmp/dotnet-install.XXXXXX.sh)"

    if command -v curl >/dev/null 2>&1; then
        curl -fsSL https://dot.net/v1/dotnet-install.sh -o "$installer" ||
            { rm -f "$installer"; fail "下载 .NET 安装脚本失败，请检查网络或代理"; }
    else
        wget -q https://dot.net/v1/dotnet-install.sh -O "$installer" ||
            { rm -f "$installer"; fail "下载 .NET 安装脚本失败，请检查网络或代理"; }
    fi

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

# ---------- 注册并启动 systemd 服务 ----------
info "生成并注册系统服务 ${SERVICE_NAME}.service ..."

cat <<EOF | $SUDO tee "$SERVICE_PATH" >/dev/null
[Unit]
Description=Scm.Net Web Application
After=network.target

[Service]
WorkingDirectory=${APP_DIR}
ExecStart=/usr/bin/dotnet Scm.Net.dll
Restart=always
RestartSec=5
StandardOutput=journal+console
StandardError=journal+console
Environment=ASPNETCORE_ENVIRONMENT=Production

[Install]
WantedBy=multi-user.target
EOF
$SUDO chmod 0644 "$SERVICE_PATH"

$SUDO systemctl daemon-reload
$SUDO systemctl enable "${SERVICE_NAME}.service"
$SUDO systemctl restart "${SERVICE_NAME}.service"

sleep 2
if $SUDO systemctl is-active --quiet "${SERVICE_NAME}.service"; then
    info "服务 ${SERVICE_NAME} 已启动"
else
    warn "服务未能保持运行，请查看日志：journalctl -u ${SERVICE_NAME} -n 50 --no-pager"
fi

$SUDO systemctl --no-pager --full status "${SERVICE_NAME}.service" || true

echo
info "完成。常用命令："
echo "    systemctl status ${SERVICE_NAME}"
echo "    systemctl restart ${SERVICE_NAME}"
echo "    journalctl -u ${SERVICE_NAME} -f"
