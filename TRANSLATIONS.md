# Translation system plan

This plan adds UI translations to Envimix. It is shared code, so it belongs on `main` and reaches `turbo` and `nem` through the usual merge.

## Rules

- No label is built dynamically. Every translatable label is in a manialink XML file and has an `id`.
- Each translated manialink applies its translations at the top of its `Main()`.
- The language is `LocalUser.Language`. On the server side it is the same field, read as `player.User.Language`.
- Translations are files in `Media/Translations/[language].json`, requested with `Http.CreateGet`.
- A JSON file is requested and deserialized once per ManiaApp or context (the title menu, the solo playground, the map editor, the game mode), never once per manialink layer.
- The result is a `Text[Text]` that every layer reads at the start of `Main()`.
- Storage uses `Local` declarations (`for LocalUser`) and `Net` declarations (`for UI`) only. Nothing is `persistent`.

## 1. Translation files

```
Envimix/Media/Translations/
    en.json
    cs.json
    de.json
    ...
```

Each file is a flat JSON object of key-value pairs, so it deserializes straight into `Dictionary<string, string>` (`Text[Text]`):

```json
{
    "Notice.LabelNotice": "You will be able to switch the car after the intro ends for everyone.",
    "321Go.Go": "Go!",
    "Dashboard.CheckpointCounter": "Checkpoint $o%1/%2",
    "OnlinePlayMenu.StatusLoadingServers": "Loading servers...",
    "Common.Default": "Default"
}
```

### Key naming

| Kind | Key format | Example |
|---|---|---|
| Static label in the XML | `{Manialink}.{ControlId}` | `Notice.LabelNotice` |
| Text set at runtime from C# | `{Manialink}.{Purpose}` | `OnlinePlayMenu.StatusLoadingServers` |
| Text used by several manialinks | `Common.{Purpose}` | `Common.Go` |
| Text sent by the mode | `Mode.{Purpose}` | `Mode.NoticeCarSwitchAfterIntro` |

`{Manialink}` is the manialink class or file name (`SoloMenu`, `Endscreen`, `321Go`). Keys are stable identifiers: never rename a key just to change its English text.

### Parameters

Strings with values in them use `%1`, `%2`, ... placeholders and are filled with `TextLib.Compose`, which the codebase already uses for `S_VehicleFileFormat`:

```csharp
LabelCheckpointCounter.Value = TextLib.Compose(Translate("Dashboard.CheckpointCounter", "Checkpoint $o%1/%2"), CPCounter.ToString(), checkpointCount.ToString());
```

Keep styling out of translations where possible: put `$t` and similar codes in the label's `textprefix` attribute, not in the text.

### Fallback

- `en.json` is the canonical list of keys. Translators copy it and translate the values.
- English also stays in the XML (`text="..."`) and in the C# fallback argument of `Translate`. A missing file or a missing key leaves the English text in place, so nothing ever shows a raw key or an empty label.
- If `LocalUser.Language` has a region part (`en-US`, `pt_BR`) and the full file does not exist, try the part before the separator. Check the actual values first (see Verification).

### Packaging

- Make sure the Envimix project build copies `Media/Translations/*.json` to the output folder, the way it handles `Media/Skins.json`.
- Add `"Media/Translations"` to `roots` in [Envimix.Packager/Program.cs](Envimix.Packager/Program.cs). The packaged multiplayer modes read the files from whatever title pack the server runs. `IsTextFile` already accepts `.json`.

## 2. Contexts and who loads

Each context that creates layers loads the translations once, before or while it creates them, and stores the result where its layers can read it.

| Context | Script | Layers it holds | Storage |
|---|---|---|---|
| Title menu | [Scripts/MainMenu.cs](Envimix/Scripts/MainMenu.cs) (`CManiaAppTitle`) | MainMenu, SoloMenu, LocalPlayMenu, OnlinePlayMenu, EditorsMenu, Leaderboards, Intro, PreloadThumbnails, Loading | `Local` for `LocalUser` |
| Map editor | [Scripts/MapTypes/TrackMania/EnvimixExplore.cs](Envimix/Scripts/MapTypes/TrackMania/EnvimixExplore.cs) | Explore | `Local` for `LocalUser` |
| Game modes (solo and multiplayer) | [Scripts/Modes/TrackMania/UniverseModeBase.cs](Envimix/Scripts/Modes/TrackMania/UniverseModeBase.cs), inherited by Envimix, EnvimixSolo, EnvimixTimeAttack, EnvimixTeamAttack | every `Manialinks/Universe2` layer, including the ones the solo client ManiaApp creates | `Net` for `UI` |
| Ghost viewer | [Scripts/Modes/TrackMania/ViewGhost.cs](Envimix/Scripts/Modes/TrackMania/ViewGhost.cs) | 321GoViewGhost, MultilapViewGhost, Checkpoint2 | `Net` for `UI` |

