---
title: Generator scale goes down to 0.1 and grain stays at four steps
author: Eugen
date: 2026-12-29
branch: master
id: l-145361f7
scope: repo
status: active
replaces: l-73fdf069
src: agent
touches:
  - AGENTS.md
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/PierUI.cs
  - src/Style.cs
  - src/WoodTexture.cs
  - tools/panel-live.mjs
---

## Decided
- The generator scale button cycles 0.1, 0.2, 0.25, 0.5, 0.75 and 1, because the player asked for those smaller scales and for values above 1 to go away. The button keeps a fixed width so the label length does not resize the row.
- Grain cycles 1, 2, 3 and 4. Step 4 keeps the previous 46 Hz look. Steps 1 to 3 use the earlier coarser frequencies 22, 30 and 38, because the player said grain and scale both change stripe density, so the finer steps 5 to 9 are unnecessary. The grain number is the generator step for that sine frequency, not a count of waves on one board.
- Saved grain above 4 clamps to 4. Saved scales snap to the nearest listed step, and values above 1 become 1.

## Tried and ruled out
- Leaving grain at 4 through 9: the player asked to stop at 4.
- Leaving scale at 0.5 through 3: the player asked for 0.1 through 1.

## Watch out
- Ready photos still use scale, and grain stays muted while a photo is selected.

In the code: UI/PierBuilder.mjs scales and grain, UI/PierBuilder.css .pb-texturescale, src/Style.cs SnapTextureScale, src/WoodTexture.cs GrainHz, src/PierUI.cs textureGrain and textureScale.
