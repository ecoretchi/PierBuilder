---
title: Wood grain starts at the previous look
author: Eugen
date: 2026-12-29
branch: master
id: l-73fdf069
scope: repo
status: active
replaces: l-99c574d4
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
- Волокно starts at 4 and only goes up, to 5 and then 6, because 4 is the wood the player already saw. From 6 the button returns to 4. Steps 1, 2 and 3 are gone, so the grain cannot become coarser than that previous look. Saved values below 4 are raised to 4.
## Tried and ruled out
- Cycling grain from 1: the player asked to start from the previous look and only go finer.
## Watch out
- The UI test clicks Волокно 4, then sets grain 6 and checks the next click sends textureGrain:4.
- Cities2 must exit before PierBuilder.dll is replaced. The waiting installer copies the new build after the game closes.

In the code:
- UI/PierBuilder.mjs grain button
- src/Style.cs textureGrain
- src/PierUI.cs textureGrain
- src/WoodTexture.cs Apply
