# Intro to VR — Boxing Game Tutorials

Build a Beat Saber–style boxing game in Unity XR: blocks fly toward the player, punches score hits, and a counter tracks your score.

This course uses the **Unity VR Template** project (`2026-intro-to-vr`) with XR Interaction Toolkit and OpenXR.

## How lessons are structured

Each numbered tutorial under [`Tutorials/`](Tutorials/) includes:

1. **Goals** — what you will learn  
2. **Editor setup** — Unity Inspector / scene steps  
3. **Student tasks** — what to implement  
4. **Template code** — starter with `TODO` blanks ([`Code/Templates/`](Code/Templates/))  
5. **Solution code** — complete working version ([`Code/Solutions/`](Code/Solutions/) and live scripts in `Assets/Scripts/Boxing/`)

## Lesson map

| # | Lesson | Focus |
|---|--------|--------|
| [00](Tutorials/00-Course-Overview.md) | Course overview | Big picture & folder layout |
| [01](Tutorials/01-Project-Tour.md) | Project tour | Scenes, XR packages, conventions |
| [02](Tutorials/02-Create-Block-Prefab.md) | Block prefab | Colliders, tags, components |
| [03](Tutorials/03-Moving-Blocks.md) | Moving blocks | `BlockMover` |
| [04](Tutorials/04-Spawning-Blocks.md) | Spawning blocks | `BlockSpawner` (~1s interval) |
| [05](Tutorials/05-Detecting-Hits.md) | Detecting punches | `BlockHitDetector` + `Glove` tag |
| [06](Tutorials/06-Hit-Counter.md) | Hit counter / score | `HitCounter` + TMP UI |
| [07](Tutorials/07-Scene-Wiring.md) | Wire it together | Full playable scene checklist |
| [08](Tutorials/08-Lanes-And-Variety.md) | Lanes & variety | `LanePicker`, random offsets |
| [09](Tutorials/09-Misses-And-Polish.md) | Misses & polish | Lifetime, feedback ideas |
| [10](Tutorials/10-Instructor-Guide.md) | Instructor guide | Classroom tips & setup |

## Quick start (play the solution)

1. Open the project in **Unity 6** (`6000.5.x`).
2. Open `Assets/Scenes/BasicScene.unity` (or your XR demo scene).
3. Follow [Tutorial 07 — Scene Wiring](Tutorials/07-Scene-Wiring.md) to attach the scripts already in `Assets/Scripts/Boxing/`.
4. Enter Play Mode with a headset (or XR Device Simulator if configured).

## Student workflow

1. Read the lesson markdown.
2. Copy the matching file from `Docs/Code/Templates/` into `Assets/Scripts/Boxing/` (replace the solution file while you work).
3. Fill in every `TODO` / `YOUR CODE HERE` section.
4. Compare with `Docs/Code/Solutions/` or restore from git / the Solutions folder when stuck.

> **Note:** Template `.cs` files under `Docs/` are **not** compiled by Unity until you copy them into `Assets/`. Solution scripts under `Assets/Scripts/Boxing/` are the playable game code.

## Coding conventions (match the project)

- Namespace: `IntroToVR.Boxing` for course scripts (`Unity.VRTemplate` is reserved for Unity’s template samples).
- Serialized fields use the `m_` prefix.
- Prefer `[SerializeField]` + `[Tooltip("...")]`.
- XML `<summary>` comments on public types and members.
- Opening braces on their own line (same style as `Assets/VRTemplateAssets/Scripts/`).

## Key scripts (solutions)

| Script | Role |
|--------|------|
| `BlockMover` | Moves a block toward the player each frame |
| `BlockSpawner` | Instantiates blocks about every 1 second |
| `BlockHitDetector` | Trigger punch → register score → destroy block |
| `HitCounter` | Singleton score + optional TextMeshPro display |
| `LanePicker` | Optional left / center / right lane offsets |
