---
title: Prefab rails show the chosen name and hide custom sizes
author: Eugen
date: 2026-12-29
branch: master
id: l-7dc39df3
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Entrance.cs
  - src/PierUI.cs
  - src/TextureStyles.cs
  - tools/panel-live.html
  - tools/panel-live.mjs
---

## Decided
- When a network prefab railing is selected, the panel shows that prefab name under the type buttons and hides «Высота перил» and the step, because those sizes belong to the custom wooden rails. The player asked to see which prefab is selected.
- Custom rails and custom balusters hide the prefab name and show height and step. Balusters keep «Шаг штакет»; the two-rail posts keep «Шаг стоек».
- The name comes from the same rail list label used in the prefab window.

## Tried and ruled out
- Leaving height and step visible but muted for a prefab: the player asked not to show those controls for a prefab at all.
- Showing the prefab name for custom rails as well: the player asked to show the prefab name only when a prefab is selected.

## Watch out
- Tests/UI.mjs checks «Парковые перила» on FenceCityParkHigh01 and expects «Высота перил» only after railFence becomes custom.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: UI/PierBuilder.mjs misc rail block and .pb-railname in UI/PierBuilder.css. customRail still marks custom and customBaluster.
