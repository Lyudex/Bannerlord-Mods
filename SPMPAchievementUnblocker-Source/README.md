# SP & MP Achievement Unblocker

Unblocks achievements for both StoryMode & SandboxMode when mods are active, and makes multiplayer-only achievements obtainable in SinglePlayer.

Multiplayer achievement specific conversions:
- `Butcher of Calradia` Counts both your character's kills and the kills from the troops & companions in your party.
- `Jack of All Trades` Each individual battle is evaluated as "a single Skirmish round" for the purposes of obtaining this. Progress resets at the end of each battle.

All other multiplayer achievements should be self-explanatory. "Enemy player" = Any enemy unit.  

## Requirements:
- Harmony mod (Bannerlord.Harmony) to be installed from either NexusMods or SteamWorkshop.
- Bannerlord 1.4.8
- Steam version of Bannerlord

## Install (players)
Unzip `SPMPAchievementUnblocker.zip` into your `...\Mount & Blade II Bannerlord\Modules\` folder. Makes sure the mod is enabled in the launcher below Harmony in the load order.

Settings can be configured in `SubModule.xml`:
- `EnableMultiplayerAchievements` Set to `false` if you want multiplayer achievements to be disabled in SinglePlayer
- `EnableSandbox` Set to `false` if you want to disable achievements in Sandbox mode
- `EnableLogging` Set to `true` if you want to see progress made towards achievements whilst playing. Logs are stored in `C:\Users\*\Documents\SPMPAchievementUnblocker.log`
- `DryRun` Set to `true` if you want to generate logs and not have it affect your Steam achievements (Basically disabling the mod)

## Build (developers)
You'll need both .NET SDK and the Bannerlord installed.

You can set the game location for the build, using any of the below:
1. Rename `GameFolder.props.example` to `GameFolder.props` and edit the path
2. Run the build using `dotnet build -c Release -p:GameFolder="X:\path\to\Mount & Blade II Bannerlord"` (Amend GameFolder path to your install location)
3. Set the `BANNERLORD_PATH` environment variable within `SPMPAchievementUnblocker.csproj`
4. Let it auto discover by using the default Steam library (found through the registry)

The build writes the mod into `<GameFolder>\Modules\SPMPAchievementUnblocker`.


## Disclaimer
This entire mod is 99% written by AI/Claude
