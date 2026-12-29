---
title: Default generator textures reset from an icon
author: Eugen
date: 2026-12-29
branch: master
id: l-6e3c46c6
scope: repo
status: active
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
- Each default generator texture, Сосна, Дуб, Кедр, Тик and Ясень, has a reset icon on the card and again in the generator header. The player asked for a reset-to-default icon on those templates. File textures and custom textures stay without it.
- Reset restores grain, knots, noise, wave, sharpness and scale from TextureStyles.Presets. It leaves «Применить цвет» alone, because that switch belongs to the deck or the posts, not to the template.
- Reset changes the side only when that side already uses the template or its editor is open. Resetting an unused card does not switch the selected texture.

## Tried and ruled out
- Relying on a second click of the preset card: in the game that click reapplies the factory preset, but the live panel keeps the edited card, and the player asked for an explicit icon.

## Watch out
- The card icon sits in the corner of the 26 rem button. The header icon is the same «Сбросить до дефолта» action while the generator is open.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: UI/PierBuilder.mjs resetTexture, src/PierUI.cs resetTexture, tools/panel-live.mjs presetDefaults.
