---
title: Detailed passage width shows the compact walk icon
author: Eugen
date: 2026-12-29
branch: master
id: l-3097c18c
scope: repo
status: active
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
- Detailed «Ширина прохода» uses the same walk icon as the compact passage button, because the player asked for that icon on the detailed setting.
- The icon sits in the caption beside the label. The slider stays underneath.

## Tried and ruled out
- Leaving the detailed label as plain text: the compact button already shows the walk icon, and the player wanted that same icon in the detailed view.

## Watch out
- In the code: UI/PierBuilder.mjs builds the detailed passage label with caption walk and Ширина прохода. Compact still uses cycle with the walk glyph.
