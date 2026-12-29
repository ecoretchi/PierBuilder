---
title: Only rail type and furniture buttons got smaller with a gap
author: Eugen
date: 2026-12-29
branch: master
id: l-bd1331f1
scope: repo
status: active
replaces: l-18da3052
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
- Only the rail type buttons and the furniture buttons were made smaller. They are 28rem squares with a 4rem gap, because the player said the smaller size and the gap applied only to those buttons. Rail icons are 16rem, bench icons 20rem, and the stool icon 16rem so they stay inside the square.
## Tried and ruled out
- Changing the other panel buttons in the same pass: the player said the request was only about the furniture buttons and the rail type buttons.
## Watch out
- Keep the button titles Кастомные перила, Кастомные балясины, Перила из префабов and the furniture titles. The UI test clicks those titles.

In the code:
- UI/PierBuilder.mjs rail and furniture icons
- UI/PierBuilder.css .pb-rails and .pb-seats
