---
title: Deck boards can use three colors with plus and minus
author: Eugen
date: 2026-12-28
branch: master
id: l-b7635c85
scope: repo
status: active
src: agent
touches:
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - docs/panel-preview.html
  - src/PierUI.cs
  - src/Structure.cs
  - src/Style.cs
  - src/WoodStyles.cs
  - tools/panel-live.mjs
---

## Decided
- The deck can use one, two or three board colors. Plus adds the next board and minus removes the last one, because the player asked for a third color and those two buttons.
- One color shows only plus, two colors show plus and minus, and three colors show only minus. The last remaining color stays.
- Boards cycle the chosen colors in order. Old piers with twoBoards stay on two colors; color3 and threeBoards are new save fields.
## Tried and ruled out
- Keeping the old Вторая доска cube as the only add control: it could not add a third color or remove the last one.
## Watch out
- UI/PierBuilder.mjs, src/PierUI.cs and tools/panel-live.mjs all handle addBoard, dropBoard and color3.
- With the palette open, three board cubes plus minus must stay on one row. The board-row swatches use a 1rem gap so that row still fits the 421rem deck width.
- Cities2 must exit before PierBuilder.dll is replaced. The panel script alone cannot draw the third color.

## In the code
- src/Style.cs color3, threeBoards, AddBoard, DropBoard
- src/Structure.cs Draw cycles three colors
- UI/PierBuilder.mjs board row plus and minus
- src/WoodStyles.cs Capture and Find
