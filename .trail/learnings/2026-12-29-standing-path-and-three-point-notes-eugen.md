---
title: Standing path and three-point notes are removed
author: Eugen
date: 2026-12-29
branch: master
id: l-5933152e
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/PierUI.cs
  - src/Structure.cs
  - src/Style.cs
  - src/WoodTexture.cs
  - tools/BuildIcons.mjs
---

## Decided
- The panel no longer shows the standing notes «Для пирса нужна тропинка в 12 м от каждого входа.», «Соедините вход с тротуаром.» and «Для расчёта поставьте три точки.», because the player said those comments are unnecessary. A real park warning still appears on the cost card.
## Tried and ruled out
- Keeping the path and three-point notes as permanent instructions under the controls and the cost total.
## Watch out
- While placing entrances, the note «ЛКМ по краю — добавить вход.» still shows. The cost card still shows «Без парка строительство бесплатно.», «Неограниченный бюджет.» and «Вход соединяется с тропинкой.» when those states apply.

In the code: UI/PierBuilder.mjs controls note and pb-bottom note.
