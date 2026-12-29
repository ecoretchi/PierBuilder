---
title: Park zone width sits with the pier indicators
author: Eugen
date: 2026-12-29
branch: master
id: l-76ce7a6e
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
- Park-zone width sits in the «Показатели пирса» card, directly above «Туризм», and only while the park is on, because the player asked to move it next to the park stats.
- Walk width stays in the left drawing column, because it is the passage width rather than a park indicator.
## Tried and ruled out
- Leaving the zone slider beside walk width: the park setting then sits apart from tourism and the other indicators.
## Watch out
- `ParkQuote.Calculate` prices construction and upkeep from deck area and perimeter, because the quote reads `area`. `style.tileSize` sets the park cell in `ZoneLayout` and is not an input to the quote, so moving the zone slider leaves the card price unchanged.

In the code: `UI/PierBuilder.mjs` draws `tileSize` in `.pb-costs`; `src/ParkQuote.cs` reads `area`; `src/ZoneLayout.cs` reads `tileSize`.
