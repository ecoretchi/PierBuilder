---
title: Random seat skip chance is a 0 to 100 slider
author: Eugen
date: 2026-12-28
branch: master
id: l-70f94fa0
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
- Random seat skip chance is style.skipChance from 0 to 100, default 25, because the player asked for a slider instead of the fixed 25 percent skip.
- Old saves without skipChanceSet get 25 in Style.Ensure, because a missing int would otherwise load as 0 and stop skipping.

## Tried and ruled out
- Keeping the fixed note Шанс пропустить место — 25 percent: the player asked to set that chance from 0 to 100.

## Watch out
- Furnish.Layout skips a seat when skipChance is 100, or when a roll under 100 is below skipChance. At 0 every fitted seat stays.
- Cities2 must be restarted to load the new PierBuilder.dll.

In the code:
- src/Style.cs skipChance, skipChanceSet, Ensure
- src/Furnish.cs Layout
- src/PierUI.cs skipChance
- UI/PierBuilder.mjs Шанс пропуска
