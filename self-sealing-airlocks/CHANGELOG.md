# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

<!-- markdownlint-disable MD024 -->

## [Unreleased]

## [1.8.2] - 2026-11-16

### Fixed

- Fixed a game bug where a door saved on Open could never go back to Auto after you loaded the save: the door said Auto but stayed open, letting gas and liquid through. It now closes and seals as it should.

## [1.8.1] - 2026-11-14

### Added

- First release of this continued copy on the Steam Workshop. It starts from yohan-id's SelfSealingAirlocksRevivedV2, because the earlier published copies stopped working with the 2026 game updates; versions before 1.8.1 were made by the authors credited in the README and are not listed here.
- Mechanized, Manual and Insulated Airlocks on Auto or Locked keep their solid cells while a duplicant passes, so no gas or liquid flows through.
- An Insulated Door keeps its insulation while a duplicant passes, so it does not leak heat.
- Switching a door to Open, even with a duplicant standing in it, lets gas and liquid through.
- Deconstructing a door frees its cells.
- Saves from older versions clean themselves up.
- Duplicants can change a door's mode normally: any mod that patches doors as it loads breaks this in the base game, and this mod repairs it.

[1.8.2]: https://github.com/netstrider-canada/oni-mods/releases/tag/self-sealing-airlocks/v1.8.2
[1.8.1]: https://github.com/netstrider-canada/oni-mods/releases/tag/self-sealing-airlocks/v1.8.1
