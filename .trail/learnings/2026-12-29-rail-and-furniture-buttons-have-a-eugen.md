---
title: Rail and furniture buttons have a transparent border
author: Eugen
date: 2026-12-29
branch: master
id: l-5e35c376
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
- Rail type buttons and furniture buttons keep a 1rem transparent border, because the player asked to drop the black outline and said a transparent border was enough. The square size stays 28rem, so the gap between the buttons does not change.
## Tried and ruled out
- Leaving the #3c3c3c outline: the player asked to remove the black border.
- Applying the same border change to the other panel buttons: the earlier request covered only the furniture buttons and the rail type buttons.
## Watch out
- Keep the button titles Кастомные перила, Кастомные балясины, Перила из префабов and the furniture titles. The UI test clicks those titles.

In the code:
- UI/PierBuilder.css .pb-rails .pb5-button and .pb-seats .pb5-button
