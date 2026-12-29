---
title: Wave changes the sine form and sharpness is a separate control
author: Eugen
date: 2026-12-29
branch: master
id: l-1a19c714
scope: repo
status: active
replaces: l-1b9167bf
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
  - tools/panel-live.mjs
---

## Decided
- Волна keeps the sine inside -1..1. Step 3 stays the previous sine. Steps 1 and 2 lower the amplitude. Steps 4 to 6 raise the sine power so the crests get narrower, because multiplying the sine above 1 clipped the peaks and the player saw that as sharpness rather than a change of the sine form.
- Четкость is a separate icon button, steps 1 to 6, default 3. It changes contrast of the generated wood and of a ready photo. The button stays active while a ready texture is selected, because sharpness still applies to that photo.
- Old saves with wave 4 to 6 move that step onto sharpness and set wave back to 3, so the earlier clipped look stays on the new sharpness control.
- The generator row gap is 2 so the new sharpness button and the scale button still fit in the deck column.

## Tried and ruled out
- Leaving wave amplitude above 1: steps 4 to 6 clipped 46 to 71 percent of the sine and read as hard edges.
- Muting sharpness together with grain while a photo is selected: the photo still uses the sharpness contrast.

## Watch out
- Cities2 must exit before PierBuilder.dll is replaced. The waiting installer copies the new build after the game closes.

In the code: src/WoodTexture.cs WaveAmp, WaveShape and SharpAmp, src/Style.cs textureSharp, UI/PierBuilder.mjs sharpness button, UI/PierBuilder.css .pb-texturerow, tools/BuildIcons.mjs textureSharp.
