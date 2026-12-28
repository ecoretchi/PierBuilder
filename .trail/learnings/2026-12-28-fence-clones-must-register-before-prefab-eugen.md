---
title: Fence clones must register before prefab initialize
author: Eugen
date: 2026-12-28
branch: master
id: l-b46deadc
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
- Register PierBuilder_* fence clones from PierFenceCatalog in PrefabUpdate, UpdateBefore PrefabInitializeSystem, the same way ParkCatalog registers park entrances.
- PrefabSystem runs PrefabUpdate at the start of MainLoop. PierTool and PierUI run later in ToolUpdate and UIUpdate. CleanUpSystem then strips Created, so a clone added from the tool never reaches LateInitialize and NetData archetypes stay invalid.
- Look up vanilla fences and clones by scanning prefab entities and GetPrefabName. PrefabID equality includes the asset hash, so new PrefabID("FencePrefab", name) misses builtin fences.
- Keep spawning only the pier clones, never the vanilla fence, so city fences still flatten terrain.

## Tried and ruled out
- Adding the clone from RailChoices or SpawnRails during UI/tool update: AddPrefab succeeds, but the clone is never initialized and Player.log repeats PierBuilder: missing fence.
- Treating NetGeometryData alone as ready: LateInitialize still has not created the node and edge archetypes.

## Watch out
- Restore and preview must wait until the clone node and edge archetypes are valid, then clear FlattenTerrain and ClipTerrain on that clone.
- Do not snap spawned fence nodes to terrain with NetUtils.AdjustPosition.

In the code: src/NativeRails.cs PierFenceCatalog, src/Mod.cs UpdateBefore PierFenceCatalog.
