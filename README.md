<div align="center">

# WheelExec
<img width="728" height="593" alt="image" src="https://github.com/user-attachments/assets/cbfe8258-971d-463e-a0fe-257a87d2f7f5" />

**A modern Roblox Luau script executor built on top of the Cosmic API.**  
*UI by ServerSadzz*

![.NET](https://img.shields.io/badge/.NET%208-WPF-512BD4?style=flat-square)
![Platform](https://img.shields.io/badge/Platform-Windows-0078D6?style=flat-square)

</div>

---

## Overview

WheelExec is a Roblox script executor with a floating-window WPF interface, a full Monaco code editor, multi-tab support, script file management, a built-in Script Hub powered by ScriptBlox, multi-client management, hotkeys, Discord Rich Presence, and deep theming.

All windows are chromeless, borderless, and animated. Configuration saves automatically to `C:\Cosmic\WheelUi_Config.json`.

---

## Features

| Feature | Description |
|---|---|
| Monaco Editor | Full VS Code-based editor with Lua/Luau syntax highlighting and cursor tracking |
| Multi-Tab | Open multiple scripts in tabs, rename, close, and navigate between them |
| Inject & Execute | One-click inject into all Roblox instances, execute to all clients or a specific one |
| File Manager | Built-in Scripts, Workspace, and AutoExec folder browsers inside the editor |
| AutoExec Toggle | Enable/disable scripts by moving them between `AutoExec` and `AutoExecDisabled` folders |
| Script Hub | Browse ScriptBlox — Trending, Recent, and Search — and open directly into the editor |
| Client Manager | View all connected Roblox clients with their resolved Roblox usernames |
| Themes | 4 built-in themes plus a fully customizable theme with a per-color hex picker |
| Hotkeys | Global configurable hotkeys for Execute, New Tab, Next Tab, Save, Open File, and Inject |
| Discord RPC | Rich Presence showing connected client count, with optional custom status lines |
| Always on Top | Pin all windows above other apps |
| Auto Save | Automatically saves active script to Scripts, Workspace, AutoExec, or a custom path |

---

## Windows

WheelExec uses a sidebar navigation with independent floating windows.

| Window | Description |
|---|---|
| Home | Quick actions (Inject, Script Hub shortcut), connection status and client info |
| Editor | Monaco editor with tabs, file manager panel, toolbar, and auto-save |
| Script Hub | ScriptBlox browser — Trending, Recent, Search with one-click open or copy |
| Client Manager | Lists all connected clients by PID and Roblox username |
| Settings | All configuration options organized in tabs |
| Sidebar | Persistent navigation bar — toggle any window from here |

---

## Hotkeys

All hotkeys are fully configurable in **Settings > Hotkeys**. Supports Ctrl, Alt, and Shift modifiers.

| Action | Description |
|---|---|
| Execute | Run the active script on all connected clients |
| New Tab | Open a blank editor tab |
| Next Tab | Switch to the next tab |
| Save File | Save the active tab to disk |
| Open File | Open a `.lua` / `.luau` / `.txt` file into a new tab |
| Inject | Inject into all running Roblox processes |

---

## Themes

| Theme | Description |
|---|---|
| Dark | Deep navy blacks with blue accent — the default |
| Purple | Dark base with violet/purple accents |
| Crimson | Dark base with blood-red accents |
| WhitePurple | Softer mid-purple with lighter text |
| Custom | Fully editable — set every palette color individually via hex picker |

---

## File Structure

WheelExec manages files under `C:\Cosmic\`:

```
C:\Cosmic\
  Scripts\              general script storage
  Workspace\            active working scripts
  AutoExec\             scripts that run automatically on inject (enabled)
  AutoExecDisabled\     scripts toggled off (skipped on inject)
  Wheel_Tabs.json       saved editor tabs
  WheelUi_Config.json   all UI and executor settings
```

Hotkeys are saved separately at:

```
%AppData%\WheelExec\hotkeys.json
```

---

## AutoExec

Scripts placed in `C:\Cosmic\AutoExec\` run automatically when a client connects.

Inside the **Editor > AutoExec** panel, each script has a toggle switch:

- **On** — file lives in `AutoExec\` and will execute on inject
- **Off** — file is moved to `AutoExecDisabled\` and skipped on inject

Toggling physically moves the file between the two folders. No config entries needed.

---

## Settings Reference

| Setting | Default | Description |
|---|---|---|
| Auto Inject | Off | Automatically inject when Roblox is detected |
| Always on Top | Off | Keep all windows above other applications |
| Theme | Dark | Active color theme |
| Unlock FPS | Off | Remove Roblox FPS cap |
| Max FPS | 60 | Target FPS when cap is active |
| Discord RPC | On | Show Rich Presence in Discord |
| Discord Custom | Off | Use custom status lines instead of client count |
| Auto Save | Off | Automatically save the active script on changes |
| Auto Save Delay | 1500ms | Debounce delay before auto-save triggers |
| Auto Save Folder | Scripts | Target folder for auto-save |
| Editor Background | Off | Custom image behind the Monaco editor |
| Editor BG Opacity | 0.18 | Transparency of the background image |

---

## Script Hub

The Script Hub connects to the ScriptBlox API and displays scripts in a card grid.

- **Trending** — most popular scripts right now
- **Recent** — latest uploaded free scripts
- **Search** — search by keyword

Clicking **Open** fetches the full Lua source from rawscripts.net and opens it in a new editor tab.  
Clicking **Copy** copies the full script source to your clipboard.

---

## Building

Requirements: **.NET 8 SDK**, Windows only.

```bash
cd WheelRMKK
dotnet run
```

To publish as a single self-contained executable:

```bash
dotnet publish -c Release
```

---

## Dependencies

| Package | Version | Purpose |
|---|---|---|
| Microsoft.Web.WebView2 | 1.0.2478.35 | Monaco editor host |
| DiscordRichPresence | 1.0.150 | Discord Rich Presence |
| System.Drawing.Common | 8.0.0 | WebView2 transparent background |

---

<div align="center">

WheelExec — UI by ServerSadzz · Cosmic API

</div>
