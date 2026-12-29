---
title: Custom texture settings can delete the open card
author: Eugen
date: 2026-12-29
branch: master
id: l-c0c0e181
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - README.md
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Entrance.cs
  - src/PierUI.cs
  - src/Structure.cs
  - src/Style.cs
---

## Decided
- Custom texture settings show a trash icon beside close, because the player asked for a delete icon next to the cross. The icon removes the custom texture whose settings are open, then closes that window.
- Ready presets stay without a delete icon, because a ready card cannot be removed. The minus button still pops only the last added custom texture.
- The delete command is dropTexture with the open slot. A drop without a slot still pops the last custom card.

## Tried and ruled out
- Showing the trash icon on preset settings: those templates stay in the library.

## Watch out
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: UI/PierBuilder.mjs texture window, src/PierUI.cs dropTexture, tools/panel-live.mjs dropTexture.
