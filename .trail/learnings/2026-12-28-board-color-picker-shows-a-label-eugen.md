---
title: Board color picker shows a label and two more woods
author: Eugen
date: 2026-12-28
branch: master
id: l-039c70d2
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
- After a board is selected, the deck column shows Выбор цвета: and then the swatch row, because the palette used to sit flush against the board buttons and the player asked for that label and a gap.
- Ready woods now include Кедр and Берёза, because the player asked for one or two more wood colors and those two sit apart from the existing pine, oak, teak, walnut, ash and graphite.
- Color clamps use Style.LastColor, because a fixed 0..5 would drop the new woods back to graphite.
## Tried and ruled out
- Leaving the six old swatches in the board row: there was no room for a label, and the player asked for Выбор цвета: before the palette.
## Watch out
- UI/PierBuilder.mjs names and src/Style.cs Names and Colors must stay in the same order. images/pierbuilder/sample6.svg and sample7.svg are the new previews.
- Cities2 must be restarted before the new DLL loads. The panel script and samples can be copied earlier, but choosing Кедр or Берёза needs the matching DLL.
## In the code
- src/Style.cs Colors, Names, LastColor
- src/PierUI.cs wood and color clamps
- UI/PierBuilder.mjs Выбор цвета and names
- UI/PierBuilder.css .pb-colorpick
- tools/BuildSamples.mjs colors
