---
title: View toggle sits right after the lift step
author: Eugen
date: 2026-12-29
branch: master
id: l-bcaf4f97
scope: repo
status: active
replaces: l-4eedb4f5
src: agent
touches:
  - AGENTS.md
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Mod.cs
  - src/PierUI.cs
  - src/Removal.cs
  - src/Structure.cs
  - src/Style.cs
---

## Decided
- The view toggle sits right after the lift-step button, in its own strip, because the player pointed at that spot on the top bar. «Сброс стиля» stays on the far right.
## Tried and ruled out
- Leaving the toggle just left of «Сброс стиля»: it sat on the far right of the panel, away from the lift controls the player marked.
## Watch out
- The button title is the view a click will open: Компактно while sliders are showing, Подробно while compact buttons are showing.

In the code: `UI/PierBuilder.mjs` puts `.pb-viewstrip` inside `.pb-toolleft`, after the title strip. `UI/PierBuilder.css` gives `.pb-viewstrip` a left margin.
