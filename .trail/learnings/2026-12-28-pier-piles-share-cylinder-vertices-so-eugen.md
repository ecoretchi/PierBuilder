---
title: Pier piles share cylinder vertices so normals can smooth
author: Eugen
date: 2026-12-28
branch: master
id: l-432a90f0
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
- Draw each pier pile as one cylinder in src/Structure.cs: the rim vertices are shared by neighboring side faces, because Mesh.RecalculateNormals averages normals only at shared vertices.
- Keep boards, beams, and rails on separate Face vertices, because their edges should stay sharp.

## Tried and ruled out
- Calling RecalculateNormals on the old pile strips: each Face wrote four new vertices, so neighboring faces never shared a vertex and the pile stayed faceted.

## Watch out
- Smooth normals even the light on the cylinder. The outline still has the same side count.
