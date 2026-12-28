---
title: Fence catalog must scan net prefabs and log when clones never register
author: Eugen
date: 2026-12-28
branch: master
id: l-ba55f623
scope: repo
status: active
replaces: l-b46deadc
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
- Collect pier fence clones from both the FenceData query and the NetData prefab scan. The panel already falls back to NetData when FenceData finds nothing, so the catalog must use the same scan or PierBuilder_* clones never register.
- Create PierFenceCatalog with GetOrCreate in PierTool.OnCreate, the same way ParkCatalog is created. UpdateBefore alone left the 18:54 launch with no clone registration.
- Log fence catalog created, fence clones count, no fence prefabs, catalog not ready, and missing fence. Silent spawn failure hid the last launch: custom wooden rails still drew, network FencePrefab rails did not, and Player.log had no PierBuilder lines.

## Tried and ruled out
- Waiting for missing fence warnings after the PrefabUpdate clone move: that launch logged nothing, because missing fence is printed only after the catalog registers.
- Scanning only PrefabData+FenceData+NetData for clone sources: if that query is empty the catalog never sets Registered, restore waits forever, and SpawnRails falls back to custom rails without a warning.

## Watch out
- After a city load Player.log should contain PierBuilder: fence catalog created and PierBuilder: fence clones N/N. If it only says catalog not ready or no fence prefabs, network rails still cannot spawn.
- Keep spawning only PierBuilder_* clones, never the vanilla fence.

In the code:
- src/NativeRails.cs PierFenceCatalog.Collect, SpawnRails
- src/Mod.cs PierTool.OnCreate
- src/PathAccess.cs RestoreSurfaces
