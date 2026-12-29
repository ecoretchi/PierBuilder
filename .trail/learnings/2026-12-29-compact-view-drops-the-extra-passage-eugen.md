---
title: Compact view drops the extra passage heading
author: Eugen
date: 2026-12-29
branch: master
id: l-0adc4600
scope: repo
status: active
replaces: l-1494fafa
src: agent
touches:
  - AGENTS.md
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
- Detailed view keeps one accordion section open. «Настил» starts open. «Опоры и подкосы» and «Разное» start closed. A click across the full header opens that section and closes the others.
- «Разное» holds the rails, the entry width and the furniture. Texture cards stay inside «Настил».
- Compact view keeps plain headings for «Настил» and «Опоры и подкосы». Rails and furniture follow with no extra heading, because the player said «Борт и проход» is unnecessary.

## Tried and ruled out
- Keeping «Борт и проход» on the compact second column: the player asked to delete that label. The rail and furniture controls already name themselves.
- Putting «Разное» on the compact view: compact has no accordion, and the detailed heading is not needed there.

## Watch out
- Tests/UI.mjs checks that compact view no longer contains «Борт и проход» and still shows «Перила».
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: compact deck column in UI/PierBuilder.mjs appends misc with no heading. Detailed view still uses fold(2,"Разное",...).
