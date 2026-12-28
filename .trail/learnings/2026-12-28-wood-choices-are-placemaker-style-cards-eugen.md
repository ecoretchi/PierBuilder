---
title: "Wood choices are Placemaker-style cards, and two colors are a new style"
author: Eugen
date: 2026-12-28
branch: master
id: l-3a48798d
scope: repo
status: active
replaces: l-cc3733bd
src: agent
touches:
  - AGENTS.md
  - PierBuilder.csproj
  - README.md
  - Tests/Program.cs
  - Tests/Tests.csproj
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - docs/card.png
  - docs/edit.png
---

## Decided
- Show wood as a 3-column style browser like the Placemaker reference: preview card, name on the picture, selected ring, and a last card Новый стиль.
- The six ready woods stay the board choice. Clicking one selects that wood and turns the custom style off.
- Новый стиль turns on twoBoards. Then a Свой стиль card shows the two woods, and Доска 1 / Доска 2 pickers appear under the grid. Boards alternate the two colors only while that style is on.
- The style column is 328rem wide so three 96rem cards fit inside the column padding. Narrower, the third card wraps and the row looks like two columns.

## Tried and ruled out
- Keeping the old two-column samples plus a Кастомные доски switch: the player then sent the Placemaker style browser as the reference.
- Replacing the wood picker with cards and Доска 1 / Доска 2 slot buttons before a style is chosen: the player said that made the board choice more complicated.

## Watch out
- Swatches are titled Доска 1 or Доска 2 plus the wood name, so the UI test can tell them from the style cards.
- Old saves without boardColors still copy color into color2.

In the code:
- UI/PierBuilder.mjs wood style cards and Новый стиль
- UI/PierBuilder.css .pb-samples and .pb-style
- src/Style.cs twoBoards
- src/Structure.cs Draw
- src/PierUI.cs twoBoards, color, color2
