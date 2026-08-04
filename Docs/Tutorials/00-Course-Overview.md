# 00 Course Overview

## The game

Blocks get thrown at you on the music. Each block shows a hand and punch:

| Symbol | Meaning | VR face | Keyboard |
|---|---|---|---|
| `O` | Straight punch (jab here) | Front | `A` / `J` |
| `>` | Left hook | Left | `S` |
| `<` | Right hook | Right | `K` |
| `^` | Uppercut | Bottom | `D` / `L` |

Land the right punch and you score a slice of the current boxing pattern. Miss the punch and the multiplier drops to 0. Let a block clip past you and you lose a life. Run out of lives and you KO. Clear the round and you still get a letter grade plus hit / miss share.

## Solo / Multiplayer arena

Playable `Solo` and `Multiplayer` scenes load the Creed rooftop ring from the Start Menu. A DJ mannequin asks which track to use. Audio streams from the public R2 CDN in `Resources/Solo/music_cdn.json`. Files are named from the track title in snake_case (example: `Eye Of The Tiger` becomes `eye_of_the_tiger.mp3`). Charts live under `Assets/Resources/Solo/Charts/`. Block colours are customisable via `Resources/Solo/BlockVisualConfig`.

## Why one core matters

```text
VR glove contact -> PunchCue -> shared rules -> score / combo / lives / grade
```

`BoxingCore.cs` owns cue data, combos, deterministic generation, contact face rules, score rules, and the end grade. Unity components only translate scene events into that core.

## Learning paths (pick a difficulty)

| Path | Folder | Vibe |
|---|---|---|
| Easy | [Easy/Task](Easy/Task/README.md) | Claim the rooftop. Paint the plastic, nickname the board. |
| Medium | [Medium/Task](Medium/Task/README.md) | Make it throw hands. Combo maths, rival throws, end card roast. |
| Hard | [Hard/Task](Hard/Task/README.md) | Bleed, grade, swagger. Blood budget, curve, miss sting, fashion week. |

Instructor answers live in each difficulty's hidden `.Solutions/` folder. Students should not open those during the lab.

Facilitator demo script: repo root `Flow.md` (Scopes, XR Origin, Locomotion, Interactables, Triggers, Scene).

## Learning outcomes

By the end, students can:

- explain a Unity component, prefab, trigger, and scene reference
- follow data from input to validation to UI
- use a seed to reproduce a generated sequence
- test pure C# rules separately from physics
- make and justify one accessible game change

## Before starting

- Work in pairs when headsets are limited.
- Open `StartMenu` (or `Solo`), press Play, and confirm the song picker before editing.
- Confirm the Console has no red compile errors.
- Keep movements compact. Do not punch hard or lock joints.
- If you add a new script, leave a `// TODO:` at the edit seam.

## Five Unity words

- **Scene:** a saved collection of game objects, like one level.
- **GameObject:** an item in the Hierarchy. Behaviour comes from its components.
- **Component:** one focused behaviour or data set attached to a GameObject.
- **Prefab:** a reusable GameObject saved as an asset.
- **Trigger:** a collider that reports overlap without physically pushing objects.

Next: [01 Project Tour](01-Project-Tour.md)
