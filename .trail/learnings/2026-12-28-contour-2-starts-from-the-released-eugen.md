---
title: Contour 2 starts from the released contour point
author: Eugen
date: 2026-12-28
branch: master
id: l-f6ebb076
scope: repo
status: active
src: agent
touches:
  - PierBuilder.csproj
  - README.md
  - Tests/Program.cs
  - Tests/Tests.csproj
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - docs/panel-preview.html
  - src/Contours.cs
  - src/Editing.cs
---

## Decided
- After a point is placed on a closed contour and the mouse is released, the construction line of the next contour starts from that point, because the player needs to see contour 2 before its points exist.
- That point stays on contour 1 until the next click. The click away from it creates both contour 2 points at once: the first is the contour 1 point, the second is the click.
- Hovering the created contour 1 point turns it green. A click on that green point starts dragging and does not create contour 2.

## Tried and ruled out
- Starting contour 2 on the same click that inserts the contour 1 point: the release would already own the next contour, and a later click on the point could not return to dragging.
- Adding only the cursor point on the contour 2 click: the new contour then started beside contour 1 instead of from the created point.

## Watch out
- Cities2 must exit before PierBuilder.dll is replaced.
- The branch line is edit-mode Точки only. Closing a contour still turns point editing off.

In the code:
- src/Editing.cs branchRing, AimBranch, CommitBranch
- src/Panel.cs green branch point and construction line
