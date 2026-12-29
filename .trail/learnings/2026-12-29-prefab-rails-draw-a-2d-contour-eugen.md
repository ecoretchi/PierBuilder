---
title: Prefab rails draw a 2D contour map in the totals column
author: Eugen
date: 2026-12-29
branch: master
id: l-09febabc
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - README.md
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Entrance.cs
  - src/PierUI.cs
  - src/Structure.cs
  - src/Style.cs
---

## Decided
- When custom rails are off and a prefab fence is selected, the totals column draws a 2D minimap of the rail runs. The player asked to see those rails as a contour in the info window.
- The map uses the selected rail color. «Как в игре» draws the contour in a dark slate so it stays visible on the light background.
- The background is a light gray-blue with a light vertical gradient. Entrance gaps and shared contour edges stay open, because the runs come from RailPath.Runs.
- Custom rails and custom balusters hide the map. Their height and step stay the controls for those rails.

## Tried and ruled out
- Drawing the map for custom wooden rails as well: the player asked for the map when custom rails are off.

## Watch out
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: PierUI.RailMap sends outline and rail runs, UI/PierBuilder.mjs railMap draws them in .pb-railmap.
