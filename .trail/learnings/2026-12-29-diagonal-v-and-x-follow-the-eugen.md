---
title: Diagonal V and X follow the post step
author: Eugen
date: 2026-12-29
branch: master
id: l-d28b7a94
scope: repo
status: active
replaces: l-085b0b7c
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
  - src/Entrance.cs
  - src/Furnish.cs
---

## Decided
- Diagonal bars fill each bay between posts, because the player asked that V and X follow «Шаг стоек» so the ends meet the posts and the rails at the crossings.
- Posts still use the same count as before: n is ceil of the span divided by the post step, and each bay is that span divided by n. X draws both bars from one post to the next, from the top rail to the middle rail. V draws the left bar from the left post at the top rail to the bay midpoint on the middle rail, and the right bar from that midpoint to the right post at the top rail.
- Both patterns still stop at the middle rail, because the earlier request was that the diagonals do not reach the deck.
- The totals preview draws the same bays between consecutive preview posts, because the side view must show the same crossings as the built rail.

## Tried and ruled out
- Keeping a fixed rise equal to a 45 degree run, spaced every 0.28 m: that angle ignored the posts, so the ends missed the posts when the post step changed.
- Drawing V and X on a separate grid from the posts: the player asked the ends to meet the posts and the rails.

## Watch out
- Changing `railStep` on `customDiagonal` changes both the posts and the V or X bays.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: src/Furnish.cs Layout railDiag, UI/PierBuilder.mjs railMap, Tests/Program.cs CheckDiags.
