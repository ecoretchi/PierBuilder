---
title: Deck texture turn sits in the deck texture row
author: Eugen
date: 2026-12-29
branch: master
id: l-1fee813e
scope: repo
status: active
replaces: l-a29dd358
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
- Развернуть текстуру на 90° sits in the deck texture row inside «Настил». The click toggles style.textureTurn and turns only the board grain. The board-turn button stays on the «Настил» header.

## Tried and ruled out
- Leaving the texture turn on a separate texture header: that header is gone, because texture now lives in the deck section.
- Reusing boardTurn for the texture: that button rotates the boards themselves.

## Watch out
- The UI test clicks Развернуть текстуру на 90° while «Настил» is open.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: textureRow in UI/PierBuilder.mjs, style.textureTurn, Structure.BoardUv.
