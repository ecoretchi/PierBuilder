---
title: Panel windows open as tabs and first column sections give way
author: Eugen
date: 2026-12-30
branch: master
cost: { minutes: 3079, tokens: 34632050 }
id: l-394f6ce3
scope: repo
status: active
replaces: l-d3d6af13
src: agent
touches:
  - UI/PierBuilder.mjs
  - UI/PierBuilder.css
  - tools/BuildIcons.mjs
  - src/PierCard.cs
  - src/PierUI.cs
  - src/ParkCatalog.cs
  - "src/ParkService.cs#ConnectParks"
  - "UI/PierBuilder.mjs#FoldScroll"
  - "UI/PierBuilder.mjs#keepFit"
---

The rail side view stands over the totals in the third column of the detailed view and folds under Preview in the first column of the compact view, because the player asked for it there; the earlier place after the templates in both views is dropped. In the compact view Preview is never open together with another first-column section. The entrances and the templates are never open together in either view: sampleFold hides the templates while the entrances are shown, and closing the entrances leaves both closed. An entrance picked on the pier itself opens the entrances section (effect on pickedDoors), otherwise its settings would stay hidden under the templates. The texture settings and the prefab rail list share one outline with the row or button that opened them (pb-textureedge, pb-railtabedge, pb-railframe). The outline goes around the whole texture row, not one card, so the other textures stay in reach.
The three columns are 358, 465 and 369rem because the player asked for the free width to be shared evenly. The price card then ends at 1856 of 1920, and the right icons of the game start near 1880, measured on the player's screenshot, so there is no room for a wider panel. All blocks stretch to the tallest one (.pb-body align-items:stretch). The lists of templates and prefab rails measure the price card without its spare room (costsEnd subtracts .pb-space): measuring the stretched card would let the lists only grow and never shrink. railRoom divides by the third column width, so 369 in UI/PierBuilder.mjs must change together with the CSS.
The kind of a contour is chosen before drawing by two plus tiles, addContour:piles and addContour:pontoon, because the player asked for them instead of the two buttons that changed the kind of a ready contour (contourKind is gone). The pontoon plus shows a deck on floats, not a boat: boats can stand at any pier, so a boat did not tell the kinds apart. Without kind in the state the panel shows one plain plus with addContour. The game does not send kind yet, and src/PierUI.cs knows only addContour, so step M2 must add both commands and addingKind.
The pier card and the totals show deck height over the land or water under the contour edges, measured by Clearance.Of in src/Clearance.cs and read by ReadClearance in src/PierCard.cs. Decided because the map height (529.59 m) told the player nothing. Ruled out: keeping the build cost in the card of a built pier. It is recalculated from the current plan, not a record of a payment, and only parks are charged, so it misled. The cost stays in the editor, where ParkService charges the difference. Watch out: Reach in src/PierUI.cs still returns map heights, because FocusPier needs them for the camera.
The hidden park gate is a real building to the game, so it could burn or gather crime. The user wants the pier to be safe.

Decided: set the risk to zero instead of cancelling a fire after it starts. `ParkCatalog.Add` gives the clone `DestructibleObject` with `m_FireHazard=0`. The game's FireHazardSystem, fire spread in FireSimulationSystem and lightning in WeatherPhenomenonSystem all skip a zero. A prefab without this component counts as 100, so removing the component would make it worse.

Crime has no such number on the building: the rate comes from the city service prefab shared by all parks. The game adds CrimeProducer to a building once, on Created, when its prefab has ConsumptionData and requires a road. So `PierTool.ConnectParks` removes CrimeProducer from the gate, before its check of the road edge.

Ruled out: changing CrimeAccumulationData, because it would change every park in the city. Removing ServiceObject from the gate, because it ties the gate to its city service.

Watch out: this is read from Game.dll and not yet seen in the game.
The panel height lives in `UI/PierBuilder.css` (`.pb-settings`, `.pb-samples`, `.pb-folds`, `.pb-railwin` at 360rem) and a long accordion is cut by `.pb-foldcut` through flex shrink, because the player saw the panel grow tall and then shrink.

Ruled out: measuring the open section after the first render and then setting its height in rem. In the browser the correction is invisible, but in the game the layout comes a frame or more later and the panel re-renders only on a new state, so the tall panel stayed on the screen for a noticeable time.

`FoldScroll` and `keepFit` in `UI/PierBuilder.mjs` still measure, but only for the scroll bar and for bringing a just opened section into sight.

Ruled out: a scroll inside the open section with the headings of the others always in sight, and a separate scroll for the templates. The player wants one scroll for the whole accordion, because the headings take the room.
