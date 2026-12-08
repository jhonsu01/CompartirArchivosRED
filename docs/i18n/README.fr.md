<div align="center">

# 📡 Compartir Archivos RED

[English](./README.en.md) · [Español](../../README.md) · [Português](./README.pt.md) · **Français** · [Deutsch](./README.de.md) · [Русский](./README.ru.md) · [简体中文](./README.zh-CN.md) · [日本語](./README.ja.md) · [한국어](./README.ko.md)

<div align="center">
  <img src="../../assets/banner.png" alt="CompartirArchivosRED Banner" width="100%" />
</div>

**Transfert de fichiers sur réseau local (LAN/WiFi) entre Android (mobile et TV), Windows et Linux**
Découverte automatique · Appairage par code PIN · Sans cloud, sans câbles

[![Release](https://img.shields.io/github/v/release/jhonsu01/CompartirArchivosRED?label=dernière%20version)](https://github.com/jhonsu01/CompartirArchivosRED/releases)
[![CI](https://img.shields.io/github/actions/workflow/status/jhonsu01/CompartirArchivosRED/ci.yml?label=CI)](https://github.com/jhonsu01/CompartirArchivosRED/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-informational.svg)](../../LICENSE)

</div>

---

## ✨ Fonctionnalités (v0.8.0)

- 🌐 **Interface multilingue (9 langues)** sur Android/TV, Windows et Linux : *English, Español, Português, Français, Deutsch, Русский, 简体中文, 日本語, 한국어* (détection automatique de la langue système + sélecteur intégré).
- 🔎 **Découverte automatique** des appareils sur le même réseau (diffusion UDP multi-interface).
- 🔐 **Appairage sécurisé par code PIN** à 6 chiffres avec expiration.
- 📤 **Transfert de fichiers** par TCP : fichiers multiples, barre de progression, gros fichiers et notifications.
- 📁 **Gestionnaire de fichiers intégré** sur Android (Ouvrir/installer `.apk`, Déplacer, Renommer, Supprimer et dossier de réception configurable), compatible avec la télécommande sur **Android TV**.
- 🌙 **Mode sombre** (Material 3 sur Android, thème sombre sur Windows et Linux).
- 🖥️📱🐧 **Multiplateforme** : client **Android / Android TV** (`.apk`), **Windows** (`.msi`) et **Linux** (`-amd64.deb`).

> Feuille de route : chiffrement TLS et historique des transferts. Voir [`docs/guia_app_transferencia_archivos.md`](../guia_app_transferencia_archivos.md).

## 📦 Téléchargements

Téléchargez la dernière version depuis la page **[Releases](https://github.com/jhonsu01/CompartirArchivosRED/releases)** :

| Plateforme | Fichier                                   |
| ---------- | ----------------------------------------- |
| Android    | `CompartirArchivosRED-<version>.apk`      |
| Windows    | `CompartirArchivosRED-<version>.msi`      |
| Linux      | `CompartirArchivosRED-<version>-amd64.deb`|

Les binaires sont compilés et publiés **automatiquement** par GitHub Actions à chaque tag `v*`.

## 🚀 Démarrage rapide

1. Installez l'application sur les deux appareils (même WiFi/LAN).
2. Ouvrez-la : chaque appareil s'annonce et apparaît dans la liste de l'autre.
3. Sur l'**expéditeur**, cliquez sur *Envoyer*, choisissez les fichiers et sélectionnez l'appareil destinataire.
4. Le **destinataire** affiche un **code PIN** ; saisissez-le sur l'expéditeur pour autoriser.
5. Le transfert démarre ; les fichiers arrivent dans le dossier de téléchargement du destinataire.

## 🗂️ Structure du dépôt

```
├── android/            App Android et Android TV (Kotlin + Jetpack Compose)
├── windows/            App Windows (.NET 8 WPF) + installateur WiX (MSI)
├── linux/              App Linux (.NET 8 Avalonia) + empaquetage .deb
├── shared/protocol/    Protocole commun documenté (PROTOCOL.md)
├── docs/               Documentation et README en 9 langues (docs/i18n/)
├── .github/workflows/  CI/CD (build + release automatique APK, MSI et DEB)
├── VERSION             Version sémantique actuelle (source de vérité)
└── CHANGELOG.md        Historique des modifications
```

## 🛠️ Compiler localement

### Windows (`.msi`)

Prérequis : **.NET SDK 8**, **WiX Toolset 5+** (`dotnet tool install --global wix`).

```powershell
pwsh windows/build-msi.ps1 -Version 0.8.0
# Résultat : dist/CompartirArchivosRED-0.8.0.msi
```

### Android (`.apk`)

Prérequis : **JDK 17**, **Android SDK** (ou ouvrir `android/` dans Android Studio).

```bash
cd android
./gradlew assembleDebug
# Résultat : android/app/build/outputs/apk/debug/app-debug.apk
```

### Linux (`.deb`)

Prérequis : **.NET SDK 8** et `dpkg-deb` (Debian/Ubuntu), ou **Docker** sous Windows/macOS.

```bash
dotnet publish linux/src/App/CompartirArchivosRED.Linux.csproj -c Release -r linux-x64 --self-contained true -p:Version=0.8.0 -o linux/publish
linux/packaging/build-deb.sh 0.8.0 "$PWD/linux/publish" "$PWD/dist" "$PWD/linux/packaging/icon.png"
# Résultat : dist/CompartirArchivosRED-0.8.0-amd64.deb
```

## 📈 Gestion des versions

- La version est définie dans [`VERSION`](../../VERSION) et [`CHANGELOG.md`](../../CHANGELOG.md).
- Pour publier : incrémentez la version, créez le tag `vX.Y.Z` et poussez-le →
  GitHub Actions compile et publie la Release avec l'APK, le MSI et le DEB joints.
- **Seule la dernière release est conservée :** lors de la publication d'une nouvelle version,
  le workflow supprime automatiquement les releases (et tags) précédentes.

## 🔒 Protocole et sécurité

Voir [`shared/protocol/PROTOCOL.md`](../../shared/protocol/PROTOCOL.md). L'appairage requiert
un code PIN ; le canal de données passera à TLS dans une future version.

## 📄 Licence

[MIT](../../LICENSE) © 2026 Jhon Supelano
