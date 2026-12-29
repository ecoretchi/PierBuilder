---
title: Length step is an icon button and a step button on one line
author: Eugen
date: 2026-12-29
branch: master
id: l-fd7c0c31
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
- The length step sits on one line: the Шаг длины button shows the length icon and then the text, and the step value is the same kind of button as the lift step, with bars and the current metres. The player asked for that icon-then-text button and the step button from the lift control on one line. A click on the value button moves the step from 1 m through 8 m and back to 1 m, and turns the length snap on, the same way the old slider set grid. The slider under Шаг длины is gone, because the step now lives on that button.
## Tried and ruled out
- Leaving the length slider on a second line under Шаг длины: the player asked for the button and the step control on one line.
- Moving the 0,5 м lift step out of the toolbar: that button stays beside the height controls. The length row uses the same button pattern for the length step.
## Watch out
- Keep the Шаг длины toggle title and the Вкл/Выкл label. The UI test clicks that label.
- lengthStep still accepts 1 to 8 and sets grid. The UI sends the next value as lengthStep:N.

In the code:
- UI/PierBuilder.mjs length step row and stepBars
- UI/PierBuilder.css .pb-step and .pb-lengthstep
- src/PierUI.cs lengthStep command
