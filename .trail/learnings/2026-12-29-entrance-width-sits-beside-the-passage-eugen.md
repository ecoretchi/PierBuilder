---
title: Entrance width sits beside the passage width
author: Eugen
date: 2026-12-29
branch: master
id: l-0088e05c
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - README.md
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/Entrance.cs
  - src/PierUI.cs
  - src/Structure.cs
  - src/TextureStyles.cs
  - tools/panel-live.html
---

## Decided
- «Ширина входа» sits in the left drawing column beside «Ширина прохода», because the player pointed from the passage width to the entrance width and asked to move it there.
- Compact view puts the two cycle buttons on one row. Detailed view puts the entrance slider under the passage slider.
- The control left the rails and furniture block, so rail color no longer has the entrance width under it.
- The slider stays as narrow as the passage slider, because the left column is only 212 rem.

## Tried and ruled out
- Leaving «Ширина входа» under the rail color: the player asked to put it next to the passage width.
- Moving only the compact button: the detailed slider lived in the same rails block, so both views move together.

## Watch out
- In the code: UI/PierBuilder.mjs renders both widths inside pb-zones. Compact uses a nowrap pb-compactrow. The entrance control stays muted when there is no entrance.
