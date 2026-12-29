---
title: Generator map zooms with the texture scale
author: Eugen
date: 2026-12-29
branch: master
id: l-36c9002b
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
- The generator map zooms with Масштаб, because the player said the scale slider changed nothing on that map. Scale 1 keeps the previous full tile. A smaller scale crops toward the center and draws the grain and knots larger, matching the board UV where a smaller scale covers less of the texture.
- Card faces and hover maps use the same zoom, because they draw the same generator map.

## Tried and ruled out
- Leaving woodMap on a fixed 0 to 1 tile: the scale slider then left the preview unchanged.

## Watch out
- The map cache key includes scale, otherwise a zoom change would reuse the previous picture.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: woodMap in UI/PierBuilder.mjs, .pb-texturemap data-scale.
