---
title: Texture generator docks in the third column
author: Eugen
date: 2026-12-29
branch: master
id: l-1423aee0
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/PierUI.cs
  - src/TextureStyles.cs
  - tools/panel-live.html
  - tools/panel-live.mjs
---

## Decided
- The texture generator opens as the third settings column, in the place that used to hold rails and furniture, because that column is free once those controls move left.
- Rails, entry width and furniture sit in the second column under the deck and supports.
- Detailed view groups that moved block under «Разное». Compact view keeps the older «Борт и проход» heading there, because the request named «Разное» only for the detailed mode.
- The generator column appears only while a custom texture is open, so the closed panel stays two columns wide.

## Tried and ruled out
- Leaving the generator as a floating window over the park card: the third column is the place the player pointed at.
- Putting «Разное» on the compact view as well: compact already labels the same block «Борт и проход».

## Watch out
- In the code: `UI/PierBuilder.mjs` builds `misc` and appends it inside `pb-deck`. Detailed view prefixes «Разное»; compact prefixes «Борт и проход». `textureWindow` is a `pb-column pb-side pb-texturewin` child of `pb-settings`, and `position` is relative rather than the floating `pb-railwin`. `Tests/UI.mjs` checks the third column while the generator is open.
