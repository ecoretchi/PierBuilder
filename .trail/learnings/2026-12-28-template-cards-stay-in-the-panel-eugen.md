---
title: Template cards stay in the panel and scroll when they overflow
author: Eugen
date: 2026-12-28
branch: master
id: l-9f65725a
scope: repo
status: active
replaces: l-bce6f6b0
src: agent
touches:
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - docs/panel-preview.html
  - tools/panel-live.mjs
  - docs/panel-preview-design.html
---

## Decided
- The first settings column is titled Шаблоны пирсов, because the player asked to rename Пирсы.
- The template cards stay inside the settings panel and the window. The list height stops at the lower of the Настил and Борт columns and the window bottom. Extra rows scroll with the same custom bar as the rail list, and the bar appears only when the cards overflow.
- The style column is 344rem wide so three 96rem cards and the scrollbar sit side by side. At 328rem the third card wraps.

## Tried and ruled out
- Letting the style column grow the panel: saved cards then drew below the dark panel onto the game view.
- Capping the list only to the window: on a tall window the cards still stuck out below the settings panel.
- A native scrollbar: the Cities UI list already uses a custom track, and the player marked that bar on the template column.

## Watch out
- The heading text is Шаблоны пирсов. Tests/UI.mjs looks for that string.
- Контуры sit above the template heading, so the measured list height starts below those thumbnails.
- docs/panel-preview-design.html stays the frozen design copy and still says Пирсы.

In the code:
- UI/PierBuilder.mjs Panel style list, styleRoom and styleScroll
- UI/PierBuilder.css .pb-samples, .pb-styles and .pb-stylescroll
- Tests/UI.mjs
- docs/panel-preview.html
