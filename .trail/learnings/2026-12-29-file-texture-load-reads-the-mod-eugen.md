---
title: File texture load reads the mod folder and keeps the tool alive
author: Eugen
date: 2026-12-29
branch: master
id: l-d6d2528d
scope: repo
status: active
replaces: l-ad0f3315
src: agent
touches:
  - AGENTS.md
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Contours.cs
  - src/Drawing.cs
  - src/Editing.cs
  - src/Panel.cs
  - src/PierUI.cs
  - src/Structure.cs
---

## Decided
- Choosing a file texture reads woodFine.jpg and woodOak.jpg from the mod folder first. Cities Skylines II still loads PierBuilder with an empty assembly path, and the game that is open now is still running the morning DLL that calls GetDirectoryName on that empty path and throws Invalid path.
- If the photo cannot be loaded, the deck falls back to the generator and the tool keeps drawing.

## Tried and ruled out
- Leaving the photo path on Assembly.Location: the open game log shows that call throwing Invalid path as soon as a file texture is selected, and the tool update then fails every frame.

## Watch out
- The installed PierBuilder.dll is still the 09:38 build. Cities2 must exit before the waiting installer can replace it with the build that reads the mod folder.
- woodFine.jpg and woodOak.jpg are already in the installed images/pierbuilder folder.

In the code: src/WoodTexture.cs PhotoFile, ModFolder, AssemblyFolder and Apply.
