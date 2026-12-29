---
title: Middle rail follows the top rail height
author: Eugen
date: 2026-12-29
branch: master
id: l-ff115f9a
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - Tests/Program.cs
  - src/PierUI.cs
  - src/Style.cs
  - tools/panel-live.mjs
---

## Decided
- The middle rail keeps its share of the top-rail height. Changing «Высота перил» from the minimum to the maximum and back used to clamp `railMid` down to the short rail and leave it there, so the middle rail stayed near the deck. The player asked to bind the middle rail to the top rail and to restore it when the height returns.
- `Style.SetRailHeight` scales `railMid` by the new height over the previous height, then `Ensure` clamps it into the rail. A middle rail left at a shorter rail's ceiling, such as 0.32 m after the 0.50 m minimum, returns to 48 percent of the current height.
- A middle rail that was set on purpose, such as 0.35 m or 0.80 m, keeps that share when the height changes. Old saves with no middle rail still start at 48 percent.

## Tried and ruled out
- Only clamping `railMid` to the new height: lowering the rail wrote the shorter ceiling into `railMid`, and raising the rail again left the middle rail at the bottom.

## Watch out
- `Furnish.Layout` and the side preview still read the stored `railMid`. The height slider must call `SetRailHeight` so the stored middle rail moves with the top rail.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: src/Style.cs SetRailHeight and FitRailMid, src/PierUI.cs railHeight, tools/panel-live.mjs railHeight, Tests/Program.cs middle rail follow.
