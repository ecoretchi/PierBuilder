---
title: Custom rails are on/off parts and the preview keeps a fixed span
author: Eugen
date: 2026-12-29
branch: master
id: l-6f82c57b
scope: repo
status: active
replaces: l-db24483d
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
- Custom rails are independent on/off parts: middle rail `railBar`, balusters `railBaluster`, V `railV` and X `railCross`. Posts and the top rail stay. The player asked to enable every part or only some, because exclusive type buttons made that slower and took more panel space.
- The prefab button stays after those parts, separated by a larger empty gap in `.pb-rails .pb-railprefab`.
- Old saves with `custom`, `customBaluster` and `customDiagonal` migrate in `Style.Ensure` when `railParts` is still false, because those saves must keep the previous look.
- `railMap` draws a fixed 6.6 m side view, because a window of `Math.max(postStep*2, 4.4)` grew with the post step. From about 2.2 m the preview always showed two equal bays, so 2.2, 2.4 and 3 m looked the same. Game logic still places posts at the chosen step up to 3 m.

## Tried and ruled out
- Keeping exclusive buttons Кастомные перила, Кастомные балясины and Кастомные диагонали: the player asked for on/off parts instead.
- Leaving the preview width tied to twice the post step: above 2.1 m the mini map stopped showing a larger step, while `Furnish.Layout` still used that step.

## Watch out
- Panel defaults must include `railParts`, `railBar`, `railBaluster` and `railV`, because the panel copies only keys that exist in defaults.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: UI/PierBuilder.mjs railLook, railMap and railPicker. src/Style.cs railBar, railBaluster, railV, railCross and Ensure. src/Furnish.cs Layout. src/PierUI.cs railBar, railBaluster, railV and railCross. UI/PierBuilder.css .pb-railprefab.
