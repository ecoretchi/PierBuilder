---
title: Shared tone and board tone move separately
author: Eugen
date: 2026-12-28
branch: master
id: l-ff08545b
scope: repo
status: active
src: agent
touches:
  - PierBuilder.csproj
  - README.md
  - Tests/Program.cs
  - Tests/Tests.csproj
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - docs/panel-preview.html
  - src/Contours.cs
  - src/Editing.cs
---

## Decided
- Тон древесины and Тон доски are independent. The shared slider writes only tone. The selected board writes only shade, shade2 or shade3.
- A board shade of -20 adds nothing. The deck color uses the shared tone plus that board shade, because the player saw both sliders move together when they shared one value.
- Old saves keep their shared tone. Missing board shades start at -20, so the pier looks the same until a board tone is moved.

## Tried and ruled out
- Showing the shared slider from tone while board 1 also wrote tone: moving the selected board moved the shared slider with it.
- toneAll copying one value onto every board: moving the shared slider then moved the selected board slider too.

## Watch out
- Cities2 must exit before PierBuilder.dll is replaced. The panel can keep the sliders apart from the script; the deck combines them only after the new DLL loads.

In the code:
- src/Style.cs shade, BoardToneValue and BoardWood
- UI/PierBuilder.mjs tone and shade sliders
- src/PierUI.cs shade, shade2 and shade3
