---
title: Preview fence clear removes leftover temp rail nets
author: Eugen
date: 2026-12-28
branch: master
id: l-39b07fde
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
- Preview fence clear marks every preview edge and node Deleted and Updated, then sweeps leftover Temp PierBuilder_ fence entities, because destroying only the linked preview entities left the drawn fence on screen after the railing choice changed.
- Preview fence nodes and edges get Game.Tools.Temp as soon as they are created, so the later clear can find a fence that is no longer in the preview link buffer.
- Deck board direction stays on the first drawn line of the contour. A later multi-contour pier keeps that rule per contour.

## Tried and ruled out
- Clearing the preview only through the PierRailLink buffer and then DestroyEntity: the player still saw the large fence after switching the prefab, and Apply already drew the selected fence.
- Replacing the first-line board direction with a stored axis: the player said the direction from the first drawn line stays.

## Watch out
- Built pier fences are not Temp, so the preview sweep must keep requiring Game.Tools.Temp.
- Cities2 must exit before the new PierBuilder.dll is copied.

In the code:
- src/NativeRails.cs ClearPreviewRails, SweepPreviewRails, MarkPreviewTemp, spawningPreview
- src/Deck.cs Generate
