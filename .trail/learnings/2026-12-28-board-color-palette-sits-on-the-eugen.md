---
title: Board color palette sits on the right of the deck column
author: Eugen
date: 2026-12-28
branch: master
id: l-8155459c
scope: repo
status: active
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
- In the Настил column, Выбор цвета: stays on the left and the wood swatches sit on the right edge of the column, because the player asked to bind the palette to the right side. The label and the eight colors from the previous picker stay.
## Tried and ruled out
- Leaving the swatch row on the left under the label: the player asked for the palette on the right of the column, and the deck column is wide enough for the label and the swatches on one row.
## Watch out
- UI/PierBuilder.css .pb-colorpick is a row with space-between. .pb-boardpal uses margin-left:auto and flex-end so the swatches stay on the right if the row wraps.
## In the code
- UI/PierBuilder.css .pb-colorpick and .pb-boardpal
- UI/PierBuilder.mjs palette markup
