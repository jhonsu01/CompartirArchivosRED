<div align="center">

# 📡 Compartir Archivos RED

[English](./README.en.md) · [Español](../../README.md) · [Português](./README.pt.md) · [Français](./README.fr.md) · [Deutsch](./README.de.md) · **Русский** · [简体中文](./README.zh-CN.md) · [日本語](./README.ja.md) · [한국어](./README.ko.md)

<div align="center">
  <img src="../../assets/banner.png" alt="CompartirArchivosRED Banner" width="100%" />
</div>

**Передача файлов по локальной сети (LAN/WiFi) между Android (смартфон и ТВ), Windows и Linux**
Автоматическое обнаружение · Сопряжение по PIN-коду · Без облака и кабелей

[![Release](https://img.shields.io/github/v/release/jhonsu01/CompartirArchivosRED?label=последняя%20версия)](https://github.com/jhonsu01/CompartirArchivosRED/releases)
[![CI](https://img.shields.io/github/actions/workflow/status/jhonsu01/CompartirArchivosRED/ci.yml?label=CI)](https://github.com/jhonsu01/CompartirArchivosRED/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-informational.svg)](../../LICENSE)

</div>

---

## ✨ Возможности (v0.8.0)

- 🌐 **Мультиязычный интерфейс (9 языков)** на Android/TV, Windows и Linux: *English, Español, Português, Français, Deutsch, Русский, 简体中文, 日本語, 한국어* (автоопределение языка системы + встроенный переключатель языка).
- 🔎 **Автоматическое обнаружение** устройств в одной сети (UDP-рассылка по всем сетевым интерфейсам).
- 🔐 **Безопасное сопряжение по 6-значному PIN-коду** с ограничением срока действия.
- 📤 **Передача файлов по TCP**: несколько файлов, индикатор прогресса, большие файлы и уведомления.
- 📁 **Встроенный файловый менеджер** на Android (открытие/установка `.apk`, перемещение, переименование, удаление и выбор папки приёма), удобный для пульта **Android TV**.
- 🌙 **Тёмная тема** (Material 3 на Android, тёмная тема на Windows и Linux).
- 🖥️📱🐧 **Кроссплатформенность**: **Android / Android TV** (`.apk`), **Windows** (`.msi`) и **Linux** (`-amd64.deb`).

> Дорожная карта: шифрование TLS и история передач. См. [`docs/guia_app_transferencia_archivos.md`](../guia_app_transferencia_archivos.md).

## 📦 Загрузки

Скачайте последнюю версию на странице **[Releases](https://github.com/jhonsu01/CompartirArchivosRED/releases)**:

| Платформа | Файл                                     |
| --------- | ---------------------------------------- |
| Android   | `CompartirArchivosRED-<версия>.apk`      |
| Windows   | `CompartirArchivosRED-<версия>.msi`      |
| Linux     | `CompartirArchivosRED-<версия>-amd64.deb`|

Сборки компилируются и публикуются **автоматически** через GitHub Actions при каждом теге `v*`.

## 🚀 Быстрый старт

1. Установите приложение на оба устройства (в одной сети WiFi/LAN).
2. Откройте его: каждое устройство автоматически появится в списке на другом.
3. На **отправителе** нажмите *Отправить*, выберите файлы и устройство назначения.
4. **Получатель** покажет **PIN-код**; введите его на отправителе для подтверждения.
5. Начнётся передача; файлы сохранятся в папке загрузок получателя.

## 🗂️ Структура репозитория

```
├── android/            Приложение для Android и Android TV (Kotlin + Jetpack Compose)
├── windows/            Приложение для Windows (.NET 8 WPF) + установщик WiX (MSI)
├── linux/              Приложение для Linux (.NET 8 Avalonia) + сборка .deb
├── shared/protocol/    Документированный общий протокол (PROTOCOL.md)
├── docs/               Документация и README на 9 языках (docs/i18n/)
├── .github/workflows/  CI/CD (автосборка и публикация APK, MSI и DEB)
├── VERSION             Текущая семантическая версия
└── CHANGELOG.md        История изменений
```

## 🛠️ Локальная сборка

### Windows (`.msi`)

Требования: **.NET SDK 8**, **WiX Toolset 5+** (`dotnet tool install --global wix`).

```powershell
pwsh windows/build-msi.ps1 -Version 0.8.0
# Результат: dist/CompartirArchivosRED-0.8.0.msi
```

### Android (`.apk`)

Требования: **JDK 17**, **Android SDK** (или открыть `android/` в Android Studio).

```bash
cd android
./gradlew assembleDebug
# Результат: android/app/build/outputs/apk/debug/app-debug.apk
```

### Linux (`.deb`)

Требования: **.NET SDK 8** и `dpkg-deb` (Debian/Ubuntu) либо **Docker** на Windows/macOS.

```bash
dotnet publish linux/src/App/CompartirArchivosRED.Linux.csproj -c Release -r linux-x64 --self-contained true -p:Version=0.8.0 -o linux/publish
linux/packaging/build-deb.sh 0.8.0 "$PWD/linux/publish" "$PWD/dist" "$PWD/linux/packaging/icon.png"
# Результат: dist/CompartirArchivosRED-0.8.0-amd64.deb
```

## 📈 Версионирование

- Версия хранится в [`VERSION`](../../VERSION) и [`CHANGELOG.md`](../../CHANGELOG.md).
- Для выпуска: обновите версию, создайте тег `vX.Y.Z` и отправьте его →
  GitHub Actions соберёт и создаст Release с файлами APK, MSI и DEB.
- **Хранится только последний релиз:** при публикации новой версии workflow
  автоматически удаляет предыдущие релизы и теги.

## 🔒 Протокол и безопасность

См. [`shared/protocol/PROTOCOL.md`](../../shared/protocol/PROTOCOL.md). Сопряжение требует
PIN-код; шифрование канала данных через TLS запланировано в будущей версии.

## 📄 Лицензия

[MIT](../../LICENSE) © 2026 Jhon Supelano
