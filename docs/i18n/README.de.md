<div align="center">

# 📡 Compartir Archivos RED

[English](./README.en.md) · [Español](../../README.md) · [Português](./README.pt.md) · [Français](./README.fr.md) · **Deutsch** · [Русский](./README.ru.md) · [简体中文](./README.zh-CN.md) · [日本語](./README.ja.md) · [한국어](./README.ko.md)

<div align="center">
  <img src="../../assets/banner.png" alt="CompartirArchivosRED Banner" width="100%" />
</div>

**Dateiübertragung im lokalen Netzwerk (LAN/WLAN) zwischen Android (Mobil & TV), Windows und Linux**
Automatische Erkennung · PIN-Kopplung · Ohne Cloud, ohne Kabel

[![Release](https://img.shields.io/github/v/release/jhonsu01/CompartirArchivosRED?label=neueste%20Version)](https://github.com/jhonsu01/CompartirArchivosRED/releases)
[![CI](https://img.shields.io/github/actions/workflow/status/jhonsu01/CompartirArchivosRED/ci.yml?label=CI)](https://github.com/jhonsu01/CompartirArchivosRED/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-informational.svg)](../../LICENSE)

</div>

---

## ✨ Funktionen (v0.8.0)

- 🌐 **Mehrsprachige Oberfläche (9 Sprachen)** auf Android/TV, Windows und Linux: *English, Español, Português, Français, Deutsch, Русский, 简体中文, 日本語, 한국어* (automatische Systemsprachenerkennung + integrierte Sprachauswahl).
- 🔎 **Automatische Geräteerkennung** im selben Netzwerk (Multi-Interface-UDP-Broadcast).
- 🔐 **Sichere 6-stellige PIN-Kopplung** mit Ablaufzeit.
- 📤 **TCP-Dateiübertragung**: mehrere Dateien, Fortschrittsbalken, große Dateien und Benachrichtigungen.
- 📁 **Integrierter Dateimanager** unter Android (`.apk` öffnen/installieren, Verschieben, Umbenennen, Löschen und konfigurierbarer Empfangsordner), vollständig bedienbar per Fernbedienung auf **Android TV**.
- 🌙 **Dunkelmodus** (Material 3 auf Android, dunkles Design auf Windows und Linux).
- 🖥️📱🐧 **Plattformübergreifend**: **Android / Android TV** (`.apk`), **Windows** (`.msi`) und **Linux** (`-amd64.deb`).

> Roadmap: TLS-Verschlüsselung und Übertragungsverlauf. Siehe [`docs/guia_app_transferencia_archivos.md`](../guia_app_transferencia_archivos.md).

## 📦 Downloads

Laden Sie die neueste Version auf der **[Releases](https://github.com/jhonsu01/CompartirArchivosRED/releases)**-Seite herunter:

| Plattform | Datei                                     |
| --------- | ----------------------------------------- |
| Android   | `CompartirArchivosRED-<Version>.apk`      |
| Windows   | `CompartirArchivosRED-<Version>.msi`      |
| Linux     | `CompartirArchivosRED-<Version>-amd64.deb`|

Die Binärdateien werden bei jedem `v*`-Tag **automatisch** durch GitHub Actions erstellt und veröffentlicht.

## 🚀 Schnellstart

1. Installieren Sie die App auf beiden Geräten (im selben WLAN/LAN).
2. Öffnen Sie sie: jedes Gerät meldet sich automatisch und erscheint in der Liste des anderen.
3. Wählen Sie auf dem **Absender** *Senden*, die gewünschten Dateien und das Zielgerät.
4. Der **Empfänger** zeigt eine **PIN** an; geben Sie diese beim Absender zur Bestätigung ein.
5. Die Übertragung startet; die Dateien landen im Download-Ordner des Empfängers.

## 🗂️ Projektstruktur

```
├── android/            Android- & Android-TV-App (Kotlin + Jetpack Compose)
├── windows/            Windows-App (.NET 8 WPF) + WiX-Installer (MSI)
├── linux/              Linux-App (.NET 8 Avalonia) + .deb-Paketierung
├── shared/protocol/    Dokumentiertes gemeinsames Protokoll (PROTOCOL.md)
├── docs/               Dokumentation und READMEs in 9 Sprachen (docs/i18n/)
├── .github/workflows/  CI/CD (automatischer Build + Release für APK, MSI & DEB)
├── VERSION             Aktuelle semantische Version (Single Source of Truth)
└── CHANGELOG.md        Änderungsprotokoll
```

## 🛠️ Lokal kompilieren

### Windows (`.msi`)

Voraussetzungen: **.NET SDK 8**, **WiX Toolset 5+** (`dotnet tool install --global wix`).

```powershell
pwsh windows/build-msi.ps1 -Version 0.8.0
# Ausgabe: dist/CompartirArchivosRED-0.8.0.msi
```

### Android (`.apk`)

Voraussetzungen: **JDK 17**, **Android SDK** (oder `android/` in Android Studio öffnen).

```bash
cd android
./gradlew assembleDebug
# Ausgabe: android/app/build/outputs/apk/debug/app-debug.apk
```

### Linux (`.deb`)

Voraussetzungen: **.NET SDK 8** und `dpkg-deb` (Debian/Ubuntu) oder **Docker** unter Windows/macOS.

```bash
dotnet publish linux/src/App/CompartirArchivosRED.Linux.csproj -c Release -r linux-x64 --self-contained true -p:Version=0.8.0 -o linux/publish
linux/packaging/build-deb.sh 0.8.0 "$PWD/linux/publish" "$PWD/dist" "$PWD/linux/packaging/icon.png"
# Ausgabe: dist/CompartirArchivosRED-0.8.0-amd64.deb
```

## 📈 Versionierung

- Die Version steht in [`VERSION`](../../VERSION) und [`CHANGELOG.md`](../../CHANGELOG.md).
- Zum Veröffentlichen: Version erhöhen, Tag `vX.Y.Z` erstellen und pushen →
  GitHub Actions baut und veröffentlicht das Release mit APK, MSI und DEB.
- **Nur das neueste Release bleibt erhalten:** Beim Veröffentlichen einer neuen Version löscht
  der Workflow automatisch frühere Releases (und Tags).

## 🔒 Protokoll & Sicherheit

Siehe [`shared/protocol/PROTOCOL.md`](../../shared/protocol/PROTOCOL.md). Die Kopplung erfordert
eine PIN; der Datenkanal wird in einer zukünftigen Version auf TLS umgestellt.

## 📄 Lizenz

[MIT](../../LICENSE) © 2026 Jhon Supelano
