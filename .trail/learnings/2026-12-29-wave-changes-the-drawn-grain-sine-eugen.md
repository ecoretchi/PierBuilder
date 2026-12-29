---
title: Wave changes the drawn grain sine height
author: Eugen
date: 2026-12-29
branch: master
id: l-daf05ad1
scope: repo
status: active
replaces: l-69222e7c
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
  - src/WoodTexture.cs
---

## Decided
- Волна changes the drawn sine height of the grain lines. The bands shift along v by wave * sin(u * PI * 4), so two cycles run across the tile. Step 1 measures 6 px peak to trough on the 160 px map, step 3 measures 18 px, step 6 measures 47 px. Noise still adds the irregular bend on top of that sine.
- Grain brightness stays the plain sine. The earlier amplitude multiplier only changed contrast, and the traced band stayed 2 px high at both wave 1 and wave 6.

## Tried and ruled out
- Raising WaveAmp as a brightness multiplier: the player drew the grain path and marked h, and that path height did not change.
- Letting the wave slider scale the noise warp: Шум already owns that bend.

## Watch out
- WoodTexture.Build and woodMap must keep the same bend, otherwise the panel map and the deck diverge.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: src/WoodTexture.cs WaveAmp and Build, woodMap in UI/PierBuilder.mjs.
