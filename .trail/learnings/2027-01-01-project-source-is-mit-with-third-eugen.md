---
title: Project source is MIT with third-party licenses left as they are
author: Eugen
date: 2027-01-01
branch: master
cost: { minutes: 700, tokens: 6647081 }
id: l-82427107
scope: repo
status: active
src: agent
touches:
  - ".grok/skills/cs2-modding-ui/SKILL.md"
  - AGENTS.md
  - README.md
  - Tests/UI.mjs
  - Tests/Words.mjs
  - Tests/ui/card.mjs
  - Tests/ui/contours.mjs
  - Tests/ui/controls.mjs
  - Tests/ui/doors.mjs
  - Tests/ui/folds.mjs
---

## Decided
- PierBuilder source is MIT, copyright 2026 Евгений Корецкий. The text is the root LICENSE. MIT was chosen because the GitHub repo is already public and the author wanted reuse with the copyright notice kept. A link to https://github.com/ecoretchi/PierBuilder stays a request, not a second license.
- Third-party files keep their own licenses: Harmony and Clipper2 from NuGet, tools/vendor/lucide under ISC, Coloris under MIT, React preview copies under the React license.
- The publication editor keeps the plain text layer. A title with a line under it is a separate layer, kind pair, because the author uses that pair almost every time and one layer is easier to drag.
- The gap between the title and the line is the pair field gap, shown as Между. Default 8 matches the old topic placement: title at y, line at y+64, title line step 56.
- A topic click inserts one pair. Saved cards keep their two separate text layers until the author replaces them.

## Tried and ruled out
- Leaving the public repo without a license: readers can see the code, but reuse rights stay unclear.
- Treating the store-editor README link request as the project license: it covered only the publication editor and did not grant the usual MIT rights.
- GPL: copyleft would force derivative mods to publish source, which is a poor fit for a Cities: Skylines II mod that runs inside the game.

## In the code
- LICENSE
- README.md section Лицензия
- tools/store-editor/README.md
- docs/PUBLISHING.md
- tools/store-editor/js/items.js pair()
- tools/store-editor/js/render.js facesOf, textBox, linesOf
- tools/store-editor/js/view.js draws each face of a pair
- tools/store-editor/js/topics.js
