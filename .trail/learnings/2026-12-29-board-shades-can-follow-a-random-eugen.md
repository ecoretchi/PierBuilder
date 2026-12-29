---
title: Board shades can follow a random order
author: Eugen
date: 2026-12-29
branch: master
id: l-48180b96
scope: repo
status: active
src: agent
touches:
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/PierUI.cs
  - src/Structure.cs
  - src/Style.cs
  - tools/BuildIcons.mjs
  - tools/panel-live.mjs
---

## Decided
- «Случайный порядок» is a radio on the same row as «Оттенки досок». With shades on, board shade slots are picked from shadeSeed and the row, so the deck stays stable while the preview redraws. Color order of two or three boards stays the same; only the shade variant is shuffled.
## Tried and ruled out
- A second switch under «Оттенки досок»: the player asked for a radio on that same line.
- Reshuffling on every preview draw: the deck would flicker while the tool is open.
## Watch out
- Old saves leave randomShades off, so the previous shade pattern stays until the radio is chosen.
- Cities2 must exit before PierBuilder.dll is replaced. The live page only shows the radio; the shuffled deck needs the new DLL.

In the code:
- UI/PierBuilder.mjs shade row
- src/Style.cs BoardSlot and randomShades
- src/Structure.cs Draw
- src/PierUI.cs randomShades
