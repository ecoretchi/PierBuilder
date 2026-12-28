---
title: Prefab rail color appears only when the fence has a channel
author: Eugen
date: 2026-12-28
branch: master
id: l-7b0cee65
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Mod.cs
  - src/NativeRails.cs
  - src/PierUI.cs
  - src/Style.cs
  - tools/panel-live.mjs
---

## Decided
- Show «Цвет перил» only when the selected network fence has a color channel: NetCustomColorData on the prefab, or a ColorProperties channel that CanBeModifiedByExternal. The player asked to check the prefab channel before adding the picker.
- A chosen wood color is written to NetCustomColorVariation on the spawned nodes and edges, and to CustomMeshColor on their lanes. «Как в игре» leaves railColorSet false so old saves keep the prefab color.
- The live panel fallback marks FenceCityParkHigh01 and FenceCityParkLow01 as channel fences because their surfaces carry a ControlMask. The game list replaces that flag from the loaded prefab.
## Tried and ruled out
- Treating every ControlMask texture as the channel flag: residential fence surfaces are not named like FenceResidentialLow01, so the loaded prefab is the check that decides the picker.
## Watch out
- Cities2 must exit before PierBuilder.dll is replaced. The panel can show the picker from the fallback list, but the game applies the color only after the new DLL loads.
- UI/PierBuilder.mjs, src/PierUI.cs and tools/panel-live.mjs all handle railColor. railColor:-1 clears railColorSet.

In the code:
- src/NativeRails.cs FenceHasChannel, PaintRail, RefreshRailColors
- src/Style.cs railColor, railColorSet
- UI/PierBuilder.mjs Цвет перил
