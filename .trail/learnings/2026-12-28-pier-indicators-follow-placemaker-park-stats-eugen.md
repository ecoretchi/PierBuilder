---
title: Pier indicators follow Placemaker park stats
author: Eugen
date: 2026-12-28
branch: master
id: l-5f9fa9fe
scope: repo
status: active
replaces: l-647b2f62
src: agent
touches:
  - AGENTS.md
  - Mod.cs
  - NativeRails.cs
  - ParkCatalog.cs
  - ParkQuote.cs
  - ParkService.cs
  - PathAccess.cs
  - PierBuilder.css
  - PierBuilder.mjs
  - PierUI.cs
---

## Decided
- Pier park indicators use the same model as Placemaker park stats: suggested tourism, leisure, wellbeing, reach and capacity come from deck area and seating, and each slider can be moved on its own. Recommended values sit on the rail, and the tooltip names the recommended number.
- Tourism minimum stays 1. The suggested value and the vanilla band grow with pier area. Furniture can raise the suggestion through seating, and the area band stays the ceiling reference.
- A chosen slider value of 0 means keep the suggestion. Old 10/20/30/40 saves still divide once, then the later 1-based tiers multiply by 10 so the hidden park keeps the old game attractiveness.
- Without a path only tourism stays adjustable. The hidden gate prefab is keyed by the applied stats, and old v1 tier prefabs stay registered for existing saves.

## Tried and ruled out
- Keeping the invented tier formulas and locking leisure, wellbeing, reach and capacity: the player said the screenshots came from Placemaker, where every stat has its own slider and a recommended mark.
- Copying Placemaker source into PierBuilder: Placemaker is GPL-3.0, so the estimator and panel were reimplemented from the public park-stats description.

## In the code:
- ParkQuote.Calculate, ParkQuote.Band, ParkQuote.GateId
- Style.attraction, leisure, coverage, capacity, wellbeing, parkScale
- ParkCatalog registers PierBuilder_ParkEntrance_v1_* and v2 stat keys
- PierBuilder.mjs stat rows, recommended marks and tooltips
