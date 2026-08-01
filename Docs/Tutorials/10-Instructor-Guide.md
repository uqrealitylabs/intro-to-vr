# 10 — Instructor Guide

## Course intent

Students build a minimal Beat Saber–style boxing loop in Unity XR: spawn → move → punch → score.

Working solutions ship in `Assets/Scripts/Boxing/` so demos work immediately. Students practice by swapping in `Docs/Code/Templates/` files and filling TODOs.

## Suggested classroom flow

| Session | Content | Duration (approx.) |
|---------|---------|--------------------|
| 1 | Tutorials 00–02 (tour + prefab + tags) | 45–60 min |
| 2 | Tutorials 03–04 (move + spawn) | 60–90 min |
| 3 | Tutorials 05–07 (hits + score + wire-up) | 60–90 min |
| 4 | Stretch 08–09 / showcase | 45–60 min |

## Demo setup (before class)

1. Open Unity 6 project; let packages resolve.
2. Follow [07 — Scene Wiring](07-Scene-Wiring.md) once and save a demo scene, e.g. `Assets/Scenes/BoxingDemo.unity`.
3. Verify headset or XR Device Simulator input.
4. Confirm TMP essentials are imported.

## Student troubleshooting

| Symptom | Likely cause |
|---------|----------------|
| No blocks appear | Prefab not assigned on `BlockSpawner` |
| Blocks spawn but do not move | Missing `BlockMover` on prefab |
| Blocks move the wrong way | `Player Target` not assigned / wrong transform |
| Punches do nothing | Tag mismatch (`Glove`), trigger/Rigidbody setup |
| Score never changes | No `HitCounter` in scene, or Instance destroyed |
| Compile errors after copying templates | Two copies of the same class — keep only one under `Assets/` |

## Grading ideas

- Completes `BlockSpawner` timer + `Instantiate` (Tutorial 04)
- Completes `OnTriggerEnter` tag check (Tutorial 05)
- Completes `HitCounter` UI update (Tutorial 06)
- Bonus: lanes or miss counter (08–09)

## Do not

- Ask students to edit `Assets/VRTemplateAssets` or `Assets/Samples` for this course.
- Commit secrets or local Library/Temp folders (already gitignored).

## Package context

Relevant packages already in `Packages/manifest.json`:

- `com.unity.xr.interaction.toolkit`
- `com.unity.xr.openxr` / platform OpenXR packages
- `com.unity.xr.hands`
- TextMesh Pro (via UGUI / project resources)
- `com.unity.learn.iet-framework` (available if you later author in-Editor IET tutorials)

## Restoring the lab

Live scripts:

```
Assets/Scripts/Boxing/BlockMover.cs
Assets/Scripts/Boxing/BlockSpawner.cs
Assets/Scripts/Boxing/BlockHitDetector.cs
Assets/Scripts/Boxing/HitCounter.cs
Assets/Scripts/Boxing/LanePicker.cs
```

Reference copies:

```
Docs/Code/Solutions/
Docs/Code/Templates/
```
