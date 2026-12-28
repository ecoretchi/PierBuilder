---
title: Rail list height follows the visible rows
author: Eugen
date: 2026-12-28
branch: master
id: l-44f444a6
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
- The rail type list sizes itself to the visible rows and only grows up to 128rem, because a fixed 168rem box left an empty hole under the buttons and made the settings panel taller.
- The filter stays above the list. When the catalog is longer than the viewport, the custom scrollbar still appears.

## Tried and ruled out
- Keeping a fixed 168rem list under the new filter: the side column grew, and the empty area in the left controls column grew with it.

## Watch out
- A filtered list with one row must stay about one row tall, otherwise the panel opens a blank gap under Тип перил.

In the code:
- UI/PierBuilder.mjs railPicker view height
- UI/PierBuilder.css .pb-fences
