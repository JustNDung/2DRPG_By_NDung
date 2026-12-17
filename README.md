# Ashfall — The Thirteenth Bell

A 2D action RPG by NDung. **Story chapters** follows Red Hood and the warrior through five chapters, ten stages with three rooms each and a final choice. **Expedition** is a nine-room, seed-based challenge. **Classic campaign** opens the original castle adventure, with its skill tree, crafting, equipment, checkpoints and Bringer of Death fight.

![Moonlit title screen with the warrior above the castle](docs/title.png)

## Play on Windows

Press **F11** anywhere to switch between a window and borderless fullscreen. In windowed mode, drag a corner to resize or double-click the title bar to maximize or restore. **Alt+Enter** also switches display mode.

Open `Builds/LanternWin64/Ashfall.exe` in the release workspace or extract the entire `Builds/LanternWin64.zip` archive first. Keep the executable, data folder, DLLs and Mono runtime together. Builds are local artifacts excluded from Git.

The title menu waits for mouse release before quitting. The two final Windows tests exited cleanly after returning from Story. Unity still logs a ComputeBuffer cleanup warning on exit.

## Story chapters

Choose **Story chapters -> The unlit road**, then press **Enter** to begin. In Candle lane, move with A/D and hold Space to reach the three high lights. Watch for the red warning before spikes rise. Press **E** at the east door. Defeat the sentries in Mill yard, then use Shift to dash through the lamps in the third room. Left click to strike. Press Esc to pause and T to retry the current room.

![Candle lane has a high route above the spikes](docs/candle-lane.png)

Each stage teaches a different combination of campaign abilities. Story kits cover every skill-tree entry across the ten stages. Reach the eastern gate to save the next unlock. In the chapter book press Tab to play Memory pairs for an optional health bonus. See the [chapter guide, controls and story](docs/CHAPTERS.md) for the other trials.

## Expedition

Highlight **Start expedition**. Type up to six digits to set a seed or press **R** to reroll, then press Enter. Try **135790**. Repeating the seed and route choices reproduces the layout and equipment offers in this build.

| Expedition input | Action |
| --- | --- |
| A / D or left / right | Move |
| Space | Jump. Hold for height, release for a shorter jump. |
| S + Space | Drop through a platform |
| J or left mouse | Hold for a three-hit combo, including in midair |
| Shift | Dash. Pass through a foe winding up under a red **!** to interrupt, reset dash and gain 40 charge. |
| K or right mouse | Spend 100 charge to hit nearby foes and clear projectiles |
| E | Warp between the two blue arches or cross the exit after defeating all foes |
| Escape | Pause, inspect relics, change sound or reduce motion |
| Arrows / WASD, Enter or click | Navigate and choose |

Each seed now generates a different route from the earlier release. The blue arches connect the west road to an eastern balcony. Enemies still guard the exit. Time your dash past the hanging blade or climb above it for a gold cache worth 25 HP and 50 charge. Bosses have an escort.

![A hanging blade guards the lookout](docs/lookout.png)

Green vials on high platforms give 18 health and 25 charge. Small red arrows point toward enemies outside the camera. Jump over the floor vents as their red warning spikes rise. After the opening room, look for gates on raised platforms.

## Choose a route

After each of the first eight rooms, **Refuge** restores 22 HP and equips one relic. **Peril** adds a Lamplost to the next room and equips two copies. Ranks stack until death, victory or leaving the run. Retry starts fresh with the same seed. Expeditions are session-only and do not write the campaign save.

| Region | Gatekeeper | What to watch |
| --- | --- | --- |
| Russet Hollow | Thorn Warden | Jump or counter the lunge. Watch for low waves after impact. |
| The Drowned Ward | Tide Oracle | Cross the fan of orbs and track the Oracle after a blink. |
| Cinder Spire | Cinder Regent | Move out of marked columns. Below half health three columns ignite together. |

![Tide Oracle begins a cast under the moon](docs/battle5-102.png)

