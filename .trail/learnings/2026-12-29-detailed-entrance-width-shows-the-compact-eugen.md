---
title: Detailed entrance width shows the compact entry icon
author: Eugen
date: 2026-12-29
branch: master
id: l-19e2e1ff
scope: repo
status: active
replaces: l-3097c18c
src: agent
touches:
  - AGENTS.md
  - README.md
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Entrance.cs
  - src/PierUI.cs
  - src/Structure.cs
  - src/TextureStyles.cs
  - tools/panel-live.html
---

## Decided
- Detailed «Ширина входа» uses the same entryWidth icon as the compact entrance button, because the player asked for that icon too.
- The icon sits in the caption beside the label. The slider stays underneath.

## Tried and ruled out
- Leaving the detailed entrance label as plain text: the compact button already shows the entry icon, and the player wanted that same icon in the detailed view.

## Watch out
- In the code: UI/PierBuilder.mjs builds the detailed entrance label with caption entryWidth and Ширина входа. Compact still uses cycle with the entryWidth glyph.
