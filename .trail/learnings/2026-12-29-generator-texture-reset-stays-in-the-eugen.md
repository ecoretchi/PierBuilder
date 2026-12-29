---
title: Generator texture reset stays in the settings window
author: Eugen
date: 2026-12-29
branch: master
id: l-5ef5c484
scope: repo
status: active
replaces: l-6e3c46c6
src: agent
touches:
  - AGENTS.md
  - README.md
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Entrance.cs
  - src/PierUI.cs
  - src/Structure.cs
  - src/Style.cs
---

## Decided
- Reset-to-default for a generator preset stays in the open generator header, next to close. The player asked why the same icon was drawn on the texture buttons themselves, and those cards stay plain.
- The icon appears only for Сосна, Дуб, Кедр, Тик and Ясень while that preset editor is open. File textures and custom textures have no reset.
- Reset restores grain, knots, noise, wave, sharpness and scale from TextureStyles.Presets. It leaves «Применить цвет» alone, because that switch belongs to the deck or the posts.

## Tried and ruled out
- A reset icon on each default generator card: it covered the texture button and the player rejected it.

## Watch out
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: UI/PierBuilder.mjs resetTexture in the generator header, src/PierUI.cs resetTexture, tools/panel-live.mjs presetDefaults.
