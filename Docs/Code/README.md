# Workshop Code

Working reference code:

| Folder | Role |
|---|---|
| `Assets/Scripts/StartMenu/` | Title menu, gym backdrop, mode carousel |
| `Assets/Scripts/Solo/` | Gameplay rules, spawn, hits, score, solo bootstrap |
| `Assets/Scripts/Multiplayer/` | Local-challenge bootstrap (extends Solo) |

Scenes: `Assets/Scenes/{StartMenu,Solo,Multiplayer}.unity`.

`Templates/` contains focused TODO exercises. `Solutions/` contains task-specific answers that do not duplicate live production files.

| Exercise | Template | Reference |
|---|---|---|
| VR first-contact validation | `Templates/FirstContactExercise.cs` | `Assets/Scripts/Solo/BlockHitDetector.cs` |
| Timing grades | `Templates/TimingJudge.cs` + `Templates/TimingJudgeTests.cs` | `Solutions/TimingJudge.cs` |

For the timing exercise, copy both template files into `Assets/Tests/EditMode/`. Work on a branch and compare with `git diff`; do not overwrite the live gameplay implementation.
