---
title: Knot grain module needs a default UI register
author: Eugen
date: 2026-12-29
branch: master
cost: { minutes: 57, tokens: 475816 }
id: l-7acf2170
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.mjs
  - src/PierUI.cs
  - src/Style.cs
  - tools/panel-live.mjs
  - UI/PierBuilderKnotGrain.mjs
---

## Decided
- PierBuilderKnotGrain.mjs exports a default register function that does nothing. Cities Skylines II treats every .mjs in the mod folder as a UI module and calls that default export. Without it the loader throws `t is not a function`, the PierBuilder button never appears, and the city toolbar stays without the pier tool.
- PierBuilder.mjs still imports knotCenter and warpKnotGrain from that file. The empty register only satisfies the game loader.
- Compact step bars stay inside the 28rem button. A long list such as skip chance (21 steps) or park zone size (17 steps) scales the old `4+i*3` heights so the tallest bar is 22rem. Short lists, including the lift-step button, keep the old heights.

## Tried and ruled out
- Leaving KnotGrain as a helper module with only named exports: the 15:37 launch logged `TypeError: t is not a function` while loading mod UI, and the pier button was missing in the city.
- Leaving the raw `4+i*3` height: the 21 skip-chance bars reached 64rem and drew out through the bottom of the furniture panel.
- Clipping the button with `overflow:hidden` only: the staircase would still be taller than the button and lose its top.

## Watch out
- The game already has the broken module loaded. Cities2 must restart before the pier button can appear.
- The installed PierBuilderKnotGrain.mjs must be the copy that exports the default register.

In the code: UI/PierBuilderKnotGrain.mjs default register, UI/PierBuilder.mjs import of knotCenter and warpKnotGrain.
- The UI test checks that compact skip-chance bars stay at or below 22rem and still rise.

In the code: `stepBars` in `UI/PierBuilder.mjs`.
