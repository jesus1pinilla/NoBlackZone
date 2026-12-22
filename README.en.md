![NoBlackZone](assets/banner.png)

# NoBlackZone

Shadow, brightness, contrast, gamma and vibrance profiles for Windows, per monitor and with keyboard shortcuts. Designed for Escape from Tarkov and compatible with any game.

[Versión en español](README.md)

![Profiles tab](docs/profiles-en.png)

## Features

- Creates color profiles and applies them with a keyboard shortcut.
- General shortcuts apply the next profile, reset the color and adjust shadows and gamma without opening the window.
- Each profile can set the color temperature, from cool to warm.
- The shadows control brightens only dark areas, leaving the rest of the image unchanged.
- Includes a test image to adjust profiles without starting the game, and shares them as a file.
- Each profile can target its own monitor, and each monitor can have a different active profile at the same time.
- When a game starts it can apply a profile and turn HDR off, and restores both when the game closes.
- Shows an on-screen notification when the profile or HDR changes.
- Reapplies the profile if the game or Windows removes it, and the original color after an unexpected shutdown.
- Real-time adjustment with sliders or by dragging the color curve.
- Guided tutorial, automatic updates and built-in version history.
- Available in English and Spanish.

Available with an installer or as a single portable `.exe` file. Administrator rights are not required.

## Requirements

Windows 10 or 11 with .NET Framework 4.x (already included). Only tested on Windows 11 with an NVIDIA card. Vibrance works only with NVIDIA and relies on functions NVIDIA does not document: if a driver changes them, the other features are not affected.

## Usage

1. Download one of the two versions:
   - [**Installer**](https://github.com/jesus1pinilla/NoBlackZone/releases/latest/download/NoBlackZone-Instalador.exe) (recommended): creates shortcuts and can be removed from Windows Apps. Settings are kept when updating.
   - [**Portable**](https://github.com/jesus1pinilla/NoBlackZone/releases/latest/download/NoBlackZone.exe): a single file that runs without installing anything.
2. Open it and choose the default monitor and the language in **Settings**.
3. Use the initial keyboard shortcuts or change them in **Profiles**: Ctrl+Alt+0 (Default), Ctrl+Alt+9 (Tarkov Low) and Ctrl+Alt+8 (Tarkov Full).
4. Adjust a profile with the sliders or the curve. Changes are not saved until you select **Save changes** or **Save as new**.
5. For automatic activation, add the games in **Games**.

Settings are stored in `NoBlackZone.json`: in `%LOCALAPPDATA%\NoBlackZone` when installed, or next to the `.exe` when portable. The installer copies them from a portable version if it is running. The files are not signed, so Windows SmartScreen may show a warning.

**Activity log:** `NoBlackZone.log`, in the same folder as the settings, records starts, profile and HDR changes, configured games that are detected and errors. It is not sent anywhere and can be opened from **Settings > Open log**.

**Internet connection:** the application checks GitHub for a new version when it starts and once a day while it stays open. If there is a new version at startup, it must be installed to continue; if the update fails or there is no connection, the application can still be used. The download is verified with its SHA-256 hash. Profiles and settings are not sent.

## Games and anti-cheat

The application uses Windows and NVIDIA display functions. It does not read or modify the game: it only checks whether its process is running. The on-screen notification is a small, opaque, standard window that can be turned off. However, **there is no guarantee** about how each anti-cheat will treat it. Use it at your own risk.

## Build and contribute

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1 -Test
```

The `-Installer` option also builds the installer and requires [Inno Setup 6](https://jrsoftware.org/isinfo.php).

Issues and pull requests are welcome in English or Spanish.

## License

[MIT](LICENSE). Independent project, not affiliated with Battlestate Games. Names and trademarks belong to their owners.

The game screenshots in `assets/escenas`, also shown in `docs`, belong to each game's creators and are **not** covered by the MIT license. They are included only for adjusting color. Rights holders can request removal through an **Issue**.
