---
title: Panel preview shows contour thumbnails above the style cards
author: Eugen
date: 2026-12-28
branch: master
id: l-4be39e8d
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
- docs/panel-preview.html shows the live panel, so Контуры sit above Пирсы and Дорожка sits under Точки, the same as UI/PierBuilder.mjs. The player was looking at that preview and asked where the contours went.
- In the game the Контуры row appears once the pier has a contour. The installed panel script still builds that row.
## Tried and ruled out
- Leaving docs/panel-preview.html without the contour thumbnails: the preview then starts at Пирсы and the player cannot see the contour row.
## Watch out
- docs/contour-ui.html is an older review mock. The page the player checks is docs/panel-preview.html.
- Contour thumbnails use images/pierbuilder/contourBlueprint.svg.
## In the code
- docs/panel-preview.html Контуры and Дорожка
- UI/PierBuilder.mjs contours and Дорожка
