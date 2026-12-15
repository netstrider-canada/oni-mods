# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

<!-- markdownlint-disable MD024 -->

## [Unreleased]

## [0.1.4] - 2026-12-15

### Fixed

- The version number the mod writes to the game log now matches the mod's version. 0.1.3 still said 0.1.2, which made it look as if the update had not arrived.

## [0.1.3] - 2026-12-12

### Fixed

- Deconstructing a Trailblazer lander while it was still coming down deleted the duplicant inside. That lander is now left for a duplicant to take down, so it lands and lets its passenger out first.

## [0.1.2] - 2026-12-06

### Changed

- Inside a landed rocket, duplicants on that asteroid now count, so things inside it are deconstructed instantly even with nobody aboard. A rocket in space still needs someone aboard.

### Fixed

- Removing a habitat module right after building it, before its inside was ready, could break the game. That module is now left for a duplicant to take down, as it would be without the mod.

## [0.1.1] - 2026-11-19

### Fixed

- Deconstruct orders on an asteroid with no duplicants now stay normal jobs.

## [0.1.0] - 2026-11-14

### Added

- First release on the Steam Workshop.
- Deconstruct orders finish at once, whether from the Deconstruct tool, a building's Deconstruct button or a rocket module's.
- What drops is the game's own: the same materials and amounts a duplicant would get back, at the building's temperature and with its germs.
- Whatever the building held comes out as the game drops it: a storage bin's contents land on the floor, and a pipe's contents spill into its cell.
- Works while the game is paused.

[0.1.4]: https://github.com/netstrider-canada/oni-mods/releases/tag/honest-instant-deconstruction/v0.1.4
[0.1.3]: https://github.com/netstrider-canada/oni-mods/releases/tag/honest-instant-deconstruction/v0.1.3
[0.1.2]: https://github.com/netstrider-canada/oni-mods/releases/tag/honest-instant-deconstruction/v0.1.2
[0.1.1]: https://github.com/netstrider-canada/oni-mods/releases/tag/honest-instant-deconstruction/v0.1.1
[0.1.0]: https://github.com/netstrider-canada/oni-mods/releases/tag/honest-instant-deconstruction/v0.1.0
