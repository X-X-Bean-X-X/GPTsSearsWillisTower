# GPT's Sears | Willis Tower 1.420.72

Creator: **X_Bean_X**. A combined native Cities: Skylines II building with furnished podium and observation-level spaces, optional operating venues and civic upgrades.

**Publication status:** [the new tower listing 171549](https://mods.paradoxplaza.com/mods/171549/Any), version 1.420.72, is **Unlisted at the user's request**: its share link works, while it is excluded from search/browsing. The required [venue companion 171547](https://mods.paradoxplaza.com/mods/171547/Windows), version 0.4.10, is Public. Both anonymous downloads match the release bytes. [GitHub release downloads](https://github.com/X-X-Bean-X-X/GPTsSearsWillisTower/releases/tag/v1.420.72) are public and their downloaded checksums are verified. The current API reports the separate old WIP listing 170634 as removed and unlisted; this release did not delete or edit it.

![Approved promotional cover](docs/Thumbnail.png)

## Place one tower

Own **Park Adventures** and enable [Anarchy (74604)](https://mods.paradoxplaza.com/mods/74604/Windows) and [GPT's Sears | Willis Tower - Venue Fixed Placement 0.4.10 (171547)](https://mods.paradoxplaza.com/mods/171547/Windows). The final Paradox dependency links are the supported subscriber workflow. The COK alone does not contain the venue companion code. Use one tower package per playset; disable the old WIP package when using the completed listing, since their stable building identities overlap.

Place the Signature Building, position it, provide suitable roads/pedestrian access and utilities, then purchase optional upgrades. Hotel, restaurant and retail activity still requires normal native workers, goods and customers. The Jackson roadside shelter needs an ordinary city bus route and depot. There is no tower-owned shuttle depot.

[Subscriber setup and dependency instructions](docs/dependencies.md).

## Included spaces

Jackson glass atrium and lobby, landscaped podium gardens, modern artwork, Skyline Galleria with eleven shops, Grand Utopia Hotel, Morton's Steakhouse, Franklin Food Court, Skydeck, The Ledge and Photos, observation-level dining, underground parking, civic/service upgrades and the firefighting helipad. Some modeled visitors are decorative props.

Both native LCD displays retain all nine videos, independent playlist ordering and the 925-second schedule at 5 fps. Native window lighting retains three authored patterns. No separate video or lighting runtime is required.

## Source and build

`native-1.420.72/` holds every member of the accepted native package; `package-index.json` records its ZIP metadata and checksums. `python build_release.py` rebuilds the exact COK under `dist/` and verifies full ZIP CRC, Stored compression and SHA-256. The older `native/` tree remains historical R72 source; it is not the current build input.

`companion/Source` contains the six editable helper files. `companion/Build-Helper.ps1` requires the game Managed directory, Roslyn compiler and normal CS2 SDK postprocessor; see its parameters. `companion/Content` is the exact tested postprocessed runtime, bundled Harmony 2.2.2 and its MIT license. Game/SDK binaries, author QA bridges, city saves and private settings are excluded.

## Validation and limits

The broader G30 campaign covered fresh placement, upgrade/owned-venue setup, access and save/reload. The accepted LCD revision subsequently passed cold native loading and matched paused/normal/maximum-speed close-up measurements. Median native render-callback intervals changed from 119.10 to 51.40 ms, 120.63 to 52.00 ms and 120.53 to 52.36 ms on the test PC. These are scoped callback measurements, not guaranteed display FPS or universal compatibility.

Passive native playback samples observed all nine clips, all 27 playlist entries and natural wraps on both displays with no phase/structural faults. The original bounded passive report retains its Unverified 925.5-second-duration criterion: polling stopped after 917.56 animation seconds during cleanup. This does not turn that duration into a pass or claim every rendered frame was inspected.

Reviewed Windows game: **1.7.0f1 (1452.d68f)**. The helper checks the reviewed Game.dll fingerprint and declines to activate on an unreviewed game update. Final matched QA used **Write Everywhere disabled**; compatibility with Write Everywhere is not certified. Minimal-playset and every DLC-ownership combination are not claimed as verified.

## Gallery and links

[View the complete 29-photo gallery](docs/gallery/README.md). The PNG/JPEG files are actual game captures. One explicitly labeled fire-engine image comes from earlier native garage QA; the other 28 are from the accepted5fps build. The promotional cover and icon use AI-assisted artwork.

- [Support on Ko-fi](https://ko-fi.com/x_bean_x)
- [GitHub project](https://github.com/X-X-Bean-X-X/GPTsSearsWillisTower)
- [Existing discussion](https://forum.paradoxplaza.com/forum/threads/gpts-sears-willis-tower.1953167/)
- [Legacy WIP listing](https://mods.paradoxplaza.com/mods/170634/Windows)

AI-assisted asset/code development and custom artwork. Third-party and game content retain their own rights; no blanket license or endorsement by depicted businesses, Colossal Order or Paradox Interactive is implied.
