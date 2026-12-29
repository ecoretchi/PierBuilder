---
title: A second click on the last path point finishes the path
author: Eugen
date: 2026-12-29
branch: panel-canvas-fixes
id: l-3aefd68c
scope: repo
status: active
src: agent
touches:
  - ".grok/skills/cs2-modding-ui/SKILL.md"
  - AGENTS.md
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Drawing.cs
  - src/InfoCard.cs
  - src/Panel.cs
---

## Decided
- A path is not a contour. After two or more path points, a second click on the last point finishes the pier, the same way Построить and Enter do.
- The contour still closes by a click on its first point and stays a draft until Построить or Enter. That closing click still does not build the pier.
## Tried and ruled out
- Leaving path finish only on Построить and Enter: the player asked for the second click on the last path point, because a path has no ring to close.
## Watch out
- Cities2 must exit before PierBuilder.dll is replaced. The click uses the same 0.3 m reach as the old "too close to the last point" check.
## In the code
- src/Drawing.cs PathInput
- src/InfoCard.cs
- src/Panel.cs path points
