---
title: Pier railings preview as network FencePrefab before apply
author: Eugen
date: 2026-12-28
branch: master
id: l-033966c2
scope: repo
status: active
replaces: l-f5c15a70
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
- Built pier railings and the live preview both use CS2 network FencePrefab nets in src/NativeRails.cs, not static EU_Railing pieces, because network fences share nodes and join at corners.
- Default type is FenceCityParkHigh01 in Style.railFence, because that park railing matches a pier edge.
- Choosing a railing type or toggling railings shows those same FencePrefab nets on the draft contour before Build or Apply, because the player needs to see what will be placed.
- Preview nets are marked Game.Tools.Temp with TempFlags.Create, because the serializer and SiteSnap already skip Temp, and PierTool leaves applyMode at None so ToolClearSystem does not wipe them each frame.
- Procedural Furnish.Layout rails stay only as a fallback when the fence prefab is missing.

## Tried and ruled out
- Static EU_Railing StaticObjectPrefab pieces in the same way as NativeBenches.cs, because they do not join as a continuous net.
- Leaving preview on procedural Furnish.Layout until build, because the player could not see the chosen network railing before applying.

## Watch out
- Do not snap spawned fence nodes to terrain with NetUtils.AdjustPosition, otherwise the railing drops below the deck.
- RailPath.Runs must keep a run open across corners after an entrance gap, otherwise one entrance splits the fence into extra pieces.
- Clear preview rails before Build and CancelEdit, otherwise the draft nets stay on top of the built pier.
