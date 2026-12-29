---
title: Length snap is an icon button with the label beside it
author: Eugen
date: 2026-12-29
branch: master
id: l-02cc7263
scope: repo
status: active
replaces: l-fd7c0c31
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
- The length step row is an icon button, then the text Шаг длины, then the step button with bars and metres, because the player asked for the button, the text beside it, and then the step button, and said the Вкл/Выкл label is not needed. The icon button still toggles the length snap and shows the active state by its highlight, because the snap still has to turn on and off without that label.
## Tried and ruled out
- Putting the icon, the text Шаг длины, and Вкл inside one wide button: the player asked for the icon button first, the text next to that button, and no on or off label.
## Watch out
- The UI test finds the toggle by the title Привязка к шагу длины. The visible label Шаг длины sits beside that button.
- lengthStep still accepts 1 to 8 and sets grid. The step button sends the next value as lengthStep:N.

In the code:
- UI/PierBuilder.mjs length step row
- UI/PierBuilder.css .pb-step and .pb-step-toggle
