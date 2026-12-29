---
title: Rail and furniture icons sit on smaller square buttons
author: Eugen
date: 2026-12-29
branch: master
id: l-18da3052
scope: repo
status: active
replaces: l-b8dc2f4b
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
- Rail type buttons and furniture buttons are 32rem squares with a #3c3c3c outline, because the player asked for square buttons and a slightly lighter black border. Rail icons are 18rem, bench icons 22rem, and the stool icon 18rem, a little smaller than the old 22 and 27.
## Tried and ruled out
- Keeping the rail buttons at 44 by 28: the player asked for square buttons after that size was set.
## Watch out
- Keep the button titles Кастомные перила, Кастомные балясины, Перила из префабов and the furniture titles. The UI test clicks those titles.
- .pb-seats buttons no longer grow across the row. The square size is what keeps the furniture icons beside the Мебель heading.

In the code:
- UI/PierBuilder.mjs rail and furniture icons
- UI/PierBuilder.css .pb-rails and .pb-seats
