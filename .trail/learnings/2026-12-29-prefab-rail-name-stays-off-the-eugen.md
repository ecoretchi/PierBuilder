---
title: Prefab rail name stays off the panel
author: Eugen
date: 2026-12-29
branch: master
id: l-ca593563
scope: repo
status: active
replaces: l-7dc39df3
src: agent
touches:
  - AGENTS.md
  - README.md
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Entrance.cs
  - src/PierUI.cs
  - src/Structure.cs
  - src/Style.cs
---

## Decided
- The panel does not print the selected prefab rail name, because the player called «Парковые перила» an unnecessary inscription. The type stays visible on the deck preview and in the prefab window.
- A network prefab still hides «Высота перил» and the step, because those sizes belong to the custom wooden rails. Custom rails and custom balusters still show those controls.
- Compact view keeps the single rail-color icon under the rail buttons. Detailed view keeps the «Цвет перил» palette.

## Tried and ruled out
- Showing the chosen prefab name under the type buttons: the player asked to remove that line.

## Watch out
- The prefab window still titles each fence, including «Парковые перила», so the list can be filtered and clicked.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: UI/PierBuilder.mjs misc rail block. The compact color button stays in .pb-railnamerow.
