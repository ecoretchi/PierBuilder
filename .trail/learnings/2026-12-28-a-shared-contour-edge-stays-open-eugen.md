---
title: A shared contour edge stays open without railings
author: Eugen
date: 2026-12-28
branch: master
id: l-707a1633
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
- If two contours of the same pier share an edge, that shared segment is a passage. Rails are omitted on both sides of the shared segment, for custom rails and for network FencePrefab rails.
- A partial overlap opens only the shared piece. The free remainder of each edge keeps rails. A corner touch is not a shared edge.
- Clicked entrances stay for free outer edges. The shared passage is taken from geometry, not stored as an entrance.
- When the contours are pulled apart, the edge is outer again and the rails return.
- Benches stay off the shared passage, the same way Furnish.Layout already skips seating on an entrance edge.
## Tried and ruled out
- Leaving rails on a shared edge and cutting only a clicked entrance: the player asked for a passage between contours and said a common edge does not need railings.
- Opening the passage on only one contour: the other contour's fence would still block the walk.
## Watch out
- RailPath.Intervals and Furnish.Layout currently cut rails only for style.entries. Shared-edge omission belongs in the assembly of every contour, before custom and network rails are drawn.
- The live panel still edits one contour. docs/contour-ui.html is the review mock.
## In the code
- src/RailPath.cs Runs and Intervals
- src/Furnish.cs Layout
- src/NativeRails.cs SpawnRails
- src/Style.cs OnEdge
- docs/contour-ui.html
