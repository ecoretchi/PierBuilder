---
title: Grain bends around knots and stays continuous at the tile seam
author: Eugen
date: 2026-12-29
branch: master
id: l-a5ef91e2
scope: repo
status: active
replaces: l-6445ea03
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
- Grain lines bend around each knot. The sample moves toward the knot center, so the drawn lines look pushed away. The dark knot stays on the unwarped point. Zero knots leaves the straight grain.
- Knot grain warp fades to zero halfway across the tile from each knot. `edge` multiplies the pull by `(1-2*|d|)^2` on both axes, so a large knot size no longer jumps the grain sample when the wrapped distance flips at 0.5.
## Tried and ruled out
- Leaving knots as dark spots only: the grain lines passed straight through the knot.
- A very large bend radius: size 6 smeared the whole map and the waves stopped reading as wood.
- Leaving the pull on the wrapped distance alone: at size 6 the sample v jumped by about 0.30 across the horizontal seam opposite each knot, and the map showed a straight break through the grain.
## Watch out
- WoodTexture.Build and woodMap both call this warp, so the panel map and the deck stay the same.
- The game loads PierBuilder.mjs as a module, so PierBuilderKnotGrain.mjs is installed beside it.
- Cities2 must exit before the files are replaced.

In the code: src/KnotGrain.cs Warp and Edge, UI/PierBuilderKnotGrain.mjs warpKnotGrain and edge, src/WoodTexture.cs Build, woodMap in UI/PierBuilder.mjs.