Why the in-race layers use `Net` and not the client ManiaApp:

- Multiplayer has no client ManiaApp: `ClientManiaAppUrl` is commented out in Envimix, EnvimixTimeAttack and EnvimixTeamAttack. Players can also join from another title pack, so nothing loaded earlier in the title menu can be relied on.
- The mode already writes per-player data to `UIManager.GetUI(player)` (`Net_PrepareLoading`, `Net_MyRatings`), and layers such as Notice already read `Net` variables `for UI`.
- In solo, EnvimixSolo is also a `UniverseModeBase` mode and its layers can read `UI` too (Notice and Checkpoint3 already do), so each Universe2 manialink has exactly one place to read from, whether it runs in solo or multiplayer.
- `EnvimixSingleplayerClient` and `EnvimixMultiplayerClient` need no change.

Why the menus use `Local for LocalUser`: the codebase already shares non-persistent `for LocalUser` variables between contexts. The title ManiaApp sets `EnvimixTurboUserBanReason` and `EnvimixExplore` reads it. The title ManiaApp sets `mapDefaultCars` and EditorsMenu and LocalPlayMenu read it. A context that finds the dictionary already loaded for the current language skips the request.

## 3. Storage contract

### Local (menus, editor)

ManiaScript names (generated from the C# local variable names):

```
declare Text[Text] EnvimixTranslations for LocalUser;
declare Text EnvimixTranslationsLanguage for LocalUser;
```

Writer, C# side:

```csharp
var envimixTranslations = Local<Dictionary<string, string>>.For(LocalUser);
var envimixTranslationsLanguage = Local<string>.For(LocalUser);
```

### Net (in-race layers)

```
declare netwrite Text[Text] Net_EnvimixTranslations for UIManager.GetUI(Player);   // mode
declare netwrite Text Net_EnvimixTranslationsLanguage for UIManager.GetUI(Player); // mode

declare netread Text[Text] Net_EnvimixTranslations for UI;                         // manialink
declare netread Text Net_EnvimixTranslationsLanguage for UI;                       // manialink
```

`EnvimixTranslationsLanguage` is the readiness marker: a layer knows the dictionary is valid when it is not empty.

## 4. Loading

### Shared helpers

Add `Scripts/Libs/Envimix/Localization.cs`, a static lib in the style of `Loading`, included with `[Include(typeof(Localization))]`. Only the scripts that load the files include it: the title ManiaApp, the map type and the modes. Manialinks cannot use libs, so they never reference it (see section 5).

- `string GetFileName(string language)`: returns `Translations/{language}.json` (lowercased).
- `string GetBaseLanguage(string language)`: returns the part before `-` or `_`, or `""` when there is none.
- `string Translate(Dictionary<string, string> translations, string key, string fallback)`: returns the value if the key exists and is not empty, otherwise the fallback. The title ManiaApp uses it when it builds the loading screen.

`Http` and `Wait` are bound to the context, so the request itself stays in each context's existing `ReadFile`, which every one of them already has.

If `EnvimixExplore` turns out not to support `[Include]` either, inline the two file name helpers there. They are a few lines each.

### ManiaApps and map types (Local)

In `MainMenu.cs` and `EnvimixExplore.cs`, before the first `UILayerCreate()`:

```csharp
private Dictionary<string, string> ReadTranslations(string language)
{
    var translations = new Dictionary<string, string>();
    var json = ReadFile(Localization.GetFileName(language));

    if (json == "" && Localization.GetBaseLanguage(language) != "")
    {
        json = ReadFile(Localization.GetFileName(Localization.GetBaseLanguage(language)));
    }

    if (json != "")
    {
        translations.FromJson(json);
    }

    return translations;
}

private void LoadTranslations()
{
    var envimixTranslations = Local<Dictionary<string, string>>.For(LocalUser);
    var envimixTranslationsLanguage = Local<string>.For(LocalUser);

    if (envimixTranslationsLanguage.Get() == LocalUser.Language)
    {
        return;
    }

    envimixTranslations.Set(ReadTranslations(LocalUser.Language));
    envimixTranslationsLanguage.Set(LocalUser.Language);
}
```

`ReadFile` waits for the request, so the dictionary is ready before any layer starts and every layer can apply it at the top of `Main()`.

`ReadFile` logs a warning for a missing file. For translations that is expected (an untranslated language), so give `ReadTranslations` a variant that does not log, or log once per language.

### Game modes (Net)

In `UniverseModeBase` (and the same in `ViewGhost`, which does not derive from it):

```csharp
public Dictionary<string, Dictionary<string, string>> TranslationsByLanguage;   // file cache, one entry per language
public Dictionary<string, string> TranslationsLanguageSent;                     // login -> language already sent

private Dictionary<string, string> GetTranslations(string language)
{
    if (!TranslationsByLanguage.ContainsKey(language))
    {
        TranslationsByLanguage[language] = ReadTranslations(language); // same body as above, without Local
    }

    return TranslationsByLanguage[language];
}

private void SendTranslations()
{
    foreach (var player in AllPlayers)
    {
        var ui = UIManager.GetUI(player);

        if (ui is null)
        {
            continue;
        }

        var language = player.User.Language;

        if (TranslationsLanguageSent.ContainsKey(player.User.Login) && TranslationsLanguageSent[player.User.Login] == language)
        {
            continue;
        }

        var envimixTranslations = Netwrite<Dictionary<string, string>>.For(ui);
        var envimixTranslationsLanguage = Netwrite<string>.For(ui);
        envimixTranslations.Set(GetTranslations(language));
        envimixTranslationsLanguage.Set(language);

        TranslationsLanguageSent[player.User.Login] = language;
    }
}
```

- Each language file is requested and deserialized once per mode run, no matter how many players use it.
- Each client receives only its own language.
- Call `SendTranslations()` once before the layers are created and then every loop tick, which also covers players and spectators who join later. The check costs one dictionary lookup per player.
- Remove a player's `TranslationsLanguageSent` entry when they leave, so a rejoin gets the data again.

## 5. Manialink pattern

Every translated manialink gets one `ApplyTranslations()` method and calls it first in `Main()`.

Manialinks cannot use libs, so each translated manialink defines its own `Translate` and `SetLabel`, shown below. They are about ten lines and identical everywhere. If manialink libs become possible later, move them into a lib then.

### Menu manialink (Local)

```csharp
public Dictionary<string, string> Translations = new();

[ManialinkControl] public required CMlLabel LabelPlay;
[ManialinkControl] public required CMlLabel LabelEditors;

private string Translate(string key, string fallback)
{
    if (Translations.ContainsKey(key) && Translations[key] != "")
    {
        return Translations[key];
    }

    return fallback;
}

private void SetLabel(CMlLabel label, string key, string fallback)
{
    label.SetText(Translate(key, fallback));
}

private void ApplyTranslations()
{
    var envimixTranslations = Local<Dictionary<string, string>>.For(LocalUser);
    Translations = envimixTranslations.Get();

    SetLabel(LabelPlay, "MainMenu.LabelPlay", "Play");
    SetLabel(LabelEditors, "MainMenu.LabelEditors", "Editors");
}

public void Main()
{
    ApplyTranslations();
    // existing code
}
```

The dictionary is copied once into the `Translations` field. Runtime strings read that field and do not query `LocalUser` again.

### In-race manialink (Net)

```csharp
[Netread(NetFor.UI)] public required Dictionary<string, string> EnvimixTranslations { get; init; }
[Netread(NetFor.UI)] public required string EnvimixTranslationsLanguage { get; init; }

public string AppliedTranslationsLanguage = "";

private void ApplyTranslations()
{
    Translations = EnvimixTranslations;
    AppliedTranslationsLanguage = EnvimixTranslationsLanguage;

    SetLabel(LabelNotice, "Notice.LabelNotice", "You will be able to switch the car after the intro ends for everyone.");
}

public void Main()
{
    ApplyTranslations();
    // existing code
}

public void Loop()
{
    if (EnvimixTranslationsLanguage != AppliedTranslationsLanguage)
    {
        ApplyTranslations();
    }

    // existing code
}
```

`Translations`, `Translate` and `SetLabel` are the same as in the menu pattern.

A `Net` value can arrive a few frames after the layer starts, so the `Loop` check applies it once it lands. Nothing blocks in `Main()`, and the check is one text comparison per frame. This is also why `SetLabel` takes the English fallback explicitly instead of reading the label's current text: a second `ApplyTranslations()` would otherwise fall back to the previous language.

### Labels with repeated ids

Several manialinks use `framemodel` / `frameinstance` (EditorsMenu, Leaderboards, LocalPlayMenu, OnlinePlayMenu, Checkpoint2, Checkpoint3, Endscreen, Envimania, LiveRankingsCar, LiveRankingsCar2), so one id appears many times. Translate those with one key per model label and apply it to every instance in `ApplyTranslations()`, by looping over the parent frame's `Controls` and calling `GetFirstChild(id)` on each, the same way the code already reads the instances.

### Shared method order

Per [AGENTS.md](AGENTS.md): `Translate` and `SetLabel` come before `ApplyTranslations`, which comes before its callers. `Main()` and `Loop()` can sit anywhere.

## 6. Text that does not come from the XML

### Runtime strings in manialink C#

About 60 places assign literal text at runtime, for example:

- `321Go.cs`: `LabelCountdown.Value = "Go!"`
- `Dashboard.cs`: `"Distance: $o?"`, `"No checkpoints"`, `$"Checkpoint $o{CPCounter}/{checkpointCount}"`
- `OnlinePlayMenu.cs`: `"Loading servers..."`, `"No servers found"`, `"ALL"`, `"PUBLIC"`, `"PRIVATE"`
- `LocalPlayMenu.cs`: `"Searching for local servers..."`, `"No local servers found"`
- `EditorsMenu.cs`: `"Edit Replay"`, `"Edit Map"`

Replace each with `Translate(key, englishFallback)`, using `TextLib.Compose` where values are inserted. List them with:

```
rg -n '(\.Value|\.SetText\()\s*=?\s*\(?\$?"[A-Za-z]' Envimix --glob '*.cs'
```

If a translated runtime string is only set on an event and not every frame, `ApplyTranslations()` in a Net manialink must refresh it too, so a late `Net` arrival does not leave it in English.

### Text sent by the mode

The mode currently sends English text through `Net` variables, for example `NoticeMessage` (Notice) and `EnvimaniaStatusMessage` (Envimania). The mode does not know which language to write into a variable shared by everyone, so:

- the mode sends a key (`Mode.NoticeCarSwitchAfterIntro`) and, where needed, its parameters in a second variable, and
- the layer that shows it maps the keys it can receive to `Translate(key, englishFallback)`, so a missing translation still shows English and never the raw key.

### Generated XML

These pieces build XML in code. They are the exception to "no dynamically built labels":

- **Vehicle list** in the Menu (solo, built in `EnvimixSingleplayerClient`) and MultiplayerMenu (built in `Envimix.cs`): the `LabelDefault` label (`"Default"`) is injected into `FrameInnerVehicles` before the layer starts. The Menu or MultiplayerMenu manialink translates it in `ApplyTranslations()` by looping over `FrameInnerVehicles` like any repeated id (key `Common.Default`). The vehicle name labels are car names and stay untranslated.
- **Title loading screen** (`Loading.GetLoadingManialink` in [Scripts/Libs/Envimix/Loading.cs](Envimix/Scripts/Libs/Envimix/Loading.cs)): `"LOADING..."`, `"Heading over to..."`, `"...a mysterious place..."`, `"by ..."` and the tips. The title ManiaApp already holds the dictionary, so pass it to `GetLoadingManialink` and translate while building. Tips become keys such as `Loading.Tip1`, `Loading.Tip2`.
- **Multiplayer loading screen** (`Envimix.cs`): it is created for everyone (`UIAll`), so it cannot carry one language. Its only text is the credit line, which stays untranslated.

## 7. Implementation order

1. **Verify the unknowns** (see below) with a debug log, before writing the system.
2. Add `Media/Translations/en.json` (empty object) and the packaging changes. Rebuild.
3. Add `Scripts/Libs/Envimix/Localization.cs` (for the loader scripts only).
4. Title menu: `LoadTranslations()` in `MainMenu.cs` before the layers are created. Translate MainMenu first, end to end, as the reference implementation.
5. Remaining title menu manialinks: SoloMenu, LocalPlayMenu, OnlinePlayMenu, EditorsMenu, Leaderboards, Intro, then the title loading screen.
6. Modes: `SendTranslations()` in `UniverseModeBase` and `ViewGhost`. Translate Notice first as the Net reference, then the other Universe2 layers.
7. Mode-sent text: switch `NoticeMessage`, `EnvimaniaStatusMessage` and any others to keys.
8. Map editor: `LoadTranslations()` in `EnvimixExplore.cs`, then the Explore manialink.
9. Write `cs.json` (or another language) as the first real translation to test with.
10. Optional: a check in the packager or a small test that every key referenced in code exists in `en.json` and that other language files contain no unknown keys.

After each code step, run `dotnet build -t:Rebuild` on the Envimix project, as [AGENTS.md](AGENTS.md) requires.

## 8. Verification

Check these in game before relying on them:

- **`LocalUser.Language` format.** Log it in the title and in a mode (`player.User.Language`) and confirm it is a short code such as `en` or `cs`, and whether it can have a region part. File names follow this value.
- **`Local for LocalUser` sharing.** The ban reason and `mapDefaultCars` already show that the title ManiaApp and other contexts share it. Confirm that a layer created right after `LoadTranslations()` reads the new value in its first `Main()`.
- **`Net for UI` size.** Measure how long a full dictionary (a few hundred keys) takes to reach a client on a dedicated server, and whether there is a size limit on one `Net` variable. If there is, split by area (`Net_EnvimixTranslationsMenu`, `Net_EnvimixTranslationsRace`).
- **Late joiners and spectators.** Join a running server as a player and as a spectator and confirm both receive their language.
- **Language change.** Changing the game language takes effect in the next context (next menu load or next server join). Live switching inside a running context is not planned.
- **Missing file.** With a language that has no JSON file, every label stays in English and the log has no repeated warnings.
