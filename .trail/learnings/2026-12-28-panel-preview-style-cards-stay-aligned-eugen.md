---
title: Panel preview style cards stay aligned only when every card is wrapped
author: Eugen
date: 2026-12-28
branch: master
id: l-eaf46eec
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
  - docs/card.png
  - docs/edit.png
---

## Decided
- The HTML panel preview must wrap every style card in `.pb-stylewrap`, the same structure the live panel builds in `UI/PierBuilder.mjs`. Spacing and the third-column margin reset live on the wrap, so a bare `.pb-style` button sits flush and the columns drift.
- Keep the live grid on wrap margins and `:nth-child(3n)`. The rest of `UI/PierBuilder.css` spaces controls with margins, and this stylesheet has no flex `gap`.
## Tried and ruled out
- Leaving `docs/panel-preview.html` with mixed bare buttons and wraps: Сосна, Тик, Орех, Ясень, Графит and «Новый стиль» had no right margin, while Дуб and the saved style did, so the third column no longer lined up.
- Replacing those margins with `gap` on `.pb-styles`: the browser preview would look even, but the game panel already aligns once every card is a wrap, and the live stylesheet has never used flex gap.
## Watch out
- `docs/panel-preview.html` is only a browser mock. After the wraps match the live panel, the three columns share one x and the row gap stays 6rem.
## In the code
- `docs/panel-preview.html` style cards
- `UI/PierBuilder.css` `.pb-styles`, `.pb-stylewrap`, `.pb-stylewrap:nth-child(3n)`
- `UI/PierBuilder.mjs` `namedCard` and the «Новый стиль» wrap
