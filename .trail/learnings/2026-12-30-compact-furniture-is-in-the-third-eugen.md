---
title: Compact furniture is in the third column
author: Eugen
date: 2026-12-30
branch: master
id: l-5a8b720f
scope: repo
status: active
src: agent
touches:
  - UI/PierBuilder.mjs
  - UI/PierBuilder.css
---

In the compact view the furniture stands in the third column (pb-more in UI/PierBuilder.mjs), above the marina, so that column is there even without a marina. The player asked for it, and it replaces the earlier choice to drop the column when there is no marina. The rail color button stands in pb-railhead right after the rail switch and no longer in a row of its own under the rail buttons. Until a color is chosen it shows four wood colors (pb-woodquad) in place of the crosshair, because the player read the cross as a close mark. The palette still opens under the row. The outside-click check needs two refs, railTintKey for the button and railTintBox for the palette, because they no longer share a parent of their own.
