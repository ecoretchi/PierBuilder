---
title: Park card keeps its sliders and path row follows the walking zone
author: Eugen
date: 2026-12-29
branch: master
id: l-dab9580d
scope: repo
status: active
replaces: l-20dddb8c
src: agent
touches:
  - AGENTS.md
  - README.md
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Entrance.cs
  - src/PierUI.cs
  - src/Structure.cs
  - src/TextureStyles.cs
  - tools/panel-live.html
---

## Decided
- The park card keeps the detailed slider rows in both panel views. Compact view of the rest of the panel no longer switches this card to the wrapping train, because the player asked to leave the card as the sliders.
- The compact train markup, cycle buttons and .pb-statrain styles stay in the code. parkCardCompact is false, so that layout is archived until it is turned back on.
- The card row «Тропинка» reads style.walking. «Есть» means the pier has a Walking Area. «Нет» means that zone is off. A nearby city path is a separate park check: each entrance needs a path within 12 m, and a built park reports «Вход подключён к тропинке» or «Нет связи с тропинкой».

## Tried and ruled out
- Leaving the compact park train on when the panel switches to compact view: the player asked not to switch this card yet.

## Watch out
- Tests/UI.mjs expects the park-zone slider in compact view and no .pb-statrain.
- Cities2 must exit before the panel files are replaced.

In the code: parkCardCompact and the «Тропинка» row in UI/PierBuilder.mjs. FindGate and ServiceStatus in src/ParkService.cs.
