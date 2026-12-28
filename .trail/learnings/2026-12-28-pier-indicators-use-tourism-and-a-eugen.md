---
title: Pier indicators use tourism and a walking path
author: Eugen
date: 2026-12-28
branch: master
id: l-d4c82d0d
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - Mod.cs
  - NativeRails.cs
  - ParkCatalog.cs
  - ParkQuote.cs
  - ParkService.cs
  - PierBuilder.css
  - PierBuilder.mjs
  - PierUI.cs
  - README.md
---

## Decided
- The park block is titled Показатели пирса. The tourism slider is the only adjustable park stat. Leisure, wellbeing, coverage and capacity are readouts from ParkQuote.
- Turning the pier indicators off greys those rows. The path row stays visible, because the pier needs a walking path rather than a CS2 road-path cost line.
- Park frontage still accepts a free roadside cell, and also a nearby pedestrian path when no roadside cell exists.

## Tried and ruled out
- Copying the CS2 title Показатели парка and the Дорожки cost row: the pier is not a park lot, and its access is the walking path.
- Requiring a roadside cell only: the player said the pier only needs a path.

## In the code:
- PierBuilder.mjs costs panel and selected card
- ParkQuote.leisure, wellbeing, coverage, capacity
- SiteSnap.Frontage and PathFrontage
- ParkService gate warnings
