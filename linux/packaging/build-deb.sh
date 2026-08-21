#!/usr/bin/env bash
# Empaqueta la app Avalonia publicada (self-contained linux-x64) en un .deb amd64.
# Uso: build-deb.sh <version> <publish_dir> <out_dir> <icon_png>
set -euo pipefail

VERSION="${1:?falta version}"
PUBLISH_DIR="${2:?falta publish dir}"
OUT_DIR="${3:?falta out dir}"
ICON="${4:?falta icono}"

PKG="compartirarchivosred"
WORK="$(mktemp -d)"
ROOT="$WORK/pkgroot"

mkdir -p "$ROOT/DEBIAN" \
         "$ROOT/opt/$PKG" \
         "$ROOT/usr/bin" \
         "$ROOT/usr/share/applications" \
         "$ROOT/usr/share/icons/hicolor/256x256/apps"

cp -r "$PUBLISH_DIR"/. "$ROOT/opt/$PKG/"
chmod +x "$ROOT/opt/$PKG/CompartirArchivosRED"

cat > "$ROOT/usr/bin/$PKG" <<EOF
#!/bin/sh
exec /opt/$PKG/CompartirArchivosRED "\$@"
EOF
chmod +x "$ROOT/usr/bin/$PKG"

cat > "$ROOT/usr/share/applications/$PKG.desktop" <<EOF
[Desktop Entry]
Type=Application
Name=Compartir Archivos RED
Comment=Transferencia de archivos en red local (LAN/WiFi)
Exec=/opt/$PKG/CompartirArchivosRED
Icon=$PKG
Terminal=false
Categories=Network;FileTransfer;Utility;
EOF

cp "$ICON" "$ROOT/usr/share/icons/hicolor/256x256/apps/$PKG.png"

INSTALLED_SIZE="$(du -sk "$ROOT/opt" "$ROOT/usr" | awk '{s+=$1} END {print s}')"

cat > "$ROOT/DEBIAN/control" <<EOF
Package: $PKG
Version: $VERSION
Section: net
Priority: optional
Architecture: amd64
Maintainer: Jhon Supelano <jhonsu777@gmail.com>
Installed-Size: $INSTALLED_SIZE
Depends: libc6, libx11-6, libice6, libsm6, libfontconfig1, libgl1, libglib2.0-0
Description: Compartir Archivos RED - transferencia de archivos en LAN
 Transferencia de archivos en red local (LAN/WiFi) entre Android y Windows.
 Descubrimiento automatico de dispositivos y emparejamiento por PIN.
EOF

mkdir -p "$OUT_DIR"
DEB="$OUT_DIR/CompartirArchivosRED-$VERSION-amd64.deb"
dpkg-deb --root-owner-group --build "$ROOT" "$DEB"
echo "DEB generado: $DEB"
