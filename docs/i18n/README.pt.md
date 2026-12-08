<div align="center">

# 📡 Compartir Archivos RED

[English](./README.en.md) · [Español](../../README.md) · **Português** · [Français](./README.fr.md) · [Deutsch](./README.de.md) · [Русский](./README.ru.md) · [简体中文](./README.zh-CN.md) · [日本語](./README.ja.md) · [한국어](./README.ko.md)

<div align="center">
  <img src="../../assets/banner.png" alt="CompartirArchivosRED Banner" width="100%" />
</div>

**Transferência de arquivos em rede local (LAN/WiFi) entre Android (celular e TV), Windows e Linux**
Descoberta automática · Pareamento por PIN · Sem nuvem, sem cabos

[![Release](https://img.shields.io/github/v/release/jhonsu01/CompartirArchivosRED?label=última%20versão)](https://github.com/jhonsu01/CompartirArchivosRED/releases)
[![CI](https://img.shields.io/github/actions/workflow/status/jhonsu01/CompartirArchivosRED/ci.yml?label=CI)](https://github.com/jhonsu01/CompartirArchivosRED/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-informational.svg)](../../LICENSE)

</div>

---

## ✨ Recursos (v0.8.0)

- 🌐 **Interface multilíngue (9 idiomas)** no Android/TV, Windows e Linux: *English, Español, Português, Français, Deutsch, Русский, 简体中文, 日本語, 한국어* (detecção automática do idioma do sistema + seletor integrado no app).
- 🔎 **Descoberta automática** de dispositivos na mesma rede (UDP broadcast multi-interface).
- 🔐 **Pareamento seguro por PIN** de 6 dígitos com expiração.
- 📤 **Transferência de arquivos** via TCP: múltiplos arquivos, barra de progresso, arquivos grandes e notificações.
- 📁 **Gerenciador de arquivos interno** no Android (Abrir/instalar `.apk`, Mover, Renomear, Excluir e pasta de recebimento configurável), compatível com controle remoto na **Android TV**.
- 🌙 **Modo escuro** (Material 3 no Android, tema escuro no Windows e Linux).
- 🖥️📱🐧 **Multiplataforma**: cliente **Android / Android TV** (`.apk`), **Windows** (`.msi`) e **Linux** (`-amd64.deb`).

> Roadmap: criptografia TLS e histórico de transferências. Veja [`docs/guia_app_transferencia_archivos.md`](../guia_app_transferencia_archivos.md).

## 📦 Downloads

Baixe a versão mais recente na página de **[Releases](https://github.com/jhonsu01/CompartirArchivosRED/releases)**:

| Plataforma | Arquivo                                  |
| ---------- | ---------------------------------------- |
| Android    | `CompartirArchivosRED-<versão>.apk`      |
| Windows    | `CompartirArchivosRED-<versão>.msi`      |
| Linux      | `CompartirArchivosRED-<versão>-amd64.deb`|

Os binários são compilados e publicados **automaticamente** pelo GitHub Actions em cada tag `v*`.

## 🚀 Uso rápido

1. Instale o app em ambos os dispositivos (mesmo WiFi/LAN).
2. Abra o app: cada dispositivo se anuncia e aparece na lista do outro.
3. No **remetente**, toque em *Enviar*, escolha os arquivos e selecione o dispositivo de destino.
4. O **destinatário** exibe um **PIN**; digite-o no remetente para autorizar.
5. A transferência começa; os arquivos chegam na pasta de downloads do destinatário.

## 🗂️ Estrutura do repositório

```
├── android/            App Android e Android TV (Kotlin + Jetpack Compose)
├── windows/            App Windows (.NET 8 WPF) + instalador WiX (MSI)
├── linux/              App Linux (.NET 8 Avalonia) + empacotamento .deb
├── shared/protocol/    Protocolo comum documentado (PROTOCOL.md)
├── docs/               Documentação e READMEs em 9 idiomas (docs/i18n/)
├── .github/workflows/  CI/CD (build + release automático de APK, MSI e DEB)
├── VERSION             Versão semântica atual (fonte da verdade)
└── CHANGELOG.md        Histórico de alterações
```

## 🛠️ Compilar localmente

### Windows (`.msi`)

Requisitos: **.NET SDK 8**, **WiX Toolset 5+** (`dotnet tool install --global wix`).

```powershell
pwsh windows/build-msi.ps1 -Version 0.8.0
# Resultado: dist/CompartirArchivosRED-0.8.0.msi
```

### Android (`.apk`)

Requisitos: **JDK 17**, **Android SDK** (ou abrir `android/` no Android Studio).

```bash
cd android
./gradlew assembleDebug
# Resultado: android/app/build/outputs/apk/debug/app-debug.apk
```

### Linux (`.deb`)

Requisitos: **.NET SDK 8** e `dpkg-deb` (Debian/Ubuntu), ou **Docker** no Windows/macOS.

```bash
dotnet publish linux/src/App/CompartirArchivosRED.Linux.csproj -c Release -r linux-x64 --self-contained true -p:Version=0.8.0 -o linux/publish
linux/packaging/build-deb.sh 0.8.0 "$PWD/linux/publish" "$PWD/dist" "$PWD/linux/packaging/icon.png"
# Resultado: dist/CompartirArchivosRED-0.8.0-amd64.deb
```

## 📈 Versionamento

- A versão fica em [`VERSION`](../../VERSION) e em [`CHANGELOG.md`](../../CHANGELOG.md).
- Para publicar: atualize a versão, crie a tag `vX.Y.Z` e faça push da tag →
  o GitHub Actions compila e cria a Release com APK, MSI e DEB anexados.
- **Apenas a última release é mantida:** ao publicar uma nova versão, o workflow
  remove automaticamente as releases (e tags) anteriores, mantendo somente a mais recente.

## 🔒 Protocolo e segurança

Veja [`shared/protocol/PROTOCOL.md`](../../shared/protocol/PROTOCOL.md). O pareamento
exige PIN; o canal de dados migrará para TLS em uma versão futura.

## 📄 Licença

[MIT](../../LICENSE) © 2026 Jhon Supelano
