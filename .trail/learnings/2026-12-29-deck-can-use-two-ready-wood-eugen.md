---
title: Deck can use two ready wood textures
author: Eugen
date: 2026-12-29
branch: master
id: l-103e5f75
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - PierBuilder.csproj
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/PierUI.cs
  - src/Structure.cs
  - src/Style.cs
  - src/WoodTexture.cs
---

## Decided
- The texture row has a Рисунок button that cycles Генератор, Мелкое and Дуб. Мелкое loads woodFine.jpg and Дуб loads woodOak.jpg, both Poly Haven CC0 grain photos without plank seams. The photos are turned so the grain follows the board, then converted to grayscale so the wood color still tints them. A normal map is built from the brightness.
- While a ready texture is selected, Волокно, Сучки, Шум and Волна stay visible and muted. Поворот and Масштаб still apply. Missing files fall back to the generator.
## Tried and ruled out
- Plank-floor photos: the deck already draws separate boards, and those photos add extra seams.
- Copying Cities: Skylines II wood textures into the mod.
## Watch out
- The installer must copy woodFine.jpg and woodOak.jpg with the svg icons.
- Old saves without texturePhoto stay on the generator.
- The UI test clicks Генератор and checks the next value is texturePhoto:1.
- Cities2 must exit before PierBuilder.dll is replaced. The waiting installer copies the new build after the game closes.

In the code:
- UI/PierBuilder.mjs photo button
- src/Style.cs texturePhoto
- src/WoodTexture.cs LoadPhoto
- images/pierbuilder/woodFine.jpg
- images/pierbuilder/woodOak.jpg
- tools/InstallAfterExit.ps1
