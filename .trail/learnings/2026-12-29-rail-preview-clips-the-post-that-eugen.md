---
title: Rail preview clips the post that crosses the edge
author: Eugen
date: 2026-12-29
branch: master
id: l-079f32cf
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.mjs
  - src/PierUI.cs
  - src/Style.cs
  - tools/panel-live.mjs
---

## Decided
- The side preview keeps the real post step from the left edge. The player asked not to plant an extra post on the right edge of that preview.
- A post whose step carries it across the right edge is drawn at that real position and clipped by the preview edge. The same clip covers a picket or a V/X bay that crosses the edge.
- The built railing still divides each span into equal bays. This change is only the totals side view.

## Tried and ruled out
- Keeping a closing post on the right edge of the preview: the last bay became a leftover, and the player asked to drop that extra post.

## Watch out
- The preview canvas is 240 px wide, with the railing drawn from x=16 to x=224. Posts are 8 px wide, and the clip stops at x=224.
- Cities2 must reload the panel script before the side view changes. The DLL did not change.

In the code: UI/PierBuilder.mjs railMap, Tests/UI.mjs rail preview clip.
