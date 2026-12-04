# SlashBar

A Windows shortcut bar. Type a command and run it — with icon rails, side panels, and history.

## Install (users)

1. Download the zip from the [latest Release](https://github.com/vuillin/slash-bar/releases/latest) (`SlashBar-v*-win-x64.zip`).
2. Extract the folder.
3. Run `SlashBar.exe`.

No .NET install required (self-contained build).

## Interface

Press `Ctrl+Space` (default; remappable in Settings) to show the bar at the bottom of the screen (the monitor under the mouse cursor).

**Bar** — type a command (e.g. `calc 2+2`, `web docs`) or **any app name** (e.g. `vsc`, `calcu`); suggestions appear below — modules on top, apps in a separate **Apps** block. `Tab` or a **click** completes, `Enter` runs the highlighted line (an app opens directly). `↑` / `↓` cycle suggestions / parameters first, then **command history**.

**Rails** — icons on each side of the bar open common tools:
- left: Color Picker, Weather, Calendar
- right: Memo, Clipboard

**Panels** — Memo, Color, Clip, Weather, Calendar, and Settings open as docked side panels (several can stay open). Drag the header to detach. The yellow traffic-light minimizes a panel to a bottom-left icon shelf (click to restore); red closes. They also open via command (`memo`, `color`, `clip`, `weather`, `calendar`, `settings`). The Settings gear sits to the right of the `esc` badge on the bar. In Settings you can set weather defaults, **remap hotkeys**, and switch **Light / Dark** theme.

**Tray** — SlashBar stays in the notification area. Left-click shows the bar. Right-click: Show bar, Calendar, Settings, Quit.

**History** — clipboard and picked colors keep a history in their panels (clipboard entries show a content-type icon). Bar commands can be replayed with the arrow keys.

## Shortcuts

Defaults (change under Settings → Hotkeys; click a shortcut, press a new combo, or reset):

| Key | Action |
|-----|--------|
| `Ctrl+Space` | Open / close the bar |
| `Ctrl+Shift+A` | Pin / unpin the foreground window (always on top) |
| `Ctrl+Shift+Q` | Quit |
| `Esc` | Close |
| `Tab` | Complete the selected command or parameter |
| Click suggestion | Same as `Tab` |
| `↑` / `↓` | Cycle suggestions / parameters, then command history |
| `Enter` | Run the highlighted command / open the highlighted app |

## Modules

See [docs/](docs/README.md).

## Changelog

See [CHANGELOG.md](CHANGELOG.md).

## Development

Prerequisite: [.NET SDK](https://dotnet.microsoft.com/download) (Windows), compatible with `net10.0-windows`.

```powershell
cd SlashBar
.\run.ps1
```

Or directly:

```powershell
cd SlashBar
dotnet run
```

To build a local Release zip (same layout as CI):

```powershell
cd SlashBar
.\publish.ps1
```

The zip is written to `publish/SlashBar-v*-win-x64.zip`. GitHub Releases are created automatically when you push a `v*` tag (e.g. `v1.0.0`).

## License

[MIT](LICENSE) — Copyright (c) 2026 Thomas Vuillin.
