---
title: New decks start wider with a darker remapped tone
author: Eugen
date: 2026-12-28
branch: master
id: l-587a5e2c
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
- New piers start with rim 80 cm, board width 85 cm, gap 4 cm and thickness 18 cm, matching the deck the player set by eye.
- Tone default is -30. Slider -20 shows the old tone 0, slider +50 still shows the old +50, and the dark end moves to -70 so the old -50 remains reachable. The light half is a lerp from the new -20 to +50.
- Old saves without toneShift remap stored tone so the same wood look stays: values at or below 0 move down by 20, and positive values lerp onto the new -20..+50 span.

## Tried and ruled out
- Extending the linear scale to +70: that would make +50 brighter than the current +50, and the player asked to keep +50 as it is now.
- Leaving the tone range at -50..+50 after moving zero to -20: the old darkest look would disappear.

## Watch out
- Wood color uses ToneValue, not the raw slider. Tests must check -20 as the neutral look and +50 as the old maximum.
- Double-click on the tone slider resets to -20, the new neutral, not 0.

In the code:
- src/Style.cs ToneValue, toneShift, defaults
- UI/PierBuilder.mjs defaults and tone slider
- src/PierUI.cs tone clamp
