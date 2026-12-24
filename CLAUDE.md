# Geometry Of Chaos (Geometria del Caos)

Tetris recreation in Unity with difficulty modes and falling items. It was a final course project
by Joel and Victor and is now being polished as a portfolio piece, so priorities are: no visible
bugs, runs on a stranger's machine, and code that reads well to a reviewer.

## Stack

- Unity **2022.3.45f1**, URP 14 (2D), TextMeshPro
- Input System 1.7.0. Bindings live in `Assets/TetrisGame/Controls/Controls.inputactions`;
  the rebinding UI is a modified copy of the package sample in `Assets/Samples/Input System/`
- MongoDB C# driver (`Assets/Plugins`) for the online leaderboard
- A Java + MySQL helper (`Assets/StreamingAssets/TetrisBBDD`) launched from the game

## Scene flow

Code loads scenes by build index, so the order in Build Settings matters:

| Index | Scene | Purpose |
|---|---|---|
| 0 | MenuScene | Main menu, difficulty select, creates most persistent managers |
| 1 | InputName | Three-letter name entry |
| 2 | PlayerBindings | Settings: volume, ghost piece, rebinding |
| 3 | GameScene | Gameplay |
| 4 | Statistics | Leaderboard, shown after game over |

Always enter play mode from **MenuScene**. Starting in GameScene fails because `MenuManager`,
`SoundFXManager` and others do not exist yet.

## Code map

- `Assets/TetrisGame/Scripts/`
  - `Board.cs`: grid, spawning, hold, line clears, score, game over
  - `Piece.cs`: input, movement, rotation and wall kicks, lock delay, level-up speed
  - `Ghost.cs`: landing preview
  - `Data.cs`, `Pieces.cs`: tetromino shapes and SRS wall-kick tables
  - `Items/ItemManager.cs`: spawns items and applies effects, keyed on GameObject tag
  - `GameDataController.cs`, `SaveGameData.cs`: end-of-game data, saved locally as JSON
- `Assets/Menu/Scripts/`: menus, name entry, volume sliders, `MenuManager` (cross-scene state)
- `Assets/Music and Sounds/`: `SoundFXManager`, `SoundMixerManager`
- `Assets/MongoConnection.cs` writes scores; `MongoDBExport.cs` reads them

Difficulty is set in `MenuInicio.cs`: Classic (0.7 s per step, no items), Hard (0.5 s, items),
Extreme (0.1 s, items).

## Gotchas

- `DontDestroyOnLoad` only works on root GameObjects. `Board`, `GameManager`, `LetterManager` and
  `MongoConnection` are children in their scenes, so they do **not** persist despite calling it.
  `GameDataController` is a root object and does.
- `SoundMixerManager.Set*Volume` takes a **linear 0-1** value and converts it to decibels.
- Some `.cs` files are not valid UTF-8 (accented Spanish comments). Preserve their encoding when
  editing, or convert the file deliberately.
- Do not hand-edit `.unity` or `.prefab` files while the Unity Editor has the project open.
- Every asset needs its `.meta` file committed, moved and deleted along with it.

## Known issues

Remove entries as they are fixed.

Seen in the Editor log:

- [ ] `Ghost.cs:25`: null reference if Settings was not opened first, because `GameManager` only
      exists in PlayerBindings. The ghost piece breaks on a normal first run.
- [ ] `ItemManager.cs:158`: null reference when a clock item lands. `pieces` is unassigned on the
      prefab, so neither clock changes the speed.
- [ ] `HighscoreReader.cs`: reads `Highscore.dat` every frame and throws every frame when the file
      is empty.
- [ ] The Java helper needs a reachable MySQL server; without one the high score never loads.

Found by reading the code, not yet reproduced:

- [ ] `Board.cs:2`, `JavaExecutor.cs:6`: `using UnityEditor;` in runtime code should break player
      builds.
- [ ] `JavaExecutor.cs:64`: kills **every** `java` process on the machine on quit, not only its own.
      It also checks for the bundled JRE but then runs `java` from PATH.
- [ ] `GameDataController`: the persistent instance keeps a reference to the first game's `Board`, so
      a second game in one session should save the first game's score.
- [ ] `Piece.cs:178-196`: level-up passes `-80` and `0` (decibels) to the linear volume setters, and
      ignores the player's saved volume.
- [ ] `SoundMixerManager.cs:27`: volume prefs default to 0, so a fresh install should start silent.
- [ ] `ItemManager.cs:80`: FastClock subtracts 0.2 s, which makes Extreme's 0.1 s delay negative.
- [ ] `ItemManager.cs:95`: the 1LineUP item spawns but does nothing (effect commented out).
- [ ] `Board.cs:111`: level-up threshold drifts when a multi-line clear passes a multiple of 10.
- [ ] `HighScore_Table.cs:49`: shows "2ST" instead of "2ND".
- [ ] `GameManager.cs:62`: logs twice per frame.
- [ ] Mongo calls run synchronously on the main thread and can freeze the game when offline.
- [ ] `README.md`: badge labels and link targets do not match, and there is no gameplay description,
      screenshots or controls.

## Verifying changes

There are no automated tests. Check changes by playing from MenuScene and reading the Console
(or `%LOCALAPPDATA%\Unity\Editor\Editor.log`). For anything touching persistence, play **two games
in one session**. Make a Windows player build before calling the project finished.
