---
title: "Ready wood textures are toggle pictures, not a generator cycle"
author: Eugen
date: 2026-12-29
branch: master
id: l-4d8dc257
scope: repo
status: active
replaces: l-103e5f75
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
- Ready wood textures are two picture buttons on the second texture row: Мелкое shows woodFine.jpg and Дуб shows woodOak.jpg. There is no Генератор / Мелкое / Дуб cycle, because the player said that switch misunderstood ready textures.
- Clicking a ready texture selects it. Clicking the selected texture again turns it off and returns the deck to the generator, because generator settings come back only after the ready texture is switched off.
- While a ready texture is on, Волокно, Сучки, Шум and Волна are muted. Поворот and Масштаб stay available, because those still change how the photo sits on the board. Turning the ready texture off activates the generator settings again.
## Tried and ruled out
- A round-robin button that included Генератор as one of the texture choices. The player asked for ready textures as their own icons, with the generator as the state when no ready texture is selected.
## Watch out
- The UI test clicks Мелкое for texturePhoto:1 and clicks it again for texturePhoto:0.
- The installer still copies both jpg files with the svg icons.

In the code: UI/PierBuilder.mjs second texture row, UI/PierBuilder.css .pb-texturepic, Tests/UI.mjs, images/pierbuilder/woodFine.jpg, images/pierbuilder/woodOak.jpg.
