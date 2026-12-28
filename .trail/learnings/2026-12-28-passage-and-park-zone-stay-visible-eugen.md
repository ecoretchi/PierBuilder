---
title: Passage and park zone stay visible as a green contour
author: Eugen
date: 2026-12-28
branch: master
id: l-2bf7331a
scope: repo
status: active
src: agent
touches:
  - PierBuilder.csproj
  - README.md
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Contours.cs
  - src/Drawing.cs
  - src/Editing.cs
  - src/Mod.cs
---

## Decided
- The passage and park-zone contour stays visible for the whole pier draft, drawn as a green line, because the player asked to see it always and to keep it distinct from the blue pier contour.
- The old hover preview that lasted two seconds is gone: DrawPreview rebuilds the zone outline whenever the draft changes.
- The park slider label is «Парковая зона», because «Сторона плитки» was only a stand-in for the inner park cell.

## Tried and ruled out
- Keeping the blue zone outline on hover: the player asked for a constant green line, separate from the pier contour.
- Leaving the label «Сторона плитки»: the player said the name should describe the park zone.

## Watch out
- Cities2 must exit before PierBuilder.dll is replaced.
- A built pier that is only selected does not show this draft outline.

## In the code
- src/Panel.cs Draw green zone boundaries
- src/Mod.cs DrawPreview calls PreviewZones
- src/PierUI.cs PreviewZones
- UI/PierBuilder.mjs Парковая зона
