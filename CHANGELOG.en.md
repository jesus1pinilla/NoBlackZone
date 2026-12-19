# Changelog

The app shows this file in its Versions tab. The Spanish one is [CHANGELOG.md](CHANGELOG.md): both must list the same changes.

## [1.5]

### Added
- The curve can be dragged: each point moves one setting (shadows, gamma, brightness and contrast) and the sliders follow. Double-click a point to bring it back to neutral.
- After an update, the app shows what has changed the first time you open it.
- Versions tab, with the changes of every version.
- Menu for each profile: right-click it to show it on screen, rename it, change its hotkey, duplicate it, export it, move it, use it with a game or delete it. It also opens with the Menu key.
- Keys in the profile list: Enter shows it on screen, F2 renames it and Delete deletes it.

### Changed
- The window can be resized and maximized, and remembers its size.
- The test image opens inside the program, next to the controls, and in higher resolution. It appears by itself when the window is maximized. If the profile is applied to another monitor, it warns you and can move the window there.
- Versions have been renumbered, and 2.0 is kept for a major change. The ones called 2.0, 2.1, 2.2 and 2.2.1 are now 1.2, 1.3, 1.4 and 1.4.1.

## [1.4.1]

### Changed
- The built-in profiles are now called Default, Tarkov Low and Tarkov Full. This only affects new installations: the profiles you already have do not change.

### Fixed
- People who tried 1.4 before its release did not get the new version notice, because it had the same number.

## [1.4]

### Added
- Export and import profiles in a `.nbz` file. When importing you choose which ones to add, and yours are never replaced.
- Test image: an Escape from Tarkov screenshot or a drawn scene to adjust a profile without starting the game, with a button to see the screen without the profile while you hold it.
- Notice when there is a new version. It asks GitHub at most once a day, never while a game on your list is running, and can be turned off. It does not download or install anything.

## [1.3]

### Added
- Installer in English and Spanish, with no administrator rights. It copies the settings of the portable version if it is running, updates in place and can be removed from Windows Apps.

### Changed
- The installed version keeps its settings in the user folder. The portable one still keeps them next to the `.exe`.

## [1.2]

### Added
- Shadows control: brightens only dark areas, without washing out the rest of the image.
- Vibrance (*digital vibrance*) in each profile, with NVIDIA cards. Removing the color brings back the one you had.
- Games tab: several games, each with its own profile and HDR options.
- Per-monitor profiles: each monitor can have a different active one at the same time.
- Interface in English and Spanish.
- Recovery: if the app closes unexpectedly, it removes the leftover color the next time you open it.
- Short on-screen notice when the profile or HDR changes, with a configurable position. It can be turned off.

### Changed
- Moving the sliders no longer saves the profile: there are buttons to save the changes, save them as a new profile or discard them.
- Settings from earlier versions are converted automatically. The game you had moves to the Games tab.
- Windows no longer rejects very extreme curves: they are limited to what it accepts.

## [1.1]

### Changed
- New design in black and grey with green details, and its own logo.

### Added
- Button to turn the chosen monitor's HDR on and off.
- Option to turn HDR off when the game starts and bring it back afterwards.

## [1.0]

### Added
- Brightness, contrast and gamma profiles with global hotkeys.
- Monitor selection by model.
- Manual or automatic activation depending on the game's process.
- Start with Windows and an icon next to the clock.
