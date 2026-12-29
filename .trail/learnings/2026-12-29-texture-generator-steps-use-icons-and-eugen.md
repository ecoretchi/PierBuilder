---
title: Texture generator steps use icons and keep the number
author: Eugen
date: 2026-12-29
branch: master
id: l-f364da6a
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - PierBuilder.csproj
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/PierUI.cs
  - src/Structure.cs
  - src/Style.cs
  - src/WoodTexture.cs
---

## Decided
- Волокно, Сучки, Шум and Волна are icon buttons. The Russian name stays in the title and the hover hint. The step bars and the number stay on the button, because the control is round-robin and the number is the current step.
## Tried and ruled out
- Leaving the words on the button: the row was already tight, and the request was to replace that text with icons.
## Watch out
- Tests/UI.mjs finds these buttons by title, for example «Волокно 4 · нажмите для смены». The visible label is now only the number.
- New glyphs live in tools/BuildIcons.mjs as textureGrain, textureKnots, textureNoise and textureWave. Each needs the white svg and the -accent svg.

In the code: UI/PierBuilder.mjs texture row, tools/BuildIcons.mjs, images/pierbuilder/textureGrain.svg and the matching knots, noise and wave files.
