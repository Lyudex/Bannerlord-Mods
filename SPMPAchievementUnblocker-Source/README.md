# SP & MP Achievement Unblocker

Keeps story mode achievements active with mods, and counts the multiplayer-only achievement stats in story mode battles.
Needs the Harmony mod (Bannerlord.Harmony) and Bannerlord 1.4.8.

## Install (players)
Unzip the `SPMPAchievementUnblocker` folder into `...\Mount & Blade II Bannerlord\Modules\`, enable it in the launcher below Harmony.
Settings are in `SubModule.xml`: `EnableMultiplayerAchievements`, `EnableLogging`, `DryRun` (leave `DryRun` at `false` to write to Steam).

## Build (developers)
You need the .NET SDK and the game installed. Tell the build where the game is, any one of:
1. `dotnet build -c Release -p:GameFolder="X:\path\to\Mount & Blade II Bannerlord"`
2. set the `BANNERLORD_PATH` environment variable once
3. copy `GameFolder.props.example` to `GameFolder.props` and edit the path
4. do nothing if Steam is installed in its default library (found through the registry)

The build writes the mod into `<GameFolder>\Modules\SPMPAchievementUnblocker`.
