---
title: Custom rail preview is a small side view on blue-gray
author: Eugen
date: 2026-12-29
branch: master
id: l-d81b59e6
scope: repo
status: active
replaces: l-1abcba01
src: agent
touches:
  - AGENTS.md
  - README.md
  - Tests/Program.cs
  - Tests/Tests.csproj
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Entrance.cs
  - src/PierUI.cs
  - src/Structure.cs
---

## Decided
- The totals column draws a side view of the selected custom railing: posts, the top rail, the middle rail on custom rails, and vertical pickets on balusters. The player corrected the earlier top-down contour.
- The preview stays only for custom rails and custom balusters. Prefab fences hide it.
- The preview width is one third of the totals column. The background is a blue-gray gradient, #9aafc0 to #6a8296.
- The detailed accordion heading for rails and furniture is «Перила и мебель».

## Tried and ruled out
- Keeping the top-down contour map: the player asked for the railing seen from the side, with posts, the top rail and pickets visible.
- Leaving the preview as wide as the totals column: the player asked to make that preview region three times smaller.
- The pale #e7eef3 to #c8d5df wash: the player said that background read as white.

## Watch out
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: railMap in UI/PierBuilder.mjs, .pb-railmap in UI/PierBuilder.css, fold title in the detailed deck column.
