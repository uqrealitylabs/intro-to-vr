# 01 — Project Tour

## Goals

- Orient yourself in this Unity VR Template project.
- Learn naming / style conventions used by course scripts.
- Identify which packages power XR input.

## Step-by-step

### 1. Open the project

1. Launch the Unity Hub and open `2026-intro-to-vr`.
2. Confirm the Editor version matches `ProjectSettings/ProjectVersion.txt` (Unity 6000.5.x).

### 2. Explore important folders

| Folder | What is there |
|--------|----------------|
| `Assets/Scenes/` | `BasicScene`, `SampleScene` |
| `Assets/XR/`, `Assets/XRI/` | XR Management / Interaction Toolkit config |
| `Assets/VRTemplateAssets/Scripts/` | Unity sample behaviours (`LaunchProjectile`, `DestroyObject`, …) |
| `Assets/Samples/` | XR Hands + XRI demo content |
| `Assets/Scripts/Boxing/` | **Your boxing game scripts** (this course) |
| `Packages/manifest.json` | XR Interaction Toolkit, OpenXR, XR Hands, TMP, IET |

### 3. Conventions used in course code

Course scripts live in namespace `IntroToVR.Boxing` and follow the same patterns as `Unity.VRTemplate`:

```csharp
[SerializeField]
[Tooltip("Seconds between each spawn.")]
float m_SpawnInterval = 1f;
```

- Private serialized fields: `m_Name`
- Public property wrappers when useful
- XML docs on types

### 4. Existing patterns worth noticing

- `LaunchProjectile` — instantiates a prefab and applies force (similar idea to spawning).
- `DestroyObject` / `DestroySelf` — timed cleanup of spawned objects.
- `IncrementUIText` (XRI Starter Assets) — increments TMP text from events (similar to our hit counter).

You will **not** modify those sample scripts. Your work stays under `Assets/Scripts/Boxing/` and `Docs/`.

## Template / solution

This lesson has no code to fill in. Skim `Assets/Scripts/Boxing/` so you know the four core types: `BlockMover`, `BlockSpawner`, `BlockHitDetector`, `HitCounter`.

## Checkpoint

- [ ] I can find `Assets/Scripts/Boxing/`
- [ ] I know Docs live outside Assets until templates are copied in
- [ ] I understand we use tag `Glove` for punches (added in later lessons)

## Next

→ [02 — Create the Block Prefab](02-Create-Block-Prefab.md)
