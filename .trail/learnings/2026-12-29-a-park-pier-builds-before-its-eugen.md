---
title: A park pier builds before its path is connected
author: Eugen
date: 2026-12-29
branch: master
id: l-7f02fedf
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - UI/PierBuilder.mjs
  - src/Mod.cs
  - src/ParkService.cs
---

## Decided
- A park pier builds even when no path or roadside cell is within 12 m of the entrance. The player asked to drop that block, because the path can be brought later.
- With no nearby path, the hidden park gate stands at the entrance. When a path or road later comes within 12 m, the gate moves to that frontage and the building is marked Updated.
- A missing entrance and a height difference over 2 m at a found path still stop the build.
## Tried and ruled out
- Keeping the old refusal «Нет тропинки в 12 м от входа»: Построить then rolled the pier back, and the draft vanished when the menu closed.
## Watch out
- Cities2 must exit before PierBuilder.dll is replaced.
## In the code
- src/ParkService.cs FindGate and ConnectParks
- src/Mod.cs Controller.Update
- UI/PierBuilder.mjs cost note
