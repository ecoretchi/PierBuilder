---
title: Style reset asks for confirmation before it changes the pier
author: Eugen
date: 2026-12-29
branch: master
id: l-71c4d170
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Mod.cs
  - src/PierUI.cs
  - src/Removal.cs
  - src/Structure.cs
  - src/Style.cs
---

## Decided
- «Сброс стиля» asks before changing anything. The button only opens the existing confirm window, and the style is replaced after «Сбросить».
- Reset confirmation reuses the deletion gate because while `confirming` the tool already accepts only confirm and cancel, and Escape or right-click already close that window. A separate `confirmReset` flag keeps confirm from deleting the pier or a contour.
- After confirmation the old reset stays: a new style keeps `park`, `walkWidth`, `tileSize` and the entrances.

## Tried and ruled out
- Resetting immediately from the button: the player asked for a confirmation first.
- Reusing `confirming` with no extra flag: the next confirm would run the deletion path and remove the pier.

## Watch out
- `ResolveRemoval` must handle `confirmReset` before contour or pier deletion.
- Cities2 must exit before `PierBuilder.dll` is replaced.

In the code: `AskReset` and `ApplyStyleReset` in `src/Removal.cs`, `case "reset"` in `src/PierUI.cs`, confirm window in `UI/PierBuilder.mjs`.
