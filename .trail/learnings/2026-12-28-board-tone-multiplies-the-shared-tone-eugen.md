---
title: Board tone multiplies the shared tone
author: Eugen
date: 2026-12-28
branch: master
id: l-d6f005e3
scope: repo
status: active
replaces: l-ff08545b
src: agent
touches:
  - src/Style.cs
  - src/PierUI.cs
  - UI/PierBuilder.mjs
  - Tests/Program.cs
---

## Decided
- Shared tone and each board tone multiply. The shared slider stays a signed percent through the existing ToneValue map. Each board shade is a percent from 0 to 200, and 100 is the neutral factor 1. The deck uses clamp(ToneValue(tone) * shade / 100, -50, 50), then Paint lerps that percent with lerp(wood, black or white, t). Adding the two tones was dropped because the player asked for 0.1 times 2 to become 0.2.
- Old saves have no shadePercent flag. Ensure sets those board shades to 100 so the pier keeps the shared tone until a board tone moves. A shade command sets shadePercent.
## Tried and ruled out
- Keeping the board slider at -70..50 and mapping -20 to factor 1. The factor could not reach 2, and the player example uses board tone 2.

In the code:
- src/Style.cs BoardToneValue multiplies ToneValue(tone) by BoardShade/100
- UI/PierBuilder.mjs boardToneValue uses the same product, and the board slider range is 0..200
- src/PierUI.cs shade, shade2 and shade3 clamp to 0..200
