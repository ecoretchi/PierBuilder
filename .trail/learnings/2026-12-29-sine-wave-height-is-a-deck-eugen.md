---
title: Sine wave height is a deck texture setting
author: Eugen
date: 2026-12-29
branch: master
id: l-1b9167bf
scope: repo
status: active
replaces: l-891617d6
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
- Волна runs from 1 to 6 and changes the height of the main sine. Step 3 keeps the previous amplitude. Lower steps make the bands paler, higher steps make them stronger. The same amplitude also changes the bump height of that sine.
- The second texture row holds Шум, Волна and Масштаб, because the wave height is another generator setting and those three buttons still fit on one line.
## Tried and ruled out
- Scaling the fine sine with the same button: the player asked for the sine wave height, and the main grain sine is the band they see.
## Watch out
- Old saves without textureWave get 3, so the previous band strength stays.
- The UI test clicks Волна 3 and checks the next value is textureWave:4.
- Cities2 must exit before PierBuilder.dll is replaced. The waiting installer copies the new build after the game closes.

In the code:
- UI/PierBuilder.mjs wave button
- src/Style.cs textureWave
- src/WoodTexture.cs WaveAmp
- src/PierUI.cs textureWave
