---
title: Rail switch and type buttons share one row
author: Eugen
date: 2026-12-29
branch: master
id: l-b2b6276f
scope: repo
status: active
replaces: l-b8dc2f4b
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
- «Перила», its switch and the three type buttons share one row, because the player showed the two rail rows and asked to pack them into one line. The separate «Тип перил» heading is gone. The switch stays on the left and the type buttons stay on the right.
- A selected prefab name still sits under that row. Custom rails still show height and step there.

## Tried and ruled out
- Keeping «Перила» and «Тип перил» as two rows: the player asked to put that block on one line.
- Putting the three type buttons under their own heading again: the one-line row already names the rails with «Перила».

## Watch out
- Keep the button titles Кастомные перила, Кастомные балясины and Перила из префабов.
- .pb-railhead .pb-switchrow must stay width auto, otherwise the switch takes the full column and pushes the type buttons down.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: UI/PierBuilder.mjs misc starts with pb-railhead. UI/PierBuilder.css .pb-railhead.
