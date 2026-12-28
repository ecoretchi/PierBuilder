---
title: Custom wooden rails stay first in the railing type list
author: Eugen
date: 2026-12-28
branch: master
id: l-912d8c4d
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - PierBuilder.csproj
  - README.md
  - Tests/Program.cs
  - Tests/Tests.csproj
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - docs/card.png
  - docs/edit.png
---

## Decided
- The rail type list starts with the custom wooden railing id custom, because the player asked to keep the original PierBuilder rails as the first choice.
- Choosing custom draws Furnish.Layout rails on the preview and the built pier, and clears any FencePrefab nets, because custom is a real type rather than only a missing-prefab fallback.
- Network FencePrefab types stay in the same list after custom. The default remains FenceCityParkHigh01.

## Tried and ruled out
- Leaving procedural rails only as a fallback when a fence prefab is missing: the player could no longer pick the original custom railing from the menu.

## Watch out
- RailPath.NetworkFence must stay false for custom, otherwise the catalog would try to spawn a fence named custom.
- RailChoices must not cache the list until at least one network fence is found, otherwise an early empty catalog would freeze the menu on custom plus the default park fence.
- PierUI accepts railType:custom through RailPath.SelectableFence, not NetworkFence.

In the code:
- src/RailPath.cs CustomFence, SelectableFence, Label
- src/NativeRails.cs RailChoices, SpawnRails, ShowPreviewRails
- src/PierUI.cs Command railType
- UI/PierBuilder.mjs fallbackRails
