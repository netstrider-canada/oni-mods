# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

<!-- markdownlint-disable MD024 -->

## [Unreleased]

## [0.2.3] - 2026-12-15

### Fixed

- The version number the mod writes to the game log now matches the mod's version. 0.2.2 still said 0.2.1, which made it look as if the update had not arrived.

## [0.2.2] - 2026-12-12

### Fixed

- On a small map with no room left for another rocket cabin's inside, building a cabin crashed the game. That order is now refused, and nothing is spent.
- Changing a rocket module to one the colony could no longer pay for removed the old module and built nothing. The new module is now left for duplicants to build, as the game does without the mod.

## [0.2.1] - 2026-12-06

### Changed

- Inside a landed rocket, duplicants on that asteroid now count, so things you build inside it are built instantly even with nobody aboard.

### Fixed

- The rocket screen now stays open after each module is built, ready for the next one, as it does without the mod.
- Changing a habitat module right after building it, before its inside was ready, could break the game. The Change button now waits a moment until the inside is ready.

## [0.2.0] - 2026-11-19

### Added

- Works with Honest Instant Dig: a building over natural ground is dug and built at once.

### Changed

- Buildings that need a skill to build (conveyors, the Auto-Sweeper, Steam Turbines, Heavi-Watt wires) now stay normal orders unless a duplicant on that asteroid has the skill.

### Fixed

- Build orders on an asteroid with no duplicants now stay normal orders.

## [0.1.5] - 2026-11-14

### Added

- First release on the Steam Workshop.
- A build order is built at once when the asteroid has the materials, and the materials are taken from your stock.
- An order the asteroid cannot pay for is refused with the usual "No materials" message, so nothing is ever built for free.
- Stock on another asteroid never pays for a build here.
- Tile swaps, wires and pipes, including long drags, are instant too, each piece charged its own cost.
- Materials are taken from the nearest piles first.
- Works while the game is paused.

[0.2.3]: https://github.com/netstrider-canada/oni-mods/releases/tag/honest-instant-build/v0.2.3
[0.2.2]: https://github.com/netstrider-canada/oni-mods/releases/tag/honest-instant-build/v0.2.2
[0.2.1]: https://github.com/netstrider-canada/oni-mods/releases/tag/honest-instant-build/v0.2.1
[0.2.0]: https://github.com/netstrider-canada/oni-mods/releases/tag/honest-instant-build/v0.2.0
[0.1.5]: https://github.com/netstrider-canada/oni-mods/releases/tag/honest-instant-build/v0.1.5
