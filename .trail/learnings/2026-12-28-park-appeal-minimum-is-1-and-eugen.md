---
title: Park appeal minimum is 1 and the maximum grows with pier area
author: Eugen
date: 2026-12-28
branch: master
id: l-647b2f62
scope: repo
status: active
src: agent
touches:
  - Mod.cs
  - NativeRails.cs
  - ParkCatalog.cs
  - ParkQuote.cs
  - ParkService.cs
  - PierBuilder.css
  - PierBuilder.mjs
  - PierUI.cs
  - README.md
  - Style.cs
---

## Decided
- Park appeal has no Auto button. The slider minimum is 1 and the maximum is the size ceiling from deck area: 1 + floor(area/120 m2), capped at 32. Furniture does not raise the ceiling.
- Until the player moves the slider, the quote uses that size ceiling. Each step below it discounts deck and supports by 1.5%.
- Old saves stored 10/20/30/40. Style.Ensure divides those once and sets appealUnits so later values such as 10 stay on the 1-based scale.

## Tried and ruled out
- Keeping Auto as a size-and-furniture preset: the player asked for a fixed minimum of 1 and a maximum that grows only with pier size.
- Leaving the slider at 10-40: the requested minimum is 1, so the menu shows the tier itself while the hidden park prefab still receives tier*10.

## In the code:
- ParkQuote.MaxAppeal and ParkQuote.Calculate
- Style.attraction, Style.appealUnits, Style.Ensure
- ParkCatalog registers PierBuilder_ParkEntrance_v1_1 through v1_32
- PierBuilder.mjs park slider min 1, max from appealMax
