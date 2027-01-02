# Publishing PierBuilder to Paradox Mods

The publishing script uses the official CSII ModPublisher directly, without changing the existing .NET project or the local installation script. No credentials are stored in the repository.

## Prepare and check the package

From the repository root in PowerShell:

```powershell
.\tools\Publish.ps1
```

This runs the Release build and the C# tests, puts the panel together from `UI/panel/` into `bin/ui/` (`tools/BuildPanel.mjs`), runs the UI tests on that built panel, then creates a fresh directory under `bin/paradox/` with the game files in `content/` and the listing metadata and images in `Properties/`. It does not upload anything or modify the installed mod.

The listing template is `Properties/PublishConfiguration.xml`. The script takes the mod version from `PierBuilder.csproj`, the cover from `images/PierBuilder-logo-version.png` and the screenshots from `docs/store/`. The cover shows the version, so the script draws it anew each time; by hand: `node tools/store-editor/cover.mjs`. Its background and light are in `docs/store/logo.json` and its layers in `docs/store/cover.json`, both changed in the editor of the pictures, on the canvas “Обложка”.

A picture can carry logos too, each with its own colours and with or without the version. After the version or such a logo has changed, build the pictures again in the editor: the script stops while one of them shows an old logo. What was built is noted in `docs/store/logo-cards.json`.

Every `.jpg` directly in `docs/store/` becomes a screenshot, sorted by file name, so number them: `01-presets.jpg`, `02-loungers.jpg`. Each must be 2 MB or smaller. The game shots they are made from stay in `docs/store/originals/`. A picture that is not ready yet stays in `docs/store/hold/`. Subfolders and other files, such as PNG and `cards.json`, are not published. The cards can be arranged in the editor: `node tools/store-editor/server.mjs`, then open `http://127.0.0.1:8770/`. The editor code is under the MIT license in `LICENSE`; the note is in `tools/store-editor/README.md`. An upload replaces the whole set on the listing: pictures that are no longer in the folder disappear, whatever their names. With no JPG in the folder the screenshots of the listing stay as they are. Do not list screenshots in `PublishConfiguration.xml`, the script fills them in. Set the recommended game version in the template or override it with `-GameVersion`.

## First upload

1. Open the game and install the Modding Toolchain through Options → Modding if it is missing. The script also looks for the publisher bundled in the game installation and accepts `-PublisherPath` if necessary.
2. Check the prepared package and listing. Back up the city and close the game before uploading.
3. Run:

   ```powershell
   .\tools\Publish.ps1 -Publish
   ```

4. The publisher uses the Paradox login saved by the game. “You were not logged in before” means there is none: start the game, sign in to Paradox in its main menu, close the game and send again. The window of Paradox Mods in the editor shows whether there is a login and has a button that starts the game. Do not put account credentials in the script, project, or command line.
5. Copy the assigned numeric mod ID into `<ModId Value="" />` in the repository's `Properties/PublishConfiguration.xml`. Keep that ID for all future releases.
6. Open [Paradox Mods](https://mods.paradoxplaza.com/), review the listing and change visibility from Hidden to Public when ready. Skyve will discover the public listing through its Paradox Mods integration; there is no separate Skyve upload.

## Subsequent releases

Bump the project version, verify the ModId, then run:

```powershell
.\tools\Publish.ps1 -Publish
```

The script selects `NewVersion` when the stored ModId is nonempty, and `Publish` otherwise. If an upload fails, check whether Paradox has already created the listing before attempting a second first upload.

## Only the page

New pictures or a new description do not need a new version:

```powershell
.\tools\Publish.ps1 -PageOnly            # prepares and checks
.\tools\Publish.ps1 -PageOnly -Publish   # sends
```

This uses `Update` of ModPublisher: the thumbnail, all the screenshots, the description, tags and links are replaced, the files of the mod are not sent. The version and the changelog are sent too, so they are repeated from `docs/store/published.json`, which every release writes. The script stops when the project already has another version than the last release. 

## From the editor

The button with the cloud in the editor of the pictures does both: “Только страница” is `-PageOnly`, “Новая версия мода” is a full release with the build and the tests, takes the changelog from `docs/store/whats-new.md` and asks for the game version. The right half shows the page as it will look, its text, and what differs from the last sending, which is kept in `docs/store/published-page.json`. Checking sends nothing; sending opens only after a check and stops if anything has changed since. A release needs a version in `PierBuilder.csproj` newer than the one in `docs/store/published.json`. While the mod has no ModId the same choice makes the first upload; write the number from the log into the template afterwards.

When testing a subscribed release, disable or move aside the local development copy of PierBuilder first to avoid loading it instead of the downloaded version. Normal local builds and installs do not upload to Paradox Mods.

The panel pictures `06` to `09` are taken from the live panel in English: `node tools/ReadmeShots.mjs en`. Run it again after the panel changes.
