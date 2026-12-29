---
title: Clicking a generator texture opens the third column
author: Eugen
date: 2026-12-29
branch: master
id: l-14be816c
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - README.md
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Entrance.cs
  - src/PierUI.cs
  - src/Structure.cs
  - src/TextureStyles.cs
  - src/WoodTexture.cs
---

## Decided
- Clicking a generator texture, preset or custom, opens its settings in the third column. textureEdit stores the full slot. File cards Мелкое and Дуб only select the texture and close the generator.
- Preset generator cards are rebuilt each state, so an open preset editor overlays the current style grain, knots, noise, wave, sharp and scale onto that card. Slider changes write those fields on the active style.

## Tried and ruled out
- Opening the generator only on a second click of a custom card: the player asked to see the generator after pressing a generator texture.

## Watch out
- Tests/UI.mjs opens the custom card with textureEdit 7, the first custom slot after the seven presets.
- tools/panel-live.mjs uses the same full-slot textureEdit.

In the code: src/PierUI.cs textureEdit, editTexture and TextureCardsForUi, textureRow in UI/PierBuilder.mjs.
