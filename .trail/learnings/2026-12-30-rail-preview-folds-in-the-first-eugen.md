---
title: Rail preview folds in the first column
author: Eugen
date: 2026-12-30
branch: master
id: l-d3d6af13
scope: repo
status: active
src: agent
touches:
  - UI/PierBuilder.mjs
  - UI/PierBuilder.css
---

The rail side view left the totals (detailed) and the rail block (compact) and stands in the first column under the heading "Preview", after the templates, in both views; the player named the heading that way. The first column folds with the same headers as the second (foldHead in UI/PierBuilder.mjs), but its sections are independent and start open, because the player asked that all of them can be shown or all closed, unlike the single open section of the second column. Closed titles are in sampleShut. The template list height (styleRoom) now leaves room for whatever stands below it in .pb-samples, otherwise the list pushed the preview out of the panel. With prefab rails there is no side view, so the Preview section is left out.
