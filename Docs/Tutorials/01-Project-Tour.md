# 01 — Project Tour

## Find the important parts

| Path | Purpose |
|---|---|
| `Assets/Scenes/StartMenu.unity` | Title menu (build index 0); also `Solo` / `Multiplayer` |
| `Assets/Scripts/Solo/BoxingCore.cs` | Platform-independent rules and deterministic combinations |
| `Assets/Scripts/Solo/` | Movement, spawning, input, score, sessions, music |
| `Assets/Input/Solo/Boxing.inputactions` | Six rebindable keyboard actions |
| `Assets/Prefabs/{StartMenu,Solo,Multiplayer}/` | Prefabs grouped by scene |
| `Assets/{Art,Audio,Materials,Models,Textures}/{scene}/` | Same scene split for other asset types |
| `Assets/Tests/EditMode/` | Fast rules tests |
| `Docs/Code/Templates/` | Student TODO files |
| `Docs/Code/Solutions/` | Reference solution for the workshop task |

## Trace one cue

1. `BlockSpawner` asks `PunchSequenceGenerator` for the next cue.
2. It places left-hand cues left and right-hand cues right.
3. `BlockMover` moves the block toward the camera.
4. VR uses `PunchGlove`; PC uses `DesktopPunchInput`.
5. `BlockHitDetector` accepts or rejects the first input.
6. `HitCounter` updates score, combo, and multiplier.
7. `GameSession` ends the round or starts player two's same-seed turn.

## Unity habits used here

- Private Inspector fields use `[SerializeField]` and the `m_` prefix.
- Public rules are small C# types that EditMode tests can create directly.
- Scene references stay in components; rules do not search the scene.
- Imported Unity sample files stay untouched.

Checkpoint: explain which file you would edit to change a rule, a key, a visual, and a scene reference.

Next: [02 — Create the Block Prefab](02-Create-Block-Prefab.md)
