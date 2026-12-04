# GPT's Sears | Willis Tower — WIP 0.1.72

Creator: **X_Bean_X**. Native content revision R72. Tested on Cities: Skylines II **1.7.0f1**, Unity **2022.3.71f1**. This is a WIP release, not certification that every requested simulation feature is finished.

## Package and source

- Final COK SHA-256: `486736f6608601420e5997f47a95a6ce82a5b1ff0c4fbe7770dbe8ba46e93e2c`.
- 304,527,758 bytes; 5,176 members; 2,588 stable CIDs; 924 Prefab files.
- ZIP CRC, unique paths, unique CIDs, and Stored compression passed. No DLL, EXE, or PDB is distributed. No unresolved package CID references were found; built-in game GUID references are a separate category.
- Native dependency metadata declares **Anarchy, Paradox Mods 74604**. The native sharing panel read this requirement correctly. No DLC dependency is declared by the native package metadata; optional DLC-dependent behavior is not thereby guaranteed.
- The only change from the tested installed R72 package is `package.deps`. All other 5,175 members are byte-identical. Root and upgrade identities are preserved.
- Complete native source and per-member metadata are available in the GitHub repository. The build script reproduced the exact finalized package hash.

## In-game checks

| Check | Result and scope |
| --- | --- |
| Installed R72 identity and prefab resolution | Passed in the busy test city; zero unresolved Building prefab references. |
| Upgrade labels | All 22 titles and descriptions resolved. |
| Selected icons and names | R72 native visual review passed. The Ledge display name is **The Ledge and Photos**. |
| Upper-floor route, arrival, and leisure use | Prior R62 controlled native tests passed for existing Cims at both Skydeck and Ledge, including physical local Y=411.06. No teleport, created citizens, or walking-speed edits. This is controlled demand, not a measured natural visitor rate. |
| Skydeck visual continuity | Prior R62 fresh-process review passed 10 day and 10 night views. R65 corrected the central panorama gap. Final R72 night oblique review retained an upright panorama, continuous floor, and visible decorative Ledge figures. |
| Save/reload | Prior R72 native reload passed with the existing test save. A fresh public-download-only reload is recorded separately after publication. |
| Current native lighting | Masks 207, 819, and 252 appeared automatically. Two complete fades measured approximately 35 native seconds; complete holds measured approximately 85.34 and 80.16 clip seconds. The bounded observer stopped before completing the final fade, so this run does not claim a continuous full-loop pass. |
| Earlier native lighting cycle | R108 reconciled evidence includes all three unequal holds and all three native fades, including a paused observation boundary on one wall-time measurement. The exact animation clip remains unchanged; the PhotoPanes prefab changed only its vertex/index count metadata. |
| Current natural-activity observation | Seven nearby humans and 31 buses passing near the stop were observed. Zero completed garage deliveries or upstairs activity/boarding/photo events were recorded in the bounded window. Passing buses do not prove boarding. |

Lighting percentages must be based on actual windows, not the fraction of active lighting groups. The current native timing observation does not independently recalculate that geometric percentage or establish new multi-instance starting-offset evidence.

## Performance evidence

Current-build smoke measurements used the same camera, 4K output, focused game, 20-second warm-up, and approximately 45-second measurement at each ordinary UI speed. These are **native render callbacks**, not presented-frame measurements.

| Speed | Median ms | p95 ms | p99 ms | Worst ms | Over 50 ms | Over 100 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 1× | 43.545 | 72.807 | 118.816 | 403.421 | 274 | 14 |
| 4× | 44.506 | 78.684 | 149.963 | 3094.356 | 281 | 17 |

A heavy activity observer and source/export disk work were running. There is no matched predecessor comparison. These windows are **confounded smoke checks, not a performance regression pass**. Service capacity, coverage, and useful operation need their own city-specific evidence before mass placement.

## Known unfinished features

- Buying Galleria does not have a verified automatic creation path for eleven operating shop companies. Eleven companies inherited from earlier tests are not proof of automatic delivery.
- Hotel bookings, room inventory/rates, and Morton's company operation or meal transactions are unverified for the fixed interior upgrades.
- Actual upper-floor photography, unseeded visitor volume, garage deliveries, and tourist-bus boarding remain unverified. The bus stop needs a suitable serving route.
- Paid observation tickets are not implemented.
- Observation-level restaurant work is **on hold at the user's request**. Its automatic fixed placement, Relocate disable, and displayed Restaurant Appeal remain unresolved. Earlier separately placed native transaction tests are historical evidence, not an automatic-placement pass.
- People posed in Ledge boxes 1, 3, and 4 are decorative; box 2 is intentionally empty.
- Transit Planner was disabled in the tested playset following the compatibility investigation. This release does not claim compatibility with every mod or playset.

## Presentation and feedback

The WIP cover uses an actual in-game screenshot with AI-assisted promotional composition. The gallery uses raw native screenshots. Custom icons and interior artwork include AI-assisted work. No claim that promotional artwork is raw test evidence is made.

This project is definitely a **WORK IN PROGRESS**. Comments, suggestions, and bug reports are welcome at the forum link below the Paradox Mods listing. The publication and resulting discussion link are recorded in the release metadata once verified.

Support: https://ko-fi.com/x_bean_x

Source: https://github.com/X-X-Bean-X-X/GPTsSearsWillisTower

## Public subscriber verification update — 2026-12-04

- Public WIP listing, X_Bean_X identity, public visibility, required Anarchy dependency, dedicated Ko-fi/GitHub links and matching native subscriber download were verified.
- A cold process loaded the public package. A fresh native placement in a clean stock-map test produced exactly one tower and zero unresolved Building prefab references.
- PASS: the base tower saved and reloaded. PASS: Skydeck and The Ledge were purchased through the native upgrade workflow with Anarchy enabled; the same test save was overwritten and reloaded. Exactly one tower and both public-source upgrades persisted, with zero unresolved Building prefab references. All 22 upgrade titles/descriptions resolved, including The Ledge and Photos.
- This clean-map run tests purchase and persistence. It does not add a new road-access, visitor-volume, meal, photography or revenue pass. Earlier controlled busy-city arrival/use evidence remains separately scoped above.
- Existing development saves use local PrefabIDs. CS2 derives a different PrefabID namespace from the published mod ID. Those local references do not automatically resolve to the public package; no automatic migration is claimed. The original development save was not overwritten.
- One native Skydeck purchase-preview test crashed after authoring-driver placement. The native crash log had no usable managed stack. The normal-reload retry bought both upgrades and saved/reloaded successfully. The cause remains unidentified; this is not a universal crash-fix claim. Transit Planner was disabled.
- A package audit found 924 distinct prefab type/name pairs and no duplicate published identities.
- No generated forum URL has been returned by Paradox. The requested feedback invitation is present; a working forum destination has not yet been verified.
