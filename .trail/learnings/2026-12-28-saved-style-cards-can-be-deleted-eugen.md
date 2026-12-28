---
title: Saved style cards can be deleted with a trash icon
author: Eugen
date: 2026-12-28
branch: master
id: l-538ee4f7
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
- A saved style card has a trash icon that sends deleteStyle:N and removes that card from wood-styles.json, because the player asked to delete a style from the card itself.
- The six ready wood cards keep only the pencil, because they are the built-in tones and renaming them is enough.
- Deleting the selected style leaves the current pier settings in place and clears the style slot, because the deck should keep the look it already has.

## Tried and ruled out
- Putting the trash on the six ready woods: those cards are the fixed wood choices, and the player asked to delete a style.

## Watch out
- After a delete, a later selected slot and an open style name index both move down by one, otherwise the next pick or rename hits the wrong card.
- Cities2 must be restarted to load the new PierBuilder.dll. The trash button alone is not enough while the old DLL is still running.
