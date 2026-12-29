---
title: Wave noise is adjustable and grain goes to 9
author: Eugen
date: 2026-12-29
branch: master
id: l-891617d6
scope: repo
status: active
replaces: l-73fdf069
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
- Волокно runs from 4 to 9, because 4 is the previous wood and the player asked for a higher ceiling. From 9 the button returns to 4.
- Шум runs from 1 to 6. Step 3 keeps the previous wave bend. Lower steps straighten the waves, higher steps bend them more. The same step also scales the fine-wave wobble.
- The end of Настил uses two compact rows: texture turn, Волокно and Сучки, then Шум and Масштаб. The extra noise button no longer fits on one line.
## Tried and ruled out
- Leaving grain capped at 6: the player asked for a maximum of 9.
- A random seed for the waves: the player asked for more or less noise, and the generator still draws one fixed tile for each setting.
## Watch out
- Old saves without textureNoise get 3, so the previous bend stays.
- The UI test clicks Шум 3 and checks that grain 9 wraps to textureGrain:4.
- Cities2 must exit before PierBuilder.dll is replaced. The waiting installer copies the new build after the game closes.

In the code:
- UI/PierBuilder.mjs texture rows
- src/Style.cs textureNoise
- src/WoodTexture.cs NoiseAmp and GrainHz
- src/PierUI.cs textureNoise
