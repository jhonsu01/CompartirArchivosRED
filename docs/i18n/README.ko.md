<div align="center">

# 📡 Compartir Archivos RED

[English](./README.en.md) · [Español](../../README.md) · [Português](./README.pt.md) · [Français](./README.fr.md) · [Deutsch](./README.de.md) · [Русский](./README.ru.md) · [简体中文](./README.zh-CN.md) · [日本語](./README.ja.md) · **한국어**

<div align="center">
  <img src="../../assets/banner.png" alt="CompartirArchivosRED Banner" width="100%" />
</div>

**Android(모바일 및 TV), Windows, Linux 간 로컬 네트워크(LAN/WiFi) 파일 전송**
자동 기기 검색 · PIN 페어링 · 클라우드 없이, 케이블 없이

[![Release](https://img.shields.io/github/v/release/jhonsu01/CompartirArchivosRED?label=최신%20버전)](https://github.com/jhonsu01/CompartirArchivosRED/releases)
[![CI](https://img.shields.io/github/actions/workflow/status/jhonsu01/CompartirArchivosRED/ci.yml?label=CI)](https://github.com/jhonsu01/CompartirArchivosRED/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-informational.svg)](../../LICENSE)

</div>

---

## ✨ 주요 기능 (v0.8.0)

- 🌐 **다국어 인터페이스 (9개 언어)** (Android/TV, Windows, Linux): *English, Español, Português, Français, Deutsch, Русский, 简体中文, 日本語, 한국어* (시스템 언어 자동 감지 + 앱 내 언어 전환 지원).
- 🔎 **자동 기기 검색**: 동일한 네트워크의 기기를 멀티 인터페이스 UDP 브로드캐스트로 자동 탐지.
- 🔐 **안전한 6자리 PIN 페어링** (만료 시간 적용).
- 📤 **TCP 파일 전송**: 다중 파일, 진행률 표시줄, 대용량 파일 및 알림 지원.
- 📁 **내장 파일 관리자** (Android): `.apk` 열기/설치, 이동, 이름 바꾸기, 삭제 및 수신 폴더 설정 지원, **Android TV** 리모컨 완벽 호환.
- 🌙 **다크 모드** (Android Material 3, Windows 및 Linux 다크 테마).
- 🖥️📱🐧 **크로스 플랫폼**: **Android / Android TV** (`.apk`), **Windows** (`.msi`), **Linux** (`-amd64.deb`).

> 로드맵: TLS 암호화 및 전송 기록. 자세한 내용은 [`docs/guia_app_transferencia_archivos.md`](../guia_app_transferencia_archivos.md)를 참고하세요.

## 📦 다운로드

**[Releases](https://github.com/jhonsu01/CompartirArchivosRED/releases)** 페이지에서 최신 버전을 다운로드하세요:

| 플랫폼  | 파일                                   |
| ------- | -------------------------------------- |
| Android | `CompartirArchivosRED-<버전>.apk`      |
| Windows | `CompartirArchivosRED-<버전>.msi`      |
| Linux   | `CompartirArchivosRED-<버전>-amd64.deb`|

바이너리는 모든 `v*` 태그에서 GitHub Actions를 통해 **자동으로** 빌드 및 배포됩니다.

## 🚀 빠른 시작

1. 두 기기(동일한 WiFi/LAN)에 앱을 설치합니다.
2. 앱을 실행하면 각 기기가 서로의 목록에 자동으로 표시됩니다.
3. **보내는 기기**에서 *보내기*를 누르고 파일과 대상 기기를 선택합니다.
4. **받는 기기**에 표시된 **PIN**을 보내는 기기에 입력해 승인합니다.
5. 전송이 시작되며 파일은 받는 기기의 다운로드 폴더에 저장됩니다.

## 🗂️ 저장소 구조

```
├── android/            Android 및 Android TV 앱 (Kotlin + Jetpack Compose)
├── windows/            Windows 앱 (.NET 8 WPF) + WiX 설치 프로그램 (MSI)
├── linux/              Linux 앱 (.NET 8 Avalonia) + .deb 패키징
├── shared/protocol/    공통 프로토콜 문서 (PROTOCOL.md)
├── docs/               문서 및 9개 언어 README (docs/i18n/)
├── .github/workflows/  CI/CD (APK, MSI, DEB 자동 빌드 및 릴리스)
├── VERSION             현재 시맨틱 버전 (기준 버전)
└── CHANGELOG.md        변경 내역
```

## 🛠️ 로컬 빌드

### Windows (`.msi`)

요구 사항: **.NET SDK 8**, **WiX Toolset 5+** (`dotnet tool install --global wix`).

```powershell
pwsh windows/build-msi.ps1 -Version 0.8.0
# 결과: dist/CompartirArchivosRED-0.8.0.msi
```

### Android (`.apk`)

요구 사항: **JDK 17**, **Android SDK** (또는 Android Studio에서 `android/` 열기).

```bash
cd android
./gradlew assembleDebug
# 결과: android/app/build/outputs/apk/debug/app-debug.apk
```

### Linux (`.deb`)

요구 사항: **.NET SDK 8** 및 `dpkg-deb` (Debian/Ubuntu), 또는 Windows/macOS의 **Docker**.

```bash
dotnet publish linux/src/App/CompartirArchivosRED.Linux.csproj -c Release -r linux-x64 --self-contained true -p:Version=0.8.0 -o linux/publish
linux/packaging/build-deb.sh 0.8.0 "$PWD/linux/publish" "$PWD/dist" "$PWD/linux/packaging/icon.png"
# 결과: dist/CompartirArchivosRED-0.8.0-amd64.deb
```

## 📈 버전 관리

- 버전은 [`VERSION`](../../VERSION)과 [`CHANGELOG.md`](../../CHANGELOG.md)에서 관리됩니다.
- 배포 방법: 버전을 올리고 `vX.Y.Z` 태그를 생성해 푸시하면 GitHub Actions가 APK, MSI, DEB가 포함된 Release를 자동으로 생성합니다.
- **최신 릴리스만 유지:** 새 버전이 배포되면 워크플로우가 이전 릴리스와 태그를 자동으로 삭제합니다.

## 🔒 프로토콜 및 보안

[`shared/protocol/PROTOCOL.md`](../../shared/protocol/PROTOCOL.md)를 참고하세요. 페어링에는 PIN이 필요하며 데이터 채널은 향후 버전에서 TLS로 전환될 예정입니다.

## 📄 라이선스

[MIT](../../LICENSE) © 2026 Jhon Supelano
