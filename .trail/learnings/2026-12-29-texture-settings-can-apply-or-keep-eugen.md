---
title: Texture settings can apply or keep the wood color
author: Eugen
date: 2026-12-29
branch: master
id: l-996de3de
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - README.md
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Entrance.cs
  - src/PierUI.cs
  - src/Structure.cs
  - src/Style.cs
---

## Decided
- «Применить цвет» sits under each texture row and again in the generator settings, because the player asked for that switch in the texture settings and file textures never open the generator column. Deck and posts keep separate flags, `textureColor` and `postTextureColor`.
- The switch starts on, matching the old look: photos stay grayscale and the board color tints the texture. Old saves without `textureColorSet` turn the switch on.
- Turning it off leaves the texture's own color. A file texture then keeps its photo color, and the generator map stays gray. The preview follows the same switch.

## Tried and ruled out
- Putting the switch only in the generator column: «Мелкое» and «Дуб» only select, so their color could not be changed there.

## Watch out
- `WoodTexture` caches the gray photo and the color photo under different keys. The gray key stays `-(photo*10+sharp)`, the color key is `-(1000+photo*10+sharp)`.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: UI/PierBuilder.mjs flag «Применить цвет», src/Style.cs textureColor, src/Structure.cs board tint, src/WoodTexture.cs keepColor.
