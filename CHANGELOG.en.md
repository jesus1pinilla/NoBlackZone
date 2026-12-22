# Changelog

The application displays this file in its Versions tab. The Spanish version is [CHANGELOG.md](CHANGELOG.md): both must list the same changes.

## [1.6]

### Added
- Color temperature for each profile, from cool to warm.
- Shortcuts tab, with general shortcuts to apply the next profile, reset the color and change the shadows and gamma.
- Quick adjustment: the shadows and gamma shortcuts change the applied profile without opening the window and show the value on screen. Changes are not saved automatically.
- Activity log with profile and HDR changes, to help diagnose errors. It is stored only on the computer and can be opened from Settings.
- New tutorial steps for these features.

### Fixed
- On first start, the required update is shown before the tutorial.
- The status at the bottom of the window changes language with the rest of the application.

## [1.5]

### Added
- Automatic update: the application checks for a new version when it starts and, if there is one, it must be installed to continue. Download, verification, installation and restart are automatic, in both the installed and portable versions.
- Guided tutorial of the main features on first start, which can be repeated from Settings.
- Interactive color curve: each point controls one setting (shadows, gamma, brightness or contrast) and stays in sync with its slider. Double-clicking a point restores its neutral value.
- Summary of changes the first time the application starts after an update.
- Versions tab, with the change history.
- Context menu for each profile, with a right click or the Menu key: apply, rename, change the keyboard shortcut, assign to a game, duplicate, export, reorder and delete.
- Keys in the profile list: Enter applies the profile, F2 renames it and Delete deletes it.

### Changed
- The window can be resized and maximized, and keeps its size between sessions.
- The test image is now part of the Profiles tab, in higher resolution, and is displayed automatically when the window is maximized. If the profile is applied to another monitor, this is indicated and the window can be moved there.
- Complete review of the application and installer texts.
- New version numbering. Versions 2.0, 2.1, 2.2 and 2.2.1 become 1.2, 1.3, 1.4 and 1.4.1.

## [1.4.1]

### Changed
- The initial profiles are named Default, Tarkov Low and Tarkov Full. This only affects new installations.

### Fixed
- Preliminary copies of version 1.4 did not receive the new version notification.

## [1.4]

### Added
- Profile export and import using `.nbz` files. Importing allows selecting the profiles and does not replace existing ones.
- Test image to adjust profiles without starting the game: an Escape from Tarkov screenshot or an illustration, with comparison without a profile.
- New version notification. GitHub is queried at most once a day, never while a configured game is running, and the check can be turned off. Nothing is downloaded or installed automatically.

## [1.3]

### Added
- Installer in English and Spanish, with no administrator rights. It keeps the settings of the portable version if it is running, updates the existing installation and can be uninstalled from Windows Apps.

### Changed
- The installed version stores its settings in the user folder. The portable version keeps them in the folder of the `.exe` file.

## [1.2]

### Added
- Shadows control, which brightens only the dark areas of the image.
- Vibrance (*digital vibrance*) per profile on NVIDIA cards. Resetting the color restores the original value.
- Games tab, with a profile and HDR options for each game.
- Per-monitor profiles, with an independent active profile on each one.
- Interface in English and Spanish.
- Recovery after an unexpected shutdown: the original color is restored when the application starts.
- On-screen notification when the profile or HDR changes, with a configurable position and the option to turn it off.

### Changed
- The sliders do not save the profile automatically. Changes can be saved, saved as a new profile or discarded.
- Settings from earlier versions are converted automatically.
- Extreme curves are limited to the values accepted by Windows.

## [1.1]

### Changed
- New design in black and grey with green details, and a new logo.

### Added
- HDR can be turned on and off on the selected monitor.
- HDR is turned off automatically when the game starts and restored when it closes.

## [1.0]

### Added
- Brightness, contrast and gamma profiles with global keyboard shortcuts.
- Monitor selection by model.
- Manual or automatic activation based on the game's process.
- Start with Windows and an icon in the notification area of the taskbar.
