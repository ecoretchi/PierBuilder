---
title: Template rename focuses the name field
author: Eugen
date: 2026-12-29
branch: master
id: l-cbf8fcc4
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/PierUI.cs
  - src/TextureStyles.cs
  - tools/panel-live.html
  - tools/panel-live.mjs
---

## Decided
- Clicking the pencil on a pier template or a ready style focuses the name field and selects the current name, so the caret blinks and the rename is visible. The field keeps autoFocus, and a ref focuses and selects it after the panel state opens the rename.

## Tried and ruled out
- Relying on the rename button staying highlighted: the player could not see that editing had started, because the caret was missing.
- Checking the click only on tools/panel-live.mjs: that mock ignored nameEdit, so the name field never appeared even though the game already set namingKind.

## Watch out
- Keep the input titled Название стиля. tools/panel-live.mjs must handle nameEdit, nameCancel, woodName and styleName before a live click can show the caret.
- Cities2 can keep the old panel script until the tool is closed and opened again.

In the code: nameFocus and the useEffect in UI/PierBuilder.mjs namedCard. C# nameEdit already sets namingKind and namingIndex in src/PierUI.cs. Live mock handling is in tools/panel-live.mjs.
