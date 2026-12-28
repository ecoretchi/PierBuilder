---
title: Saved pier deck returns even if fence clones are late
author: Eugen
date: 2026-12-28
branch: master
id: l-e54fe228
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
- Rebuild the saved deck from PierRecord when the city is ready, without waiting for pier fence clones. The deck mesh lives only in the running session, so a restore that waits on PierFencesReady leaves the saved benches and drops the pier after load.
- Spawn prefab rails after the catalog is ready, then redraw that pier without the procedural fallback. Custom wooden rails stay on the restored mesh.

## Tried and ruled out
- Holding RestoreSurfaces until PierFencesReady returns true: restore then exits while the fence catalog has not registered, and the loaded city never gets the deck back.
- Treating missing plaintext in the city save as a lost PierRecord: the save payload is not stored as readable JSON, so that search cannot decide whether the record was written.

## Watch out
- After load Player.log should contain PierBuilder: restored N saved piers. Prefab rails can appear a moment after the deck if the catalog is still starting.
- Do not copy PierBuilder.dll into the Mods folder while Cities2 is running.

In the code:
- src/PathAccess.cs RestoreSurfaces, FinishRails
- src/Mod.cs Controller.Update
