---
title: Pier indicator tooltips name the Placemaker recommended value
author: Eugen
date: 2026-12-28
branch: master
id: l-e8102e06
scope: repo
status: active
replaces: l-cf81ef4b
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
- Each pier indicator row stays a slider with a hover tooltip, and the tooltip now names the Placemaker recommended value for that stat.
- Tourism, leisure, wellbeing, reach and capacity are all adjustable. A white rail mark shows the recommended value.
- Reach is shown in metres below 1000 and in kilometres from 1000.

## Tried and ruled out
- Leaving leisure, wellbeing, reach and capacity locked to the tourism tier: Placemaker lets each park stat move on its own, and the player asked to follow those examples.

## In the code:
- PierBuilder.mjs stat rows, tips and PierSlider mark
- PierBuilder.css pb-stat, pb-tip and pb-rec
