---
name: cs2-modding-ui
description: 'The Cities: Skylines II mod UI discipline: the C#-to-JavaScript binding layer and the game''s React frontend. Use when a mod needs a panel, button or overlay in the game''s UI, when exposing C# state to the frontend or invoking C# from it, when injecting into the game''s own component tree, when a UI mod''s bundle does not load or its styles do not apply, or when checking what the game''s frontend already provides.'
---

# Modding the Cities: Skylines II UI

The game's interface is a web page: React components rendered by Coherent Gameface, shipped on disk as one JavaScript bundle beside one stylesheet.
A UI mod is a second ES module the page loads and hands the module registry, through which it overrides, extends or appends to the game's own components.
Its C# half publishes state and receives calls over the binding layer, where every binding is a `group.name` path.

Work by the `cs2-modding` skill's working loop: find how the game's own UI does the thing, in the bundle, before writing.
A trap you meet here that this skill misses goes through that skill's trap reports.

## Which source answers what

- The installed bundle, `Cities2_Data/Content/Game/UI/index.js` with `index.css` beside it, answers for the whole frontend: the module registry and its paths, the component tree, the formatters, the wire format a binding arrives in.
  It ships minified to one line, so read the reformatted copy the setup record names; where `UI bundle copy` is absent or `(none)`, route the user to `cs2-modding-setup`.
- The decompile answers only for the C# half: the binding types in `Colossal.UI.Binding`, and the `Game.UI.*` systems that register the game's own bindings.
  A C# grep that finds nothing about a module, an export or a class name settles nothing.
- The official UI scaffold under the install's `.ModdingToolchain` answers for the modules a UI mod may import and for the game's TypeScript declarations.

The sibling `coherent-gameface` plugin tells whether a CSS or JS feature exists in the game's Cohtml version, and drives the live UI over the debugging port `cs2-modding-setup`'s launch options open.
It is optional; everything here works without it.

## Traps

- A throw in a mod's registrar skips every registrar after it, other mods' included, and after a UI reload leaves the whole UI unrendered: wrap the registrar's body in `try`/`catch`. [symbol: none]
- `getModule` throws on an export it cannot resolve, and a throw at a module's top level drops that mod's whole UI with nothing logged: call it inside a `try`. [symbol: none]
- A value the scaffold's `cs2/*` typings declare with a single `export` compiles and is `undefined` at runtime: import only the values they declare `export export` or name in an `export { … }` list, by its alias there and through the namespace wrapping the list. [symbol: none]
- A C# answer to a frontend request comes back on the promise of `call`, from a `CallBinding` with a result type, rather than through a trigger and a separate value binding. [symbol: Colossal.UI.Binding.CallBinding]
- A `CallBinding` result skips the binding writers, so an `Entity` arrives as `{Index, Version}`: return a primitive, or a type whose public members are named as the frontend reads them. [symbol: Colossal.UI.Binding.RawCallBindingBase]
- A `GetterValueBinding` added with `AddBinding` keeps its first value until you call its `Update()`: add it with `AddUpdateBinding`, and call `base.OnUpdate()` in any `UISystemBase.OnUpdate` override. [symbol: Game.UI.UISystemBase]
- Every UI mod's images share the one `coui://ui-mods/` host, so another mod's image at the same path can show in place of yours: give image files names unique to the mod. [symbol: Colossal.UI.DefaultResourceHandler] [symbol: Game.Modding.ModManager]
- A literal `font-size` ignores the player's text-scale setting: use the game's `--fontSize*` tokens, or `calc(<n>rem * var(--fontScale))`. [symbol: none]
- Cohtml drops `display:grid` and `grid-template-*`. `Logs/UI.log` writes `Unable to parse declaration: display - grid`. A browser preview still lays the grid out, so the live panel can look right while the game stacks the cells in one column. Lay columns out with flex and a fixed cell width, and keep `display:grid` out of the mod stylesheet.

## What the game's UI does not support

The live panel runs in a browser, so all of this looks right there and breaks in the game.
After any CSS change, start the game and read `Logs/UI.log` for `Unsupported CSS property`, `Unsupported CSS pseudo class selector`, `Unable to parse declaration` and `is not supported`.
The log does not name the stylesheet, and other mods write there too: match each line against `UI/PierBuilder.css`.

Rejected in `UI.log` (Cohtml 2.2.12.3):

| Does not work | Use instead |
|---|---|
| `display:grid`, `grid-template-*` | flex with a fixed cell width |
| `:not(...)`, `:last-of-type` | a class of its own, set from JS |
| `object-fit` | an image of the right proportions, or a box with `overflow:hidden` |
| `linear-gradient` with two stops in one entry, `#666 0 2rem` | one position per color: `#666 0, #666 2rem` |
| `width:max-content`, `max-width:none`, `max-height:none` | an explicit size, or leave the property out |
| `inset` | `left`, `top`, `right`, `bottom` |
| `outline`, `border-style:dashed` | a solid `border` or `box-shadow` |
| `align-items:baseline` | `center` or `flex-end` |
| `color:inherit`, `font-size:inherit` | the value itself |
| `var(...)` in a shorthand such as `margin` or `border-color` | the long properties: `margin-left`, `border-left-color` |
| `font-variant-numeric`, `text-rendering`, `will-change`, `word-wrap`, `resize`, `direction` | do not rely on them |

