# Agent guidelines

## Code style

### Method order

Define a method before (above) any method that calls it, so helpers come first and the code that uses them follows.

The exceptions are the constructor, `Main()` and `Loop()`. They can be placed anywhere and may call methods defined further down, including event handlers registered in the constructor (`RaceEvent += ...`, `PluginCustomEvent += ...`, `MouseClick += ...`).

When adding a new method, place it above its first caller. When adding a new call to an existing method that is defined below the caller, move that method up.

## Verification

After code changes, always rebuild the affected .NET project or solution with `dotnet build -t:Rebuild`.
