---
title: Compact deck sizes drop centimeters so the row fits
author: Eugen
date: 2026-12-29
branch: master
id: l-0e2ea8bc
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Mod.cs
  - src/PierUI.cs
  - src/Removal.cs
  - src/Structure.cs
  - src/Style.cs
---

## Decided
- Compact buttons for centimeter sizes show only the number. The player asked to drop «см» so the deck row fits on one line.
- The button title still says the value in centimeters, so the hover text keeps the unit. Detailed sliders still show «см».
- Dropping «см» alone left the tone button on a second line. The deck compact row also uses a tighter gap, smaller button padding, and bars with no gap between them, so the five buttons stay on one line even at 150, 150, 10, 40 and -70 %.

## Tried and ruled out
- Removing only the «см» caption: the four shorter buttons still left the tone button wrapped underneath.
- Widening the deck column: the player asked for the row to fit by dropping the unit, and the existing column width is enough once the buttons are tighter.

## Watch out
- Other compact rows keep the previous button spacing. Only `.pb-deck` tightens the compact row.
- Cities2 must exit before the panel files are replaced.

In the code: `cycle` in `UI/PierBuilder.mjs`, `.pb-deck .pb-compactrow` and `.pb-deck .pb-compactstep` in `UI/PierBuilder.css`.
