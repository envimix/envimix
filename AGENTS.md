# Agent guidelines

## Branches

`main` holds the core shared by all Envimix distributions. Distribution-specific code lives on branches derived from it (`turbo` for Envimix Turbo, `nem` for Nadeo Envimix, `nations` for Envimix Nations). See the Branches section in README.md. Put shared changes on `main` and merge `main` into the distribution branches; never merge a distribution branch into `main`.

When shared code needs distribution-specific behavior, `main` defines a hook method with a default body and a comment starting with "Distribution branches", and the distribution branches replace only that body (such as `AddDistributionItems` in ViewGhost, or the solo campaign hooks in `Scripts/MainMenu.cs`).

## Code style

### Method order

Define a method before (above) any method that calls it, so helpers come first and the code that uses them follows.

The exceptions are the constructor, `Main()` and `Loop()`. They can be placed anywhere and may call methods defined further down, including event handlers registered in the constructor (`RaceEvent += ...`, `PluginCustomEvent += ...`, `MouseClick += ...`).

When adding a new method, place it above its first caller. When adding a new call to an existing method that is defined below the caller, move that method up.

## Verification

After code changes, always rebuild the affected .NET project or solution with `dotnet build -t:Rebuild`.
