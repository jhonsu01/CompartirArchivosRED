<div align="center">

# 📡 Compartir Archivos RED

[English](./README.en.md) · [Español](../../README.md) · [Português](./README.pt.md) · [Français](./README.fr.md) · [Deutsch](./README.de.md) · [Русский](./README.ru.md) · [简体中文](./README.zh-CN.md) · **日本語** · [한국어](./README.ko.md)

<div align="center">
  <img src="../../assets/banner.png" alt="CompartirArchivosRED Banner" width="100%" />
</div>

**Android（スマホ・TV）、Windows、Linux 間のローカルネットワーク (LAN/WiFi) ファイル転送**
自動検出 · PIN ペアリング · クラウド不要、ケーブル不要

[![Release](https://img.shields.io/github/v/release/jhonsu01/CompartirArchivosRED?label=最新バージョン)](https://github.com/jhonsu01/CompartirArchivosRED/releases)
[![CI](https://img.shields.io/github/actions/workflow/status/jhonsu01/CompartirArchivosRED/ci.yml?label=CI)](https://github.com/jhonsu01/CompartirArchivosRED/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-informational.svg)](../../LICENSE)

</div>

---

## ✨ 主な機能 (v0.8.0)

- 🌐 **多言語 UI（9 言語対応）**（Android/TV・Windows・Linux）：*English, Español, Português, Français, Deutsch, Русский, 简体中文, 日本語, 한국어*（システム言語の自動検出 + アプリ内切り替え）。
- 🔎 **自動デバイス検出**：同一ネットワーク上のデバイスをマルチインターフェース UDP ブロードキャストで自動検出。
- 🔐 **安全な 6 桁 PIN ペアリング**（有効期限付き）。
- 📤 **TCP ファイル転送**：複数ファイル、プログレスバー、大容量ファイル、通知に対応。
- 📁 **内蔵ファイルマネージャー**（Android）：`.apk` の開く／インストール、移動、名前変更、削除、受信フォルダー設定に対応し、**Android TV** のリモコンでも操作可能。
- 🌙 **ダークモード**（Android は Material 3、Windows・Linux もダークテーマ）。
- 🖥️📱🐧 **クロスプラットフォーム**：**Android / Android TV** (`.apk`)、**Windows** (`.msi`)、**Linux** (`-amd64.deb`)。

> ロードマップ：TLS 暗号化と転送履歴。詳細は [`docs/guia_app_transferencia_archivos.md`](../guia_app_transferencia_archivos.md) を参照。

## 📦 ダウンロード

**[Releases](https://github.com/jhonsu01/CompartirArchivosRED/releases)** ページから最新バージョンをダウンロードできます：

| プラットフォーム | ファイル                                     |
| ---------------- | -------------------------------------------- |
| Android          | `CompartirArchivosRED-<バージョン>.apk`      |
| Windows          | `CompartirArchivosRED-<バージョン>.msi`      |
| Linux            | `CompartirArchivosRED-<バージョン>-amd64.deb`|

バイナリは `v*` タグごとに GitHub Actions によって**自動**ビルド・公開されます。

## 🚀 クイックスタート

1. 両方のデバイス（同一 WiFi/LAN）にアプリをインストールします。
2. アプリを起動すると、互いのデバイス一覧に自動的に表示されます。
3. **送信側**で「送信」を押し、ファイルと送信先デバイスを選択します。
4. **受信側**に表示される **PIN** を送信側で入力して承認します。
5. 転送が始まり、ファイルは受信側のダウンロードフォルダーに保存されます。

## 🗂️ リポジトリ構成

```
├── android/            Android / Android TV アプリ (Kotlin + Jetpack Compose)
├── windows/            Windows アプリ (.NET 8 WPF) + WiX インストーラー (MSI)
├── linux/              Linux アプリ (.NET 8 Avalonia) + .deb パッケージング
├── shared/protocol/    共通プロトコル仕様 (PROTOCOL.md)
├── docs/               ドキュメントおよび 9 言語 README (docs/i18n/)
├── .github/workflows/  CI/CD (APK / MSI / DEB の自動ビルド・リリース)
├── VERSION             現在のセマンティックバージョン
└── CHANGELOG.md        変更履歴
```

## 🛠️ ローカルビルド

### Windows (`.msi`)

要件：**.NET SDK 8**、**WiX Toolset 5+** (`dotnet tool install --global wix`)。

```powershell
pwsh windows/build-msi.ps1 -Version 0.8.0
# 出力: dist/CompartirArchivosRED-0.8.0.msi
```

### Android (`.apk`)

要件：**JDK 17**、**Android SDK**（または Android Studio で `android/` を開く）。

```bash
cd android
./gradlew assembleDebug
# 出力: android/app/build/outputs/apk/debug/app-debug.apk
```

### Linux (`.deb`)

要件：**.NET SDK 8** と `dpkg-deb`（Debian/Ubuntu）、または Windows/macOS 上の **Docker**。

```bash
dotnet publish linux/src/App/CompartirArchivosRED.Linux.csproj -c Release -r linux-x64 --self-contained true -p:Version=0.8.0 -o linux/publish
linux/packaging/build-deb.sh 0.8.0 "$PWD/linux/publish" "$PWD/dist" "$PWD/linux/packaging/icon.png"
# 出力: dist/CompartirArchivosRED-0.8.0-amd64.deb
```

## 📈 バージョニング

- バージョンは [`VERSION`](../../VERSION) と [`CHANGELOG.md`](../../CHANGELOG.md) で管理されています。
- リリース手順：バージョンを更新し、`vX.Y.Z` タグを作成してプッシュすると、GitHub Actions が APK・MSI・DEB 付きの Release を自動作成します。
- **最新リリースのみ保持**：新しいバージョンが公開されると、ワークフローが過去のリリースとタグを自動的に削除します。

## 🔒 プロトコルとセキュリティ

[`shared/protocol/PROTOCOL.md`](../../shared/protocol/PROTOCOL.md) をご覧ください。ペアリングには PIN が必要で、データチャネルは将来のバージョンで TLS 化される予定です。

## 📄 ライセンス

[MIT](../../LICENSE) © 2026 Jhon Supelano
