---
title: Knot generator has quantity and size sliders
author: Eugen
date: 2026-12-29
branch: master
id: l-fa148bcd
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
- The generator now has two knot sliders, because the player asked for quantity and size. Количество stays the old Сучки count from 0 to 5. Размер goes from 1 to 6, and 3 keeps the previous knot radius.
- Old saves and custom textures without a size get 3, so the previous wood stays. Reset of a generator preset restores both quantity and size from the template.
- Deck and posts keep separate size values, the same way they already keep separate knot counts.

## Tried and ruled out
- Leaving one Сучки slider and only adding size: the player asked for two sliders, quantity and size.

## Watch out
- WoodTexture cache keys include knot size, otherwise a size change would reuse the previous map.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: UI/PierBuilder.mjs textureKnots and textureKnotSize, src/WoodTexture.cs Knot, src/Style.cs textureKnotSize.