Briar Cats pounce, Lamplost fire from the air and Veil Runners lunge across a longer lane. Ember Edge raises base damage, Echo Bell charges burst faster, Wind Spurs shorten dash recovery, Ironheart increases health, Briar Fang heals on kills and Sun Glass strengthens combo finishers.

## Original campaign

Choose **Classic campaign → Play campaign** to load existing progress or begin if no save exists. **New campaign** asks before deleting the previous save. The campaign retains the original Unity product name and save location.

Move with A/D, jump with Space and strike with left mouse. Unlocked abilities use Shift for dash, Q for counter, right mouse for sword, F for crystal and R for black hole. Use 1 for an equipped flask. C opens character equipment, B opens crafting, K opens skills and O opens options.

Gold lights above trapped corridors grant 20 HP and 25 souls. At an active checkpoint, **G** enters a side vault. G again retreats. Clear the objective and use E at the far door for a full heal and 150 or 300 souls. Each vault pays once per scene load. When both checkpoints are active, press **T** beside one to travel to the other. Death inside a vault leaves your lost souls at the entrance.

![A watch walk over the castle patrol](docs/castle-walk.png)

## Develop and verify

Use Unity Hub with Windows Build Support. Check `ProjectSettings/ProjectVersion.txt` for your checkout. The Windows player was tested on Unity **6000.3.11f1** in an isolated copy of the locally upgraded project. The tracked baseline specifies **6000.0.24f1**. Open `Assets/Scenes/MainMenu.unity` for the title and expedition or `MainScene.unity` for direct campaign testing. Keep both input backends enabled.

With .NET 10 SDK, run the engine-independent checks from the repository root.

```powershell
dotnet run --project Checks/Expedition.csproj
```

These check 18,000 room configurations, seed replay, boss counts, spawn clearance, ledge and gate constraints, movement, defeat and 30 complete simulated mixed-route runs. They also check animation event timing and method names, lift endpoints, cache and blade collisions, ledge heights in the new passages and vaults, all 24 skill keys, 10 enemy prefabs and 94 memory boards. The pilot sends gameplay commands. It does not test Unity rendering or physical devices.

Build with MainMenu first and MainScene second in the Windows build profile. From PowerShell with the project closed in Unity, run the following command or use Build Profiles in the editor.

```powershell
$unity = "C:\Program Files\Unity\Hub\Editor\6000.3.11f1\Editor\Unity.exe"
New-Item -ItemType Directory -Force Builds/LanternWin64
& $unity -batchmode -nographics -quit -projectPath "$PWD" -logFile "$PWD\Builds\windows.log" -buildWindows64Player "$PWD\Builds\LanternWin64\Ashfall.exe"
```

Check the log for a successful build and open the player in a visible window. Test seed 135790, the pause menu, a raised exit, both rewards, all bosses, defeat and retry. Use an isolated save when testing campaign creation. Review both 1280×720 and a smaller window. Verify the Windows maximize and restore buttons, F11 during a chapter and Alt+Enter. Keep Resizable Window enabled in Player Settings. Exclude Unity's debug symbols folder from the release archive.

## Architecture and art direction

- `Assets/Scripts/Expedition/Model` contains the route generator, 120 Hz simulation, attack patterns and relic rules. Keep cosmetics independent of the layout seed.
- `ExpeditionPlayer` connects input, sound, navigation and scene loading. `ExpeditionMenu`, `Landscape` and `Canvas2D` render a fitted 640×360 frame with display-resolution type.
- `Assets/Resources/Ashfall.asset` references the project's existing textures, font and sound. Use warm gold for focus, mint for recovery and coral for danger. Pair warning colors with shapes or motion. Preserve the player's silhouette over the parallax layers.
- The campaign retains its own Unity physics, state machines, inventory, pooled effects and save services. Keep expedition upgrades out of serialized campaign data.

See the [implementation prompt and workflow references](docs/IMPLEMENTATION_PROMPT.md) for continuing development.
