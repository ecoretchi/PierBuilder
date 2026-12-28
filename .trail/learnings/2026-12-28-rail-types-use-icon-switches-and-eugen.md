---
title: Rail types use icon switches and a prefab picker
author: Eugen
date: 2026-12-28
branch: master
id: l-5660b588
scope: repo
status: active
replaces: l-47767d99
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
- Rail type is chosen with three icon buttons, like the seat toggles: custom two-rail wood, custom balusters, and a last button that opens the FencePrefab list.
- The prefab filter and scrollbar stay on that list only. Custom designs are no longer rows in the long catalog.
- Clicking the prefab button keeps the current network fence, or FenceCityParkHigh01 when a custom design is selected.

## Tried and ruled out
- Leaving both custom designs as the first rows of the full rail list: the player asked for icon switches, with prefab choice as the last icon.

## Watch out
- Keep the three icon buttons titled Кастомные перила, Кастомные балясины and Перила из префабов, otherwise the UI test cannot click them.
- Show the prefab list only while a network fence is selected, otherwise a custom choice still opens the long catalog.

In the code:
- UI/PierBuilder.mjs railPicker
- images/pierbuilder/railPrefab.svg
- Tests/UI.mjs
