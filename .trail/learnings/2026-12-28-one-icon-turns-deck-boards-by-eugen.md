---
title: One icon turns deck boards by 90 degrees
author: Eugen
date: 2026-12-28
branch: master
id: l-10031c48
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
- One icon button beside Настил toggles style.boardTurn and rotates deck boards 90 degrees from the first edge.
- Board slicing uses the turned axes. Pile rows stay on the original first-edge grid, so posts and braces do not jump when the boards turn.
- Old saves without boardTurn keep the previous board direction.

## Tried and ruled out
- Reusing the boardTurn axes for pile placement: the interior post grid rotated with the boards and moved the existing supports.

## Watch out
- Keep the button title Развернуть доски на 90°, otherwise the UI test cannot click it.
- Deck.Generate must restore the first-edge axes before placing piles.

In the code:
- src/Deck.cs Generate
- src/Style.cs boardTurn
- UI/PierBuilder.mjs Настил heading
- images/pierbuilder/boardTurn.svg
