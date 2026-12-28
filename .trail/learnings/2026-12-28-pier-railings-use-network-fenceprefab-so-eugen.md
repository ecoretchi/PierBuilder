---
title: Pier railings use network FencePrefab so corners join
author: Eugen
date: 2026-12-28
id: l-f5c15a70
scope: repo
status: active
src: agent
---

## Decided
- Built pier railings use CS2 network FencePrefab nets in NativeRails.cs, not static EU_Railing pieces, because network fences share nodes and join at corners.
- Default type is FenceCityParkHigh01 in Style.railFence, because that park railing matches a pier edge.
- Preview stays in Furnish.Layout because native nets appear only after build.

## Tried and ruled out
- Static EU_Railing StaticObjectPrefab pieces in the same way as NativeBenches.cs, because they do not join as a continuous net.

## Watch out
- Do not snap spawned fence nodes to terrain with NetUtils.AdjustPosition, otherwise the railing drops below the deck.
- RailPath.Runs must keep a run open across corners after an entrance gap, otherwise one entrance splits the fence into extra pieces.
