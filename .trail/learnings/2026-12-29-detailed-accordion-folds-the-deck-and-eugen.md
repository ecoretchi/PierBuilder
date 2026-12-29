---
title: Detailed accordion folds the deck and the supports
author: Eugen
date: 2026-12-29
branch: master
id: l-fe45e46d
scope: repo
status: active
replaces: l-e70f6313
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
- Detailed view keeps one accordion section open. «Настил» starts open. «Опоры и подкосы» is the other section. A click across the full header opens that section and closes the other. Clicking the open header closes it.
- Texture cards and the texture turn button sit inside «Настил». Compact view shows «Настил» and «Опоры и подкосы» together, with the deck texture row under the deck controls.

## Tried and ruled out
- A third accordion section «Текстура»: the player moved texture into the deck because it belongs only to the boards.
- A title button that only covers the words: the header still takes a click across its full length.

## Watch out
- Tests/UI.mjs keeps a real hook list for the panel. Opening supports hides the deck texture cards. A later check that needs the deck opens «Настил» again.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: deckFold and fold in UI/PierBuilder.mjs. The header is .pb-foldhead in UI/PierBuilder.css.
