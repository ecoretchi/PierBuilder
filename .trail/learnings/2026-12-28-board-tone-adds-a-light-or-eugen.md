---
title: Board tone adds a light or dark offset
author: Eugen
date: 2026-12-28
branch: master
id: l-2b154969
scope: repo
status: active
replaces: l-d6f005e3
src: agent
touches:
  - src/Style.cs
  - UI/PierBuilder.mjs
  - Tests/Program.cs
---

## Decided
- Board tone is an offset on the shared tone, not a multiplier. The board slider stays 0..200 percent. 100 adds 0 and leaves the shared tone. 0 adds -100 and darkens. 200 adds +100 and lightens. The deck uses ToneValue(tone) + shade - 100, then Paint lerps that amount.
- Multiplying was dropped after the player saw 100 darken the board and 0 lighten it. The default shared tone is negative, so a larger factor made the board darker and a zero factor removed that darkening.
- Paint clamps the lerp amount to 1, because the board offset can carry the tone past 100.
## Tried and ruled out
- Keeping shade/100 as a factor on the shared tone. With a dark shared tone, 200 darkened further and 0 looked lighter, the reverse of the board slider the player asked for.

In the code:
- src/Style.cs BoardToneValue adds BoardShade-100 to ToneValue(tone)
- UI/PierBuilder.mjs boardToneValue uses the same offset
- src/Style.cs Paint caps the lerp amount at 1
