---
title: Contour thumbnails are half-size squares
author: Eugen
date: 2026-12-28
branch: master
id: l-760ba702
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
  - src/Contours.cs
  - src/Mod.cs
  - src/Panel.cs
---

## Decided
- Contour thumbnails are 48rem squares, half the old 96rem width, because the player asked for smaller square contour cards. Style cards stay 96 by 72.
- Six square thumbnails fit in the style column, so the row clears the right margin on every sixth card. The contour name uses 9rem type so Контур 1 stays inside the square.

## Tried and ruled out
- Halving the thumbnail to 48 by 36: the player asked for squares, and a short rectangle still reads as the old card shape.

## Watch out
- docs/panel-preview-design.html keeps the frozen 96 by 72 contour cards. The live panel and docs/panel-preview.html use UI/PierBuilder.css.

In the code:
- UI/PierBuilder.css .pb-contourwrap and .pb-contour
- Tests/UI.mjs contour thumbnail size
