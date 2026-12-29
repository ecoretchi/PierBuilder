---
title: Grain lines bend around each knot
author: Eugen
date: 2026-12-29
branch: master
id: l-0369a000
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
- Grain lines bend around each knot, because the player asked for a push that grows as the sample gets closer to the knot. The sample moves toward the knot center, so the drawn lines look pushed away. The dark knot stays on the unwarped point.
- The warp lives in its own files, because the player asked not to put the algorithm into the texture builder. Knot size scales the bend, and zero knots leaves the previous straight grain.
## Tried and ruled out
- Leaving knots as dark spots only: the grain lines passed straight through the knot, and the player still saw no bend.
- A very large bend radius: size 6 smeared the whole map and the waves stopped reading as wood.
## Watch out
- WoodTexture.Build and woodMap must warp the same sample, otherwise the panel map and the deck diverge.
- The game loads PierBuilder.mjs as a module, so PierBuilderKnotGrain.mjs is installed beside it.
- Cities2 must exit before the files are replaced.

In the code: src/KnotGrain.cs Warp, UI/PierBuilderKnotGrain.mjs warpKnotGrain, src/WoodTexture.cs Build, woodMap in UI/PierBuilder.mjs.
