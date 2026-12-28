---
title: Contour mock keeps the current panel and adds only contours and path
author: Eugen
date: 2026-12-28
branch: master
id: l-68fd8b4d
scope: repo
status: active
replaces: l-70154b85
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
- The contour review mock keeps the current panel: lift, trash, length step, style rename and delete, braces, furniture, skip chance, park column and the rail window. Only Контуры above Пирсы and the Дорожка button beside Точки are added.
- The Дорожка icon is two straight parallel lines.
- Contour thumbnails stay flat blueprint drawings. A thumbnail selects style only. Point mode edits every contour.
- After a contour closes, the next drawing starts the next contour and its thumbnail appears.
## Tried and ruled out
- A stripped mock that dropped rename, braces, skip chance and the rail window: the player asked to keep the finished panel and add only contours and the path button.
- A curved or volumetric path icon: the player asked for two straight lines.
## Watch out
- docs/contour-ui.html is the review mock. The live panel still has no Контуры row and no Дорожка button.
## In the code
- docs/contour-ui.html
- docs/panel-preview.html
- tools/BuildIcons.mjs walkway glyph
- images/pierbuilder/walkway.svg
