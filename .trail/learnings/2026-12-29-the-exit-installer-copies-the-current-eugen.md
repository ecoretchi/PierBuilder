---
title: The exit installer copies the current build
author: Eugen
date: 2026-12-29
branch: master
id: l-5d8ab4aa
scope: repo
status: active
src: agent
touches:
  - Tests/Program.cs
  - Tests/UI.mjs
  - UI/PierBuilder.css
  - UI/PierBuilder.mjs
  - src/PierUI.cs
  - src/Structure.cs
  - src/Style.cs
  - tools/BuildIcons.mjs
  - tools/InstallAfterExit.ps1
  - tools/panel-live.html
---

## Decided
- tools/InstallAfterExit.ps1 builds Release, stages the current PierBuilder.dll, UI/PierBuilder.mjs, UI/PierBuilder.css and images/pierbuilder, then waits for Cities2 to exit and copies that stage into the mod folder. The player asked the automatic copier to work as intended, because the old script stayed pinned to bin/release-0.9.4 and would put the midnight build back over a newer install.
- While the game is open, the script records the files already in the mod folder. After exit it replaces a file only when that file is still the one recorded at the start, or already matches the stage.
## Tried and ruled out
- Leaving the stage at bin/release-0.9.4: that folder is the midnight package, not the current UI and DLL.
- Refusing any mod file that differs from bin/backup-before-0.9.4: a later manual install then looks like an unexpected change and the copier stops.
## Watch out
- Cities2 must exit before PierBuilder.dll is replaced. Start the script while the game is open; it waits and copies after exit.
- bin/install.log says Waiting for Cities2 to exit while the copier is alive, then Installed and verified.

In the code:
- tools/InstallAfterExit.ps1
- UI/PierBuilder.mjs, UI/PierBuilder.css
- bin/Release/netstandard2.1/PierBuilder.dll
