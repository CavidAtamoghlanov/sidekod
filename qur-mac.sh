#!/bin/bash
# SideKod-u macOS-da yığır və /Applications/SideKod.app kimi quraşdırır (köhnə Köməkçi.app silinir). Mac-də işlət: bash qur-mac.sh
# Lazımdır: .NET 9 SDK (https://dot.net). Proqram özündə .NET daşıyır, istifadəçiyə ayrıca lazım deyil.
set -euo pipefail
cd "$(dirname "$0")"
arx=$([ "$(uname -m)" = arm64 ] && echo osx-arm64 || echo osx-x64)
cixis=$(mktemp -d)
dotnet publish SideKod.csproj -c Release -r "$arx" --self-contained true -p:UseAppHost=true -p:DebugType=none -o "$cixis/bin" --nologo -v q

app="$cixis/SideKod.app"
mkdir -p "$app/Contents/MacOS" "$app/Contents/Resources"
cp -R "$cixis/bin/." "$app/Contents/MacOS/"

# İkon: sidekod.ico-dan .icns (sips və iconutil macOS-da var)
ikon="$cixis/sidekod.iconset"; mkdir -p "$ikon"
sips -s format png sidekod.ico --out "$cixis/ikon.png" >/dev/null
for o in 16 32 128 256 512; do
  sips -z $o $o "$cixis/ikon.png" --out "$ikon/icon_${o}x${o}.png" >/dev/null
  sips -z $((o*2)) $((o*2)) "$cixis/ikon.png" --out "$ikon/icon_${o}x${o}@2x.png" >/dev/null
done
iconutil -c icns "$ikon" -o "$app/Contents/Resources/sidekod.icns"

versiya=$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' SideKod.csproj)
cat > "$app/Contents/Info.plist" <<PLIST
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
  <key>CFBundleName</key><string>SideKod</string>
  <key>CFBundleDisplayName</key><string>SideKod</string>
  <key>CFBundleIdentifier</key><string>az.protokod.sidekod</string>
  <key>CFBundleVersion</key><string>$versiya</string>
  <key>CFBundleShortVersionString</key><string>$versiya</string>
  <key>CFBundleExecutable</key><string>SideKod</string>
  <key>CFBundleIconFile</key><string>sidekod</string>
  <key>CFBundlePackageType</key><string>APPL</string>
  <key>LSMinimumSystemVersion</key><string>12.0</string>
  <key>NSHighResolutionCapable</key><true/>
</dict>
</plist>
PLIST

pkill -x Komekci 2>/dev/null || true
pkill -x SideKod 2>/dev/null || true
rm -rf "/Applications/Köməkçi.app" "/Applications/SideKod.app"
cp -R "$app" /Applications/
codesign --force --deep -s - "/Applications/SideKod.app" 2>/dev/null || true
open "/Applications/SideKod.app"
echo "Quraşdırıldı: /Applications/SideKod.app"
echo "Siçanı tərpətmək üçün: Sistem Ayarları → Məxfilik və Təhlükəsizlik → Əlçatanlıq → SideKod (ekran icazəsiz də oyaq qalır)."
