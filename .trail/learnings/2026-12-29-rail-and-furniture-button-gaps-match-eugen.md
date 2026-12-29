---
title: Rail and furniture button gaps match the space around the rows
author: Eugen
date: 2026-12-29
branch: master
id: l-3b19f9c9
scope: repo
status: active
src: agent
touches:
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/PierUI.cs
  - src/Structure.cs
  - src/Style.cs
  - tools/BuildIcons.mjs
  - tools/panel-live.html
  - tools/panel-live.mjs
---

## Decided
- The rail type buttons and the furniture buttons use one 4rem gap between the buttons, above the row, and below the row. The player marked the space between the rail buttons and the larger spaces under both button rows, and asked for equal gaps. The old 2rem padding belonged to the dark tray. With that tray gone, the padding plus the 4rem bottom margin made the space under the buttons 8rem, while the button gap was 4rem. Padding is now 0 and each group has a 2rem vertical margin, which together with the neighbouring 2rem row margins gives 4rem.
## Tried and ruled out
- Keeping the 2rem tray padding after the parent fill became transparent: it left the gaps under the button rows twice as large as the gaps between the buttons.
## Watch out
- Keep the button titles Кастомные перила, Кастомные балясины, Перила из префабов and the furniture titles. The UI test clicks those titles.
- .pb-gap above the furniture heading is the section break before Мебель, not the gap under the furniture buttons.

In the code:
- UI/PierBuilder.css .pb-rails and .pb-seats
