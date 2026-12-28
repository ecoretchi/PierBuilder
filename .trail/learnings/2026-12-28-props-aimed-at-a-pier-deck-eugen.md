---
title: Props aimed at a pier deck are seated on the deck height
author: Eugen
date: 2026-12-28
branch: master
id: l-d2549c8f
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
- Seat vanilla props on a pier by intercepting ObjectToolSystem raycast in src/PropSeat.cs. If the camera ray hits a pier deck closer than the game hit, the control point moves to that deck point. After SnapJob, control points and object definitions whose XZ lies on the pier are raised to deck height, and Elevation is set to deck minus terrain. Temp and Created props are lifted the same way after ModificationBarrier1.
- Why: Tool raycast hits terrain, water and game objects, not the pier mesh. SnapJob.CalculateHeight then writes terrain height back onto the control point, and brush placement samples terrain again. A Unity MeshCollider would not enter that path.
- Buildings stay on terrain. Props aimed at ground beside or under the pier stay on the ground, because seating runs only while the current object-tool ray hit the deck.
## Tried and ruled out
- Adding MeshCollider to the pier GameObject: Cities: Skylines II placement does not use Unity physics colliders.
- Changing only the ray hit Y: Burst SnapJob overwrites that height with terrain before the preview is created.
- Patching SnapJob itself: the snap job is Burst-compiled, so Harmony cannot change it.
## Watch out
- 0Harmony.dll must be copied next to PierBuilder.dll. The mod assembly references Harmony 2.2.2.
- Cities2 must exit before PierBuilder.dll and 0Harmony.dll are replaced. After restart Player.log should contain PierBuilder: prop seat ready.
- In the code: src/PropSeat.cs AfterRaycast, BeforeDefinitions, AfterDefinitions, LiftTemps; src/Picking.cs Hit; src/Mod.cs OnLoad.
