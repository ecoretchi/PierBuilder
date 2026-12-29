---
title: Detailed texture sliders sit in two columns
author: Eugen
date: 2026-12-29
branch: master
id: l-2c762fe1
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/PierUI.cs
  - src/Structure.cs
  - src/Style.cs
  - src/WoodTexture.cs
  - tools/BuildIcons.mjs
---

## Decided
- In the detailed view, grain, knots, noise, wave, sharpness and scale sit in two columns, because the player asked to pack those six sliders. Each cell keeps the icon, the label, the slider and the value. Compact keeps the round-robin buttons.
## Tried and ruled out
- Leaving the six detailed sliders in one full-width column: the player asked for two columns.
## Watch out
- While a ready texture is on, the first four cells stay muted and the two-column grid stays. The scale readout has to fit 0,25×.

In the code: UI/PierBuilder.mjs pb-texturegrid, UI/PierBuilder.css .pb-texturegrid.
