---
title: Panel view switch is one icon toggle
author: Eugen
date: 2026-12-29
branch: master
id: l-23522cf7
scope: repo
status: active
replaces: l-45c7896b
src: agent
touches:
  - AGENTS.md
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/PierUI.cs
  - src/Structure.cs
  - src/Style.cs
  - src/WoodTexture.cs
  - tools/BuildIcons.mjs
  - tools/panel-live.html
---

## Decided
- The view switch beside the pier title is one icon toggle, because the player asked for a button with an icon rather than the two text buttons Подробно and Компактно. Clicking it swaps the whole panel between detailed sliders and compact round-robin buttons. The detailed icon shows slider tracks. The compact icon shows a tighter grid, and the button stays highlighted while the compact view is on.
## Tried and ruled out
- Two labeled buttons Подробно and Компактно: the player corrected that the switch should be one icon button.
## Watch out
- The button title is the view a click will open: Компактно while sliders are showing, Подробно while compact buttons are showing. The UI test clicks those titles.
- New glyphs viewDetail and viewCompact are written by tools/BuildIcons.mjs. The installer copies every svg from images/pierbuilder.

In the code: UI/PierBuilder.mjs view toggle, UI/PierBuilder.css .pb-view, images/pierbuilder/viewDetail.svg and viewCompact.svg.
