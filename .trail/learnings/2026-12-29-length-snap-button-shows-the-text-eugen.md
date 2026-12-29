---
title: Length snap button shows the Шаг длины text
author: Eugen
date: 2026-12-29
branch: master
id: l-79832c29
scope: repo
status: active
replaces: l-7d98e678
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
- The length snap button shows the length icon and the text Шаг длины, because the player asked to put that text back inside the button. The step button with bars and metres stays beside it on the same line. The Вкл/Выкл label stays off, because the player already said that label is not needed. The left column is 212 rem wide so Шаг длины stays on one line next to the step button.
- The length step still goes from 1 m to 6 m, because the player set the maximum step to 6 m. After 6 m the step button returns to 1 m.
## Tried and ruled out
- Leaving Шаг длины as plain text beside an icon-only button: the player asked to put the text back into the button.
- Keeping the left column at 206 rem: Шаг длины wrapped onto two lines inside the button.
## Watch out
- The UI test finds the toggle because its children include Шаг длины. The button title stays Привязка к шагу длины.
- lengthStep accepts 1 to 6 and sets grid. From 6 m the step button sends lengthStep:1.

In the code:
- UI/PierBuilder.mjs length step row
- UI/PierBuilder.css .pb-controls, .pb-step and .pb-step-toggle
- Tests/UI.mjs length snap toggle
