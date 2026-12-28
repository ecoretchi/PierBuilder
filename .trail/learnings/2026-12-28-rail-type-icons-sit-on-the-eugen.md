---
title: Rail type icons sit on the right of their heading
author: Eugen
date: 2026-12-28
branch: master
id: l-b8dc2f4b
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
- Тип перил and its three icon buttons share one row: the label stays on the left and the buttons sit on the right, the same way Мебель lines up with the seat icons. The player showed that row in a screenshot and asked for that alignment.
- The rail buttons stay 44 by 28, with the icon centered, and they no longer stretch across the column. A stretched row put the icons under the heading instead of beside it.
## Tried and ruled out
- Leaving the three rail buttons on their own full-width row under Тип перил: the player showed the icons on the right of that heading, level with the furniture icons.
## Watch out
- Keep the button titles Кастомные перила, Кастомные балясины and Перила из префабов. The UI test clicks those titles.
- .pb-rails keeps margin-bottom 4rem so the heading and the buttons share one vertical center, matching .pb-seats.
## In the code
- UI/PierBuilder.mjs side column Тип перил row
- UI/PierBuilder.css .pb-rails and .pb-railpick
