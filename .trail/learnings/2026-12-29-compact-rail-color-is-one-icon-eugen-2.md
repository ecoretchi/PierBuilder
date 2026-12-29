---
title: Compact rail color is one icon under the rail buttons
author: Eugen
date: 2026-12-29
branch: master
id: l-c7bf426d
scope: repo
status: active
replaces: l-3b649c31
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
- Compact view shows rail color as one icon under the rail type buttons, because the full palette crowded the compact rail row and the player asked to drop the prefab name that used to sit beside the icon. The icon opens the palette below. A click outside that row and palette hides it.
- The icon and palette appear only when the selected network fence has a color channel.

## Tried and ruled out
- Placing the compact color icon to the right of the prefab name: the name line was removed.

## Watch out
- Tests/UI.mjs stubs useEffect, so the outside click is checked on the live panel.

In the code: railTintOpen and .pb-railtintbtn in UI/PierBuilder.mjs and UI/PierBuilder.css.
