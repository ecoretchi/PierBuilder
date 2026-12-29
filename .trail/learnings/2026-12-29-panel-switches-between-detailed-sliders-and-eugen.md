---
title: Panel switches between detailed sliders and compact buttons
author: Eugen
date: 2026-12-29
branch: master
id: l-45c7896b
scope: repo
status: active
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
- The panel has two views, switched by «Подробно» and «Компактно» beside the pier title, because the player asked to try the whole layout both ways. Подробно keeps the current sliders. Компактно replaces numeric settings with round-robin buttons that show the current value, the same click pattern as the texture generator.
- Compact steps are a short list that includes the usual defaults, because cycling every slider tick would take too many clicks. Подробно still reaches the fine values.
## Tried and ruled out
- Replacing the sliders outright: the player asked to keep the current controls and switch views.
## Watch out
- Compact park stats use a short ladder from the current min, suggested and max. The live preview needs those ranges on its mock state, otherwise the tourism button stays on one value.

In the code: UI/PierBuilder.mjs compact view, UI/PierBuilder.css .pb-views and .pb-compactstep, tools/panel-live.mjs.
