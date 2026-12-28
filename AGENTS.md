# PierBuilder

Мод для Cities: Skylines II: свободный деревянный настил с Walking Area, опциональным парком, мебелью и перилами.

Версия сборки: `0.9.2`. Игра: `G:\Games\CS2\Cities Skylines II (2023)\Cities Skylines II`. Мод ставится в `%USERPROFILE%\AppData\LocalLow\Colossal Order\Cities Skylines II\Mods\PierBuilder`.

## Сборка и проверка

- `dotnet build -c Release`
- `dotnet run --project Tests`
- `node Tests/UI.mjs`

Рабочие исходники: C# в `src/`, панель в `UI/`, значки в `images/`, скрипты в `tools/`, снимки в `docs/`. Каталоги `bin/` и `obj/` — сборки, бэкапы и релизы. Их не править как источник истины. В игру по-прежнему кладутся `PierBuilder.dll`, `PierBuilder.mjs`, `PierBuilder.css` и `images/pierbuilder`.

## Карта кода

- `src/Mod.cs` — загрузка мода и инструмент.
- `src/Style.cs`, `src/Pier.cs`, `src/PierStore.cs` — стиль, контур, реестр пирсов.
- `src/Drawing.cs`, `src/Snap.cs`, `src/SnapControls.cs`, `src/SiteSnap.cs` — рисование и привязки. Отдельная кнопка «Направляющие 45°» цепляет точку к диагоналям от соседних углов. Пока рисуется дорожка, синий полупрозрачный след показывает полосу будущего пирса вместе с отрезком до курсора.
- `src/Editing.cs`, `src/Entrance.cs`, `src/Picking.cs`, `src/EdgePick.cs` — выбор, правка контура, входы.
- `src/Deck.cs`, `src/TimberFrame.cs`, `src/Structure.cs`, `src/Furnish.cs` — доски, сваи, сетка, мебель и перила. Кнопка у «Настил» включает `style.boardTurn` и разворачивает доски на 90°.
- `src/NativeBenches.cs` — игровые скамейки `GardenBench01/03/04` как `StaticObjectPrefab`.
- `src/NativeRails.cs`, `src/RailPath.cs` — сетевые перила `FencePrefab` вдоль края, выбор типа, предпросмотр до применения, сохранение и удаление вместе с пирсом. Клоны `PierBuilder_*` регистрирует `PierFenceCatalog` в `PrefabUpdate` до `PrefabInitializeSystem`.
- `src/PathAccess.cs`, `src/WalkingOutline.cs` — Walking Area и сохранение `PierRecord`.
- `src/ParkCatalog.cs`, `src/ParkService.cs`, `src/ParkQuote.cs` — скрытый вход парка, тропинка или клетка у дороги, смета. Показатели пирса берут рекомендуемые туризм, отдых, благополучие, охват и вместимость от площади; каждый ползунок можно сдвинуть.
- `src/PierUI.cs`, `UI/PierBuilder.mjs`, `UI/PierBuilder.css` — панель и карточка.

Скамейки берутся из готовых `StaticObjectPrefab`. Тип перил выбирается тремя кнопками-значками: `custom` — стойки с двумя перекладинами, `customBaluster` — стойки с вертикальными балясинами, третья открывает сетевые `FencePrefab`. Оба кастомных варианта рисует `Furnish.Layout`. Процедурный вид остаётся запасным, если префаб недоступен.

## Входы

Входы хранятся в `style.entries`. Старые сохранения без списка поднимаются из `entryEdge`, `entryT`, `openEntry` и `through`.

- ЛКМ по краю добавляет новый проход;
- повторный клик по существующему входу убирает только его;
- на одной стороне может быть несколько входов;
- ширина общая для всех проёмов;
- пересекающиеся проёмы подсвечиваются красным;
- для парка тропинка или дорога проверяется у каждого входа, объект обслуживания остаётся один.

## Перила из префабов

Тип перил выбирается тремя кнопками-значками: кастомные деревянные перила (`custom`), кастомные балясины (`customBaluster`) и выбор сетевого ограждения `FencePrefab`, не статические куски `EU_Railing*` и не `*Piece*`. По умолчанию стоит `FenceCityParkHigh01`, выбранный тип сразу виден на контуре до «Построить» или «Применить». Список префабов открывается плавающим окном с крестиком, фильтруется по названию, длинный список прокручивается своим ползунком. Для пирса используются копии префабов `PierBuilder_*` без `FlattenTerrain` и `ClipTerrain`, чтобы перила не поднимали рельеф. Клоны создаёт `PierFenceCatalog` в `PrefabUpdate` до `PrefabInitializeSystem`: `PrefabSystem` запускает эту фазу в начале кадра, а `CleanUpSystem` в конце снимает `Created`. Узлы общие на углах, проёмы входов оставляют разрывы, высота берётся от настила через `Game.Net.Elevation`. Если у сетевого префаба есть цветовой канал (`NetCustomColorData` или внешний канал `ColorProperties`), панель показывает «Цвет перил». Выбранный цвет пишется в `NetCustomColorVariation` на узлах и рёбрах; «Как в игре» оставляет исходный цвет префаба.

## Trail

Перед поиском по коду используй `trail ask`, `trail grep`, `trail skeleton`, `trail callers`, `trail map`. Карта лежит в `graft/`. Для Cursor подключены `.cursor/mcp.json`, `.cursor/rules/trail.mdc` и хуки. Для Grok — `.grok/config.toml` и `.grok/skills/trail/SKILL.md`.
