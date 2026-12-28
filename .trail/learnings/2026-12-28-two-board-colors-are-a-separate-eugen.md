---
title: Two board colors are a separate custom board style
author: Eugen
date: 2026-12-28
branch: master
id: l-cc3733bd
scope: repo
status: active
replaces: l-327fcde7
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
- Keep the original wood samples: two columns, picture, name, and a check on the chosen wood. That picker still sets the pier wood.
- Two board colors are a separate style, Кастомные доски. The switch stays off by default, and only then shows the same samples for the second board.
- Boards alternate the two colors only while that style is on. Turning it off copies the first wood back onto the second board.

## Tried and ruled out
- Replacing the wood picker with Placemaker-style preview cards and Доска 1 / Доска 2 slot buttons: the player asked to leave the board choice as it was and add the second color as its own style.

## Watch out
- The second samples are titled Вторая доска and the wood name, so the UI test can tell them from the main picker.
- Old saves without boardColors still copy color into color2.

In the code:
- UI/PierBuilder.mjs wood samples and Кастомные доски
- src/Style.cs twoBoards
- src/Structure.cs Draw
- src/PierUI.cs twoBoards, color, color2
