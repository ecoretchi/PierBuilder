---
title: Detailed accordion opens one section from the full header
author: Eugen
date: 2026-12-29
branch: master
id: l-e70f6313
scope: repo
status: active
replaces: l-037334f6
src: agent
touches:
  - UI/PierBuilder.mjs
  - UI/PierBuilder.css
  - Tests/UI.mjs
  - AGENTS.md
---

## Decided
- Detailed view keeps one accordion section open. «Настил» starts open. A click across the full header, including the empty stretch beside the title, opens that section and closes the others. Clicking the open header closes it, so the column can also sit with every section shut.
- The board-turn and texture-turn buttons stay on the header and stop that click, so they change the boards or the texture and leave the open section as it is.
- Compact view still shows «Настил», «Текстура» and «Опоры и подкосы» together, with the title «Текстура» and no fold marks.

## Tried and ruled out
- Leaving each section independently open: the user asked for the usual accordion, one open section and the others hidden.
- A title button that only covers the words: the header has to take a click across its full length.

## Watch out
- `Tests/UI.mjs` keeps a real hook list for the panel. After a texture click, «Настил» is closed, so a later check that needs the gap slider or the shade row resets that hook list or opens the section again. A mock that always returns the initial state cannot open «Опоры и подкосы».
- Cities2 must exit before `PierBuilder.dll` is replaced. The waiting installer copies the panel files after the game closes.

In the code: `deckFold` and `fold` in `UI/PierBuilder.mjs`. The header is `.pb-foldhead` in `UI/PierBuilder.css`; the title button `.pb-fold` grows with `flex:1`.
