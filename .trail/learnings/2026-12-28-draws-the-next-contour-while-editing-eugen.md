---
title: "Точки draws the next contour while editing a pier"
author: Eugen
date: 2026-12-28
branch: master
id: l-ece9d338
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
- With Точки on, placing points draws a contour because that is how the first ring is made: the first contour of a new pier, the next contour after one closes, and another contour while editing a built pier.
- While editing, a click on a node or an edge still moves or inserts a point, because otherwise the existing rings could not be corrected. A click away from those rings starts the next contour, because a free click is the same gesture that starts the first contour.
- Closing that contour stores it and leaves drawing ready, because the player asked to draw the next contour immediately and to keep Построить or Применить as the build step.
- Right-click while a new contour is open undoes its last point. It does not pull a closed contour back into the draft, because Undo at an empty draft would otherwise reopen the last closed part of the pier being edited.
## Tried and ruled out
- Leaving edit-mode Точки as insert and drag only: after the pier was built, the player could not start a second contour and could only add points on the existing ring.
- Treating every edit click as a new contour: node moves and edge inserts would stop working.
## Watch out
- Cities2 must be restarted before the new DLL loads.
- A new contour while editing keeps the pier height. The point limit stays 256 per contour, and interior overlap is still rejected.
## In the code
- src/Drawing.cs OnUpdate and PointInput
- src/Editing.cs EditInput and StartContour
- src/Contours.cs CommitOpen
- src/Panel.cs Draw
