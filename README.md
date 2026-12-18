# Geotuner Research Reserve

All design and gameplay decisions made by humans. Coded with AI

Geotuners can store up to 200% research data. Once the reserve reaches 100% or less, a duplicant can perform another normal research job while tuning continues. Each completed job consumes the usual material batch and adds one charge, capped at 200%.

Data still drains only during eruptions. Geyser output, temperature, power use, material quantities and the five-Geotuner limit remain unchanged. Continuous tuning still requires power, a laboratory, materials and an available qualified duplicant.

## Build

Install the Windows .NET Framework C# compiler and Oxygen Not Included, then run:

```powershell
.\build_geotuner_mod.ps1 -GameDir 'D:\SteamLibrary\steamapps\common\OxygenNotIncluded'
```

Alternatively, build `src/geotuner_research_reserve.csproj` with .NET Framework 4.8 targeting tools and set `ONI_GAME_DIR` to the game folder. The build references the installed game assemblies and writes only the mod DLL to `mod/`.

## Install

Subscribe on [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3858147821), enable the mod in the game and restart when prompted.

Copy the contents of `mod/` into `Documents/Klei/OxygenNotIncluded/mods/Local/GeotunerResearchReserve/`, enable the mod in the game and restart when prompted. The included DLL was built against game build 766861.

## Behavior

The first research job uses the game's normal path. While broadcasting, the mod offers a second job when at most one charge remains. It uses the existing research workable, skill requirement, laboratory check and material storage. Leaving broadcasting cancels the extra job. The reserve uses the game's saved expiration timer; removing the mod leaves any stored time to drain normally.
