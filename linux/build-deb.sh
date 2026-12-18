#!/usr/bin/env bash
# Builds a system-wide .deb from the release folder made by build-release.sh:
#   dist/orbit-file-manager-<version>-linux-x86_64.deb  →  /opt/orbit, /usr/bin/orbit, menu entry and icons.
#   linux/build-release.sh linux-x64 && linux/build-deb.sh
# Needs dpkg-deb and fakeroot, plus python3-pil (or ImageMagick) to make the smaller icon sizes.
set -euo pipefail
here=$(cd "$(dirname "$0")" && pwd)
root=$(cd "$here/.." && pwd)
version=$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' "$here/Orbit.Linux.csproj" | head -1)
debversion="${DEB_VERSION:-$version+ptbr1}"
src="$root/dist/Orbit-$version-linux-x64"
out="$root/dist/orbit-file-manager-$version-linux-x86_64.deb"
[ -x "$src/orbit" ] || { echo "Run linux/build-release.sh linux-x64 first ($src is missing)." >&2; exit 1; }

stage=$(mktemp -d)
trap 'rm -rf "$stage"' EXIT
pkg="$stage/orbit-file-manager"
mkdir -p "$pkg/DEBIAN" "$pkg/opt/orbit" "$pkg/usr/bin" "$pkg/usr/share/applications" "$pkg/usr/share/pixmaps" "$pkg/usr/share/doc/orbit-file-manager"

# the app (install.sh / uninstall.sh are for the per-user tarball install, not for a system package)
cp -r "$src/Assets" "$src/icons" "$src/licences" "$src/orbit" "$src/orbit.png" "$src/LICENSE" "$src/THIRD-PARTY-NOTICES.txt" "$pkg/opt/orbit/"
ln -s /opt/orbit/orbit "$pkg/usr/bin/orbit"

# icons: several sizes for the dock, the app grid and the window switcher
resize() {
  if python3 -c 'import PIL' 2>/dev/null; then
    python3 -I -c "import sys;from PIL import Image;Image.open(sys.argv[1]).convert('RGBA').resize((int(sys.argv[3]),)*2,Image.LANCZOS).save(sys.argv[2])" "$1" "$2" "$3"
  elif command -v magick >/dev/null; then magick "$1" -resize "$3x$3" "$2"
  else cp "$1" "$2"; fi
}
for s in 48 64 128; do
  mkdir -p "$pkg/usr/share/icons/hicolor/${s}x${s}/apps"
  resize "$src/orbit.png" "$pkg/usr/share/icons/hicolor/${s}x${s}/apps/orbit-file-manager.png" "$s"
done
mkdir -p "$pkg/usr/share/icons/hicolor/256x256/apps"
cp "$src/orbit.png" "$pkg/usr/share/icons/hicolor/256x256/apps/orbit-file-manager.png"
cp "$src/orbit.png" "$pkg/usr/share/pixmaps/orbit-file-manager.png"

# menu entry: the icon by full path, so GNOME's dock always finds it
sed -e 's|@BIN@|/opt/orbit/orbit|g' -e 's|^Icon=.*|Icon=/usr/share/icons/hicolor/256x256/apps/orbit-file-manager.png|' \
  "$src/orbit.desktop" > "$pkg/usr/share/applications/orbit-file-manager.desktop"

# docs
for f in README.md CHANGELOG.md; do [ -f "$root/$f" ] && cp "$root/$f" "$pkg/usr/share/doc/orbit-file-manager/"; done
{
  echo "Format: https://www.debian.org/doc/packaging-manuals/copyright-format/1.0/"
  echo "Upstream-Name: Orbit File Manager"
  echo "Source: https://github.com/danny19862025/orbit-file-manager"
  echo
  echo "Files: *"
  echo "Copyright: danny19862025 and contributors"
  echo "License: MIT"
  sed 's/^$/./; s/^/ /' "$root/LICENSE"
  echo " ."
  echo " Third-party components: see /opt/orbit/THIRD-PARTY-NOTICES.txt and /opt/orbit/licences/"
} > "$pkg/usr/share/doc/orbit-file-manager/copyright"

find "$pkg" -type d -exec chmod 755 {} +
find "$pkg" -type f -exec chmod 644 {} +
chmod 755 "$pkg/opt/orbit/orbit"

cat > "$pkg/DEBIAN/control" <<EOF
Package: orbit-file-manager
Version: $debversion
Architecture: amd64
Maintainer: ${DEB_MAINTAINER:-Orbit pt-BR <orbit-ptbr@localhost>}
Installed-Size: $(du -sk --exclude=DEBIAN "$pkg" | cut -f1)
Depends: libc6, libgcc-s1, libstdc++6, zlib1g, libssl3t64 | libssl3, libicu78 | libicu77 | libicu76 | libicu74 | libicu72 | libicu70, libfontconfig1, libx11-6, libice6, libsm6, libxrandr2, libxi6, libxcursor1
Recommends: gvfs-backends, udisks2, xdg-utils
Suggests: mpv, ffmpeg, poppler-utils, imagemagick, rclone, fuse3, kdeconnect
Section: utils
Priority: optional
Homepage: https://github.com/danny19862025/orbit-file-manager
Description: Gerenciador de arquivos rápido e moderno (edição em português do Brasil)
 Orbit é um gerenciador de arquivos com abas, quatro modos de exibição
 (grade, detalhes, colunas e árvore), pesquisa instantânea, pré-visualização,
 arquivos compactados, visão dividida, pastas de rede e na nuvem, temas e
 pacotes de ícones.
 .
 Esta edição traz a interface traduzida para português do Brasil. Ela segue
 o idioma do sistema: em outros idiomas, o Orbit aparece em inglês.
EOF

rm -f "$out"
fakeroot dpkg-deb --build --root-owner-group -Zxz "$pkg" "$out" >/dev/null
(cd "$root/dist" && sha256sum "$(basename "$out")" > "$(basename "$out").sha256")
echo "Built dist/$(basename "$out")"