Broken with nothing in the log about the layout or the missing part:

- `margin-left:auto` in a row with `flex-wrap:wrap` did not push the last button to the right edge; the texture turn button stood right after the textures. Put the wrapping items in a group with `flex:1 1 0; min-width:0` and the button after it in a `nowrap` row with `flex:0 0 auto`. The cause is inferred from the difference with the browser, and the fix is not yet confirmed in the game.
- `overflow-y:auto` scrolls but draws no scrollbar: draw your own.
- A canvas may lack `createImageData`, `putImageData` and `toDataURL`, and the throw hides the whole panel: check for each before the call and keep a fallback.

Listed as missing or limited in Coherent's own docs. They describe the current Gameface 4.0, not the game's 2.2.12.3, so what they allow may still be absent here; none of this was tried in the game:

- Layout: every element is `display:flex` with `box-sizing:border-box`. `block` and `inline` are imitated with flex and not recommended. `flex-basis:content` is missing, `position` takes only `relative`, `absolute` and `fixed`, and `vertical-align` does not work in ordinary layout. Percentages on an absolute element count from its direct parent, not from the nearest positioned one.
- `calc()` cannot mix `%` with other units and does not work inside `@keyframes`. `min()`, `max()`, `clamp()`, `round()` and `color-mix()` came in 3.2.1.
- `text-overflow` takes only `clip` and `ellipsis`, and not on inputs. `white-space` takes `normal`, `nowrap`, `pre` and `pre-wrap`. `font-size` takes px, em, rem, vw and vh. `border-style` takes `solid`, `none` and `hidden`.
- `background-position` has no offsets, `background-repeat` no `space`, `filter` no SVG `url()`.
- Selectors not marked as supported: `:has`, `:is`, `:where`, `:focus-within`, `:focus-visible`, `:nth-of-type`, `:first-of-type`, `:nth-last-child`, `:empty`, `:checked`, `:disabled`. Set a class from JS. `:first-child`, `:last-child` and `:nth-child(n)` work, and the game's own stylesheet uses them.
- HTML: `input` is only text, password and button; build checkboxes, sliders and lists from `div` and `button`. No support is stated for `select`, `table`, `details`, `dialog` and `iframe`. `video` has no controls.
- Inline SVG has no `foreignObject`, `pattern`, `marker` or SMIL animation, and `text` is basic only.
- Canvas is 2D only. Missing: `getImageData`, `putImageData`, `createImageData`, `toDataURL`, `toBlob`, `clip`, `setLineDash`, shadows, `filter`, `roundRect`, radial and conic gradients, `isPointInPath`, `resetTransform`. `globalCompositeOperation` is only `source-over`, and strokes of rectangles and text take no gradient.
- JS: `IntersectionObserver` and `HTMLElement.click()` came in 4.0.1. `ResizeObserver` answers up to two frames late. `event.target` and `event.currentTarget` become null after the handler returns, so save them first. Styles and sizes read from JS are those of the previous frame: read them in `requestAnimationFrame`. `mouseenter` and `mouseleave` fire only on a mouse move or scroll, not when an element appears under a still cursor.

Sources: [differences to browsers](https://docs.coherent-labs.com/cpp-gameface/what_is_gfp/htmlfeaturesupport/), and the [CSS](https://docs.coherent-labs.com/cpp-gameface/content_development/supported_features_tables/cssproperties/), [selector](https://docs.coherent-labs.com/cpp-gameface/content_development/supported_features_tables/cssselectors/), [HTML](https://docs.coherent-labs.com/cpp-gameface/content_development/supported_features_tables/htmlelements/) and [canvas](https://docs.coherent-labs.com/cpp-gameface/content_development/supported_features_tables/canvassupport/) tables. A feature the game's own `index.css` or `index.js` uses is a good sign, though its stylesheet also holds a few lines the log rejects.

## Building and iterating

[The UI build and the dev loop](references/ui-build-and-devloop.md) covers what the build produces and where it lands, the externals that keep the game's modules out of the bundle, refreshing type declarations after a game update, and iterating against a running game.
Creating the UI project and hooking its build into the mod's `dotnet build` is `cs2-mod-project`'s.

## This repo

The panel of PierBuilder is written in `UI/panel/*.mjs` with the entry `UI/PierBuilder.mjs`. The game registers every `.mjs` of a mod folder as a module, so `node tools/BuildPanel.mjs` joins them into one `bin/ui/PierBuilder.mjs`, and that file ships with `PierBuilderKnotGrain.mjs` and `PierBuilder.css` from the same folder. Never copy `UI/` into the game. The official webpack build that writes into the Mods folder is not this project's install. Copy those files only after Cities2 exits. The live panel check is `tools/panel-live.html`. The game UI drops `display:grid`, so panel columns use flex.
