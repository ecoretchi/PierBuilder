---
title: Selected contour blue fills the square button
author: Eugen
date: 2026-12-29
branch: master
id: l-a5eda80e
scope: repo
status: active
src: agent
touches:
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - docs/panel-preview-design.html
  - UI/PierBuilder.mjs
  - images/pierbuilder/contourBlueprint.svg
---

## Decided
- The selected contour blue fills the square inside the cyan border, because the player saw the blueprint background stop short of the button. The old selected rule painted only the bottom label shade, which is 22rem tall on a 48rem card.
- The fill is a translucent blue gradient, so the blueprint lines stay visible under the selection color.
## Tried and ruled out
- Leaving the selected gradient on the 22rem label shade: the top of the contour button stayed dark.
- Stretching that shade over the cyan border: the border is drawn on the image, and a full-size shade would cover it.
## Watch out
- Cities2 must exit before the updated PierBuilder.css is copied into the mod folder.
- docs/panel-preview-design.html stays frozen.

In the code: UI/PierBuilder.css .pb-contouron .pb-styleshade, UI/PierBuilder.mjs contour button, images/pierbuilder/contourBlueprint.svg.
