<div align="center">

# 📡 Compartir Archivos RED

[English](docs/i18n/README.en.md) · **Español** · [Português](docs/i18n/README.pt.md) · [Français](docs/i18n/README.fr.md) · [Deutsch](docs/i18n/README.de.md) · [Русский](docs/i18n/README.ru.md) · [简体中文](docs/i18n/README.zh-CN.md) · [日本語](docs/i18n/README.ja.md) · [한국어](docs/i18n/README.ko.md)

<div align="center">
  <img src="./assets/banner.png" alt="CompartirArchivosRED Banner" width="100%" />
</div>

**Transferencia de archivos en red local (LAN/WiFi) entre Android (móvil y TV), Windows y Linux**
Descubrimiento automático · Emparejamiento por PIN · Sin nube, sin cables

[![Release](https://img.shields.io/github/v/release/jhonsu01/CompartirArchivosRED?label=última%20versión)](https://github.com/jhonsu01/CompartirArchivosRED/releases)
[![CI](https://img.shields.io/github/actions/workflow/status/jhonsu01/CompartirArchivosRED/ci.yml?label=CI)](https://github.com/jhonsu01/CompartirArchivosRED/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-informational.svg)](LICENSE)

</div>

---

## ✨ Características (v0.8.0)

- 🌐 **Interfaz multidioma (9 idiomas)** en Android/TV, Windows y Linux: *English, Español, Português, Français, Deutsch, Русский, 简体中文, 日本語, 한국어* (detección automática del idioma del sistema + selector integrado en la app).
- 🔎 **Descubrimiento automático** de dispositivos en la misma red (UDP broadcast multinterfaz).
- 🔐 **Emparejamiento seguro por PIN** de 6 dígitos con expiración.
- 📤 **Transferencia de archivos** por TCP: múltiples archivos, barra de progreso, archivos grandes y notificaciones.
- 📁 **Administrador de archivos interno** en Android (Abrir/instalar `.apk`, Mover, Renombrar, Borrar y carpeta de recepción configurable), compatible con control remoto en **Android TV**.
- 🌙 **Modo oscuro** (Material 3 en Android, tema oscuro en Windows y Linux).
- 🖥️📱🐧 **Multiplataforma**: cliente **Android / Android TV** (`.apk`), **Windows** (`.msi`) y **Linux** (`-amd64.deb`).

> Roadmap: cifrado TLS e historial de transferencias. Ver [`docs/guia_app_transferencia_archivos.md`](docs/guia_app_transferencia_archivos.md).

## 📦 Descargas

Descarga la última versión desde la página de **[Releases](https://github.com/jhonsu01/CompartirArchivosRED/releases)**:

| Plataforma | Archivo                                   |
| ---------- | ----------------------------------------- |
| Android    | `CompartirArchivosRED-<versión>.apk`      |
| Windows    | `CompartirArchivosRED-<versión>.msi`      |
| Linux      | `CompartirArchivosRED-<versión>-amd64.deb`|

Los binarios se compilan y publican **automáticamente** por GitHub Actions en cada tag `v*`.

## 🚀 Uso rápido

1. Instala la app en ambos dispositivos (mismo WiFi/LAN).
2. Ábrela: cada dispositivo se anuncia y aparece en la lista del otro.
3. En el **emisor**, pulsa *Enviar*, elige archivos y selecciona el dispositivo destino.
4. El **receptor** muestra un **PIN**; escríbelo en el emisor para autorizar.
5. La transferencia comienza; los archivos llegan a la carpeta de descargas del receptor.

## 🗂️ Estructura del repositorio

```
├── android/            App Android y Android TV (Kotlin + Jetpack Compose)
├── windows/            App Windows (.NET 8 WPF) + instalador WiX (MSI)
├── linux/              App Linux (.NET 8 Avalonia) + empaquetado .deb
├── shared/protocol/    Protocolo común documentado (PROTOCOL.md)
├── docs/               Documentación y READMEs en 9 idiomas (docs/i18n/)
├── .github/workflows/  CI/CD (build + release automático de APK, MSI y DEB)
├── VERSION             Versión semántica actual (fuente de verdad)
└── CHANGELOG.md        Historial de cambios
```

## 🛠️ Compilar localmente

### Windows (`.msi`)

Requisitos: **.NET SDK 8**, **WiX Toolset 5+** (`dotnet tool install --global wix`).

```powershell
pwsh windows/build-msi.ps1 -Version 0.8.0
# Resultado: dist/CompartirArchivosRED-0.8.0.msi
```

### Android (`.apk`)

Requisitos: **JDK 17**, **Android SDK** (o abrir `android/` en Android Studio).

```bash
cd android
./gradlew assembleDebug
# Resultado: android/app/build/outputs/apk/debug/app-debug.apk
```

### Linux (`.deb`)

Requisitos: **.NET SDK 8** y `dpkg-deb` (Debian/Ubuntu), o **Docker** desde Windows/macOS.

```bash
dotnet publish linux/src/App/CompartirArchivosRED.Linux.csproj -c Release -r linux-x64 --self-contained true -p:Version=0.8.0 -o linux/publish
linux/packaging/build-deb.sh 0.8.0 "$PWD/linux/publish" "$PWD/dist" "$PWD/linux/packaging/icon.png"
# Resultado: dist/CompartirArchivosRED-0.8.0-amd64.deb
```

## 📈 Versionado

- La versión vive en [`VERSION`](VERSION) y en [`CHANGELOG.md`](CHANGELOG.md).
- Para publicar: sube la versión, crea el tag `vX.Y.Z` y haz push del tag →
  GitHub Actions compila y crea la Release con el APK, el MSI y el DEB adjuntos.
- **Solo se mantiene la última release:** al publicar una nueva versión, el workflow
  elimina automáticamente las releases (y tags) anteriores, dejando únicamente la más reciente.

## 🔒 Protocolo y seguridad

Ver [`shared/protocol/PROTOCOL.md`](shared/protocol/PROTOCOL.md). El emparejamiento
requiere PIN; el canal de datos se moverá a TLS en una versión futura.

## 📄 Licencia

[MIT](LICENSE) © 2026 Jhon Supelano
