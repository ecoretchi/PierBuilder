---
title: Compact skip chance ends at 99
author: Eugen
date: 2026-12-29
branch: master
cost: { minutes: 39, tokens: 253147 }
id: l-73a73eac
scope: repo
status: active
replaces: l-984c194b
src: agent
touches:
  - AGENTS.md
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.mjs
  - src/PierUI.cs
  - src/Style.cs
  - tools/panel-live.mjs
  - src/Furnish.cs
---

## Decided
- The compact skip-chance button cycles 5, 15, 25, 50, 75 and 99. The player asked to replace 100 with 99.
- 99 stays 99. Style.FitSkipChance keeps that value, and other values still snap to the nearest 5 percent from 0 to 100. Without that exception, Ensure and the skipChance command rounded 99 up to 100.
- The detailed slider still ends at 100. A full skip still happens only at 100. At 99 the layout keeps the rare seat where the roll is 99.

## Tried and ruled out
- Leaving the last compact chance at 100: the player asked for 99.
- Letting the old 5 percent snap rewrite 99: the compact button would show 100 again on the next state read.

## Watch out
- From 75 the compact button sends skipChance:99.
- The detailed slider can still set 100.

In the code: UI/PierBuilder.mjs compactSteps.skipChance, src/Style.cs FitSkipChance, src/PierUI.cs skipChance, src/Furnish.cs Layout skip test.
