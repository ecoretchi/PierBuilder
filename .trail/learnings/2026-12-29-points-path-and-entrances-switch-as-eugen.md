---
title: "Points, path and entrances switch as one group"
author: Eugen
date: 2026-12-29
branch: master
id: l-e9ef92d1
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Entrance.cs
  - src/PierUI.cs
  - src/TextureStyles.cs
  - tools/panel-live.html
  - tools/panel-live.mjs
---

## Decided
- «Точки», «Дорожка» и «Входы» are one switch group. Turning one mode on turns the other two off, because the player selected entrances and then the path and the entrance mode stayed on. The three buttons sit together above the length step.
- Compact path width is a cycle button. The game already applies pathWidth. The live preview ignored that command because pathWidth lives on the tool state, not on style, so the compact button looked stuck.

## Tried and ruled out
- Leaving «Входы» below the length step as a separate toggle: after «Дорожка» the entrance mode stayed active, and Drawing.cs kept sending clicks to entrance placement.
- Treating the stuck compact width as a game bug: PierUI already clamps pathWidth from 1 to 8. Only tools/panel-live.mjs failed to write the new value.

## Watch out
- While placing is on, OnUpdate handles entrance clicks before path input. Path mode must clear placing, and entrance mode must clear pathMode.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: path, nodes and entrance in src/PierUI.cs Command. SetPlacement in src/Entrance.cs clears pathMode. The button group and compact pathWidth cycle are in UI/PierBuilder.mjs. The live mock writes pathWidth, placing and pathMode in tools/panel-live.mjs.
