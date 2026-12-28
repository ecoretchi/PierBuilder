---
title: Board turn stays dead until the game loads the DLL that handles boardTurn
author: Eugen
date: 2026-12-28
branch: master
id: l-4a17fb83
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
- The board-turn icon sits at the right of the Настил heading. A click sends boardTurn, the loaded mod toggles style.boardTurn, and the edit preview redraws because EditInput redraws whenever dirty is set.
- A copied PierBuilder.mjs can show that icon while the game is still running the DLL loaded at launch. If that DLL has no boardTurn field, the click only shows the hint and the boards stay put. The new DLL takes effect after Cities2 fully exits and the game starts again.

## Tried and ruled out
- Treating a dead board-turn click as a panel layout bug: in the 19:36 launch the icon was visible, the hint Развернуть доски на 90° appeared, and Оттенки досок still toggled. The installed DLL from 18:54 contained railFence and no boardTurn.

## Watch out
- Do not replace PierBuilder.dll while Cities2 is running. Copy UI files separately; C# changes need a full game restart.
- Keep the button title Развернуть доски на 90°.

In the code:
- UI/PierBuilder.mjs Настил heading button
- src/PierUI.cs Command boardTurn
- src/Editing.cs EditInput
- src/Deck.cs Generate
