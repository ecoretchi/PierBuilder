---
title: Codex skill links point at the Grok skill folders
author: Eugen
date: 2026-12-29
branch: master
id: l-2ede4f35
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
- Codex project skills for PierBuilder are directory symlinks in `.agents/skills/` that point at the four CS2 skills in `.grok/skills/`, because Codex follows those links and both agents then read one copy, including the local note that the game must not be restarted from the skill.
- A chat that started before the skills were added keeps the skill list from its start. A new chat is enough for Grok to discover them. Restart the app only if that new chat still does not list them.

## Tried and ruled out
- Copying the skill files a second time into `.agents/skills/`: the symlinks already share the `.grok/skills/` folders.

## Watch out
- Codex opened in the Cities: Skylines II install folder does not see PierBuilder project skills. Open Codex in the PierBuilder repository.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: `.grok/skills/cs2-modding/SKILL.md`, `.agents/skills/cs2-modding`.
