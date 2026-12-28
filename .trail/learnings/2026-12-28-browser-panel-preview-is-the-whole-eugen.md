---
title: Browser panel preview is the whole dock page
author: Eugen
date: 2026-12-28
branch: master
id: l-516a1c25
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
- The panel the player checks in the browser is docs/panel-preview.html, the whole dock: snaps, controls, style cards, deck, rails, furniture, costs and the rail window. A two-column fragment is not that preview.
- Keep that page served while the player is looking at it. Stopping the local server and deleting a temporary page leaves the preview tab empty.
## Tried and ruled out
- Opening a short tools/panel-preview.html with only Настил and Борт и проход: the player asked where the whole UI preview went.
## Watch out
- docs/panel-preview.html uses ../UI/PierBuilder.css and ../images/pierbuilder, so it has to be opened from the repo root, for example /docs/panel-preview.html.
- Update the mock when the live panel layout changes: Кедр and Берёза cards, Выбор цвета on the right, and Тип перил icons on the heading row.
## In the code
- docs/panel-preview.html
- UI/PierBuilder.css
- UI/PierBuilder.mjs
