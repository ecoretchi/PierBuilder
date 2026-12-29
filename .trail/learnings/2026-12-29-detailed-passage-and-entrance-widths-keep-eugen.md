---
title: Detailed passage and entrance widths keep their compact icons
author: Eugen
date: 2026-12-29
branch: master
id: l-e6321849
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - README.md
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Entrance.cs
  - src/PierUI.cs
  - src/Structure.cs
  - src/TextureStyles.cs
  - tools/panel-live.html
---

## Decided
- Detailed «Ширина прохода» keeps the walk icon, and detailed «Ширина входа» uses the entryWidth icon. Both match the compact buttons, because the player asked for the entrance icon after the passage icon was already added.
- Replacing the passage-icon learning with the entrance-icon learning was too narrow: the passage icon stays.

## Tried and ruled out
- Dropping the passage icon when the entrance icon was added: the player asked for the entrance icon as well, not instead.

## Watch out
- In the code: UI/PierBuilder.mjs builds both detailed labels with caption. Passage uses walk. Entrance uses entryWidth.
