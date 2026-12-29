---
title: Diagonal custom rails stop at the middle rail
author: Eugen
date: 2026-12-29
branch: master
id: l-085b0b7c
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
  - src/Entrance.cs
  - src/Furnish.cs
---

## Decided
- A fourth rail button, `Кастомные диагонали`, draws posts, a top rail, a middle rail, and diagonal bars. The player asked for decorative diagonal bars that stop at the middle rail and do not reach the deck.
- The bars lean the same way, about 45 degrees, every 0.28 m. They run from the underside of the top rail to the top of the middle rail.
- This type keeps `Шаг стоек` from 0.8 to 2 m, the same post step as the two-rail custom fence. The totals preview shows the same side view, with the diagonals only in the upper band.
- `Furnish.Layout` still draws the straight rails through `railBox`. The diagonal bars use a new `railDiag` callback, and `Structure` draws each bar as a sloped rail beam.

## Tried and ruled out
- Drawing the diagonals with the existing rail boxes: those boxes stay level, so a diagonal bar needs its own sloped piece.
- Running the bars down to the deck: the player asked them to stop at the middle rail.

## Watch out
- `customRail` and `RailPath.CustomFenceType` include `customDiagonal`, so prefab rails stay off and the height and post-step controls stay visible.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: src/RailPath.cs CustomDiagonal, src/Furnish.cs Layout railDiag, src/Structure.cs RailBeam, UI/PierBuilder.mjs railPicker and railMap, tools/BuildIcons.mjs customDiagonal.
