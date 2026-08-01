# 00 — Course Overview

## Goals

- Understand what you are building: a VR boxing / Beat Saber–style game.
- Know where tutorials, templates, and solution code live.
- Know the core gameplay loop.

## The game loop

```
BlockSpawner (every ~1s)
    → Instantiates block prefab in front of the player
        → BlockMover flies the block toward the headset / XR Origin
            → Player punches with a collider tagged "Glove"
                → BlockHitDetector registers a hit
                    → HitCounter increments score UI
                    → Block is destroyed
            → If the player misses, BlockMover destroys the block past the player
```

## Folders you will use

| Path | Purpose |
|------|---------|
| `Docs/Tutorials/` | Step-by-step lessons |
| `Docs/Code/Templates/` | Starter scripts with TODOs |
| `Docs/Code/Solutions/` | Reference solutions (same as Assets) |
| `Assets/Scripts/Boxing/` | **Live** Unity scripts (compiled) |
| `Assets/Scenes/` | `BasicScene`, `SampleScene`, XR demos |
| `Assets/VRTemplateAssets/` | Unity VR Template helpers (do not edit for this course) |

## Prerequisites

- Unity 6 installed (project version: see `ProjectSettings/ProjectVersion.txt`)
- An XR headset **or** XR Device Simulator for testing
- Basic C# familiarity (`Update`, `Instantiate`, `OnTriggerEnter`)

## Suggested order

Complete tutorials **01 → 07** for a playable game. Tutorials **08–09** are stretch goals. Tutorial **10** is for instructors.

## Next

→ [01 — Project Tour](01-Project-Tour.md)
