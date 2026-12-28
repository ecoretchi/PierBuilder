---
title: Lift moves a closed or edited pier
author: Eugen
date: 2026-12-28
branch: master
id: l-455621e4
scope: repo
status: active
src: agent
touches:
  - src/Drawing.cs
  - src/Editing.cs
---

## Decided
- Up and down move the pier whenever a contour, a path, or an edit already has a deck. The lift changes draft.height. Before the first point, the same buttons only change the start offset, because the first point still takes its height from the ground.
- Why the buttons looked dead: after a contour closes, and while a built pier is edited, the open point list is empty. Raise treated that empty list as "no pier yet" and left draft.height unchanged, so the number on the panel moved and the deck stayed.

In the code:
- src/Drawing.cs Raise changes draft.height when shapes or the path axis already exist
- src/Editing.cs BeginEdit loads the built pier into shapes and leaves draft.points empty
