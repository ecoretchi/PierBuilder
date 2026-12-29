---
title: Compact skip chance uses six chances
author: Eugen
date: 2026-12-29
branch: master
cost: { minutes: 27, tokens: 228018 }
id: l-984c194b
scope: repo
status: active
replaces: l-87e1e6c5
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
- The detailed skip-chance slider still moves by 5 percent from 0 to 100. Style.Ensure and the skipChance command still snap a saved value to the nearest 5 percent.
- The compact skip-chance button cycles only 5, 15, 25, 50, 75 and 100. The player asked for that short list in compact mode only. From the default 25 the next press goes to 50.
- A value set on the detailed slider, such as 40, stays until the compact button is pressed. The next press then takes the next listed chance above the current value.

## Tried and ruled out
- Keeping the compact button on every 5 percent from 0 to 100: that list drew 21 bars and the player asked compact mode to offer only the six chances.
- Changing the detailed slider to the same six values: the player limited the short list to compact mode.

## Watch out
- Default skip chance stays 25, which is already on the compact list.
- The UI test clicks the compact button at 25 and expects skipChance:50.

In the code: UI/PierBuilder.mjs compactSteps.skipChance and the detailed skipChance slider step 5, src/Style.cs Ensure, src/PierUI.cs skipChance.
