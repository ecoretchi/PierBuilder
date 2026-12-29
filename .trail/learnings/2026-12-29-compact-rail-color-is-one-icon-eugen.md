---
title: Compact rail color is one icon beside the prefab name
author: Eugen
date: 2026-12-29
branch: master
id: l-3b649c31
scope: repo
status: active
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
- Compact view shows rail color as one icon to the right of the prefab name, because the full palette crowded the compact rail row. The icon opens the palette below. A click outside the name row and palette hides it, otherwise the swatches stay on screen after the choice. Detailed view still shows the «Цвет перил» heading and swatches.
- The icon and palette appear only when the selected network fence has a color channel, because a fence without that channel cannot take a custom color.

## Tried and ruled out
- Leaving the full palette always visible in compact view: the player asked for one icon beside the prefab name.

## Watch out
- Tests/UI.mjs stubs useEffect, so the outside click is checked on the live panel.

In the code: railTintOpen and .pb-railtintbtn in UI/PierBuilder.mjs and UI/PierBuilder.css.
