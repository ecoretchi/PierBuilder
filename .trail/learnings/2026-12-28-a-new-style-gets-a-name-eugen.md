---
title: A new style gets a name field and every style card can be renamed
author: Eugen
date: 2026-12-28
branch: master
id: l-f9d9eaf4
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
- Новый стиль immediately adds a card and opens its name field, because the player asked to name the style when it is created. The card copies every setting from the selected saved style; otherwise it copies the current pier settings.
- Every style card, including the six ready woods, has a pencil. Clicking it opens an inline name field, because the player asked to edit the name on the card itself. Enter or leaving the field saves the name. Escape keeps the previous name.
- Custom style names and renamed ready woods live in Mods/PierBuilder/wood-styles.json, because the cards must keep those names after a reload. An old array file still loads, and a card without a name falls back to the wood label so earlier saves still show a title.

## Tried and ruled out
- Leaving a new card named only by the two woods: the player asked for a name editor when the style is created, and a pencil on each style.

## Watch out
- A style name is sent as styleName:N:name or woodName:N:name, so the name may contain a colon. Keep those commands ahead of the numeric command parser, otherwise a name is rejected as a bad number.
- Cities2 must be restarted to load the new PierBuilder.dll.

In the code:
- src/WoodStyles.cs name, Load, Save, NextName
- src/PierUI.cs newStyle, nameEdit, styleName, woodName
- UI/PierBuilder.mjs namedCard and the name input
