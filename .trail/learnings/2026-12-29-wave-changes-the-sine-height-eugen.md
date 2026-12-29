---
title: Wave changes the sine height
author: Eugen
date: 2026-12-29
branch: master
id: l-69222e7c
scope: repo
status: active
replaces: l-1a19c714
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
- Волна changes the sine height. Step 3 keeps amplitude 1. Steps 1 and 2 stay lower. Steps 4 to 6 raise amplitude to 1.35, 1.7 and 2.05 so the drawn wave grows. WaveShape stays 1 on every step.
- The live generator map span rose from 33 at wave 1 to 52 at wave 3 and 73 at wave 6.

## Tried and ruled out
- Capping amplitude at 1 and narrowing crests on steps 4 to 6: the player saw the same sine height and said the slider was changing depth instead of the wave drawing.

## Watch out
- Style.Ensure still moves an old save without textureSharpSet from wave 4 to 6 onto sharpness and sets wave back to 3. After that flag is set, wave 4 to 6 stay on the wave control.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: src/WoodTexture.cs WaveAmp and WaveShape, woodMap in UI/PierBuilder.mjs.
