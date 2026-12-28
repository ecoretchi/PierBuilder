---
title: Deck seating does not lift a prop twice
author: Eugen
date: 2026-12-28
branch: master
id: l-5b132faa
scope: repo
status: active
replaces: l-d2549c8f
src: agent
touches:
  - src/PropSeat.cs
---

## Decided
- Seating a prop on the deck is repeatable. The deck lift is the clearance from terrain to the deck, and it is applied once. A later seat keeps that height instead of adding the clearance again.
- Why: the ray hit already puts the control point on the deck, and LiftTemps seats the same preview every frame. The old seat treated the current height above terrain as an extra lift, so each pass raised the prop by the deck clearance and the preview climbed into the sky. The next mouse move rebuilt the preview from the terrain hit, so the prop dropped back to the ground.
## Tried and ruled out
- Adding the current height above terrain on every seat: that height already included the deck lift after the first pass.

In the code:
- src/PropSeat.cs Seat keeps a prop already on the deck at deck height plus the player elevation above the deck
