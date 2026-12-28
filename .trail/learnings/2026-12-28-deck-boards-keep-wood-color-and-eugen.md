---
title: Deck boards keep wood color and gain a grain texture
author: Eugen
date: 2026-12-28
branch: master
id: l-f600afc0
scope: repo
status: active
src: agent
touches:
  - AGENTS.md
  - PierBuilder.csproj
  - README.md
  - Tests/Program.cs
  - Tests/Tests.csproj
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - docs/card.png
  - docs/edit.png
---

## Decided
- Deck boards keep the chosen wood color and also receive a wood grain texture. The grain is a generated albedo and normal map on the HDRP Lit material, multiplied by the existing BaseColor.
- Structure writes UVs along each board, pile and brace, then rebuilds tangents so the grain follows the board direction, including boardTurn.
- The same wood maps go on piles, braces and procedural furniture so the pier is not flat color beside textured boards.

## Tried and ruled out
- Leaving the deck as tinted HDRP Lit with no texture: the player asked for standard wood textures on the boards, not color alone.
- Shipping extracted game textures: the grain is generated at runtime so the mod does not copy Cities: Skylines II assets.

## Watch out
- A mesh without UVs stays a flat color even after the material gets a BaseColorMap.
- Cities2 must exit before the new PierBuilder.dll is copied. The texture needs the matching DLL and a full restart.

In the code:
- src/WoodTexture.cs Apply and generated albedo/normal
- src/Mod.cs Init
- src/Structure.cs BoardUv, SetUVs, RecalculateTangents
