---
title: Custom rails draw the totals contour map
author: Eugen
date: 2026-12-29
branch: master
id: l-1abcba01
scope: repo
status: active
replaces: l-09febabc
src: agent
touches:
  - AGENTS.md
  - README.md
  - Tests/Program.cs
  - Tests/Tests.csproj
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Entrance.cs
  - src/PierUI.cs
  - src/Structure.cs
---

## Decided
- The totals column draws the 2D rail map only when rails are on and the type is custom or custom baluster. The player corrected the earlier rule: prefab fences leave the totals column without that map.
- PierUI.RailMap sends RailPath.Runs for those custom types, including entrance gaps and the open shared edge between joined contours. The live panel sample uses the same open join, so the map shows two decks rather than broken rectangles.

## Tried and ruled out
- Keeping the map on prefab rails: the player asked to see it only for custom rails.
- Showing the map for custom rails while RailMap still skipped their runs: the column would draw only the faint deck outline.

## Watch out
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: UI/PierBuilder.mjs shows .pb-railmap when customRail is selected, and src/PierUI.cs RailMap builds runs only for RailPath.CustomFenceType.
