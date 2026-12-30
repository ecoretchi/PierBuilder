---
title: Panel windows open as tabs and first column sections give way
author: Eugen
date: 2026-12-30
branch: master
cost: { minutes: 1452, tokens: 16258011 }
id: l-394f6ce3
scope: repo
status: active
replaces: l-d3d6af13
src: agent
touches:
  - UI/PierBuilder.mjs
  - UI/PierBuilder.css
  - tools/BuildIcons.mjs
---

The rail side view stands over the totals in the third column of the detailed view and folds under Preview in the first column of the compact view, because the player asked for it there; the earlier place after the templates in both views is dropped. In the compact view Preview is never open together with another first-column section. The entrances and the templates are never open together in either view: sampleFold hides the templates while the entrances are shown, and closing the entrances leaves both closed. An entrance picked on the pier itself opens the entrances section (effect on pickedDoors), otherwise its settings would stay hidden under the templates. The texture settings and the prefab rail list share one outline with the row or button that opened them (pb-textureedge, pb-railtabedge, pb-railframe). The outline goes around the whole texture row, not one card, so the other textures stay in reach.
The three columns are 358, 465 and 369rem because the player asked for the free width to be shared evenly. The price card then ends at 1856 of 1920, and the right icons of the game start near 1880, measured on the player's screenshot, so there is no room for a wider panel. All blocks stretch to the tallest one (.pb-body align-items:stretch). The lists of templates and prefab rails measure the price card without its spare room (costsEnd subtracts .pb-space): measuring the stretched card would let the lists only grow and never shrink. railRoom divides by the third column width, so 369 in UI/PierBuilder.mjs must change together with the CSS.
The kind of a contour is chosen before drawing by two plus tiles, addContour:piles and addContour:pontoon, because the player asked for them instead of the two buttons that changed the kind of a ready contour (contourKind is gone). The pontoon plus shows a deck on floats, not a boat: boats can stand at any pier, so a boat did not tell the kinds apart. Without kind in the state the panel shows one plain plus with addContour. The game does not send kind yet, and src/PierUI.cs knows only addContour, so step M2 must add both commands and addingKind.
