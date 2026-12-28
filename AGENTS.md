# PierBuilder

Мод для Cities: Skylines II: свободный деревянный настил с Walking Area, опциональным парком, мебелью и перилами.

Версия сборки: `0.9.2`. Игра: `G:\Games\CS2\Cities Skylines II (2023)\Cities Skylines II`. Мод ставится в `%USERPROFILE%\AppData\LocalLow\Colossal Order\Cities Skylines II\Mods\PierBuilder`.

## Сборка и проверка

- `dotnet build -c Release`
- `dotnet run --project Tests`
- `node Tests/UI.mjs`

Рабочие исходники лежат в корне репозитория. Каталоги `bin/` и `obj/` — сборки, бэкапы и релизы. Их не править как источник истины.

## Карта кода

- `Mod.cs` — загрузка мода и инструмент.
- `Style.cs`, `Pier.cs`, `PierStore.cs` — стиль, контур, реестр пирсов.
- `Drawing.cs`, `Snap.cs`, `SnapControls.cs`, `SiteSnap.cs` — рисование и привязки.
- `Editing.cs`, `Entrance.cs`, `Picking.cs`, `EdgePick.cs` — выбор, правка контура, входы.
- `Deck.cs`, `TimberFrame.cs`, `Structure.cs`, `Furnish.cs` — доски, сваи, сетка, мебель и перила.
- `NativeBenches.cs` — игровые скамейки `GardenBench01/03/04` как `StaticObjectPrefab`.
- `NativeRails.cs`, `RailPath.cs` — сетевые перила `FencePrefab` вдоль края, выбор типа, сохранение и удаление вместе с пирсом.
- `PathAccess.cs`, `WalkingOutline.cs` — Walking Area и сохранение `PierRecord`.
- `ParkCatalog.cs`, `ParkService.cs`, `ParkQuote.cs` — скрытый вход парка, клетка у дороги, смета.
- `PierUI.cs`, `PierBuilder.mjs`, `PierBuilder.css` — панель и карточка.

Скамейки берутся из готовых `StaticObjectPrefab`. Построенные перила — сетевые `FencePrefab`; процедурный `Furnish.Layout` остаётся для предпросмотра и запасного вида, если префаб недоступен.

## Входы

Входы хранятся в `style.entries`. Старые сохранения без списка поднимаются из `entryEdge`, `entryT`, `openEntry` и `through`.

- ЛКМ по краю добавляет новый проход;
- повторный клик по существующему входу убирает только его;
- на одной стороне может быть несколько входов;
- ширина общая для всех проёмов;
- пересекающиеся проёмы подсвечиваются красным;
- для парка дорога проверяется у каждого входа, объект обслуживания остаётся один.

## Перила из префабов

Построенный пирс ставит сетевые ограждения `FencePrefab`, не статические куски `EU_Railing*` и не `*Piece*`. Тип выбирается в меню (`style.railFence`, по умолчанию `FenceCityParkHigh01`). Узлы общие на углах, проёмы входов оставляют разрывы, высота берётся от настила через `Game.Net.Elevation`.

## Trail

Перед поиском по коду используй `trail ask`, `trail grep`, `trail skeleton`, `trail callers`, `trail map`. Карта лежит в `graft/`. Для Cursor подключены `.cursor/mcp.json`, `.cursor/rules/trail.mdc` и хуки. Для Grok — `.grok/config.toml` и `.grok/skills/trail/SKILL.md`.
