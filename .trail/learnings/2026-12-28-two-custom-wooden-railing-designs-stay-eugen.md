---
title: Two custom wooden railing designs stay first in the list
author: Eugen
date: 2026-12-28
branch: master
id: l-47767d99
scope: repo
status: active
replaces: l-912d8c4d
src: agent
touches:
  - AGENTS.md
  - PierBuilder.csproj
  - README.md
  - Tests/Program.cs
  - Tests/Tests.csproj
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - docs/card.png
  - docs/edit.png
---

## Decided
- The rail type list starts with two custom wooden designs drawn by Furnish.Layout: custom keeps posts with a top rail and a mid rail, customBaluster keeps the posts and top rail and fills the span with vertical balusters.
- Both ids are custom fence types, so preview and build draw the procedural mesh and clear FencePrefab nets. NetworkFence stays false for both.
- custom remains the original two-rail look, so the first list item still matches the earlier custom railing.

## Tried and ruled out
- A single custom list item: the player asked for two custom design variants.

## Watch out
- RailChoices must treat an empty network catalog as the two custom ids only, otherwise it would cache the list before FencePrefab types appear.
- Furnish.Layout uses the mid rail unless railFence is customBaluster, so the missing-prefab fallback keeps the original two-rail look.

In the code:
- src/RailPath.cs CustomFence, CustomBaluster, CustomFences
- src/Furnish.cs Rail
- src/NativeRails.cs RailChoices
- UI/PierBuilder.mjs fallbackRails
- images/pierbuilder/customBaluster.svg
