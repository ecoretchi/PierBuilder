---
title: Deck texture lives inside the deck section
author: Eugen
date: 2026-12-29
branch: master
id: l-27ebf6c6
scope: repo
status: active
replaces: l-b4296e9a
src: agent
touches:
  - AGENTS.md
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Contours.cs
  - src/Drawing.cs
  - src/Editing.cs
  - src/Panel.cs
  - src/PierUI.cs
  - src/Structure.cs
---

## Decided
- Texture belongs to the deck. The accordion is «Настил» and «Опоры и подкосы». The texture row sits inside «Настил» and changes only the boards.
- Five ready generator textures are named Сосна, Дуб, Кедр, Тик and Ясень. The cards use grayscale previews, and the labels do not say Генератор or текстура.
- Supports keep the previous default generator. Choosing a deck texture does not change piles or braces.
- Old saves remap texture slots once through style.textureRev. A photo slot stays on its photo with no ready card selected. A custom slot moves up by two because the ready list grew from three to five.
- Row gaps are a little larger: deck setting rows use 2.5rem and the other setting rows use 3.5rem.

## Tried and ruled out
- A separate texture accordion and a second texture row on the supports: the player said texture is no longer shared and belongs only to the deck.
- Colored wood photos on the texture cards: the player asked for texture without color.
- Naming a ready card Генератор: the player said that label is not needed.

## Watch out
- Tests/UI.mjs finds a texture card by class pb-texturepic and the wood name, because Дуб and Сосна are also wood cards.
- The installer copies texPine.jpg, texOak.jpg, texCedar.jpg, texTeak.jpg and texAsh.jpg.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: textureRow in UI/PierBuilder.mjs, TextureStyles.Presets, Style.Ensure textureRev, Structure.Draw support material.
