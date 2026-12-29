---
title: Accordion headers darken slightly on hover
author: Eugen
date: 2026-12-29
branch: master
id: l-77ff0cbf
scope: repo
status: active
src: agent
touches:
  - UI/PierBuilder.css
  - Tests/UI.mjs
---

## Decided
- The detailed accordion headers «Настил», «Текстура» and «Опоры и подкосы» turn a little darker on hover, to `#1a2530`. The title text stays the same light color.

## Tried and ruled out
- Brightening the title to white on hover: the player asked for a slightly darker tone.

## Watch out
- Cities2 must exit before `PierBuilder.dll` is replaced. The waiting installer copies the panel files after the game closes.

In the code: `.pb-foldhead:hover` in `UI/PierBuilder.css`.
