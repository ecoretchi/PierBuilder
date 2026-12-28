---
title: Code-built panel preview is separate from the HTML mock
author: Eugen
date: 2026-12-28
branch: master
id: l-ebac3907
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
- http://127.0.0.1:8765/docs/panel-preview.html is a hand-written mock. It uses UI/PierBuilder.css, but the panel markup is not rendered by UI/PierBuilder.mjs.
- The panel assembled from the current code is tools/panel-live.html. It loads UI/PierBuilder.mjs, rewrites coui icon paths, and draws the same Panel the game uses. The player asked to check the current panel without starting the game.
- That live page is served with tools/serve-preview.mjs because a plain static server sent the module as text/plain. The saved design copy stays in docs/panel-preview-design.html.
## Tried and ruled out
- Treating docs/panel-preview.html as the code build: the player asked whether that address was assembled from the current code, and it is the mock.
## Watch out
- tools/panel-live.html needs React from tools/vendor and a server that returns .mjs as text/javascript.
- Click Доска 1 on the live page to open the color row. The mock always shows that row.
## In the code
- tools/panel-live.html
- tools/panel-live.mjs
- tools/serve-preview.mjs
- UI/PierBuilder.mjs
- docs/panel-preview.html
