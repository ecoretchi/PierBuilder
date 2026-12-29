---
title: Texture map toggle matches the compact view button
author: Eugen
date: 2026-12-29
branch: master
id: l-8b72c404
scope: repo
status: active
replaces: l-dfbd4257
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
- The texture map size toggle matches the compact-view button. It is the same 28 by 26 gray pb5-button, the background stays gray, and only the icon changes. Large shows the shrink icon, small shows the enlarge icon. Hover names the size a click will open.
## Tried and ruled out
- A dark translucent overlay on the map corner: the player asked for the same button as the compact-view toggle.
- The lighter pb5-button gray: the compact-view button uses the darker strip gray #222d39.

In the code: pb-texturemapzoom in UI/PierBuilder.mjs and UI/PierBuilder.css, next to pb-view.
