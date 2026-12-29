---
title: Generator apply color sits at the top of the settings
author: Eugen
date: 2026-12-29
branch: master
id: l-1274759b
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
- In the generator settings, «Применить цвет» sits at the top, directly under the texture name and above the sliders. The deck and post texture rows keep their own switch under the texture cards, because file textures never open the generator column.
## Tried and ruled out
- Leaving the generator switch under the sliders, just above the map: the player asked to move it to the very top.

In the code: texture window in UI/PierBuilder.mjs places the flag before pb-texturegrid.
