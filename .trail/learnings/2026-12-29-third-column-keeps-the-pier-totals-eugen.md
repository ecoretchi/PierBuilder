---
title: Third column keeps the pier totals until a texture is open
author: Eugen
date: 2026-12-29
branch: master
id: l-7efcc01b
scope: repo
status: active
replaces: l-1423aee0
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
- The third settings column stays open and shows the pier result: deck height, pile count, and benches with stools. A full settings recap would repeat controls already on the panel. Entrance count stays on the Входы button.
- Opening a custom texture replaces that summary with the generator. Closing the generator brings the summary back.
- Compact view keeps the same third column, because the request did not limit the summary to the detailed view.
- While drawing or editing, pile and seat counts come from the live preview. A selected built pier still reads its stored view, because leftover preview counts would be wrong on the closed card.

## Tried and ruled out
- Leaving the closed panel two columns wide: the player asked for the third column to always show the result.
- Repeating every setting in the third column: the player rejected the duplication.
- Publishing zeros until a pier is selected: a new contour would show empty totals while the preview is already drawn.

## Watch out
- In the code: UI/PierBuilder.mjs renders pb-summary as the third settings column and swaps in 	extureWindow while 	extureEdit is open. PierTool.State uses preview counts when nothing is selected. 	ools/panel-live.mjs needs sample piles, enches and seats or the live column shows zeros.
