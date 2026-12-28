---
title: Wood color icons follow the tone slider
author: Eugen
date: 2026-12-28
branch: master
id: l-ee40f8c9
scope: repo
status: active
src: agent
touches:
  - PierBuilder.csproj
  - README.md
  - Tests/Program.cs
  - Tests/Tests.csproj
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - docs/panel-preview.html
  - src/Contours.cs
  - src/Editing.cs
---

## Decided
- Wood color icons follow the current tone as the slider moves. Board cubes, the open color palette, the pier sample and the selected style card darken or lighten with the same mix the deck uses: shared tone plus that board shade.
- A dark tone lays a black wash over the sample. A light tone lays a white wash. The wash opacity is the tone amount, so the icon matches the board color.

## Tried and ruled out
- Leaving sample icons at the raw wood color: moving Тон древесины or Тон доски did not show on the color icons.

## Watch out
- The icon wash is panel script and CSS. Reopen the pier panel after the files are copied. Rail color swatches stay on the rail color.

In the code:
- UI/PierBuilder.mjs toned and boardToneValue
- UI/PierBuilder.css pb-tonewash
