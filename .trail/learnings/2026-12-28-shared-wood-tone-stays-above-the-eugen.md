---
title: Shared wood tone stays above the selected board tone
author: Eugen
date: 2026-12-28
branch: master
id: l-659e1adc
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
- Тон древесины stays above the board cubes and sets the tone of every board at once, because the player asked to keep the shared tone on top.
- The selected board gets its own tone slider under the cubes and the color palette, labeled Тон доски 1, 2 or 3. That slider appears only while a board cube is selected.
- Changing one board tone leaves the other boards as they are. The shared slider writes the same value to tone, tone2 and tone3.

## Tried and ruled out
- Replacing Тон древесины with the selected board tone: the player asked to keep the shared tone on top and add the board tone below.

## Watch out
- Cities2 must exit before PierBuilder.dll is replaced. The panel can show both sliders from the script; toneAll reaches the deck only after the new DLL loads.

In the code:
- UI/PierBuilder.mjs shared tone and selected board tone
- src/PierUI.cs toneAll
