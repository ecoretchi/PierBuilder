---
title: Deck texture uses generator settings
author: Eugen
date: 2026-12-29
branch: master
id: l-99c574d4
scope: repo
status: active
replaces: l-a29dd358
src: agent
touches:
  - AGENTS.md
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/PierUI.cs
  - src/Structure.cs
  - src/Style.cs
  - src/WoodTexture.cs
  - tools/BuildIcons.mjs
---

## Decided
- The end of the Настил list has one texture row: texture turn, Волокно, Сучки and Масштаб, because the player asked for generation settings instead of preset textures, and for scale as a round-robin button on that same line. Волокно cycles 1 to 6 and changes the generated grain frequency. Сучки cycles 0 to 5. Масштаб cycles 0,5×, 0,75×, 1×, 1,5×, 2× and 3× and changes the board UV size. The default grain 4 and 5 knots keep the previous generated wood.
## Tried and ruled out
- Preset texture buttons: the player asked for generator settings instead.
- Leaving the texture turn beside the board turn: the texture controls now sit together at the end of Настил.
## Watch out
- Old saves without textureGen get grain 4, 5 knots and scale 1, so the previous look stays.
- Cities2 must exit before PierBuilder.dll is replaced. The waiting installer copies the new build after the game closes.
- The UI test clicks Волокно 4, Сучки 5 and Масштаб 1×.

In the code:
- UI/PierBuilder.mjs texture row
- src/Style.cs textureGrain, textureKnots, textureScale
- src/WoodTexture.cs Build
- src/Structure.cs BoardUv scale
