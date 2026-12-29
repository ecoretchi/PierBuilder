---
title: Custom rail posts step up to 2 m
author: Eugen
date: 2026-12-29
branch: master
id: l-36d20903
scope: repo
status: active
replaces: l-f1cd9580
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
- Baluster pickets use a step of 20 to 50 cm, in 5 cm steps. The detailed slider is `Шаг штакет` from 0.20 to 0.50 with step 0.05, and the compact button cycles 20, 25, 30, 35, 40, 45 and 50.
- A saved baluster step outside 20 to 50 cm returns to 25 cm. A value already inside the range snaps to the nearest 5 cm. The custom post step is outside this range, so switching to balusters resets it to 25 cm.
- Custom wooden posts use `Шаг стоек` from 0.8 to 2 m. The player said the post step is limited to 2 m and asked the slider to stop there. The old ceiling was 4 m and the old default was 2.2 m. A saved post step above 2 m clamps to 2 m. A post step below 0.8 m returns to 2 m. Switching back from balusters restores 2 m when the baluster step is below 0.8.
- Baluster posts stay 2.2 m apart. `Шаг штакет` changes the pickets, not those posts.

## Tried and ruled out
- Leaving the post slider at 4 m: the player asked the slider to match the 2 m limit.
- Leaving the default at 2.2 m: that value sits past the new 2 m ceiling.

## Watch out
- Furnish.Layout places pickets with a floor of 0.20 m, and custom posts with a ceiling of 2 m.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: UI/PierBuilder.mjs number railStep and compactSteps.railStep, src/Style.cs Ensure, src/PierUI.cs railStep and railType, src/Furnish.cs Layout, tools/panel-live.mjs railType.
