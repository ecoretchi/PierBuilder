---
title: Contour thumbnails show only the contour number
author: Eugen
date: 2026-12-28
branch: master
id: l-fd4dbd39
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
- Contour thumbnails show only the number 1, 2, 3, because the player asked to drop the words Контур 1 and Контур 2. The number is centered on the square card.
- The panel draws that number from the contour index, so the label stays 1, 2, 3 even if an older state still sends Контур 1.

## Tried and ruled out
- Keeping Контур 1 on the half-size square: the words fill the card and the player asked for the number alone.

## Watch out
- The heading remains Контуры. Only the thumbnail label is the number.
- docs/panel-preview-design.html keeps the frozen Контур 1 and Контур 2 labels.

In the code:
- UI/PierBuilder.mjs contour thumbnail label
- src/PierUI.cs ContourMark name
- UI/PierBuilder.css .pb-contour .pb-stylename
