# GPT's Sears | Willis Tower â€” WIP

Creator: **X_Bean_X**. This is an ongoing Chicago GPT project and is definitely a **work in progress**.

Comments, suggestions and bug reports are welcome at the forum link on the Paradox Mods listing. The public listing is linked below. No generated forum link has been returned by Paradox yet.

## What this repository contains

- The complete native asset data for the R72 release candidate, including prefabs, geometry, textures, animation, icons and stable asset identities.
- A per-member checksum and ZIP metadata inventory.
- A reproducible build script that verifies every source member and rebuilds the exact native package.
- Listing text, verified test scope and known limitations.

This is a Cities: Skylines II native asset, rather than a standalone Unity project. The distributed package contains no subscriber companion DLL. Anarchy is required for the tested upgrade workflow.

## Build

Use Python 3.11 or newer:

```sh
python build_release.py
```

The script writes the COK package and identity sidecar under `dist/`, checks the ZIP CRCs and Stored compression, and requires a byte-identical match to the release checksum. Import and publish through the Cities: Skylines II Editor sharing workflow.

## Verified scope and limitations

Existing Cims have passed controlled native tests of upstairs arrival and leisure use at Skydeck and The Ledge. Decorative people in Ledge boxes are static props. Natural visitor volume, live photography, paid tickets, garage deliveries, bus boarding, automatically created Galleria businesses, hotel bookings and Morton's meal transactions are not advertised as verified operating features.

The observation-level restaurant is on hold. The final test report accompanies the release; appearance and placement checks are separate from business operation.

The public subscriber package, fresh base placement, Skydeck/Ledge purchases and save/reload persistence have been verified. Older local development saves use a different native prefab namespace and do not automatically convert to the published asset. One initial native purchase-preview test crashed; it did not repeat after normal reload, but its cause remains unidentified. See the current [subscriber verification record](docs/subscriber-delivery.json).

## Links

- [Support on Ko-fi](https://ko-fi.com/x_bean_x)
- [Paradox Mods WIP listing](https://mods.paradoxplaza.com/mods/170634/Windows)
- [WIP release and downloads](https://github.com/X-X-Bean-X-X/GPTsSearsWillisTower/releases/tag/v0.1.72-wip)
- [Release test report](docs/release-test-report.md)

## Content notices

Custom project credit: X_Bean_X. No blanket license to third-party or game-provided content is granted by this repository. Third-party and game content retain their applicable ownership and terms. This repository does not imply endorsement by Colossal Order, Paradox Interactive, Willis Tower or other depicted brands.
