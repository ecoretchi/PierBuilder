---
title: Texture turn sits beside the board turn
author: Eugen
date: 2026-12-29
branch: master
id: l-a29dd358
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/PierUI.cs
  - src/Structure.cs
  - src/Style.cs
  - tools/BuildIcons.mjs
  - tools/InstallAfterExit.ps1
---

## Decided
- The deck heading has a second button, Развернуть текстуру на 90°, beside Развернуть доски на 90°, because the player asked for a texture turn next to the board turn. The click toggles style.textureTurn and Structure swaps the board UV axes, so the wood grain turns while the board direction stays. A second click restores the previous grain.
## Tried and ruled out
- Reusing boardTurn for the texture: that button rotates the boards themselves. The player asked for a separate texture button.
## Watch out
- Keep both button titles. The UI test clicks Развернуть доски на 90° and then Развернуть текстуру на 90°.
- Cities2 must exit before PierBuilder.dll is replaced. The waiting installer copies the new DLL after the game closes.
- Old saves without textureTurn keep the previous grain, because the field defaults to false.

In the code:
- UI/PierBuilder.mjs Настил heading buttons
- src/Style.cs textureTurn
- src/PierUI.cs textureTurn command
- src/Structure.cs BoardUv
