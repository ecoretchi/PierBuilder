---
title: The dark rail and furniture frame was the parent fill
author: Eugen
date: 2026-12-29
branch: master
id: l-f0f74b26
scope: repo
status: active
replaces: l-5e35c376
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
- The dark frame around the rail type buttons and the furniture buttons was the parent fill #19232d on .pb-rails and .pb-seats, because those groups sit on the panel color #222e39. The player still saw that frame after the button border became transparent, so both parent backgrounds are now transparent. The square buttons and the 4rem gap stay.
## Tried and ruled out
- Changing only the button border to transparent: the player still saw the dark outline, because it belonged to the parent group, not the button.
## Watch out
- Keep the button titles Кастомные перила, Кастомные балясины, Перила из префабов and the furniture titles. The UI test clicks those titles.
- .pb-fences still uses #19232d. That list is the prefab picker, not the rail type row.

In the code:
- UI/PierBuilder.css .pb-rails and .pb-seats
