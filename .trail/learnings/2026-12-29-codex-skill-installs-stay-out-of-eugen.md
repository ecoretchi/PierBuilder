---
title: Codex skill installs stay out of the Grok skill folder
author: Eugen
date: 2026-12-29
branch: master
id: l-4ff82680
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
- Codex and Grok keep separate project skill folders in this repo, because Codex scans `.agents/skills`, `.codex/skills`, `~/.codex/skills` and its plugin cache, while Grok reads `.grok/skills`. A Codex plugin install does not rewrite `.grok/skills`, and Codex does not load that folder.
- Grok Build may also load Codex compatibility folders and `.agents/skills`, so a skill Codex installs there can appear in Grok beside the `.grok/skills` copy. The Grok files stay in place.

## Tried and ruled out
- Treating a Codex plugin install as a write into `.grok/skills`: the Codex installer and plugin cache use Codex paths.

## Watch out
- Both tools still read the shared `AGENTS.md`. A Codex plugin that enables `cs2-dev` can restart Cities2 from a Codex session; Grok's `.grok/config.toml` stays separate.

In the code: `.grok/skills/cs2-modding/SKILL.md`, `.grok/config.toml`, `AGENTS.md`.
