# Honest Instant Mop

Mop orders finish instantly, without sandbox mode, but with some honest restrictions. Speeds up gameplay at the cost of some game challenge.

## What this mod does

- Mop orders finish instantly if you have at least one duplicant on the asteroid.
- Leaves the same bottles a duplicant would mop up (same liquid, same mass, same temperature, same germs), with the usual pop-up.
- Keeps mopping what flows into the spot until it is dry, like a duplicant would.
- Works with the game paused or running.
- Creates a normal mop task if you don't have a duplicant on that asteroid.

## What this mod doesn't do

- Disable achievements.
- Mop any tile holding more than 150 kg, including the tiles beside the order. A duplicant slowly sips from those; this mod does not.
- Let you instantly mop if you don't have a duplicant on that asteroid (a rocket landed there counts).
- Instantly mop any mop orders you had on your save before turning the mod on. Cancel one and give it again to make it instant.
- Give any duplicant Tidying experience for an instant mop.
- Remove the mop marker at once: it stays about a second after the spot is dry (when paused, until you unpause).

## Privacy

This mod collects nothing about you and sends nothing about you anywhere. It has no accounts, no analytics, no crash reporting and no advertising, and there is nothing to sell: I do not want your data. It never talks to the internet.

## How it works

The Mop tool places a mop marker on the tile, and the game mops that tile and the one on each side. The mod remembers the markers made in the running game (never one a loaded save brings back). When one appears, and again each time the liquid in those three tiles changes, it sends the game the same request a duplicant's mopping sends, for all the liquid in each tile that holds 150 kg or less. The game's own code then takes the liquid and makes the bottles, and removes the marker by its own rule once the spot is dry. If an order is cancelled before the game answers, the mod makes the bottle itself, so nothing is lost. Each take writes one `[HonestInstantMop]` line to the game log, and so does each order left to duplicants.

## How it was tested

Tested using automated tests on various saves, Spaced Out and Vanilla. The automated run plays the real game on several real Spaced Out colonies and on the base game, covering: a puddle turned into bottles of the same mass and temperature; germs carried into the bottles; the tiles beside the order mopped, and a deep one beside it left alone; the Mop tool's own refusals unchanged; liquid that flows back mopped too; the marker removed by the game's own rule; eight orders in one drag; a cancelled order losing nothing; a marker loaded from a save staying a duplicant job; an asteroid with no duplicants keeping a normal order; achievements still enabled; and, with the mod switched off, mop orders staying normal jobs. Every release is security and privacy scanned: two antivirus engines and a check for personal details on the files that ship, and CodeQL on this source. The results and file hashes are in each [release's notes](https://github.com/netstrider-canada/oni-mods/releases).

## Building

See the [top README](../README.md#building): `dotnet build -c Release` in `src`, reading the game's DLLs from `../honest-instant-build/lib/`.

Every change is listed in [CHANGELOG.md](CHANGELOG.md), and commit messages follow [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/).

## How to get support

Please raise an issue on [GitHub](https://github.com/netstrider-canada/oni-mods/issues) if you have any problems and I'll take a look.

## Other mods of mine

- [Honest Instant Build](../honest-instant-build/README.md): build orders complete instantly, without sandbox mode, but with some honest restrictions. Speeds up gameplay at the cost of some game challenge.
- [Honest Instant Deconstruction](../honest-instant-deconstruction/README.md): deconstruct orders finish instantly, without sandbox mode, but with some honest restrictions. Speeds up gameplay at the cost of some game challenge.
- [Honest Instant Dig](../honest-instant-dig/README.md): dig orders finish instantly, without sandbox mode, but with some honest restrictions. Speeds up gameplay at the cost of some game challenge.
- [Self-sealing Airlocks (Continued)](../self-sealing-airlocks/README.md): doors on Auto or Locked stay airtight, even while a duplicant walks through.

## Credits and licensing

Suggested by [Archekainophobia](https://steamcommunity.com/profiles/76561198125332612) on the [Honest Instant Dig](https://steamcommunity.com/sharedfiles/filedetails/?id=3842568184) Workshop page. Thank you! MIT: see [LICENSE](LICENSE).

## AI disclosure

I am a 20+ year software engineer. Under my design and direction I used frontier AI coding models to analyze, write, and test code. AI was not used to generate any media (art, music, etc).
