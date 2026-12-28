---
title: Prefab rail choice opens in a floating window with a close cross
author: Eugen
date: 2026-12-28
branch: master
id: l-9a391e4a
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
- Prefab railing choice opens as a floating window with a close cross, because the inline list stretched the settings panel and covered the pier controls.
- The three rail icon buttons stay in the side column. The prefab icon opens the window; custom icons close it.
- PierBuilder catalog and spawn messages go through Colossal.Logging as well as Unity Debug, because the 19:20 launch wrote no PierBuilder lines to Player.log while the old 18:54 DLL was still installed.

## Tried and ruled out
- Leaving the prefab filter and list under the three icon buttons: the player asked for a floating window with a cross.
- Trusting Unity Debug.Log alone for the next fence check: this launch had no PierBuilder lines, and the installed DLL was still the 18:54 build without catalog created logs.

## Watch out
- Keep the close button titled Закрыть, otherwise the UI test cannot dismiss the window.
- After a city load Player.log should contain [PierBuilder] loaded, fence catalog created, and fence clones N/N. The 19:20 session still ran the 18:54 DLL, so missing prefab rails there are not a new spawn failure.

In the code:
- UI/PierBuilder.mjs railPicker
- UI/PierBuilder.css .pb-railwin
- src/PierLog.cs
- src/NativeRails.cs PierFenceCatalog
