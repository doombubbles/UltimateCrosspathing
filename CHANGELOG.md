# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.9.1] - 2026-12-03

- Updated for BTD6 v58.1
- Improved Bloonscrapper behavior
  - Fixed issue where bottom path tier 1 and 2 crosspaths could stall the tower
  - Made all attacks properly be air attacks once you get bottom path tier 3+
  - Added a mod setting "Bloonscrapper Scrap mode" that switches how you'd like the tower to behave when it has tier 3+ in both the middle path and another path

## [1.9.0] - 2026-12-01

- Updated for BTD6 v58
- Added Ultimate Crosspathing for Bloonscrapper
  - More fine-tuning for the merged behavior will still be needed

## [1.8.7] - 2026-10-23

- Implemented a hopefully more permanent fix to the main menu crashes that could sometimes happen

## [1.8.6] - 2026-10-19

- Updated for BTD6 v57.2

## [1.8.5] - 2026-10-13

- Updated for BTD6 v57.1

## [1.8.4] - 2026-10-06

- Updated for BTD6 v57

## [1.8.3] - 2026-08-06

- Updated for BTD6 v56
- Added support for Sky Warden and Portable Lake Pro
  - I'm on vacation so I haven't done much testing on either of these, if the merged behavior seems wrong it will be fixed in a future update
- Updated the setup for the embedded merging data so it can now be zip compressed, dropping the file size of the dll from nearly 50 MB to just 7 MB

## [1.8.2] - 2026-06-03

- Updated for BTD6 v55

## [1.8.1] - 2026-05-12

- Regenerated TowerModels for BTD6 v54.3, fixes Primary Village bug from 54.0

## [1.8.0] - 2026-04-09

- Added support for the new Powers Pro Hype Boost Monkey and Tech Bot Prime

## [1.7.5] - 2026-04-09

- Updated for BTD6 v54

## [1.7.4] - 2026-02-12

- Updated for BTD6 v53

## [1.7.3] - 2025-12-03

- Updated for BTD6 v52

## [1.7.2] - 2025-10-15

- Updated for BTD6 v51

## [1.7.1] - 2025-08-31

- Fixed the minimum value on the Max Tiers setting slider

## [1.7.0] - 2025-08-29

