# Envimix

### Warning. This is not a representative code. The goal was just to finish the project in some way so that players can enjoy Envimix Turbo finally. Refer to this just if you want to see how something works.

This repository contains all of the gamemodes, manialinks, and other scripts that make the new envimix gamemodes possible.

The C# code is translated to ManiaScript, which is then for example compiled in the Envimix Turbo title pack. The translation is done using [ManiaScriptSharp](https://github.com/BigBang1112/maniascript-sharp).

## Branches

Each Envimix distribution lives on its own branch, derived from `main`:

- `main` - the core shared by every distribution: the Envimix gamemodes (Time Attack, Team Attack, Solo, ViewGhost), in-game manialinks, map types, editor plugins, libraries, and the packager for the script releases on other title packs.
- `turbo` - Envimix Turbo (`Envimix_Turbo@bigbang1112`): the title pack's main menu with its solo/campaign, local, online, editors and leaderboards screens, the intro and release screens, the in-map Secret manialink, and the Turbo vehicle items.
- `nem` - Nadeo Envimix (`Nadeo_Envimix@bigbang1112`), the successor of [nadeo-envimix](https://github.com/BigBang1112/nadeo-envimix): the vehicle items of that title pack.

Distribution-specific vehicle items are registered in `AddDistributionItems` of the gamemodes that need them, such as ViewGhost.

Make changes that every distribution benefits from on `main`, then merge `main` into the distribution branches. Keep distribution-specific changes on their branch only.
