# XP Left

A mod for Melvor Idle 2 that shows how much XP is left next to the time left in the skill footer, for example "**12,345 XP** · **6m 53s** left to Level 61". The XP is counted to the level picked with the footer's arrows, so changing that level changes the XP shown.

![XP Left in the skill footer: 5,613 XP to the next level, and 12,963,297 XP to a goal of 99](docs/nexus-main.png)

Requires [Melvor Mod Loader](https://github.com/falorfrozen-cmd/MelvorModLoader) 0.1.3 or newer.

## Install

1. Install Melvor Mod Loader.
2. Download `XpLeft-<version>.zip` from [Releases](https://github.com/Pdiddy973/MelvorXPLeft/releases) or [Nexus Mods](https://www.nexusmods.com/melvoridle2/mods/76).
3. Extract it into the game folder (Steam > right-click Melvor Idle 2 > Manage > Browse local files). The mod ends up in `mods\XpLeft\XpLeft.dll`.

To uninstall, delete `mods\XpLeft`.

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
<summary>Making a release</summary>

1. Set `<Version>` in `XpLeft.csproj` and add the changes to `CHANGELOG.md`.
2. Publish a GitHub release with the tag `v<version>`, for example `v1.0.0`. Leave the title and description empty: the title becomes the tag, and the description is filled with the `CHANGELOG.md` lines for that version.

The Build workflow then builds the mod and attaches `XpLeft-<version>.zip` to the release. It stops with an error if the tag and `<Version>` don't match.

It also uploads the zip to Nexus Mods as a new version of the main file, archives the previous version, sets the mod's version and adds the `CHANGELOG.md` lines for that version. That part needs a one-time setup in the repository's Settings > Secrets and variables > Actions:

- Secret `NEXUSMODS_API_KEY`: a key from [Nexus Mods API keys](https://www.nexusmods.com/settings/api-keys).
- Variable `NEXUS_MOD_ID`: the Mod ID shown under "Advanced" in the mod page's Files tab. It is a long number, not the short one in the page's address.
- Variable `NEXUS_FILE_ID`: the main file's ID, shown under "Advanced" in the mod page's Files tab.

Without `NEXUS_FILE_ID` the Nexus upload is skipped.

</details>

<details>
<summary>After a game update</summary>

The mod reads a few private parts of the game's skill footer. If a game update renames them, the mod writes one line to `MelvorModLoader.log` and does nothing, so the game keeps working. Open an issue if that happens.

</details>

## Made with Claude

This mod was written with the help of Claude, Anthropic's AI assistant, and tested in game by Pdiddy973.

## License

MIT. Not affiliated with Games by Malcs or Jagex; includes none of the game's files.
