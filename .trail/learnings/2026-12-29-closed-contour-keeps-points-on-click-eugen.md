---
title: "Closed contour keeps points on, click starts the next contour"
author: Eugen
date: 2026-12-29
branch: master
id: l-3683ce8d
scope: repo
status: active
replaces: l-a650de49
src: agent
touches:
  - src/Contours.cs
  - src/Editing.cs
  - src/Drawing.cs
  - src/Panel.cs
---

## Decided
- After a contour closes, Точки stays on and that contour stays selected. The next contour starts without pressing Точки again.
- Closed-contour points stay visible while the next contour is drawn. A click on an existing point, press and release, places the next contour point there. Holding the button and moving drags the existing point.
- A click on a closed-contour edge inserts a point into that contour. Release does not ask whether the point belongs to the selected contour or starts a new contour.

## Tried and ruled out
- Turning point drawing off after close: the player then had to press Точки before contour 2.
- Starting contour 2 only after releasing an inserted edge point and clicking again: release felt like a choice between contour 1 and a new contour.
- Treating every press on an existing point as a drag: a click could not place the next contour point.

## Watch out
- Cities2 must exit before PierBuilder.dll is replaced. The waiting installer copies the panel files after the game closes.
- A contour thumbnail still selects style and turns drawing off, so Точки has to be pressed again after that choice.

In the code: `CommitOpen` in `src/Contours.cs`, `ShapeHold` and `UseContourPoint` in `src/Editing.cs`, point drawing in `src/Panel.cs`.
