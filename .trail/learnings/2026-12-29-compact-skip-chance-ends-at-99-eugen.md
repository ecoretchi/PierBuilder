---
title: Compact skip chance ends at 99
author: Eugen
date: 2026-12-29
branch: master
cost: { minutes: 838, tokens: 9136565 }
id: l-73a73eac
scope: repo
status: active
replaces: l-984c194b
src: agent
touches:
  - AGENTS.md
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.mjs
  - src/PierUI.cs
  - src/Style.cs
  - tools/panel-live.mjs
  - src/Furnish.cs
  - UI/PierBuilderKnotGrain.mjs
  - UI/PierBuilder.css
---

Decided: the card of a built pier copies the game's info panel and Placemaker. `Panel` in `UI/PierBuilder.mjs` draws `pb-window pb-info` at 400rem, and `src/PierCard.cs` supplies the live park numbers and the camera. The marker sends the command `focus`, and `PierTool.FocusPier` calls `CameraController.GlideToBounds` with the outline bounds, because a pier has no entity of its own for the game's follow camera to hold on to.

Ruled out: `SelectedInfoUISystem.Focus` on the hidden park entrance, because it follows the entrance at the edge of the deck and a pier without a park has no such building.

Watch out: visitor places come from `LeisureUtils.GetProviderVisitors` and differ from the capacity set by the panel slider, because that slider feeds `ServiceCoverage`. A number the game does not give arrives as -1 and the card shows a dash. `tools/panel-live.html?card=park` and `?card=pier` show the card without the game.
Pier names are kept by the game's own Game.UI.NameSystem, set on the pier's walking area (surfaces[id] in src/PierCard.cs), and not in PierRecord. The game saves those names itself and drops them with the entity, so the mod's save format stays as it was. The catch: applying an edit retires the walking area and builds a new one, so Build in src/Mod.cs reads the name before Retire and sets it again on the new area. Placemaker (GPL-3.0, github.com/jackwrichards/placemaker) has no rename code of its own: nothing in its source touches NameSystem or a title field, so there was nothing to follow there. The title field is the game's EllipsisTextInput taken through cs2/modding getModule, which throws on an unknown export, hence the try and the plain input fallback. OnUpdate in src/Drawing.cs reads Keyboard.current directly, so typing in a field would have removed the pier on Delete; Typing() checks InputManager.hasInputFieldFocus and holds for two more frames because Enter and Esc close the field in the same press.

## Decided
- The compact skip-chance button cycles 5, 15, 25, 50, 75 and 99. The player asked to replace 100 with 99.
- 99 stays 99. Style.FitSkipChance keeps that value, and other values still snap to the nearest 5 percent from 0 to 100. Without that exception, Ensure and the skipChance command rounded 99 up to 100.
- The detailed slider still ends at 100. A full skip still happens only at 100. At 99 the layout keeps the rare seat where the roll is 99.
- The generator wood map draws with fillRect when the game canvas has no createImageData or putImageData. Cohtml threw `ctx.createImageData is not a function` while the pier panel rendered the texture cards, and the panel guard then hid the whole settings UI. Drawing, the pier button and the C# tool kept working.
- A wood-map failure returns an empty picture and leaves the settings panel up.
- In compact view, while the generator settings for one side are open, that side's texture column hides «Применить цвет». The switch stays at the top of the generator window. The player pointed at the deck column and called the second switch extra.
- The other side keeps its column switch. Closing the generator brings the column switch back, so a file texture can still change color without opening generator settings.
- Detailed view still shows the switch both under the texture row and in the generator settings.

## Tried and ruled out
- Leaving the last compact chance at 100: the player asked for 99.
- Letting the old 5 percent snap rewrite 99: the compact button would show 100 again on the next state read.
- Leaving the map on createImageData only: the 16:17 launch disabled the panel as soon as the deck textures rendered.
- Relying on the UI test canvas: that mock supplied createImageData, so the missing game method never failed the test.
- Leaving both compact switches visible while the generator is open: the deck column and the Ясень settings each showed «Применить цвет».
- Removing the compact column switch even when the generator is closed: a file texture does not open those settings.

## Watch out
- From 75 the compact button sends skipChance:99.
- The detailed slider can still set 100.

In the code: UI/PierBuilder.mjs compactSteps.skipChance, src/Style.cs FitSkipChance, src/PierUI.cs skipChance, src/Furnish.cs Layout skip test.
- Cities2 must restart before the copied PierBuilder.mjs is loaded.
- The UI test removes createImageData and checks that the panel and the Сосна card still render.

In the code: UI/PierBuilder.mjs woodMap, Guard.componentDidCatch.
- The UI test opens compact deck generator settings and expects two apply-color switches: the generator and the supports row.

In the code: UI/PierBuilder.mjs textureBlock.
