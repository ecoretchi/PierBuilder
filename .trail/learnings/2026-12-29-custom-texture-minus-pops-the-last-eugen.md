---
title: Custom texture minus pops the last added card
author: Eugen
date: 2026-12-29
branch: master
id: l-b3ede676
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - Tests/UI.mjs
  - UI/PierBuilder.mjs
  - src/PierUI.cs
  - src/TextureStyles.cs
  - tools/panel-live.html
  - tools/panel-live.mjs
---

## Decided
- Minus pops the last custom deck texture, because the library is a stack: the last card added is the last card removed.
- After that pop, the current pier returns to the card selected before it, not to the first preset and not to the end of the remaining row.
- Minus stays available while any custom card remains, even when a ready preset is selected. Ready cards stay.

## Tried and ruled out
- Removing the currently selected custom card: an earlier card could disappear while a later one stayed.
- Sending a removed selection back to slot 0: the first file card is not the previous choice.

## Watch out
- In the code: `src/PierUI.cs` `dropTexture` removes `customTextures.Count-1`. `RememberTextureSlot` records the slot before a pick, add, or edit. `PreviousTextureSlot` walks `textureBack` and skips the removed slot. `tools/panel-live.mjs` uses the same stack. `Tests/UI.mjs` checks that minus stays enabled on a preset while a custom card remains.
