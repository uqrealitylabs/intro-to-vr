# 2026 Intro to VR

Unity XR course project: build a **Beat Saber–style boxing game** (blocks fly at the player, punches score hits).

## Tutorials

Start here: **[Docs/README.md](Docs/README.md)**

Numbered lessons live in [`Docs/Tutorials/`](Docs/Tutorials/).  
Student starter scripts: [`Docs/Code/Templates/`](Docs/Code/Templates/).  
Reference solutions: [`Docs/Code/Solutions/`](Docs/Code/Solutions/) and live playable scripts in [`Assets/Scripts/Boxing/`](Assets/Scripts/Boxing/).

## Playable scripts (solutions)

| Script | Description |
|--------|-------------|
| `BlockSpawner` | Spawns blocks ~every 1 second |
| `BlockMover` | Moves blocks toward the player |
| `BlockHitDetector` | Counts punches via `Glove` tag triggers |
| `HitCounter` | Score singleton + TextMeshPro UI |
| `LanePicker` | Optional left/center/right lanes |

## Unity Editor setup (short)

1. Add tag **`Glove`**.
2. Create a Block prefab with trigger collider, kinematic Rigidbody, `BlockMover`, `BlockHitDetector`.
3. Add `BlockSpawner` in front of the player; assign prefab + player camera; interval `1`.
4. Tag controller/hand colliders **`Glove`**.
5. Add `HitCounter` + world-space TMP score text.

Full checklist: [Docs/Tutorials/07-Scene-Wiring.md](Docs/Tutorials/07-Scene-Wiring.md).

## Project base

Built on the Unity VR Template with XR Interaction Toolkit, OpenXR, and XR Hands. Sample content under `Assets/VRTemplateAssets/` and `Assets/Samples/` is reference-only for this course.
