---
title: Deck overhang comes from inset piles and keeps the contour
author: Eugen
date: 2026-12-28
branch: master
id: l-8d72854e
scope: repo
status: active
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
- Вынос борта keeps the drawn contour as the deck edge. The rim slider no longer grows the boards past the contour, so an edge pressed to a path stays on that path.
- The overhang comes from the piles: Deck.Generate lays boards on the contour and places piles and braces on Style.Support, the contour inset by rim.
- Rails, furniture, walking area, picking, entrances and the park quote follow the same contour. A negative rim still insets WalkingOutline.

## Tried and ruled out
- Expanding Style.Border outward by rim: the deck grew on every side, and the edge against a path covered the path. The player asked to keep the contour size and move the piles under it.

## Watch out
- A rim larger than the pier can hold makes Support fail Deck.Check. Style.Error then asks to reduce the overhang.
- Cities2 must exit before the new PierBuilder.dll is copied. Existing piers keep their saved contour; after the restart the boards sit on that contour.

In the code:
- src/Style.cs Border, Support, Error
- src/Deck.cs Generate boards on the contour and piles on Support
- Tests/Program.cs overhang keeps the 16 by 8 contour
