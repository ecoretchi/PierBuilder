---
title: Board cubes and color palette share one row
author: Eugen
date: 2026-12-28
branch: master
id: l-4fb2e043
scope: repo
status: active
replaces: l-8155459c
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
- Board cubes, Выбор цвета: and the wood swatches share one row in the Настил column, because the player showed the cubes on one line and the palette on the next and asked for a single line.
- The palette stays on the right of that row. The label sits between the board buttons and the swatches.
## Tried and ruled out
- Leaving Выбор цвета: and the swatches on a second row under the board buttons: the player asked for one line.
## Watch out
- UI/PierBuilder.mjs puts the palette inside .pb-boardrow. The row uses nowrap, so the eight swatches stay beside the cubes. At the 446rem deck width the row measured 421rem with no overflow, including two board cubes.
- Update docs/panel-preview.html the same way, with the color picker inside the board row.
## In the code
- UI/PierBuilder.mjs board row and palette
- UI/PierBuilder.css .pb-boardrow, .pb-colorpick, .pb-boardpal
- docs/panel-preview.html
