# SideKod

> A quiet sidekick on the edge of your screen: clipboard history, snippets, quick note, keep-awake. Windows & macOS.

<img src="docs/sekiller/panel.png" alt="SideKod edge panel" width="262" align="right">

SideKod is a small desktop app made by PROTOKOD. It lives as a thin green line on the edge of your screen. Move the mouse to the line and a panel slides out with your tools. Move the mouse away and the panel hides again.

The app is light: it uses little memory and almost no CPU. It is built with C#, .NET 9 and Avalonia, so one code base works on Windows and macOS.

## Features

| Module | What it does | Shortcut |
| --- | --- | --- |
| Keep screen awake | If you do not touch the mouse or keyboard for some time (30 s to 5 min), it moves the mouse a little, so the screen does not lock. | |
| Quick note | One page of notes. It saves by itself while you type. | Ctrl+Alt+N |
| Clipboard history | Remembers the last 30 texts you copied. Pick one and it is pasted into the app you were using. Pinned items are saved on disk, the rest only in memory. Copies from password managers are not saved. | Ctrl+Alt+V |
| Snippets | Texts you type often (a reply, an email signature). Pick one and it is pasted. | Ctrl+Alt+H |

Other things:

- **Ctrl+Alt+K** opens or closes the panel.
- In the clipboard and snippet window: ↑ ↓ to move, Enter to paste, 1–9 to pick fast, F2 to edit, Del to delete, Esc to close.
- Each shortcut can be turned off in the module settings.
- The line is green when all modules work and red when something stopped.
- Light and dark theme, four languages: English, Azerbaijani, Russian, Turkish.
- There is also a full window with all modules and settings.

On macOS the shortcuts use **Control+Option** instead of Ctrl+Alt.

## Download (Windows)

1. Open the [Releases](../../releases/latest) page.
2. Download `SideKod-<version>-win-x64.exe`.
3. Run it. You do not need to install .NET or anything else.

The file is not signed yet, so Windows SmartScreen may show a warning. Click **More info**, then **Run anyway**. You can check the file with the SHA256 sum next to it on the Releases page.

If you want SideKod to start with Windows, turn on **Start with the system** in Settings.

Requirements: Windows 10 or 11, 64-bit.

## Build from source

You need the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0).

**Windows** (builds, installs to `%LOCALAPPDATA%\Programs\SideKod` and adds shortcuts to the Start menu and desktop):

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File qur.ps1
```

**One-file exe for a release** (the result goes to the `cixis` folder):

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File paket.ps1
```

**macOS** (builds `SideKod.app` and copies it to `/Applications`):

```bash
bash qur-mac.sh
```

macOS support is new and not fully tested yet. To let "Keep screen awake" move the mouse, allow SideKod once in System Settings → Privacy & Security → Accessibility. Auto-paste needs the same permission.

## Where your data is

Everything stays on your computer. SideKod does not send anything to the internet.

| | Windows | macOS |
| --- | --- | --- |
| Settings and data | `%APPDATA%\SideKod` | `~/Library/Application Support/SideKod` |

Files in this folder: `ayarlar.json` (settings), `qeyd.txt` (quick note), `bufer.json` (pinned clipboard items), `hazir.json` (snippets), `xeta.log` (error log).

## Uninstall

1. Quit SideKod: tray icon → Quit.
2. Delete the program: the exe you downloaded, or `%LOCALAPPDATA%\Programs\SideKod` and its shortcuts. On macOS delete `/Applications/SideKod.app`.
3. If you also want to remove your data, delete the folder from the table above.

## For developers

The code and developer notes use Azerbaijani names (for example `Pencere` = window, `Ayarlar` = settings).

- [docs/arxitektura.md](docs/arxitektura.md): architecture, folders, platform layer, settings keys.
- [docs/dizayn.md](docs/dizayn.md): colors, icons, sizes, panel behavior.
- [docs/yeni-modul.md](docs/yeni-modul.md): how to add a new module.
- [CHANGELOG.md](CHANGELOG.md): version history.
