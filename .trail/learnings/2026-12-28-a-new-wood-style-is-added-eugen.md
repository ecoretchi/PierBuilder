---
title: A new wood style is added only after the two board colors are chosen
author: Eugen
date: 2026-12-28
branch: master
id: l-fa812c12
scope: repo
status: active
replaces: l-3a48798d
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
- Новый стиль starts a choice: Доска 1 and Доска 2 pickers appear, and a named card such as Ясень / Сосна is added to the Древесина grid only after the two woods differ.
- Clicking a saved card selects that pair again. Clicking one of the six ready woods leaves the custom pair and keeps the saved cards.
- Saved pairs live in Mods/PierBuilder/wood-styles.json so the cards survive a reload. Same-color pairs are not stored.

## Tried and ruled out
- Leaving Новый стиль as a single temporary Свой стиль card: the player could not add a selectable style, and asked that a new style be added with the choice.
- Showing a card while both boards are still the same wood: that pair is the ready style, not a new one.

## Watch out
- UI/PierBuilder.mjs sends newStyle and pickStyle:N. Clicking a ready wood while twoBoards is on must send twoBoards before color, otherwise color would remember the pair and then turn it off.
- Cities2 must be fully restarted after PierBuilder.dll changes. The panel script can be copied while the game is closed or running, but the new card list needs the matching DLL.

In the code:
- src/WoodStyles.cs Load, Save, Find
- src/PierUI.cs RememberStyle, newStyle, pickStyle, styles, makingStyle
- UI/PierBuilder.mjs saved style cards and Доска pickers
- Tests/UI.mjs newStyle, Ясень / Сосна, pickStyle:0
