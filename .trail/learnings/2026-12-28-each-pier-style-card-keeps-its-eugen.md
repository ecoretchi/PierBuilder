---
title: Each pier style card keeps its own deck settings
author: Eugen
date: 2026-12-28
branch: master
id: l-6b8008ff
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
- Each card in the Пирсы column keeps its own full settings, including the six ready woods such as Дуб. Changing board width on one card and then clicking another card restores that other card's saved width.
- Switching a card first saves the card that was open, then applies the chosen card. Contour entries and park settings stay with the pier.
- Ready-wood templates live in wood-styles.json under templates. Old files without that list start each ready wood from the default deck values and that wood color.

## Tried and ruled out
- Treating a ready wood click as a color change only: the player changed board width, clicked Дуб, and the width stayed, so the ready cards were not real style templates.
- Saving only the custom style cards: custom cards already restored width, while Сосна, Дуб and the other ready woods did not.

## Watch out
- RememberStyle used to return when woodSlot was below zero, so edits on a ready wood never reached wood-styles.json.
- Cities2 must exit before the new PierBuilder.dll is copied. The panel script can be copied earlier, but the card restore needs the matching DLL and a full restart.

In the code:
- src/WoodStyles.cs templates, MergeTemplates, ApplyWood
- src/PierUI.cs RememberStyle, wood click, pickStyle, readyWood
- UI/PierBuilder.mjs ready wood highlight
