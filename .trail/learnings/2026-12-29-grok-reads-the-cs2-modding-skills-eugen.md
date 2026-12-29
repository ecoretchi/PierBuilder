---
title: Grok reads the CS2 modding skills from the repo skill folder
author: Eugen
date: 2026-12-29
branch: master
id: l-b679d306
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
  - src/Entrance.cs
  - src/Furnish.cs
---

## Decided
- Grok reads project skills from `.grok/skills/`, because `AGENTS.md` already names that folder for this repo. The CS2 skills from CitiesSkylinesModding/agents-plugins were copied there: `cs2-modding`, `cs2-modding-ui`, `cs2-modding-setup` and `cs2-mod-project`, with their reference files, so the relative links between them still resolve.
- The copied skills keep a local note that PierBuilder has no `cs2-dev` MCP and must not stop or restart Cities2, because this project installs with `tools/InstallAfterExit.ps1` after the game exits. `dotnet build -c Release` writes `bin/Release/netstandard2.1` and is not the install.

## Tried and ruled out
- Installing the Claude Code or Codex plugin marketplaces: those commands do not load skills into Grok.
- Copying only `cs2-modding` and `cs2-modding-ui`: those skills point at `cs2-modding-setup` and `cs2-mod-project`, and the sibling folders keep those links valid.

## Watch out
- A Grok session started before the copy does not see the new skills until the next session.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: `.grok/skills/cs2-modding/SKILL.md`, `.grok/skills/cs2-modding-ui/SKILL.md`, `.grok/skills/cs2-modding-setup/SKILL.md`, `.grok/skills/cs2-mod-project/SKILL.md`, `AGENTS.md`.
