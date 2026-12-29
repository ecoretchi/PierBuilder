---
title: File textures come first and show a larger map on hover
author: Eugen
date: 2026-12-29
branch: master
id: l-bfc15107
scope: repo
status: active
replaces: l-27ebf6c6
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
- File textures come first in the deck row: Мелкое loads woodFine.jpg and Дуб loads woodOak.jpg. The generator cards Сосна, Дуб, Кедр, Тик and Ясень follow, then custom textures.
- Hovering a card that has a picture shows a tooltip with a larger grayscale map of that texture.
- Old saves remap slots once more through style.textureRev. A photo pier selects the matching file card. Other slots move up by two because the two file cards were inserted in front.

## Tried and ruled out
- Leaving only the five generator cards: the player asked for jpg and png file textures to come first.
- A text-only hover hint: the player asked for a larger map picture.

## Watch out
- Tests/UI.mjs finds texture cards by class pb-texturepic. The file card Дуб and the generator card Дуб share that name, so the test checks the first three texture titles are Мелкое, Дуб and Сосна.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: TextureStyles.Presets, Style.ShiftFileSlot, textureRow and .pb-texturetip.
