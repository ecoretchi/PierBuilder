---
title: Third column keeps one width and shows the texture map
author: Eugen
date: 2026-12-29
branch: master
id: l-186119f7
scope: repo
status: active
replaces: l-7efcc01b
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
  - tools/panel-live.html
---

## Decided
- Detailed «Ширина входа» uses the same entryWidth icon as the compact entrance button, because the player asked for that icon after the passage width already got its compact icon.
- The third column stays 354 rem wide for both the pier totals and the texture generator, because the player asked the column width to stay fixed when the totals swap for texture settings.
- The totals and the generator use the column heading style. The generator title is no longer the floating-card title bar.
- While a custom texture is open, the resulting grayscale map sits below the generator settings and updates when the settings change.

## Tried and ruled out
- Leaving the summary column at 220 rem: opening the generator then widened the third column from 220 to 354.
- Showing only the generic gray stripe on custom textures: the player asked to see the resulting texture map under the settings.

## Watch out
- In the code: UI/PierBuilder.mjs draws the preview with woodMap, a canvas copy of WoodTexture.Build. Tests/UI.mjs has no canvas, so the preview falls back to the gray stripe there. The live panel draws the real map.
