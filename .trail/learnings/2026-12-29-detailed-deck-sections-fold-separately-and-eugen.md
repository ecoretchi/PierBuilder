---
title: Detailed deck sections fold separately and compact view keeps them open
author: Eugen
date: 2026-12-29
branch: master
id: l-037334f6
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Mod.cs
  - src/PierUI.cs
  - src/Removal.cs
  - src/Structure.cs
  - src/Style.cs
---

## Decided
- Detailed view folds «Настил», «Текстура» and «Опоры и подкосы» as separate accordion sections. Each section starts open, and closing one leaves the others as they are, so the deck, the texture and the piles can stay visible together.
- Compact view keeps those blocks open and adds the title «Текстура». Collapsed detailed state is ignored while the compact view is on, so the compact controls stay on screen.
- The board-turn and texture-turn buttons sit on the section header, so they stay usable when that section is closed.
- The fold mark is a CSS triangle. `images/pierbuilder/down.svg` is a download arrow, so it is the wrong glyph for a closed section.

## Tried and ruled out
- Starting the three sections closed: the detailed panel would hide the board sliders and the generator until each title is opened, and the existing UI checks look for those controls on the first detailed render.

## Watch out
- `Tests/UI.mjs` first gives every `useState` the shared value `0`. The fold state is stored as closed=`false`, so that mock still renders the sections open. A later compact-view check uses a real hook list and clicks the titles.

In the code: `fold` in `UI/PierBuilder.mjs` builds `.pb-fold` in the detailed deck column and plain `.pb-heading` titles in compact view. Styles are `.pb-foldhead`, `.pb-fold` and `.pb-foldmark` in `UI/PierBuilder.css`.
