---
title: Edit panel height follows the content
author: Eugen
date: 2026-12-28
branch: master
id: l-f66f125f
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
- Size the edit panel blocks to their content instead of a fixed 520rem height. The fixed height left empty bands under the snap column, the settings columns and the park card.
- Keep the park card footer in normal flow under the stats. Absolute bottom only worked while the card was forced to 520rem.
- Keep the snap column aligned to the top of the row so it does not stretch into empty space.

## Tried and ruled out
- Leaving .pb-block at 520rem after the rail list became shorter: the extra height stayed as blank panel under the columns.

## Watch out
- Do not pin .pb-bottom to the bottom of .pb-costs, otherwise a content-sized card either overlaps the stats or grows empty space again.

In the code:
- UI/PierBuilder.css .pb-block, .pb-bottom, .pb-snaps
- UI/PierBuilder.mjs controls note
- Tests/UI.mjs panel height follows content
