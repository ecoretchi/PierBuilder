---
title: Rail type list needs a filter and a custom scrollbar
author: Eugen
date: 2026-12-28
branch: master
id: l-495eaac5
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
- The railing type list in the panel uses a text filter and a custom vertical scrollbar, because Cities: Skylines II cohtml can scroll overflow but does not draw a native scrollbar.
- The filter matches the Russian label or the fence prefab id, ignoring case, so a long NetworkFence catalog stays usable.
- Filter and scroll state live in Panel before the early return, because Tests/UI.mjs walks the returned element tree and does not call child function components.

## Tried and ruled out
- Leaving the list on overflow-y auto with max-height only: the catalog can grow past the visible rows, and cohtml still shows no scrollbar thumb.

## Watch out
- Keep the unfiltered rail buttons titled by their labels, otherwise the UI test cannot click Парковые перила or Штакетник.

In the code:
- UI/PierBuilder.mjs Panel and railPicker
- UI/PierBuilder.css .pb-filter and .pb-fencescroll
- Tests/UI.mjs rail filter assertions
