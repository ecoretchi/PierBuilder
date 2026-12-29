---
title: Prefab rail color reset is a crosshair with no label
author: Eugen
date: 2026-12-29
branch: master
id: l-d4709ca2
scope: repo
status: active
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
  - tools/panel-live.mjs
---

## Decided
- The rail color control that restores the prefab color is an icon button with a crosshair and no label. The player asked for «Как в игре» to lose its text and show only the crosshair. The title «Как в игре» stays on the button, and a click still sends railColor:-1.
## Tried and ruled out
- Changing the panel close crosses first: the player pointed at the rail color button, which still showed the words «Как в игре».
## Watch out
- The crosshair sits in the same 24 by 16 swatch row as the wood colors. Keep the image margin at 0, otherwise the icon shifts off the swatch.

In the code:
- UI/PierBuilder.mjs Цвет перил
- images/pierbuilder/crosshair.svg
- tools/BuildIcons.mjs crosshair
