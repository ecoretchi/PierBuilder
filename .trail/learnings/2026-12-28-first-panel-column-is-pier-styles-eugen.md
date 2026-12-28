---
title: First panel column is pier styles and deck settings stay together
author: Eugen
date: 2026-12-28
branch: master
id: l-bce6f6b0
scope: repo
status: active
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
- The first settings column in UI/PierBuilder.mjs is titled Пирсы and holds only style cards, because the player asked for styles in that column and every other setting in the remaining columns.
- Board color cubes, the palette, and Оттенки досок sit in the Настил column with the other deck settings, because the player marked those controls to leave the area under the style cards.

## Tried and ruled out
- Leaving the compact board row and Оттенки досок under the style cards: the player showed that those settings belong with the other deck controls, and the first column should stay styles only.

## Watch out
- The heading text is Пирсы. Keep the board buttons titled Доска 1 and Вторая доска, otherwise the UI test cannot find them.

In the code:
- UI/PierBuilder.mjs Panel wood and deck columns
- UI/PierBuilder.css .pb-deck .pb-boardrow
- Tests/UI.mjs
