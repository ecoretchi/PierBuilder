---
title: Diagonal rails switch between V and X
author: Eugen
date: 2026-12-29
branch: master
id: l-db24483d
scope: repo
status: active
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
- Custom diagonal rails have a switch between V-shaped and X-shaped bars, because the player asked for that switch after the diagonal type was added.
- V is the default. Each V is two bars that meet on the middle rail. X draws both crossing bars in the same bay. Both patterns still stop at the middle rail, because the earlier request was that the diagonals do not reach the deck.
- The switch sits under the post step and is labeled V-образные when off and X-образные when on. The choice is stored in `style.railCross`, because the panel needs a saved on/off value. The totals preview draws the same V or X, because the player uses that side view to see the rail before building.

## Tried and ruled out
- Keeping the earlier parallel bars, all leaning the same way: the player asked for V and X shapes, so the single lean no longer matches the request.
- Adding a fifth rail type: the player asked for a switch on the diagonal rails, so a new type button would leave two diagonal kinds instead of one control.

## Watch out
- The switch is visible only while `customDiagonal` is selected.
- Old saves leave `railCross` false, so they open as V.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: src/Style.cs railCross, src/Furnish.cs Layout, src/PierUI.cs railCross, UI/PierBuilder.mjs railMap and the V/X switch, tools/BuildIcons.mjs railCross.
