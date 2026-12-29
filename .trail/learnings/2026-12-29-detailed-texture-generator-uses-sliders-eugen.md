---
title: Detailed texture generator uses sliders
author: Eugen
date: 2026-12-29
branch: master
id: l-79efd8f3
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
- In the detailed panel, the texture generator uses sliders with an icon and a Russian label, the same row as the other deck settings, because the player asked for sliders whenever the view is detailed. Compact keeps the round-robin buttons with step bars. Texture turn and the ready texture pictures stay in both views.
## Tried and ruled out
- Leaving the generator on round-robin buttons in both views: the player said detailed should use sliders for texture generation too.
## Watch out
- Detailed scale is a slider from 0.1 to 1 in steps of 0.05. Style.Ensure snaps the value to 0.1, 0.2, 0.25, 0.5, 0.75 or 1. While a ready texture is on, grain, knots, noise and wave stay muted in both views. Sharpness and scale stay available.
- The detailed scale row uses the glyph textureScale from tools/BuildIcons.mjs.

In the code: UI/PierBuilder.mjs texture block, src/Style.cs SnapTextureScale.
