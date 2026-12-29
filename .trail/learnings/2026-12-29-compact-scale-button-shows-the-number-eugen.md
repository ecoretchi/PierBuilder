---
title: Compact scale button shows the number without the multiplier mark
author: Eugen
date: 2026-12-29
branch: master
id: l-50bc68f5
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
- The compact scale button shows only the number, such as 0,75, because the player asked to drop the «×» after the number.
- The button title still says the multiplier, for example «Масштаб 0,75×», so the hover text keeps the unit. The detailed scale slider still shows «×».
- The button keeps its fixed width, so the texture row does not jump when the value changes.

## Tried and ruled out
- Dropping «×» from the title as well: the compact centimeter buttons kept the unit in the title, and the same hover text still names the scale.

## Watch out
- Tests/UI.mjs finds the compact scale button by the title «Масштаб 1× · нажмите для смены» and checks that the face text has no «×».

In the code: `scaleText` and the compact `.pb-texturescale` face in `UI/PierBuilder.mjs`.
