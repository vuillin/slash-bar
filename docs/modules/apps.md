# Apps — App launcher

Open any installed app by typing part of its name. No prefix needed.

## Syntax

```
<app name, part of it, or initials>
```

Type in the bar, pick a line in the **Apps** block, press `Enter`.

## Matching

Results are ranked by how well the name matches (best first):

| You type | App | Match |
|----------|-----|-------|
| `notepad` | Notepad | exact name |
| `vis` | Visual Studio Code | start of the name |
| `code` | Visual Studio Code | start of a word |
| `vsc` | Visual Studio Code | initials |
| `stud` | Visual Studio Code | inside the name |
| `vscd` | Visual Studio Code | letters in order |

Same level → shorter name first, then alphabetical. Case is ignored.

## Keys

| Key | Action |
|-----|--------|
| `↑` / `↓` | Move through modules and apps |
| `Tab` / click | Fill the bar with the app name |
| `Enter` | Open the highlighted app |

## Behavior

- Modules win: if your text starts with a module prefix (`calc 2+2`, `color`), the module runs, not an app.
- Up to 5 apps are listed (3 when modules are shown too).
- Unknown text + `Enter` → "No app found" toast.
- Launched apps are added to the command history.
- Cancelling an admin (UAC) prompt is not an error.

## Sources

Indexed in the background at startup:

1. Start Menu shortcuts (`.lnk`) — yours and all users'
2. `shell:AppsFolder` — Microsoft Store / packaged apps (Calculator, Settings, Terminal…)

Same name in both → the Start Menu shortcut is used. Uninstallers are skipped.

Apps installed while SlashBar is running appear after a restart.
