---
title: Park indicators hide when the pier stats switch is off
author: Eugen
date: 2026-12-29
branch: master
id: l-a38b6a36
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - README.md
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Entrance.cs
  - src/PierUI.cs
  - src/TextureStyles.cs
  - tools/panel-live.html
  - tools/panel-live.mjs
---

## Decided
- When «Показатели пирса» is off, the tourism, leisure, wellbeing, coverage and capacity rows leave the card, together with the park-zone width, the recommended mark and the budget. The player asked to hide those rows instead of greying them out.
- The «Показатели пирса» switch stays, so the rows can be turned back on. «Тропинка» and «Без парка строительство бесплатно.» stay, because they still describe the pier while the park is off.

## Tried and ruled out
- Keeping the five stat rows visible and muted with pb-muted: the player asked to hide them, and the grey 1, 1, 1, 250 м and 100 values still filled the card.

## Watch out
- Tests/UI.mjs checks that park off removes «Туризм» and keeps «Тропинка».
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: UI/PierBuilder.mjs costs card uses s.park&& around the stat rows. README.md says the rows hide.
