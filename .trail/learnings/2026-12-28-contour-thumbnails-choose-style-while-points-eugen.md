---
title: Contour thumbnails choose style while points edit every contour
author: Eugen
date: 2026-12-28
branch: master
id: l-b47df1e9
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
- Contour thumbnails sit in the Пирсы column above the style cards. Each thumbnail shows the contour shape and its name.
- A thumbnail selects that contour for style editing only: wood, boards, rails and entrances. It does not switch point editing.
- Point mode edits every contour at once: any point, any edge, and selection.
- After contour 1 is closed, the next points drawn beside it start contour 2 of the same pier. The new contour and its thumbnail appear immediately. A separate add-contour command is not required.
## Tried and ruled out
- A contour list in the left tool column: the player asked to put contours above the style cards, as thumbnails.
- Using the thumbnail to enter point editing for one contour: points, edges and selection stay available across all contours.
## Watch out
- docs/contour-ui.html is the review mock for this layout. The live panel still edits one contour.
## In the code
- docs/contour-ui.html contour thumbnails and point-edit note
- UI/PierBuilder.mjs first column heading Пирсы
