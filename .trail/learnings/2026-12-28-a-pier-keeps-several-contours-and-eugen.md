---
title: "A pier keeps several contours, and a shared edge stays open"
author: Eugen
date: 2026-12-28
branch: master
id: l-c17e61b9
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
- A pier is a list of parts. Each part keeps its own points, deck style, entrances and first-line board direction. The pier keeps one height, and the park stays on the whole pier.
- Closing a contour stores that part and leaves drawing ready for the next contour. Построить or Enter builds every closed part. A click that closes the ring no longer builds the pier by itself.
- Point editing walks every contour. A contour thumbnail selects style only.
- Дорожка draws a centerline. The closed contour is the strip of the chosen width, default 2.4 m, from 1 to 8 m. The first path segment becomes the first contour edge.
- Shared collinear edges of the same pier are passages: rails and benches stay off that segment. Contours may touch. Interior overlap is rejected.
- Each part gets its own Walking Area. The save record stays on the first area. Old one-contour JSON still loads. A record longer than 4096 bytes is stored as PierBlob chunks, because PierRecord.data is FixedString4096Bytes.
- The point limit is 256 per contour.
## Tried and ruled out
- Keeping one Plan.points list for every contour: the second contour had nowhere to live, and rails would fence the shared edge.
- Building the pier on the closing click: the next contour could not start beside the closed one.
- Putting a managed string on PierRecord: the component has to stay unmanaged, so long JSON goes into a blob buffer.
## Watch out
- Cities2 must be restarted before the new DLL loads.
- A new contour starts with the current style and no entrance. Park access still checks every entrance on every part.
## In the code
- src/Pier.cs Part and Plan.parts
- src/Contours.cs CommitOpen and LivePlan
- src/Join.cs Shared and InteriorsOverlap
- src/WalkPath.cs Outline
- src/PathAccess.cs SavedDeck version 2 and PierBlob
- src/RailPath.cs Intervals shared cuts
- UI/PierBuilder.mjs Контуры and Дорожка
