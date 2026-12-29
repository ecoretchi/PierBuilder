---
title: Keep the pier toolbar button as the icon button
author: Eugen
date: 2026-12-29
branch: panel-canvas-fixes
id: l-89c2bce6
scope: repo
status: active
replaces: l-45b39084
src: agent
touches:
  - AGENTS.md
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
---

## Decided
- The custom rail side preview draws its own pixels and keeps the PNG when the game canvas cannot hand pixels back or export one. The same cache keeps a failed preview from redrawing every frame.
- The pier toolbar button stays the game FloatingButton with the pier icon. The player confirmed that button was fine before the panel fix.

## Tried and ruled out
- Reading the rail picture back with getImageData and toDataURL: in the game those calls are missing, so the totals column stayed empty while the wood maps, which already built their own PNG, still drew.
- Leaving the preview on the canvas export path only: the panel stayed up, but custom balusters showed no side view.
- Replacing the pier button with a large square labeled Пирс: that square hid the icon the player already had, and the player said the original icon button had no problem.

## Watch out
- Cities2 must exit before PierBuilder.dll is replaced. The panel script can be copied while the game runs, but the game has to restart before the new picture code loads.
- A missing pier button during a broken panel is not proof that FloatingButton fails to paint. Restore the original icon button before changing its shape.

In the code: railMap and paintRail in UI/PierBuilder.mjs, Launcher in the same file, .pb-railmap in UI/PierBuilder.css.
