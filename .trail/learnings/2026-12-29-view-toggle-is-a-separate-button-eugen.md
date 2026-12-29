---
title: View toggle is a separate button on the right
author: Eugen
date: 2026-12-29
branch: master
id: l-4eedb4f5
scope: repo
status: active
replaces: l-23522cf7
src: agent
touches:
  - AGENTS.md
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/PierUI.cs
  - src/Structure.cs
  - src/Style.cs
  - src/WoodTexture.cs
  - tools/BuildIcons.mjs
---

## Decided
- The view toggle is a separate icon button on the right of the top bar, just left of «Сброс стиля», because the player asked to move it off the pier title so it stays visible. It stays one icon toggle: detailed shows the slider icon, compact highlights the tighter grid icon.
## Tried and ruled out
- Leaving the toggle beside the pier title: it sat between the title and the node count and was hard to see.
- Two labeled buttons Подробно and Компактно: the player already asked for one icon button.
## Watch out
- The button title is the view a click will open: Компактно while sliders are showing, Подробно while compact buttons are showing.

In the code: UI/PierBuilder.mjs pb-toolright and pb-viewstrip, UI/PierBuilder.css .pb-viewstrip.
