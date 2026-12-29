---
title: Large knots keep grain continuous across the tile seam
author: Eugen
date: 2026-12-29
branch: master
id: l-6445ea03
scope: repo
status: active
replaces: l-0369a000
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
- Knot grain warp fades to zero halfway across the tile from each knot. `edge` in KnotGrain multiplies the pull by `(1-2*|d|)^2` on both axes, so a large knot size no longer jumps the grain sample when the wrapped distance flips at 0.5.
## Tried and ruled out
- Leaving the pull on the wrapped distance alone: at size 6 the sample v jumped by about 0.30 across the horizontal seam opposite each knot, and the map showed a straight break through the grain.
## Watch out
- WoodTexture.Build and woodMap both call this warp, so the panel map and the deck stay the same.
- Cities2 must exit before PierBuilderKnotGrain.mjs and PierBuilder.dll are replaced.

In the code: src/KnotGrain.cs Warp and Edge, UI/PierBuilderKnotGrain.mjs warpKnotGrain and edge.
