---
title: Ready wood photos load from the mod folder when the assembly path is empty
author: Eugen
date: 2026-12-29
branch: master
id: l-ad0f3315
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/PierUI.cs
  - src/Structure.cs
  - src/Style.cs
  - src/WoodTexture.cs
  - tools/BuildIcons.mjs
  - tools/panel-live.mjs
---

## Decided
- LoadPhoto finds woodFine.jpg and woodOak.jpg under the mod folder images/pierbuilder. Cities Skylines II loads PierBuilder with an empty Assembly.Location, and Path.GetDirectoryName of that empty path throws Invalid path, which aborted the pier preview as soon as a ready texture was selected.
- The loader skips an empty or unusable assembly path and then reads the same Mods/PierBuilder folder that already stores wood-styles.json. A failed photo load falls back to the generator and does not stop the tool.

## Tried and ruled out
- Calling GetDirectoryName on Assembly.Location directly: an empty location throws before File.Exists can run.

## Watch out
- The jpg files are already in the installed images/pierbuilder folder. The crash was the path lookup, not a missing texture.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: src/WoodTexture.cs LoadPhoto, PhotoFile and AssemblyFolder, src/WoodStyles.cs DefaultPath.
