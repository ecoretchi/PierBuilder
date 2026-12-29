---
title: Generator texture controls share one row
author: Eugen
date: 2026-12-29
branch: master
id: l-55603cac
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
- All generator controls sit on the first texture row: texture turn, grain, knots, noise, wave and scale. The second row holds only the ready texture pictures, because the player asked to keep those textures on the second line.
## Tried and ruled out
- Leaving noise, wave and scale on the second row beside the texture pictures. That split the generator settings across two rows.
## Watch out
- The first row is tight. The live panel measured the scale button ending inside the deck column, so a wider control would need a new fit check.
- Source files are images/pierbuilder/woodFine.jpg and woodOak.jpg. The game reads them from the mod folder images/pierbuilder next to PierBuilder.dll.

In the code: UI/PierBuilder.mjs texture rows, src/WoodTexture.cs LoadPhoto, images/pierbuilder/woodFine.jpg, images/pierbuilder/woodOak.jpg.
