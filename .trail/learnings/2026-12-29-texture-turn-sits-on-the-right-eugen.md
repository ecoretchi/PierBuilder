---
title: Texture turn sits on the right of the texture row
author: Eugen
date: 2026-12-29
branch: master
id: l-8cd5bc95
scope: repo
status: active
replaces: l-1fee813e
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
- Развернуть текстуру на 90° sits on the right edge of the deck texture row, after the texture cards and the plus and minus buttons, because the player asked to attach it to the right instead of the left. margin-left:auto keeps it on the right when the row has spare width. The click still toggles style.textureTurn.

## Tried and ruled out
- Leaving the texture turn as the first button in the row: it sat on the left, in front of Мелкое.

## Watch out
- Tests/UI.mjs expects the last child of .pb-texturepick to be Развернуть текстуру на 90°.
- Cities2 must exit before the panel files are replaced.

In the code: textureRow in UI/PierBuilder.mjs and .pb-texturerow .pb-boardturn in UI/PierBuilder.css.
