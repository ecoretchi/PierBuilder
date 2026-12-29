---
title: Texture noise slider goes up to 10
author: Eugen
date: 2026-12-29
branch: master
id: l-9c3f53a2
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - README.md
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Entrance.cs
  - src/PierUI.cs
  - src/Structure.cs
  - src/Style.cs
---

## Decided
- Шум now runs from 1 to 10, because the player asked to raise the noise slider to 10. Steps 1 to 6 keep the previous amplitudes. Steps 7 to 10 continue the same rise, so the waves bend further than the old maximum.
- Step 3 still keeps the previous bend. Old saves and presets stay on their current noise values.

## Tried and ruled out
- Leaving the ceiling at 6: the player asked for 10.

## Watch out
- NoiseAmp and the panel chaos table both need ten entries. A shorter table would read past the end at steps 7 to 10.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: UI/PierBuilder.mjs textureNoise max 10, src/WoodTexture.cs NoiseAmp, src/Style.cs textureNoise.
