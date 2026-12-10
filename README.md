# GPT's Sears | Willis Tower — 1.420.72 all-in-one

Creator: **X_Bean_X**. One subscription contains the tower, its optional upgrades and its operating-venue runtime.

**Published:** [new all-in-one Paradox item 171574](https://mods.paradoxplaza.com/mods/171574/Any), version **1.420.72**, **Public**. The anonymous Paradox download matches all 5,595 tested package members. [GitHub release downloads](https://github.com/X-X-Bean-X-X/GPTsSearsWillisTower/releases/tag/v1.420.72-all-in-one) are verified separately. See [publication verification](docs/publication-verification.json).

The previous split listings **171547** and **171549** were removed by the creator after the replacement download was verified.

![Approved promotional cover](docs/Thumbnail.png)

## Place one tower

Required: **Anarchy (74604)** and owned **Park Adventures**. No separate Sears venue-companion subscription or manual DLL installation is needed. Enable only one Sears tower package; disable the retired versions and standalone venue companion.

Use Signature Buildings, provide suitable road/pedestrian access and utilities, then purchase optional upgrades. Operating businesses/services need normal workers, goods, customers and demand. The Jackson roadside shelter needs an ordinary city bus route and depot; there is no tower-owned shuttle depot.

## Explore the complex

Jackson glass atrium and lobby, landscaped podium terraces and artwork, Skyline Galleria with eleven operating shops, Grand Utopia Hotel, Morton's Steakhouse, Franklin Food Court, Skydeck, The Ledge & Photos, observation-level dining, underground parking, optional civic/service upgrades and firefighting helipad. Some modeled visitors are decorative props.

Both native displays retain all nine videos at 5 fps. Three native nighttime window-light patterns remain. No separate video or lighting mod is required.

## Source and rebuild

`native-1.420.72/` contains every one of the 5,595 members of the final all-in-one COK, including runtime and Harmony/license. `python build_release.py` reconstructs the exact COK and checks its SHA-256/ZIP integrity using `package-index.json`.

`runtime/Source/` contains all seven editable runtime sources. `runtime/Build-Helper.ps1` uses the normal game SDK postprocessor and requires its compiler/Managed/SDK paths as parameters. The complete SDK rebuild passed and its full IL is byte-identical to the embedded tested runtime. `runtime/Content/` is the exact distributed runtime; it is already embedded in the COK, not a second subscriber installation.

The older `native/` and `companion/` source trees are retained for historical releases. They are not current build inputs. Private city saves, settings and author QA bridges are excluded.

## Validation and limits

The current combined package passed cold loading of the existing city with all 22 installed upgrades, exact tower pose, zero unresolved tower prefabs and all 3,928 checked legacy aliases. Fresh native placement, all 25 upgrade purchases and native save/reload passed: 16 aligned venue anchors, zero access warnings, 24/24 garage class/direction policies and 50/50 pedestrian graph paths before and after reload. These graph checks do not repeat actual vehicle trips. See [the scoped validation record](docs/validation-all-in-one.json).

Matched Jackson close-ups of the nine-video 5 fps design reduced median native render-callback intervals by about 57% on the test PC. These are scoped callback measurements, not guaranteed display FPS. The detailed report retains exclusions and the bounded passive-playback duration qualification.

Passive native samples observed all nine clips, all 27 playlist entries and natural wraps on both displays without phase/structural faults. The separate 925.5-second-duration criterion remains unverified: polling ended after 917.56 animation seconds during cleanup. This does not claim every rendered frame was inspected.

Reviewed Windows game: **1.7.0f1 (1452.d68f)**. The bundled runtime checks the reviewed Game.dll fingerprint and declines to activate on an unreviewed update. Final QA used Write Everywhere disabled; its compatibility is not certified.

## Gallery and links

[Explore the 29-photo day/night gallery](docs/gallery/README.md). The current approved lobby furniture replaces the older hotel-lounge view. One explicitly labeled returning fire-engine image is earlier native garage QA; all gallery images are actual game captures. Cover/icon artwork is AI-assisted.

- [Support on Ko-fi](https://ko-fi.com/x_bean_x)
- [GitHub project and releases](https://github.com/X-X-Bean-X-X/GPTsSearsWillisTower)
- [Existing discussion](https://forum.paradoxplaza.com/forum/threads/gpts-sears-willis-tower.1953167/)

AI-assisted asset/code development and artwork. Game and third-party content retain their own rights. No endorsement by depicted businesses, Colossal Order or Paradox Interactive is implied.
