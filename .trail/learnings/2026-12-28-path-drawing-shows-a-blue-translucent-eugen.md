---
title: Path drawing shows a blue translucent pier strip
author: Eugen
date: 2026-12-28
branch: master
id: l-01f103e2
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - Tests/Program.cs
  - src/Contours.cs
  - src/Drawing.cs
  - src/Mod.cs
  - src/Panel.cs
  - src/WalkPath.cs
---

## Decided
- While Дорожка is on, a blue translucent strip shows the pier band of the chosen path width, including the segment to the cursor, because the player needs to see that the path is already designing the pier.
- The strip uses the existing blue preview material. The unfinished path stays off the wooden deck preview, and the closed contours keep their wood preview.
- The path axis, its points and the strip border are drawn in the same blue as contour drawing.

## Tried and ruled out
- Leaving the path preview as the wooden deck only: until two points exist there is no strip, and the cursor segment is missing, so the player cannot see where the pier will go.
- Drawing only the centerline: the player asked for the pier trail, which is the full width of the path.

## Watch out
- Cities2 must exit before PierBuilder.dll is replaced, and the new trail appears after the next launch.
- The strip follows pathWidth, from 1 to 8 m.

In the code:
- src/PathTrail.cs Show
- src/WalkPath.cs Sides
- src/Mod.cs DrawPreview and ShowPathTrail
- src/Panel.cs PierLines path axis
- src/Contours.cs PathOutline
