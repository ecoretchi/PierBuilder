---
title: A separate 45 degree snap pulls a new point from neighboring corners
author: Eugen
date: 2026-12-28
branch: master
id: l-829a1673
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
  - docs/card.png
  - docs/edit.png
---

## Decided
- 45 degree snap is its own toggle, Направляющие 45°, separate from the 90 degree straight snap and from the orthogonal guides.
- While drawing, the new side snaps to 45 degrees or 135 degrees from the previous side.
- While editing a closed pier, inserting a point and pulling it searches 45 degree rays from the two neighboring corners. The axes are the far edge at each neighbor and the line between those neighbors. If both rays meet near the cursor, the point snaps to that crossing.
- A caught 45 degree guide wins over the orthogonal guides, and the dashed guide is drawn from the neighboring corner through the pulled point.
- The toggle starts on. Site snaps still win when they catch the cursor.

## Tried and ruled out
- Folding 45 degrees into the existing 90 degree button: the player asked for a separate snap, especially for pulling a new point on an already built pier.

## Watch out
- Snap.Resolve keeps the old argument list working; the 45 degree flag is the last argument and defaults off, so older tests stay unchanged.
- Do not replace PierBuilder.dll while Cities2 is running.

In the code:
- src/Snap.cs Diagonal, Pull, Resolve
- src/SnapControls.cs MoveNode and angle45
- src/Drawing.cs drawing snap
- UI/PierBuilder.mjs Направляющие 45°
