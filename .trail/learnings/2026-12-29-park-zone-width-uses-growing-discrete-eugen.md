---
title: Park zone width uses growing discrete steps
author: Eugen
date: 2026-12-29
branch: master
id: l-cf78522b
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/PierUI.cs
  - src/Structure.cs
  - src/Style.cs
  - src/WoodTexture.cs
  - tools/BuildIcons.mjs
---

## Decided
- Park-zone width uses the growing steps 10, 16, 26, 42, 50, 68 and 100 m, in both the detailed slider and the compact button, because the player asked for a discrete ladder like 1, 2, 4, 6, 10, 16, 26 rather than every metre from 10 to 100. The ladder continues that series from 10, and 50 stays because it is the default.
- Indicator labels share one column and the park card is wide enough for the zone hint, because the zone row used a wider label and ran past the card edge.

## Tried and ruled out
- Keeping a linear 1 m slider for the park zone: the knob at 100 m crowded the value, and the player asked for discrete growing steps.
- A literal factorial ladder 1, 2, 6, 24: the jumps skip the useful park-zone sizes.

## Watch out
- A saved width between steps stays until the slider or the compact button moves it. The next compact click goes to the next higher step.
- Double-click on the park-zone slider restores 50 m.

In the code: UI/PierBuilder.mjs tileSteps and PierSlider steps, UI/PierBuilder.css .pb-statrow and .pb-costs, src/Style.cs SnapTileSize.
