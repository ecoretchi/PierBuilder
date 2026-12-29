---
title: Detailed accordion also folds Разное
author: Eugen
date: 2026-12-29
branch: master
id: l-1494fafa
scope: repo
status: active
replaces: l-fe45e46d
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
- Detailed view keeps one accordion section open. «Настил» starts open. «Опоры и подкосы» and «Разное» start closed. A click across the full header opens that section and closes the others. Clicking the open header closes it.
- «Разное» holds the rails, the entry width and the furniture, because the player asked for that heading to join the same accordion group. Texture cards stay inside «Настил».
- Compact view keeps plain headings and no fold marks. Rails and furniture stay under «Борт и проход».

## Tried and ruled out
- Leaving «Разное» as a plain heading under the deck sections: the player asked for it to fold like «Настил» and «Опоры и подкосы».
- A third accordion section «Текстура»: the player moved texture into the deck because it belongs only to the boards.

## Watch out
- Tests/UI.mjs keeps a real hook list for the panel. Opening «Разное» hides the deck body, so a later deck check opens «Настил» again. Slider stubs that replace useState do not toggle the accordion; restore panelState and resetPanel before those checks.
- Cities2 must exit before PierBuilder.dll is replaced.

In the code: deckFold and fold in UI/PierBuilder.mjs. Detailed deck column ends with fold(2,"Разное",...). Compact uses the heading «Борт и проход». The header is .pb-foldhead in UI/PierBuilder.css.
