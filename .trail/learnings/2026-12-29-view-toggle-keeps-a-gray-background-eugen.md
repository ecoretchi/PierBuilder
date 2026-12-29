---
title: View toggle keeps a gray background and changes only the icon
author: Eugen
date: 2026-12-29
branch: master
id: l-78390d15
scope: repo
status: active
replaces: l-23522cf7
src: agent
touches:
  - AGENTS.md
  - README.md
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
- The view toggle changes only its icon. The button background stays the same gray as the lift-step button in both detailed and compact view, because the player asked not to paint the button blue when the view changes.
- Detailed still shows the slider icon, compact still shows the grid icon. The title still names the view a click will open.

## Tried and ruled out
- Highlighting the view button with the blue pb5-active fill while compact view is on: the player asked for a gray background and an icon change only.

## Watch out
- Tests/UI.mjs checks that the view button class stays free of pb5-active in both views.
- Cities2 must exit before the panel files are replaced.

In the code: UI/PierBuilder.mjs view button uses pb5-button pb-view and swaps viewDetail.svg or viewCompact.svg.
