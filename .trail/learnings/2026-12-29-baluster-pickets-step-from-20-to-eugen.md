---
title: Baluster pickets step from 20 to 50 cm
author: Eugen
date: 2026-12-29
branch: master
id: l-f1cd9580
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
  - src/Entrance.cs
  - src/Furnish.cs
---

## Decided
- Baluster pickets use a step of 20 to 50 cm, in 5 cm steps. The player asked for that range after calling the parts штакеты. The detailed slider is `Шаг штакет` from 0.20 to 0.50 with step 0.05, and the compact button cycles 20, 25, 30, 35, 40, 45 and 50.
- A saved baluster step outside 20 to 50 cm returns to 25 cm. A value already inside the range snaps to the nearest 5 cm. The old post step of 2.2 m is outside this range, so switching to balusters resets it to 25 cm.
- Custom wooden rails keep their own post step from 0.8 to 4 m. Switching back to those rails restores 2.2 m when the baluster step is below 0.8.

## Tried and ruled out
- Leaving the baluster slider on the previous 8 to 40 cm range with 1 cm steps: the player asked for 20 to 50 with a step of 5.

## Watch out
- Furnish.Layout places pickets with a floor of 0.20 m, matching the new minimum.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: UI/PierBuilder.mjs number railStep and compactSteps.railStep, src/Style.cs Ensure, src/PierUI.cs railStep and railType, src/Furnish.cs Layout, tools/panel-live.mjs railType.
