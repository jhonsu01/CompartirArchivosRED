<div align="center">

# 📡 Compartir Archivos RED

[English](./README.en.md) · [Español](../../README.md) · [Português](./README.pt.md) · [Français](./README.fr.md) · [Deutsch](./README.de.md) · [Русский](./README.ru.md) · **简体中文** · [日本語](./README.ja.md) · [한국어](./README.ko.md)

<div align="center">
  <img src="../../assets/banner.png" alt="CompartirArchivosRED Banner" width="100%" />
</div>

**在 Android（手机与电视）、Windows 和 Linux 之间通过局域网 (LAN/WiFi) 传输文件**
自动发现设备 · PIN 码配对 · 无需云端，无需数据线

[![Release](https://img.shields.io/github/v/release/jhonsu01/CompartirArchivosRED?label=最新版本)](https://github.com/jhonsu01/CompartirArchivosRED/releases)
[![CI](https://img.shields.io/github/actions/workflow/status/jhonsu01/CompartirArchivosRED/ci.yml?label=CI)](https://github.com/jhonsu01/CompartirArchivosRED/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-informational.svg)](../../LICENSE)

</div>

---

## ✨ 功能特性 (v0.8.0)

- 🌐 **多语言界面（9 种语言）**，全面支持 Android/TV、Windows 和 Linux：*English, Español, Português, Français, Deutsch, Русский, 简体中文, 日本語, 한국어*（自动检测系统语言 + 应用内实时切换）。
- 🔎 **自动发现**同一局域网内的设备（多网卡 UDP 广播）。
- 🔐 **安全 6 位 PIN 码配对**，支持超时失效机制。
- 📤 **TCP 文件传输**：支持多文件、进度条、大文件传输及完成通知。
- 📁 **Android 内置文件管理器**（打开/安装 `.apk`、移动、重命名、删除及自定义接收文件夹），完美适配 **Android TV** 遥控器。
- 🌙 **深色模式**（Android Material 3，Windows 和 Linux 深色主题）。
- 🖥️📱🐧 **跨平台**：支持 **Android / Android TV** (`.apk`)、**Windows** (`.msi`) 和 **Linux** (`-amd64.deb`)。

> 路线图：TLS 加密传输与传输历史记录。详见 [`docs/guia_app_transferencia_archivos.md`](../guia_app_transferencia_archivos.md)。

## 📦 下载安装

请前往 **[Releases](https://github.com/jhonsu01/CompartirArchivosRED/releases)** 页面下载最新版本：

| 平台    | 安装包                                    |
| ------- | ----------------------------------------- |
| Android | `CompartirArchivosRED-<版本>.apk`         |
| Windows | `CompartirArchivosRED-<版本>.msi`         |
| Linux   | `CompartirArchivosRED-<版本>-amd64.deb`   |

每次推送 `v*` 标签后，GitHub Actions 将**自动**编译并发布安装包。

## 🚀 快速开始

1. 在两台设备（处于同一 WiFi/LAN）上安装并打开应用。
2. 应用启动后会自动广播，两台设备将出现在彼此的设备列表中。
3. 在**发送方**点击*发送*，选择文件并指定目标设备。
4. **接收方**会显示一个 6 位 **PIN 码**；在发送方输入该 PIN 码即可授权传输。
5. 传输开始，接收的文件将保存在接收方的下载目录中。

## 🗂️ 仓库结构

```
├── android/            Android 与 Android TV 应用 (Kotlin + Jetpack Compose)
├── windows/            Windows 应用 (.NET 8 WPF) + WiX 安装包 (MSI)
├── linux/              Linux 应用 (.NET 8 Avalonia) + .deb 打包脚本
├── shared/protocol/    共享通信协议文档 (PROTOCOL.md)
├── docs/               开发文档及 9 国语言 README (docs/i18n/)
├── .github/workflows/  CI/CD（自动构建并发布 APK、MSI 和 DEB）
├── VERSION             当前语义化版本号（唯一版本源）
└── CHANGELOG.md        更新日志
```

## 🛠️ 本地编译

### Windows (`.msi`)

环境要求：**.NET SDK 8**、**WiX Toolset 5+** (`dotnet tool install --global wix`)。

```powershell
pwsh windows/build-msi.ps1 -Version 0.8.0
# 输出：dist/CompartirArchivosRED-0.8.0.msi
```

### Android (`.apk`)

环境要求：**JDK 17**、**Android SDK**（或在 Android Studio 中打开 `android/`）。

```bash
cd android
./gradlew assembleDebug
# 输出：android/app/build/outputs/apk/debug/app-debug.apk
```

### Linux (`.deb`)

环境要求：**.NET SDK 8** 与 `dpkg-deb`（Debian/Ubuntu），或在 Windows/macOS 上使用 **Docker**。

```bash
dotnet publish linux/src/App/CompartirArchivosRED.Linux.csproj -c Release -r linux-x64 --self-contained true -p:Version=0.8.0 -o linux/publish
linux/packaging/build-deb.sh 0.8.0 "$PWD/linux/publish" "$PWD/dist" "$PWD/linux/packaging/icon.png"
# 输出：dist/CompartirArchivosRED-0.8.0-amd64.deb
```

## 📈 版本管理

- 版本信息维护在 [`VERSION`](../../VERSION) 与 [`CHANGELOG.md`](../../CHANGELOG.md) 中。
- 发布流程：更新版本号、创建 `vX.Y.Z` 标签并推送 → GitHub Actions 自动构建并创建附带 APK、MSI 与 DEB 的 Release。
- **仅保留最新版本**：发布新版本时，工作流会自动清理旧的 Release 和标签。

## 🔒 协议与安全

参见 [`shared/protocol/PROTOCOL.md`](../../shared/protocol/PROTOCOL.md)。配对过程需验证 PIN 码，数据通道将在后续版本中升级为 TLS 加密。

## 📄 开源协议

[MIT](../../LICENSE) © 2026 Jhon Supelano
