---
title: First contour side snaps 90 degrees from the start edge
author: Eugen
date: 2026-12-28
branch: master
id: l-26369a21
scope: repo
status: active
src: agent
touches:
  - src/Snap.cs
  - src/Editing.cs
  - src/SiteSnap.cs
  - src/SnapControls.cs
  - src/Drawing.cs
---

## Decided
- The first side of a contour uses the edge the contour started from for the 90 degree snap. Contour 2 has only the point taken from contour 1, so the snap reads that contour edge, and both edges when the start point is a corner.
- Starting contour 1 on a road or path edge uses that edge direction the same way. The road snap now keeps the edge direction with the snapped point.
- The branch line of contour 2 uses this snap before the second point is placed, because that second point is aimed before the new contour has its own side.

## Tried and ruled out
- Waiting until the new contour has two points: the first side then has no previous side, and the 90 degree snap does nothing.

In the code:
- src/Snap.cs Resolve applies the 90 degree snap from a start axis when the draft has one point
- src/Editing.cs AimBranch and CommitBranch aim the contour 2 side from the contour 1 edge
- src/SiteSnap.cs Axis keeps the road or path direction
- src/SnapControls.cs RememberStart stores the start edge
