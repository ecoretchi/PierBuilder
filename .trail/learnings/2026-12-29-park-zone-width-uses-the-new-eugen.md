---
title: Park zone width uses the new metre ladder
author: Eugen
date: 2026-12-29
branch: master
id: l-f21500c3
scope: repo
status: active
replaces: l-cf78522b
src: agent
touches:
  - AGENTS.md
  - README.md
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Entrance.cs
  - src/PierUI.cs
  - src/Structure.cs
  - src/Style.cs
---

## Decided
- Park-zone width uses the steps 0, 1, 2, 4, 5, 10, 15, 20, 25, 50, 100, 125, 150, 175, 200, 250 and 300 m, because the player asked for that ladder. The detailed slider and the compact park card both read tileSteps. Default stays 50 m.
- ZoneLayout accepts 0 through 300 m. At 0 the park cells are skipped, because a zero tile would cut the core into walk-width strips. Values from 1 m upward keep their own cell size.

## Tried and ruled out
- Keeping the old 10 to 100 m clamp: the new ladder starts at 0 and ends at 300.

## Watch out
- A saved width between steps stays until the slider moves it. SnapTileSize then picks the nearest step, and a tie keeps the lower step.
- Double-click on the park-zone slider still restores 50 m.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: UI/PierBuilder.mjs tileSteps, src/Style.cs SnapTileSize, src/ZoneLayout.cs tile clamp, tools/panel-live.mjs tileSize.
