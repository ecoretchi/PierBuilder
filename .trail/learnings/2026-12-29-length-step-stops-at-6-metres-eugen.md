---
title: Length step stops at 6 metres
author: Eugen
date: 2026-12-29
branch: master
id: l-7d98e678
scope: repo
status: active
replaces: l-02cc7263
src: agent
touches:
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/PierUI.cs
  - src/Structure.cs
  - src/Style.cs
  - tools/BuildIcons.mjs
  - tools/panel-live.html
  - tools/panel-live.mjs
---

## Decided
- The length step goes from 1 m to 6 m, because the player set the maximum step to 6 m. After 6 m the step button returns to 1 m. The game clamps lengthStep to 1 through 6, and the panel shows at most 6 m even if an older value was higher.
## Tried and ruled out
- Leaving the old 8 m ceiling: the player asked for a maximum of 6 m.
## Watch out
- The UI test finds the toggle by the title Привязка к шагу длины. The visible label Шаг длины sits beside that button.
- lengthStep accepts 1 to 6 and sets grid. From 6 m the step button sends lengthStep:1.

In the code:
- src/PierUI.cs lengthStep command
- UI/PierBuilder.mjs length step button
- tools/panel-live.mjs lengthStep clamp
