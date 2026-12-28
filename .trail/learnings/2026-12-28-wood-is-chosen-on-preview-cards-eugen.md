---
title: Wood is chosen on preview cards and boards can use two colors
author: Eugen
date: 2026-12-28
branch: master
id: l-327fcde7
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
- Wood choice uses preview cards in a three-column grid, like the Placemaker park type tiles: picture, name on the shade, selected card ringed.
- Each pier stores two board colors, color and color2. Доска 1 and Доска 2 choose which color the cards edit. Odd and even board rows alternate the two colors.
- Old saves without boardColors copy color into color2, so an existing pier keeps one wood until the player picks a second.

## Tried and ruled out
- Leaving furniture and fallback rails on palette slot 2: that slot now carries the second board color, so those pieces use slot 1.

## Watch out
- Keep the slot buttons titled Цвет доски 1 and Цвет доски 2, and the cards titled by the wood name, otherwise the UI test cannot click them.
- Structure still has six material slots. Board rows use 0..3, piles use 4, preview furniture uses 5.

In the code:
- src/Style.cs color2, boardColors, Wood(int)
- src/Structure.cs Draw board rows
- UI/PierBuilder.mjs wood cards
