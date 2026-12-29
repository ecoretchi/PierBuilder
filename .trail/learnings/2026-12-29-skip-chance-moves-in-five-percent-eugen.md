---
title: Skip chance moves in five percent steps
author: Eugen
date: 2026-12-29
branch: master
id: l-87e1e6c5
scope: repo
status: active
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
- Skip chance moves in steps of 5 percent, from 0 to 100. The detailed slider uses step 5, and the compact button cycles 0, 5, 10 and so on through 100.
- Style.Ensure and the skipChance command snap a saved value to the nearest 5 percent, so an old 37 becomes 35.
- The panel copies style.skipChance only when that key is in the UI defaults. Without skipChance there, the slider always showed 25 percent even after the value changed.

## Tried and ruled out
- Leaving the detailed slider on 1 percent steps: the player asked for a 5 percent step.
- Keeping the compact list at 0, 10, 25, 50, 75, 100: that list skipped the 5 percent steps.

## Watch out
- Default skip chance stays 25, which already lands on a 5 percent step.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: UI/PierBuilder.mjs skipChance slider step 5 and compactSteps.skipChance, defaults.skipChance, src/Style.cs Ensure, src/PierUI.cs skipChance.
