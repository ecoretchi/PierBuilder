---
title: Knot sliders name the spot and size grows it
author: Eugen
date: 2026-12-29
branch: master
id: l-3447d799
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
- The knot sliders are named «Сучки кол-во» and «Размер сучков», because «Количество» and «Размер» did not say what they change.
- The knot is a dark spot on the map, and «Размер сучков» grows that spot. The old streak was too thin and pale, so moving the size slider looked like nothing changed.
## Tried and ruled out
- Leaving the flat pale knot: size 1 and size 6 both hid the spot inside the grain.
- Keeping size 3 at the old thin radius: the player asked to see the spot and to see it grow.
## Watch out
- WoodTexture.Knot and woodKnot must keep the same oval, and KnotGrain must bend around that same spot.
- Cities2 must exit before the new panel is copied.

In the code: UI/PierBuilder.mjs captions and woodKnot, src/WoodTexture.cs Knot, src/KnotGrain.cs Warp.
