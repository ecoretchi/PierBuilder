---
title: Piles and braces keep their own texture row
author: Eugen
date: 2026-12-29
branch: master
id: l-21ce900c
scope: repo
status: active
replaces: l-27ebf6c6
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
  - tools/panel-live.html
---

## Decided
- Настил and опоры with подкосы each keep their own texture row. The support row sits inside «Опоры и подкосы» and uses the same cards, plus, minus and a right-side turn. Choosing a deck card leaves the support selection as it is.
- Piles and braces take the support texture. The pile material uses postTextureGrain, Knots, Noise, Wave, Photo and Sharp. Cylinder UVs and brace UVs use postTextureScale and postTextureTurn.
- PierUI reads the side token post, so pickTexture, addTexture, editTexture and dropTexture on the support row change postTextureSlot and leave textureSlot alone.

## Tried and ruled out
- Keeping supports on the previous default generator and hiding the support row: the player asked twice where the pile and brace textures are, and still could not see them.
- Sharing one texture with the deck: the player said the support texture must be separate.

## Watch out
- Tests/UI.mjs finds a texture card by class pb-texturepic and the wood name. Compact view shows both rows, so a second Мелкое is the support card.
- Cities2 must exit before PierBuilder.dll is replaced. The waiting installer copies the panel files after the game closes.

In the code: textureRow in UI/PierBuilder.mjs, Command in src/PierUI.cs, Structure.Draw in src/Structure.cs.
