---
title: Prefab rail window stays on screen and its title drags
author: Eugen
date: 2026-12-28
branch: master
id: l-0c685b91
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
- The prefab rail window opens on the right inside the settings dock, and its title bar drags it. The dock is nearly as wide as the game screen, so placing the window at left 100% pushed it past the right edge and hid the close button.

## Tried and ruled out
- Leaving the window at left 100% with no drag handler: the 20:14 session showed only the left edge of the Перила window, the close cross was off screen, and the window could not be moved back.

## Watch out
- Keep the close button titled Закрыть.
- A copied PierBuilder.mjs and PierBuilder.css do not change the already running game. Cities2 still has to exit before the new DLL is copied, and the panel update is visible after the next launch.

In the code:
- UI/PierBuilder.mjs railPicker and moveRailWin
- UI/PierBuilder.css .pb-railwin
- Tests/UI.mjs
