# The Wolf Among Us Remastered - Ultrawide Fix

> ### [Download from Nexus Mods](https://www.nexusmods.com/thewolfamongus/mods/41?tab=files)
> Please download the mod from Nexus if you can: it supports the work and the author. If you find it useful, please leave an endorsement on the [mod page](https://www.nexusmods.com/thewolfamongus/mods/41), which also helps other players find it.

**Use version 0.1.3.** The game's Patch 1 (16 December 2026) replaced the executable, which removed earlier versions of this fix, and shows black bars at the sides on ultrawide monitors. Version 0.1.3 supports Patch 1 and the launch version. It is player-confirmed at 3440 x 1440 on Patch 1; other modes and a complete playthrough remain unverified. Also check out my other Wolf Among Us Remastered mods here:https://www.nexusmods.com/profile/Squibster99/mods?gameId=4646 

## Download and install

**Recommended: [download from Nexus Mods](https://www.nexusmods.com/thewolfamongus/mods/41?tab=files).** Choose version 0.1.3 or newer. The graphical setup is under Main files and the PowerShell setup is under Optional files.

The same files are also here on GitHub if you can't use Nexus. Choose one setup interface for the same fix:

- **[Graphical setup 0.1.3](https://github.com/Squibster99/wolf-among-us-remastered-ultrawide-fix/releases/tag/v0.1.3)**: download the `.7z` under Assets, extract it, close the game and run `Ultrawide Setup.exe`.
- **[PowerShell setup 0.1.3](https://github.com/Squibster99/wolf-among-us-remastered-ultrawide-fix/releases/tag/v0.1.3-powershell)**: extract the complete folder and run `Ultrawide Setup.ps1` in **Windows PowerShell 5.1** (`powershell.exe`, not PowerShell 7). Read its instructions for protected-folder permissions and script-policy troubleshooting.

Choose the game folder and your resolution, then Install / update. Afterwards select that resolution in the game's graphics settings. Use the `.7z` player package, rather than GitHub's automatic Source code downloads. Both editions include a README and checksum. The PowerShell edition includes readable C# helpers compiled locally and bundles no EXE or DLL.

## Updating or undoing

Close the game, run the new setup and choose the same folder/resolution, then Install / update. A recognised existing setup can be updated directly, including one that stopped working when the game was updated. If you already used Undo, install normally. No new game is required.

Keep `UltrawideFix.install.xml` and the dated backup folders beside the game executable. Do not manually replace addon files: their hashes are recorded for guarded updates/removal. Undo returns to the state before the first installation recorded in the receipt, which can include an older ultrawide addon. If the game was updated after installation, Undo removes the addon and leaves the updated game in its normal state. Saves and current preferences are preserved.

## Features and limits

Removes the supported executable's forced 16:9 rendering restriction and adds ultrawide presets plus a custom mode to its graphics menu.

- **3440 x 1440:** player-confirmed on Patch 1 and on the launch version.
- **2560 x 1080 and 3840 x 1600:** offered for testing; not confirmed in-game.
- **5120 x 1440:** experimental 32:9 option.
- **Custom dimensions:** choose a mode your display supports; input limits do not guarantee compatibility.

Menus retain their original centred layout, and wider views can expose scenery or transition edges outside the intended framing. All episodes, cinematics, dialogue and QTE layouts have not been exhaustively tested. Other mods replacing `Menu_settings.lua` can conflict. These remain community test releases.

Setup checks the complete hash of the executable and refuses any version it does not know. Supported original SHA-256 hashes:

- Patch 1 (PCS.18.3.7896): `be0985cb0f93cc576b95a5a221761025354540179595ce809f463fae02d17d5f`
- Launch version (PCS.18.3.7585): `e8cedcf34066760e480689d44964dc5596f5585c77a19a2627786a8163a65616`

Full instructions: [graphical README](docs/README.txt), [PowerShell README](powershell/README.txt).

## What changed in 0.1.3

- Added support for Patch 1. The one-byte correction is the same; the code it changes moved within the updated executable.
- Rebuilt the resolution menu script from the Patch 1 original, so the new Italian language option is kept. Each game version gets its own copy.
- Installing over an older setup works after a game update. Undo also works then, and on game versions the setup does not recognise.

Version 0.1.2 corrected the menu script's resource identifier and an encryption check that could stop saves loading.

## Source and build

- `source/Core.cs`: guarded patch, generator, installation and undo.
- `source/Setup.cs`: graphical interface.
- `source/FormatChecks.cs`: final archive regression checks.
- `source/Menu_settings.*.lua` and `assets/Menu_settings.*.template.luac`: readable menu source and compatible stripped template for each game version.
- `powershell/`: complete PowerShell source/package, including C# helpers.
- `Build.ps1`: portable graphical build script; [build details](docs/BUILD.md).
- `tests/validation.json`: validation scope and limits.

See [third-party notices](THIRD-PARTY-NOTICES.txt) for provenance. No blanket licence is asserted over upstream or game-derived material. The game executable and private test fixtures are not distributed.
