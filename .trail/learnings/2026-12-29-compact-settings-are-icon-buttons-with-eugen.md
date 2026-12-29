---
title: Compact settings are icon buttons with step bars
author: Eugen
date: 2026-12-29
branch: master
id: l-00305a97
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/PierUI.cs
  - src/Structure.cs
  - src/Style.cs
  - src/WoodTexture.cs
  - tools/BuildIcons.mjs
  - tools/panel-live.html
---

## Decided
- Compact view replaces both the slider and its text label with one round-robin button, because the player asked for icons instead of sliders and text in the compact layout. The button shows the setting icon, the same rising step bars as the lift step, and the current value. Подробно keeps the previous row: icon, text and slider.
## Tried and ruled out
- Compact buttons with only the icon and the number: the player pointed at the lift-step button and said the gradation bars were missing.
## Watch out
- The bars follow the compact step list. A value between steps lights the nearest lower step. Park stats and the park zone drop their text labels only while compact is on.
- New park-stat glyphs are attraction, leisure, wellbeing, coverage and capacity in tools/BuildIcons.mjs.

In the code: UI/PierBuilder.mjs cycle, UI/PierBuilder.css .pb-compactstep.
