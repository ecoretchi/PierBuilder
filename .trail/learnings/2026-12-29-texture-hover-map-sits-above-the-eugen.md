---
title: Texture hover map sits above the hovered card
author: Eugen
date: 2026-12-29
branch: master
id: l-86cc7c35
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
- The texture hover map sits above the card under the pointer. Its left offset is the card center minus half the map width, so Мелкое, Сосна and Ясень each get their own place. File maps stay 148 rem. Generator maps stay 74 rem.
- Generator card faces fill the 22 rem picture inside the button. Only the hover map is half size.

## Tried and ruled out
- Leaving `.pb-texturetip { left:0 }`: every hover map stayed at the left start of the texture row.
- Shrinking the generator card faces to 11 rem: the player asked to shrink only the tooltip map.

## Watch out
- The live panel dock is scaled, so the hover offset converts the card rectangle by the texture block scale before writing rem.
- Tests/UI.mjs has no canvas, so a generator hover may show no map. The file hover still checks the left offset.

In the code: textureRow and textureBlock in UI/PierBuilder.mjs, .pb-texturetip and .pb-texturepic in UI/PierBuilder.css.
