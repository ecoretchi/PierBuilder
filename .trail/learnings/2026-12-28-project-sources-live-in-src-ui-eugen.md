---
title: "Project sources live in src, UI, tools and docs"
author: Eugen
date: 2026-12-28
branch: master
id: l-a7756633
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
- Working sources live in folders: C# in src/, the panel in UI/, icons in images/, scripts in tools/, screenshots in docs/. The repo root keeps the project file, README and AGENTS.
- The game mod folder stays flat: PierBuilder.dll, PierBuilder.mjs, PierBuilder.css and images/pierbuilder. Install copies those names from the new source folders.
- dotnet build -c Release still runs from the repo root. Tests compile the moved src files and load UI/PierBuilder.mjs.

## Tried and ruled out
- Leaving the C# and UI files in the repo root: the player asked for a normal project hierarchy because every source file sat in the root.
- Copying the folder layout into the Cities Skylines II Mods directory: the game loads the UI module and stylesheet from the mod root.

## In the code:
- src/*.cs, UI/PierBuilder.mjs, UI/PierBuilder.css
- Tests/Tests.csproj, Tests/UI.mjs
- tools/BuildIcons.mjs, tools/BuildSamples.mjs, tools/InstallAfterExit.ps1
- PierBuilder.csproj
