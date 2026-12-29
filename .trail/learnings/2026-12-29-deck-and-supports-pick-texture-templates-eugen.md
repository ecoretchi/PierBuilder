---
title: "Deck and supports pick texture templates, generator settings open in a window"
author: Eugen
date: 2026-12-29
branch: master
id: l-b4296e9a
scope: repo
status: active
replaces: l-4d8dc257
src: agent
touches:
  - src/Style.cs
  - src/PierUI.cs
  - src/Structure.cs
  - UI/PierBuilder.mjs
  - UI/PierBuilder.css
  - Tests/UI.mjs
  - AGENTS.md
---

## Decided
- Настил and опоры with подкосы each keep their own texture template. Choosing a card on one row leaves the other row as it is.
- The texture rows work like the wood cards: ready templates Генератор, Мелкое and Дуб, plus a plus button and a minus button. Plus adds a custom generator texture and opens a separate window with grain, knots, noise, wave, sharpness and scale. Minus removes the selected custom texture. Ready templates stay.
- Clicking a ready texture selects it. Clicking the selected custom texture again reopens its generator window.
- Custom textures live in texture-styles.json. Old piers copy the deck texture onto the supports the first time the style is read, so a saved pier keeps the look it already had.

## Tried and ruled out
- Leaving the generator sliders in the texture section: the player asked to move those settings into the add window.
- One shared texture for the deck and the supports: the player asked for a separate support texture.
- Turning a ready texture off with a second click: the row now always has one selected template.

## Watch out
- `Tests/UI.mjs` looks for texture cards by titles such as `Мелкое · текстура`, because `Дуб` is also a wood card.
- Cities2 must exit before `PierBuilder.dll` is replaced. The waiting installer copies the panel files after the game closes.

In the code: `TextureStyles` in `src/TextureStyles.cs`, support fields on `Style`, `textureRow` and the texture window in `UI/PierBuilder.mjs`. `Structure.Draw` applies the support texture to the pile and brace material.
