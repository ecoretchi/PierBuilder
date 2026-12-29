---
title: Teak default sharpness stays at the neutral step
author: Eugen
date: 2026-12-29
branch: master
id: l-ba0b5cd5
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
- Teak keeps its grain, knot count, noise and wave, and its default sharpness is 3. Sharpness 5 pushed the already light generator tone past white: with «Применить цвет» off the map was about 99% white and the grain disappeared.
- 3 is the neutral contrast step, the same one Сосна and Кедр use, so the Teak card and the generator map show the grain again.

## Tried and ruled out
- Leaving sharpness at 5 and only turning the color tint on: the tint hides the white, and the uncolored map stays blank.
- Dropping Teak to sharpness 2: the map stays gray, and the grain is softer than the other generator presets.

## Watch out
- A pier that already chose Teak keeps the sharpness saved in its style until Teak is picked again or the preset is reset.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: TextureStyles.Presets sets Тик sharp to 3, and the same default is in UI/PierBuilder.mjs presetTextures.
