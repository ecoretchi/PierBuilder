---
title: Approved panel design preview is kept as its own copy
author: Eugen
date: 2026-12-28
branch: master
id: l-fa3fd19f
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
- The design preview the player checks is kept as a separate copy: docs/panel-preview-design.html and docs/panel-preview-design.css. Later panel updates do not rewrite those two files, because the player asked for a copy that will not be overwritten.
- docs/panel-preview.html stays the working mock. A live render from UI/PierBuilder.mjs, if added, goes to its own page and leaves the design copy untouched.
## Tried and ruled out
- Rebuilding the only preview page from code: that would replace the design the player is checking.
## Watch out
- The design copy still loads icons from images/pierbuilder. Layout stays fixed because its stylesheet is the copied panel-preview-design.css.
## In the code
- docs/panel-preview-design.html
- docs/panel-preview-design.css
- docs/panel-preview.html
