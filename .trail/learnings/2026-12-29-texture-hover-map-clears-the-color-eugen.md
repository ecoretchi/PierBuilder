---
title: Texture hover map clears the color switch under the cards
author: Eugen
date: 2026-12-29
branch: master
id: l-c27c2b33
scope: repo
status: active
replaces: l-86cc7c35
src: agent
touches:
  - AGENTS.md
  - README.md
  - Tests/Program.cs
  - Tests/Tests.csproj
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Entrance.cs
  - src/PierUI.cs
  - src/Structure.cs
---

## Decided
- The texture hover map sits above the whole texture block, with a 4 rem gap. The block includes the texture row and the color switch under it, so the map clears the hovered card and the card stays visible.

## Tried and ruled out
- `.pb-texturetip { bottom:34rem }`: 34 rem is measured from the bottom of the block, and the color switch makes the block taller than the card row. The map then covered the hovered button.

## Watch out
- The live panel dock is scaled, so a gap check uses the screen rectangles. Unscaled, the map bottom stays 4 rem above the texture block.

In the code: .pb-texturetip in UI/PierBuilder.css, textureBlock in UI/PierBuilder.mjs.
