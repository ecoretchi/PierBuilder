---
title: Pier indicator sliders show CS2-style hover tooltips
author: Eugen
date: 2026-12-28
branch: master
id: l-cf81ef4b
scope: repo
status: active
replaces: l-d4c82d0d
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
- Each pier indicator row is a slider with a hover tooltip: tourism, leisure, wellbeing, coverage, capacity. Tooltip text follows the CS2 park wording, with пирс instead of парк.
- Tourism stays the only adjustable slider. The other knobs show the values derived from the current tourism tier. Recommended numbers in the tooltip are the size-ceiling values.
- Coverage in the tooltip and row is shown in kilometres.

## Tried and ruled out
- Leaving leisure, wellbeing, coverage and capacity as plain readouts: the player pointed at the CS2 slider tooltips, so those rows need the same slider-and-tooltip treatment.

## In the code:
- PierBuilder.mjs stat rows, tips and PierSlider locked
- PierBuilder.css pb-stat and pb-tip
