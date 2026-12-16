# The Thirteenth Bell

Choose **Story chapters** at the title. The book selects the latest unlocked passage. Arrows or a click choose the level. Press Enter to begin the dialogue, then Enter again to take control. Clear its objective and press E at the eastern door. The next passage unlocks immediately. The last duel offers a choice with two endings.

## The story

At midnight the village clock strikes thirteen. Red Hood's brother Ivo disappears, but his shadow walks on. The warrior follows him through a ward whose soldiers have sworn that no one will die. The cost of that promise is written on a page in the furnace ledger.

### I · The Missing Hour

- **The unlit road** teaches the dash. Move through each gold light while dashing. Each lamp turns blue. A mirage can fight on your behalf.
- **Names in the moss** asks you to recover three pieces of Ivo's name from raised platforms. Jump past slimes and counter at the warning flash. Large slimes split into smaller ones.

### II · A Borrowed Face

- **The bell bridge** gives Red Hood time to sing to the shades. Break two waves of skeletons, archers and lizards. Use the returning sword to interrupt distant enemies.
- **A captain's oath** sends you after the gate captain and patrol. His enlarged skeleton carries the orchard key. Throw the bouncing sword into a group to spread time stop and vulnerability.

### III · The Glass Orchard

- **Two places at once** puts the crystal in its stationary form. Stand near the blue marker and press F. Run right to the gold fruit, then press F again within six seconds. A mirage takes your place when you return. If the anchor expires, go back to blue and try again.
- **The keeper's harvest** asks you to climb four terraces and recover stolen minutes. Aim for the next platform on the way up. Mirages turn into homing crystals here.

### IV · Ash in the Archive

- **The furnace ledger** requires both a cast beside each of three seals and the defeat of the guards. Multiple crystals recharge together. Line up enemies for a piercing throw.
- **A burning signature** is an escape. You can bypass enemies. Stay ahead of the advancing fire, use the high route or dash through a threat, then press E at the door.

### V · The Last Toll

- **Choir of the lost** requires a cumulative 16 seconds on the blue dial. More enemies arrive after five and eleven seconds. Use black hole, press the letters over trapped enemies, then press R again to release the attack. The spinning sword can control the centre.
- **The thirteenth bell** is a duel with the Bringer of Death. Fight with mirages instead of crystal replacements. Avoid the spell markers and follow the boss when he teleports. After clearing the gate, use the left and right arrows and Enter to decide whose hand rings the bell. Replay the duel for the other ending.

## Controls and progression

| Input | Campaign action |
| --- | --- |
| A/D, Space | Run and jump |
| Left mouse | Strike, click again for the next hit |
| Shift | Dash |
| Q | Counter once unlocked |
| Right mouse | Hold to aim, release to throw, press again to recall |
| F | Crystal, with a form chosen for this level |
| R | Black hole in chapter V |
| 1 | Use equipped flask |
| C, B, K, O | Gear, crafting, skill tree and options. Press the same key to close. |
| Esc | Pause or resume during play |
| T or M while paused | Retry the level or return to the title |

The story uses the original MainScene player, skill components, animation events, item effects, inventory, crafting, pools and enemy controllers. Each stage supplies a fresh kit. Open K to inspect its skills. Buying nodes is reserved for Classic campaign. The 24 entries rotate across levels to preserve incompatible sword and crystal forms. The five featured weapons are Wooden Sword, Stolen sword, Thunder claw, Ice and Fire and Dracula sword. Coats and flasks rotate independently. The Amulet of God joins in the captain encounter.

Progress saves locally when you cross an exit. A retry resets the current room, gear and temporary loot. The chapter book and memory rewards use separate PlayerPrefs keys. They do not read, write or delete the classic campaign file.

## The keeper's memory

In the book, highlight a passage and press Tab or click **Memory pairs**. Choose two cards with the mouse or arrows and Enter. Match all six pairs to earn a permanent **+30 starting HP** for that passage. This bonus applies once per passage and never stacks. A/D changes sets. Esc returns to the book. Matching numbers distinguish similar tiles and animation frames. The 94 sets use all 564 PNG textures in Assets/Graphics and include sound cues from all 42 music and effects clips. Source scenes, authoring files and preview GIFs are not collectibles.

## Extending the campaign

- `Assets/Scripts/Chronicle/Chronicle.cs` holds the dialogue, roster and loadouts. The skill keys match MainScene, including original spellings.
- `ChapterSession.cs` owns scene transitions and isolated progress. `ChapterDirector.cs` builds trials and evaluates completion. `StageSet.cs` handles physical terrain, scenery and the follow camera.
- `ChapterPanel.cs` renders the objective, speaker, prompts and endings. `Assets/Resources/Chapters.asset` holds ordered references to original project assets. Keep enemy order aligned with FoeKind.
- `MemoryBoard.cs` is the independent matching model. `Memories.asset` is loaded on demand when opening the side game. When changing this collection, update the deal and asset coverage checks together.
- Run `dotnet run --project Checks/Expedition.csproj` at the repository root to check the campaign skill keys, roster, memory boards and expedition regression suite.
