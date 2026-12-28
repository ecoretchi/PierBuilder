---
title: "Rail preview, custom rail step, and full style templates"
author: Eugen
date: 2026-12-28
branch: master
id: l-de05076e
scope: repo
status: active
replaces: l-fa812c12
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
- The two custom rail buttons draw their icons again. The prefab button stays the third icon.
- Changing a prefab railing clears the previous preview fence and spawns the newly selected FencePrefab. Apply already used the selected prefab; the preview must do the same before Apply.
- Custom rails show Высота перил. Custom two-rail posts use Шаг стоек, and custom balusters use Шаг штакет.
- The prefab rail window opens fixed at the upper right, as on the wide edit screenshot, and its title still drags it.
- A Древесина card is a full style template. Новый стиль saves the current settings, and later edits of that card update the same template. Selecting the card restores those settings. Contour entries stay with the pier.
- Board colors sit on one row: one or two cubes, then a palette to the right. The palette closes with Готово or when another control is clicked.

## Tried and ruled out
- Leaving the custom rail toggle without an image: the buttons stayed empty while the prefab icon still showed.
- Keeping a preview fence just because rails were live: a new prefab choice then left the first fence on screen.
- Saving only the two wood colors in a style card: the player asked the template to remember every setting.

## Watch out
- Old wood-styles.json files that only store color and color2 still load as templates.
- Cities2 must exit before PierBuilder.dll is replaced. The panel files can be copied earlier, but the preview fix needs the new DLL and a full restart.

In the code:
- UI/PierBuilder.mjs railPicker, board row, template cards
- UI/PierBuilder.css .pb-railwin and .pb-boardrow
- src/NativeRails.cs ShowPreviewRails, RailsUse, ClearPreviewRails
- src/Furnish.cs railStep
- src/WoodStyles.cs Capture and Apply
- src/PierUI.cs newStyle, pickStyle, RememberStyle