- Added support for Powers Pro: Banana Farmer Pro and Super Monkey Beacon
  - Also works for [Powers in Shop](https://github.com/doombubbles/powers-in-shop#readme)

## [1.6.2] - 2025-08-27

- Fixed for BTD6 v50

## [1.6.1] - 2025-08-12

- Fixed issue with certain UI updates to the tower selection menu bypassing the check for Max Tiers if < 15

## [1.6.0] - 2025-06-18

- Added Ultimate Crosspathing for the new Desperado tower

## [1.5.6] - 2025-04-02

- Fixed for BTD6 v48

## [1.5.5] - 2025-02-21

- Fixed Bomb Shooters and Dartling Gunners for BTD6 v47.2

## [1.5.4] - 2025-02-04

- Fixed for BTD6 v47

## [1.5.3] - 2024-12-12

- Fixed for BTD6 v46

## [1.5.2] - 2024-10-11

- Fixed damage types not being merged correctly in the last version
- Fixed error that could happen with Ice Monkey 5X5 crosspath

## [1.5.1] - 2024-10-09

- Fixed for BTD6 v45

## [1.5.0] - 2024-08-01

- Updated for BTD6 v44.0
  - Includes full crosspathing for the new Mermonkey!

## [1.4.9] - 2024-04-11

- Updated for BTD6 v42.1

## [1.4.8] - 2024-04-08

- Updated for BTD6 v42.0

## [1.4.7] - 2024-02-07

#### See the [BTD Mod Helper Install Guide](https://github.com/gurrenm3/BTD-Mod-Helper/wiki/Install-Guide) if this is your first time downloading, and the [Common Issues](https://github.com/doombubbles/ultimate-crosspathing/blob/1.4.5/HELP.md#common-issues) page for help

- Updated for BTD6 v41.0

## [1.4.6] - 2023-12-06

#### See the [BTD Mod Helper Install Guide](https://github.com/gurrenm3/BTD-Mod-Helper/wiki/Install-Guide) if this is your first time downloading, and the [Common Issues](https://github.com/doombubbles/ultimate-crosspathing/blob/1.4.5/HELP.md#common-issues) page for help

- Fixed for BTD6 v40.0

## [1.4.5] - 2023-10-16

#### See the [BTD Mod Helper Install Guide](https://github.com/gurrenm3/BTD-Mod-Helper/wiki/Install-Guide) if this is your first time downloading, and the [Common Issues](https://github.com/doombubbles/ultimate-crosspathing/blob/1.4.5/HELP.md#common-issues) page for help

- Updated tower stats for BTD6 v39
- Fixed not all boat crosspaths with Crow's Nest having full camo detection
- It's now easier for other mods to override Ultimate Crosspathing behavior

## [1.4.4] - 2023-07-28

#### See the [BTD Mod Helper Install Guide](https://github.com/gurrenm3/BTD-Mod-Helper/wiki/Install-Guide) if this is your first time downloading

- Fixed for BTD6 v31

## [1.4.3] - 2023-07-26

#### See the [BTD Mod Helper Install Guide](https://github.com/gurrenm3/BTD-Mod-Helper/wiki/Install-Guide) if this is your first time downloading

- Updated towers for v38 changes

## [1.4.2] - 2023-06-07

#### See the [BTD Mod Helper Install Guide](https://github.com/gurrenm3/BTD-Mod-Helper/wiki/Install-Guide) if this is your first time downloading

- Fixed for BTD6 v37.0

## [1.4.1] - 2023-05-09

#### See the [BTD Mod Helper Install Guide](https://github.com/gurrenm3/BTD-Mod-Helper/wiki/Install-Guide) if this is your first time downloading

- Made some fixes for compatibility with Paths++
- Improved the Error popup to direct users to a common help page

## [1.4.0] - 2023-04-06

#### See the [BTD Mod Helper Install Guide](https://github.com/gurrenm3/BTD-Mod-Helper/wiki/Install-Guide) if this is your first time downloading

- Fixed for BTD6 v36
- Added crosspathing for the Beast Handler
  - NOTE: Ninja Kiwi hardcoded a lot of stuff based on the Beast Handler only having up to two pets at once.
    For now, Beast Handler crosspathing will consist of allowing you to get up to 5 upgrades in two paths, but not any additional in the third.

#### MelonLoader 0.6.1 Required

- [Updating to MelonLoader 0.6.1](https://github.com/LavaGang/MelonLoader/releases/tag/v0.6.1) will fix all previous known crashes with villages, boats, etc
- Will also be visible in the standard MelonLoader installer

## [1.3.7] - 2023-02-17

#### See the [BTD Mod Helper Install Guide](https://github.com/gurrenm3/BTD-Mod-Helper/wiki/Install-Guide) if this is your first time downloading

- Fixed for BTD6 v35 (thx @GrahamKracker !)
- Removed the "Affect Modded Towers" option; now will simply always happen if the mod supports it

## [1.3.6] - 2022-12-26

- Now works with the official MelonLoader 0.6.0 alpha

KNOWN ISSUES:

- Crosspaths including Monkey Buccaneer 5xx Carrier Flagship will not work
- Crosspaths including Monkey Village 3xx Primary Training will not work

## [1.3.5] - 2022-12-24

#### [Click here for info about using Mod Helper with v34](https://github.com/gurrenm3/BTD-Mod-Helper/releases/latest)

- Fixed for BTD6 v34

## [1.3.4] - 2022-10-20

#### See the [BTD Mod Helper Install Guide](https://github.com/gurrenm3/BTD-Mod-Helper/wiki/Install-Guide) if this is your first time downloading

- Fixed for BTD6 v33.0
- Updated load tasks for ModHelper v3.0.4

## [1.3.3] - 2022-08-23

#### See the [BTD Mod Helper Install Guide](https://github.com/gurrenm3/BTD-Mod-Helper/wiki/Install-Guide) if this is your first time downloading

- Fixed Engineer Monkeys for BTD6 v32.2
- Towers should now fail/break individually rather than collectively

## [1.3.2] - 2022-08-10

#### NOTE: Requires Mod Helper v3.0, which is in still in alpha and hasn't been officially released. [See here for more info.](https://github.com/gurrenm3/BTD-Mod-Helper/wiki/Mod-Helper-3.0-Alpha)

- Made things even more clear when Mod Helper 3.0 is not being used

## [1.3.1] - 2022-08-07

#### NOTE: Requires Mod Helper v3.0, which is in still in alpha and hasn't been officially released. [See here for more info.](https://github.com/gurrenm3/BTD-Mod-Helper/wiki/Mod-Helper-3.0-Alpha)

- Fixed for v32.0
- Made things more clear when Mod Helper / the mod itself have failed

## [1.3.0] - 2022-07-24

#### NOTE: Requires Mod Helper v3.0, which is in still in alpha and hasn't been officially released. [See here for more info.](https://github.com/gurrenm3/BTD-Mod-Helper/wiki/Mod-Helper-3.0-Alpha)

- Update to Mod Helper 3.0
- Switch to slider from 7 to 15 for crosspathing instead of the execute order 66 toggle
- Using a new custom load step for smoother startup

[unreleased]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.9.1...HEAD
[1.9.1]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.9.0...1.9.1
[1.9.0]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.8.7...1.9.0
[1.8.7]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.8.6...1.8.7
[1.8.6]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.8.5...1.8.6
[1.8.5]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.8.4...1.8.5
[1.8.4]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.8.3...1.8.4
[1.8.3]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.8.2...1.8.3

[1.8.2]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.8.1...1.8.2

[1.8.1]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.8.0...1.8.1

[1.8.0]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.7.5...1.8.0

[1.7.5]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.7.4...1.7.5

[1.7.4]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.7.3...1.7.4

[1.7.3]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.7.2...1.7.3

[1.7.2]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.7.1...1.7.2

[1.7.1]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.7.0...1.7.1

[1.7.0]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.6.2...1.7.0

[1.6.2]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.6.1...1.6.2

[1.6.1]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.6.0...1.6.1

[1.6.0]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.5.6...1.6.0

[1.5.6]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.5.5...1.5.6

[1.5.5]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.5.4...1.5.5

[1.5.4]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.5.3...1.5.4

[1.5.3]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.5.2...1.5.3

[1.5.2]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.5.1...1.5.2

[1.5.1]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.5.0...1.5.1

[1.5.0]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.4.9...1.5.0

[1.4.9]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.4.8...1.4.9

[1.4.8]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.4.7...1.4.8

[1.4.7]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.4.6...1.4.7

[1.4.6]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.4.5...1.4.6

[1.4.5]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.4.4...1.4.5

[1.4.4]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.4.3...1.4.4

[1.4.3]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.4.2...1.4.3

[1.4.2]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.4.1...1.4.2

[1.4.1]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.4.0...1.4.1

[1.4.0]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.3.7...1.4.0

[1.3.7]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.3.6...1.3.7

[1.3.6]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.3.5...1.3.6

[1.3.5]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.3.4...1.3.5

[1.3.4]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.3.3...1.3.4

[1.3.3]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.3.2...1.3.3

[1.3.2]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.3.1...1.3.2

[1.3.1]: https://github.com/doombubbles/UltimateCrosspathing/compare/1.3.0...1.3.1

[1.3.0]: https://github.com/doombubbles/UltimateCrosspathing/compare/7a71df413d7fce7b5bef9ffc008932c79e165c30...1.3.0
