---
title: Pier fence clones do not flatten terrain under the railing
author: Eugen
date: 2026-12-28
branch: master
id: l-082e80f6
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
- Pier railings spawn from cloned fence prefabs named PierBuilder_<vanilla>, because vanilla FencePrefab initialization sets GeometryFlags.FlattenTerrain and TerrainSystem then raises the ground to the railing.
- After the clone initializes, clear FlattenTerrain and ClipTerrain on that clone only, so city fences the player places still flatten terrain.
- Saved piers whose rails still point at a flattening prefab are rebuilt on load, otherwise old nets keep lifting the shore.

## Tried and ruled out
- Clearing FlattenTerrain on the vanilla fence prefab: every park fence in the city would stop following the ground.
- Relying on Game.Net.Elevation alone: CullRoadsJob skips terrain only when the prefab lacks FlattenTerrain and ClipTerrain.

## Watch out
- Do not snap spawned fence nodes to terrain with NetUtils.AdjustPosition, otherwise the railing drops below the deck.
- RestoreSurfaces waits until the pier fence clones exist, otherwise loaded piers keep the old flattening rails.
