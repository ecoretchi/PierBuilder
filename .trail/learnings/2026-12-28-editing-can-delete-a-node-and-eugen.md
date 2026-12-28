---
title: Editing can delete a node and follow a neighbor edge
author: Eugen
date: 2026-12-28
branch: master
id: l-10625bf4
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
- While editing with Точки on, right-click a contour node to delete it. Three points stay as the minimum.
- Dragging a node can follow the continuation of a neighbor's far edge. The neighboring point picks the next edge, and the guide runs along that edge past the neighbor. This works from either neighbor, not only the previous one.
- The edge guide appears when the dragged point comes near that continuation, and it wins over the 90 degree snap, the 45 degree guides and the orthogonal guides.

## Tried and ruled out
- Leaving node editing without deletion: the player could add and drag points, but could not remove one.
- Using only the previous-neighbor 90 degree snap for this: it required dragging almost along the edge, and it ignored the other neighbor. The player showed the guide continuing the next edge from the neighboring point.

## Watch out
- Entries on the two edges that meet at the removed point are remapped onto the merged edge in Style.DropPoint.
- Do not replace PierBuilder.dll while Cities2 is running.

In the code:
- src/Editing.cs right-click delete and EditHint
- src/Snap.cs Follow
- src/SnapControls.cs MoveNode
- src/Style.cs DropPoint
- src/Panel.cs Guide uses diagA and diagB
