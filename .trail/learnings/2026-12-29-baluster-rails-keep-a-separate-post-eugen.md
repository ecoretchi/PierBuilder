---
title: Baluster rails keep a separate post step
author: Eugen
date: 2026-12-29
branch: master
id: l-008e3dfb
scope: repo
status: active
replaces: l-36d20903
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
  - src/Entrance.cs
  - src/Furnish.cs
---

## Decided
- Custom post step now runs from 0.8 to 3 m. The player asked to raise the previous 2 m ceiling. A saved post step above 3 m clamps to 3 m. A post step below 0.8 m still returns to 2 m. The default custom post step stays 2 m.
- Baluster rails show both `Шаг стоек` and `Шаг штакет`. Picket spacing stays on `railStep`. Baluster post spacing is a separate `railPostStep`, because one number cannot hold both a 25 cm picket step and a metre post step.
- A missing baluster post step returns to 2.2 m, the spacing those posts already used. The baluster post slider uses the same 0.8 to 3 m range.

## Tried and ruled out
- Reusing `railStep` for baluster posts: that field already stores the picket step, so the post control would overwrite the pickets.
- Keeping baluster posts fixed at 2.2 m: the player asked for a post-step setting on rails that already have a picket step.

## Watch out
- Old saves have no `railPostStep`. `Style.Ensure` treats a value below 0.8 as missing and writes 2.2 m.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: src/Style.cs railPostStep and Ensure, src/Furnish.cs Layout, src/PierUI.cs railPostStep, UI/PierBuilder.mjs baluster post slider, tools/panel-live.mjs railType.
