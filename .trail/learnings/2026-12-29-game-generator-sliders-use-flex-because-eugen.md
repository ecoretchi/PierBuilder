---
title: Game generator sliders use flex because grid is dropped
author: Eugen
date: 2026-12-29
branch: panel-canvas-fixes
id: l-88baed67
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
- The detailed generator sliders stay in two columns in the game as well as in the live panel. The game drops display:grid, so the two columns are a wrapping flex row with a fixed cell width.

## Tried and ruled out
- Keeping display:grid and two equal columns: the live browser shows two columns, and the game stacks every slider in one column because Cohtml rejects display:grid.

## Watch out
- The texture column is 354 rem wide. Each slider cell has to stay narrow enough for two cells and the gap to fit, or the second cell wraps onto its own line.

In the code: .pb-texturegrid in UI/PierBuilder.css, the generator sliders in UI/PierBuilder.mjs.
