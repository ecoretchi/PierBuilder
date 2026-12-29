---
title: Compact park indicators sit in a wrapping train
author: Eugen
date: 2026-12-29
branch: master
id: l-20dddb8c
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
  - src/TextureStyles.cs
  - tools/panel-live.html
  - tools/panel-live.mjs
---

## Decided
- In compact view the park-zone button and the five pier indicators sit in a wrapping train, because the player asked not to keep them in one column. The buttons stay in order and continue on the next line when the card width runs out.
- Detailed view keeps the labeled slider rows. With no path, compact still shows the locked leisure, wellbeing, coverage and capacity rows under the train, because those rows fall back to sliders.
- Indicator tips in the train span the whole train, so the explanation stays readable over the narrow buttons.

## Tried and ruled out
- Leaving each compact indicator on its own right-aligned row: the player asked for a chain instead of one column.
- Putting all six buttons on one line: their combined width is wider than the park card.

## Watch out
- Tests/UI.mjs expects six compact buttons inside .pb-statrain and no train after switching back to detailed view.
- Cities2 must exit before the panel files are replaced.

In the code: UI/PierBuilder.mjs builds .pb-statrain in the costs card. UI/PierBuilder.css wraps that row and lets the tip use the train as its containing block.
