---
title: Rail preview builds its own PNG when the canvas cannot export
author: Eugen
date: 2026-12-29
branch: panel-canvas-fixes
id: l-45b39084
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
---

## Decided
- The custom rail side preview draws its own pixels and keeps the PNG when the game canvas cannot hand pixels back or export one. The same cache keeps a failed preview from redrawing every frame.
- The pier toolbar button is a plain square with the word Пирс. The game FloatingButton and a flex button with an icon did not paint in that row.

## Tried and ruled out
- Reading the rail picture back with getImageData and toDataURL: in the game those calls are missing, so the totals column stayed empty while the wood maps, which already built their own PNG, still drew.
- Leaving the preview on the canvas export path only: the panel stayed up, but custom balusters showed no side view.

## Watch out
- Cities2 must exit before PierBuilder.dll is replaced. The panel script can be copied while the game runs, but the game has to restart before the new picture code loads.

In the code: railMap and paintRail in UI/PierBuilder.mjs, Launcher in the same file, .pb-railmap in UI/PierBuilder.css.
