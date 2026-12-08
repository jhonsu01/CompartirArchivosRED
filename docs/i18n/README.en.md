<div align="center">

# 📡 Compartir Archivos RED

**English** · [Español](../../README.md) · [Português](./README.pt.md) · [Français](./README.fr.md) · [Deutsch](./README.de.md) · [Русский](./README.ru.md) · [简体中文](./README.zh-CN.md) · [日本語](./README.ja.md) · [한국어](./README.ko.md)

<div align="center">
  <img src="../../assets/banner.png" alt="CompartirArchivosRED Banner" width="100%" />
</div>

**Local network (LAN/WiFi) file transfer between Android (mobile & TV), Windows, and Linux**
Automatic discovery · PIN pairing · No cloud, no cables

[![Release](https://img.shields.io/github/v/release/jhonsu01/CompartirArchivosRED?label=latest%20release)](https://github.com/jhonsu01/CompartirArchivosRED/releases)
[![CI](https://img.shields.io/github/actions/workflow/status/jhonsu01/CompartirArchivosRED/ci.yml?label=CI)](https://github.com/jhonsu01/CompartirArchivosRED/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-informational.svg)](../../LICENSE)

</div>

---

## ✨ Features (v0.8.0)

- 🌐 **Multilingual UI (9 languages)** across Android/TV, Windows, and Linux: *English, Español, Português, Français, Deutsch, Русский, 简体中文, 日本語, 한국어* (automatic system language detection + built-in language switcher).
- 🔎 **Automatic device discovery** on the same network (multi-interface UDP broadcast).
- 🔐 **Secure 6-digit PIN pairing** with expiration.
- 📤 **TCP file transfer**: multiple files, progress bar, large files, and notifications.
- 📁 **Built-in file manager** on Android (Open/install `.apk`, Move, Rename, Delete, and configurable receive folder), fully compatible with **Android TV** remote controls.
- 🌙 **Dark mode** (Material 3 on Android, dark theme on Windows and Linux).
- 🖥️📱🐧 **Cross-platform**: **Android / Android TV** (`.apk`), **Windows** (`.msi`), and **Linux** (`-amd64.deb`).

> Roadmap: TLS encryption and transfer history. See [`docs/guia_app_transferencia_archivos.md`](../guia_app_transferencia_archivos.md).

## 📦 Downloads

Download the latest version from the **[Releases](https://github.com/jhonsu01/CompartirArchivosRED/releases)** page:

| Platform | File                                      |
| -------- | ----------------------------------------- |
| Android  | `CompartirArchivosRED-<version>.apk`      |
| Windows  | `CompartirArchivosRED-<version>.msi`      |
| Linux    | `CompartirArchivosRED-<version>-amd64.deb`|

Binaries are built and published **automatically** by GitHub Actions on every `v*` tag.

## 🚀 Quick Start

1. Install the app on both devices (same WiFi/LAN).
2. Open it: each device announces itself and appears in the other's list.
3. On the **sender**, tap *Send*, select files, and choose the destination device.
4. The **receiver** displays a **PIN**; enter it on the sender to authorize.
5. The transfer begins; files are saved to the receiver's download folder.

## 🗂️ Repository Structure

```
├── android/            Android & Android TV app (Kotlin + Jetpack Compose)
├── windows/            Windows app (.NET 8 WPF) + WiX installer (MSI)
├── linux/              Linux app (.NET 8 Avalonia) + .deb packaging
├── shared/protocol/    Documented shared protocol (PROTOCOL.md)
├── docs/               Documentation and 9-language READMEs (docs/i18n/)
├── .github/workflows/  CI/CD (automatic build + release of APK, MSI, and DEB)
├── VERSION             Current semantic version (source of truth)
└── CHANGELOG.md        Changelog
```

## 🛠️ Build Locally

### Windows (`.msi`)

Requirements: **.NET SDK 8**, **WiX Toolset 5+** (`dotnet tool install --global wix`).

```powershell
pwsh windows/build-msi.ps1 -Version 0.8.0
# Output: dist/CompartirArchivosRED-0.8.0.msi
```

### Android (`.apk`)

Requirements: **JDK 17**, **Android SDK** (or open `android/` in Android Studio).

```bash
cd android
./gradlew assembleDebug
# Output: android/app/build/outputs/apk/debug/app-debug.apk
```

### Linux (`.deb`)

Requirements: **.NET SDK 8** and `dpkg-deb` (Debian/Ubuntu), or **Docker** on Windows/macOS.

```bash
dotnet publish linux/src/App/CompartirArchivosRED.Linux.csproj -c Release -r linux-x64 --self-contained true -p:Version=0.8.0 -o linux/publish
linux/packaging/build-deb.sh 0.8.0 "$PWD/linux/publish" "$PWD/dist" "$PWD/linux/packaging/icon.png"
# Output: dist/CompartirArchivosRED-0.8.0-amd64.deb
```

## 📈 Versioning

- The version lives in [`VERSION`](../../VERSION) and [`CHANGELOG.md`](../../CHANGELOG.md).
- To release: bump the version, create tag `vX.Y.Z`, and push the tag →
  GitHub Actions builds and creates the Release with APK, MSI, and DEB attached.
- **Only the latest release is kept:** when publishing a new version, the workflow
  automatically removes previous releases (and tags), keeping only the most recent one.

## 🔒 Protocol & Security

See [`shared/protocol/PROTOCOL.md`](../../shared/protocol/PROTOCOL.md). Pairing requires
a PIN; the data channel will move to TLS in a future release.

## 📄 License

[MIT](../../LICENSE) © 2026 Jhon Supelano
