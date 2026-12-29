---
title: "Compact setting buttons center the icon, bars and value"
author: Eugen
date: 2026-12-29
branch: master
id: l-aa4a9f1c
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Mod.cs
  - src/PierUI.cs
  - src/Removal.cs
  - src/Structure.cs
  - src/Style.cs
---

## Decided
- Compact setting buttons center the icon, the step bars and the value inside the button, because the player pointed at Настил and Мебель and said those contents stuck to the bottom.
- The bars stay on one baseline inside `.pb-bars`. Centering each bar on its own would lift the short bars off that baseline.
- The lift-step button in the top strip keeps its bottom alignment. The complaint was about the compact setting buttons.

## Tried and ruled out
- Leaving `align-items:flex-end` on `.pb-compactstep` and `.pb-texturestep`: that copied the lift-step button and pushed the icon, bars and value to the bottom of the setting button.
- Setting the button itself to `align-items:center` while the bars stayed direct children: each bar would center separately and the steps would lose their shared baseline.

## Watch out
- The UI test looks for the step bars inside `.pb-bars`.
- Cities2 must exit before `PierBuilder.dll` and the panel files are replaced.

In the code: `cycle` and the compact texture buttons in `UI/PierBuilder.mjs`, `.pb-compactstep`, `.pb-texturestep` and `.pb-bars` in `UI/PierBuilder.css`.
