# XP Left

![XP Left in the skill footer: 5,613 XP to the next level, and 12,963,297 XP to a goal of 99](docs/nexus-main.png)

Shows how much XP is left next to the time left in the skill footer of Melvor Idle 2, for example "12,345 XP · 6m 53s left to Level 61".

## Features

- Counts to the level you pick with the footer's arrows. Pick another level and the XP changes with it.
- Updates together with the game's own time.
- Uses the game's own font and colours.
- The bar stays in place as the numbers change.

## Notes

- There is nothing to set up.
- When the footer tracks more than one skill, the game hides the time to level, and the XP goes with it.

## Install

1. Install [Melvor Mod Loader](https://github.com/falorfrozen-cmd/MelvorModLoader) 0.1.3 or newer.
2. Download `XpLeft-<version>.zip` from [Releases](https://github.com/Pdiddy973/MelvorXPLeft/releases) or [Nexus Mods](https://www.nexusmods.com/melvoridle2/mods/76).
3. Extract it into the game folder (Steam > right-click Melvor Idle 2 > Manage > Browse local files). The mod ends up in `mods\XpLeft\XpLeft.dll`.
4. Start the game.

To uninstall, delete `mods\XpLeft`.

## Links

- [Nexus Mods](https://www.nexusmods.com/melvoridle2/mods/76)
- [Releases](https://github.com/Pdiddy973/MelvorXPLeft/releases)
- [Report a problem](https://github.com/Pdiddy973/MelvorXPLeft/issues)

## Changelog

See [CHANGELOG.md](CHANGELOG.md).

## More

<details>
<summary>How it works</summary>

The XP left is the XP needed for the level picked with the footer's arrows minus the XP you have now, updated every frame together with the game's own time. It uses the game's font and colours.

The time and bar area gets one fixed width that fits the longest XP text, so the bar does not move as the numbers change. When the footer tracks more than one skill, the game hides the time to level, and the XP goes with it.

</details>

<details>
<summary>Translations</summary>

The mod's own texts can be shown in other languages; item and skill names always come from the game. A language is a file in `lang/` next to the mod, named by its code (`de.json`, `pt-BR.json`). The mod uses the game's language when it has a file for it, and English otherwise. To pick another language, put its code in a file `language.txt` next to the mod, for example `mods\XpLeft\language.txt` holding `de`.

To add or fix a language, copy [`lang/en.json`](lang/en.json) and translate the text on the right of each line, keeping `{0}`, `{1}` and the like. A line you leave out shows in English. Then [open a translation issue](https://github.com/Pdiddy973/MelvorXPLeft/issues/new?template=translation.yml) with the file, or a pull request that adds it to `lang/`.

For developers: every text shown in the game goes through `Lang.T("...")`. After adding or changing one, run `python3 .github/check-lang.py --update` to rewrite `lang/en.json`. The Build workflow runs the same check without `--update` and fails when a file is out of date or a translation is broken.

</details>

<details>
<summary>Build from source</summary>

Needs the game, Melvor Mod Loader and the .NET 10 SDK.

```powershell
dotnet build -c Release
```

The DLL goes straight to `<game>\mods\XpLeft\`. If the game is in another Steam library, add `-p:GameDir="D:\SteamLibrary\steamapps\common\Melvor Idle 2"`. Close the game first, because it locks the DLL.

To make a release zip in `dist\`:

```powershell
powershell -File package.ps1
```

Without the game installed (Linux, macOS or GitHub Actions), build against the stand-in assemblies in `refs/`. They hold only the names the mod uses, with no game code, and give the same DLL:

```bash
bash refs/build-refs.sh
dotnet build -c Release -p:GameDir="$PWD/refs/game" -p:OutputPath="$PWD/build/"
```

</details>

<details>
<summary>After a game update</summary>

The mod reads a few private parts of the game's skill footer. If a game update renames them, the mod writes one line to `MelvorModLoader.log` and does nothing, so the game keeps working. Open an issue if that happens.

</details>

## Credits

Made with the help of Claude, Anthropic's AI assistant. Built on Melvor Mod Loader by falorfrozen.

## License

MIT. Not affiliated with Games by Malcs or Jagex; includes none of the game's files.
