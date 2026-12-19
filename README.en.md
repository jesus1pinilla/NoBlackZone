![NoBlackZone](assets/banner.png)

# NoBlackZone

Shadow, brightness, contrast, gamma and vibrance profiles for Windows, per monitor and with hotkeys. Made with Escape from Tarkov in mind, but it works with any game.

[Versión en español](README.md)

![Profiles tab](docs/profiles-en.png)

## What it does

- Creates color profiles and applies them with a hotkey.
- The shadows control brightens only dark areas, without washing out the rest of the image.
- Includes a test image to adjust profiles without starting the game, and shares them as a file.
- Each profile can target its own monitor, and each monitor can have a different active profile at the same time.
- When a game starts it can apply a profile and turn HDR off, and it undoes both when the game closes.
- Shows a short on-screen notice when the profile or HDR changes.
- Reapplies the profile if the game or Windows removes it, and cleans up leftover color after a crash.
- Adjust with the sliders or by dragging the curve, and see it right away.
- Shows what is new after an update and keeps a version history.
- Available in English and Spanish.

Install it, or use it as a single portable `.exe`. No administrator rights needed.

## Requirements

Windows 10 or 11 with .NET Framework 4.x (already included). Only tested on Windows 11 with an NVIDIA card. Vibrance works only with NVIDIA and relies on functions NVIDIA does not document: if a driver changes them, the rest of the app keeps working.

## How to use it

1. Download one of the two versions:
   - [**Installer**](https://github.com/jesus1pinilla/NoBlackZone/releases/latest/download/NoBlackZone-Instalador.exe) (recommended): creates shortcuts and can be removed from Windows Apps. To update, run the new installer; your settings are kept.
   - [**Portable**](https://github.com/jesus1pinilla/NoBlackZone/releases/latest/download/NoBlackZone.exe): a single file that runs without installing anything.
2. Open it and choose the default monitor and the language in **Settings**.
3. Use the hotkeys, or change them in **Profiles**: Ctrl+Alt+0 (Default), Ctrl+Alt+9 (Tarkov Low) and Ctrl+Alt+8 (Tarkov Full).
4. Move the sliders to adjust a profile. Nothing is saved until you press **Save changes** or **Save as new**.
5. To make it automatic, add your games in **Games**.

Settings are stored in `NoBlackZone.json`: in `%LOCALAPPDATA%\NoBlackZone` when installed, or next to the `.exe` when portable. The installer copies them from a portable version if it is running. The files are not signed, so Windows SmartScreen may show a warning.

**Internet access:** the app only asks GitHub, at most once a day, whether there is a new version. It does not send your profiles or settings, and never downloads anything by itself. You can turn it off in **Settings**.

## Games and anti-cheat

The app uses Windows and NVIDIA display functions. It does not read or modify the game: it only checks whether its process is running. The on-screen notice is a small, opaque, regular window that you can turn off. Even so, **there is no guarantee** about how each anti-cheat will treat it. Use it at your own risk.

## Build and contribute

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1 -Test
```

Add `-Installer` to build the installer too; it needs [Inno Setup 6](https://jrsoftware.org/isinfo.php).

Issues and pull requests are welcome in English or Spanish.

## License

[MIT](LICENSE). Independent project, not affiliated with Battlestate Games. Names and trademarks belong to their owners.

The game screenshots in `assets/escenas`, also shown in `docs`, belong to each game's creators and are **not** covered by the MIT license. They are included only for adjusting color. If you own the rights and want one removed, open an **Issue**.
