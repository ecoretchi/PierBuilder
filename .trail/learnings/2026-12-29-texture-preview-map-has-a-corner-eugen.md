---
title: Texture preview map has a corner size toggle
author: Eugen
date: 2026-12-29
branch: master
id: l-dfbd4257
scope: repo
status: active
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
- The generator texture map has one corner button that switches the preview between the full column square and a 168 rem square. The button stays in the top right of the map. Large shows the shrink icon and the title Уменьшить; small shows the enlarge icon and the title Увеличить. The choice stays in the panel and does not change the wood style.
## Tried and ruled out
- Tying this button to Масштаб: that slider already zooms the drawn grain, and the player asked to resize the preview map itself.

In the code: textureMapBig in UI/PierBuilder.mjs, .pb-texturemapzoom and .pb-texturemapsmall in UI/PierBuilder.css, images/pierbuilder/textureMapIn.svg and textureMapOut.svg.
