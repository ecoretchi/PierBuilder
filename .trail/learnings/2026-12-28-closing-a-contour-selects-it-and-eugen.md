---
title: Closing a contour selects it and snaps shared edges
author: Eugen
date: 2026-12-28
branch: master
id: l-a650de49
scope: repo
status: active
src: agent
touches:
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - docs/panel-preview.html
  - src/Contours.cs
  - src/Drawing.cs
  - src/Editing.cs
  - src/Join.cs
  - src/PierUI.cs
---

## Decided
- After a contour closes, select that contour in Контуры and turn point drawing off, because the player finished a contour, changed the color, and the change landed on the next contour while the cursor could still draw.
- A new contour starts only after Точки is turned on again. The first point then copies the selected style and clears entrances.
- While drawing the next contour, a point within 0.45 m of an existing contour snaps to that contour's corner or edge. Guides and 45 degree snap run first, then the contour snap puts the point back on the shared side.
- Closing checks the start point within that same 0.45 m, and CommitOpen seats the ring on nearby contour edges before the overlap test. A side placed just inside the neighbor used to fail as Контуры пересекаются, so the closing click appeared to do nothing.
## Tried and ruled out
- Leaving drawing on after close: the next color edit and the next click belonged to a contour that was not selected yet.
- Edge snap of 0.08 m only: the player could not land contour 2 on the shared side, and the close click then failed the overlap check.
## Watch out
- Cities2 must exit before PierBuilder.dll is replaced.
- Undo on an empty draft reopens the last contour and turns drawing back on.
- Player.log from the failed close had no PierBuilder exception. The close returned false with the overlap status.

## In the code
- src/Contours.cs CommitOpen, SnapContour, SeatOnContours, BeginNextContour
- src/Drawing.cs PointInput close and contour snap
- src/Join.cs NearEdge reach
- src/Editing.cs StartContour
