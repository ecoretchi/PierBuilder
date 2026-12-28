---
title: Path width stays in the tool column and a path can close into a pier
author: Eugen
date: 2026-12-28
branch: master
id: l-2c746e9d
scope: repo
status: active
src: agent
touches:
  - PierBuilder.csproj
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Contours.cs
  - src/Drawing.cs
  - src/Editing.cs
  - src/Mod.cs
  - src/Panel.cs
---

## Decided
- Path width sits in the controls column with the caption Ширина, and the slider uses the same narrow width as the passage slider, because the default 218 rem track stuck out of the 206 rem column and clipped the metre readout.
- Построить closes an open path even after Точки turns path mode off, because Finish used to ignore the path axis and then asked for three points.
- A path contour lowers the rim until the support polygon fits, because the default 0.80 m rim rejects a 1 m path and a short 2.4 m path with Уменьшите вынос борта.
- After a failed build the hint shows the status, because closing the path turns drawing off and the old hint hid the error behind Включите точки.

## Tried and ruled out
- Leaving the path slider at the settings-column width: the controls column is only 206 rem, so the track and the 3.9 m readout overflowed.
- Keeping the rim check unchanged for paths: width 1 m and a 1.2 m path at 2.4 m could not be committed.

## Watch out
- Cities2 must exit before PierBuilder.dll is replaced.
- A path shorter than 1 m2 still fails the deck area check.

## In the code
- UI/PierBuilder.mjs path width slider and hint
- UI/PierBuilder.css .pb-pathwidth
- src/Drawing.cs Finish
- src/Contours.cs CommitOpen
- src/Style.cs FitRim
