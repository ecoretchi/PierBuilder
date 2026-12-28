---
title: Each board color keeps its own tone
author: Eugen
date: 2026-12-28
branch: master
id: l-b69d3ab4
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
  - src/Mod.cs
---

## Decided
- Each board color keeps its own tone. Доска 1 uses tone, Доска 2 uses tone2, and Доска 3 uses tone3, because the player asked to set the tone of every chosen board color separately.
- Selecting a board cube switches the tone slider to that board and labels it Тон доски 1, 2 or 3. With no cube selected the slider still edits the first board.
- Old saves copy the single tone onto the other boards once. A new board starts with the tone of the board before it.
- Two boards with the same color still draw apart when their tones differ.

## Tried and ruled out
- One shared Тон древесины for every board: changing the tone then recolored every selected board color together.

## Watch out
- Cities2 must exit before PierBuilder.dll is replaced. The panel can show Тон доски 2 from the script, and the deck uses the separate tone only after the new DLL loads.
- boardToneSet marks saves that already store tone2 and tone3. Missing flag means copy tone after the old tone shift.

In the code:
- src/Style.cs tone2, tone3, BoardShade and BoardWood
- src/Structure.cs Draw board colors
- src/PierUI.cs tone2 and tone3
- UI/PierBuilder.mjs tone slider
