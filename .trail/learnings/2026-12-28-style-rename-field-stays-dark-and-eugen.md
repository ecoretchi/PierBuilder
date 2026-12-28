---
title: Style rename field stays dark and inside the card
author: Eugen
date: 2026-12-28
branch: master
id: l-d9ce9d2c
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
- The style name field uses the same dark panel field as the rail filter: background #19232d, text #d4e5ee, because the player rejected the light input as off the panel style. The field stays inside the 96 rem card, and the card hides its old name while the field is open so the two labels do not stack.

## Tried and ruled out
- A light field with background #f4fbff: it read as a separate white box and spilled past the card over the support settings.

## Watch out
- Keep the name input titled Название стиля, otherwise the UI test cannot find the open field.
- Cities2 can keep the old panel script until the tool is closed and opened again, or until the game is restarted.

In the code:
- UI/PierBuilder.css .pb-stylenameinput and .pb-stylewrap
- UI/PierBuilder.mjs namedCard
