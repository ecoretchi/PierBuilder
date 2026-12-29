---
title: Prefab rails open in the third column
author: Eugen
date: 2026-12-29
branch: master
id: l-e6e2d289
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
- Prefab rail choice opens in the third column, the same place as the texture generator, because the player said that column is already there and asked to drop the floating window.
- The column keeps the filter, the scrolling list and the close cross. While the list is open, the pier totals hide. Closing the list brings the totals back, because the third column shows one of totals, texture settings, or the rail list.
- Opening a generator texture closes the rail list, because both views share that column. Clicking the prefab button also closes an open texture editor for the same reason.
- The rail column uses the same 354 rem width as the totals and the texture settings.

## Tried and ruled out
- Keeping the floating rail window: the player asked to remove it now that the third column can show the list.
- Leaving the list title draggable: the column is docked, so the window drag no longer belongs there.

## Watch out
- The list stays a UI state. It is not saved on the pier.
- Tests/UI.mjs looks for pb-railwin inside the column class string, because the column class is now pb-column pb-side pb-railwin.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: UI/PierBuilder.mjs railPicker and the third-column choice, UI/PierBuilder.css pb-railwin, Tests/UI.mjs rail window checks.
