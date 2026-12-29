# Envimix

### Warning. This is not a representative code. The goal was just to finish the project in some way so that players can enjoy Envimix Turbo finally. Refer to this just if you want to see how something works.

This repository contains all of the gamemodes, manialinks, and other scripts that make the new envimix gamemodes possible.

The C# code is translated to ManiaScript, which is then for example compiled in the Envimix Turbo title pack. The translation is done using [ManiaScriptSharp](https://github.com/BigBang1112/maniascript-sharp).

## Branches

Each Envimix distribution lives on its own branch, derived from `main`:

- `main` - the core shared by every distribution
- `turbo` - Envimix Turbo (`Envimix_Turbo@bigbang1112`)
- `nem` - Nadeo Envimix (`Nadeo_Envimix@bigbang1112`)
- `nations` - Envimix Nations (`Envimix_Nations@bigbang1112`)

Make changes that every distribution benefits from on `main`, then merge `main` into the distribution branches. Keep distribution-specific changes on their branch only.
