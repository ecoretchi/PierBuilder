---
title: Prefab rail color reset is an X with no label
author: Eugen
date: 2026-12-29
branch: master
id: l-371c78ad
scope: repo
status: active
replaces: l-d4709ca2
src: agent
touches:
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/PierUI.cs
  - src/Structure.cs
  - src/Style.cs
  - tools/BuildIcons.mjs
  - tools/panel-live.html
  - tools/panel-live.mjs
---

## Decided
- The rail color control that restores the prefab color is an icon button with an X and no label, because the player asked for the mark to look like an X rather than a crosshair with a circle. The title «Как в игре» stays on the button, and a click still sends railColor:-1.
## Tried and ruled out
- A crosshair with a circle and tick marks: the player pointed at that icon and asked for an X.
## Watch out
- The X sits in the same 24 by 16 swatch row as the wood colors. Keep the image margin at 0, otherwise the icon shifts off the swatch.

In the code:
- UI/PierBuilder.mjs Цвет перил
- images/pierbuilder/crosshair.svg
- tools/BuildIcons.mjs crosshair
