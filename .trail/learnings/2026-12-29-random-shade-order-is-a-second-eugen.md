---
title: Random shade order is a second switch beside board shades
author: Eugen
date: 2026-12-29
branch: master
id: l-3d2716a7
scope: repo
status: active
replaces: l-48180b96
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
- «Случайный порядок» is the same kind of switch as «Оттенки досок», and the two sit beside each other as two columns, because the player asked for that pair and could not see a radio inside one continuous row as the same control.
## Tried and ruled out
- A radio labeled «Случайный порядок» on the shade row: the player asked for two columns like «Сваи» and «Подкосы», because the radio stayed on one solid line.
## Watch out
- The live page caches the module script. Serve it with Cache-Control no-store, otherwise a reload can keep showing the previous panel.
- The rail color row is hidden for custom rails. The live preview opens FenceCityParkHigh01 so the crosshair is visible without an extra click.

In the code:
- UI/PierBuilder.mjs shade row
- tools/panel-live.mjs railFence
- tools/panel-live.html
