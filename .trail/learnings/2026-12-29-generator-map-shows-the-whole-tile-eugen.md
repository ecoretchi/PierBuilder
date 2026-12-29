---
title: Generator map shows the whole tile so edge knots stay visible
author: Eugen
date: 2026-12-29
branch: master
id: l-36488bfd
scope: repo
status: active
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
- The generator preview shows the whole square wood tile. `.pb-texturemap img` uses `height:auto` and `object-fit:fill`, so a knot near the top or bottom of the tile stays on the map.
- Knot centers stay a hash in `[0,1)` with wrap across the tile edge. There is no inset. At size 3 the spot reaches about 0.147 across and 0.082 down, so a center on the border is clipped by the tile and continues on the opposite edge.

## Tried and ruled out
- Keeping `height:180rem; object-fit:cover`: the square 160 map was scaled to the column width and cropped to a 329 by 180 strip. Visible v was about 0.23 to 0.77, so Сосна knots at v 0.212, 0.215 and 0.997 sat outside the preview and looked as if they were placed past the texture.

In the code: UI/PierBuilder.css, UI/PierBuilderKnotGrain.mjs `knotCenter`, src/KnotGrain.cs `Center`, src/WoodTexture.cs `Knot`.
