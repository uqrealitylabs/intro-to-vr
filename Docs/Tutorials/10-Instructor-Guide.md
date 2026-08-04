# 10 — Instructor Guide

## Before the room opens

- Open the exact Unity version and let packages import.
- Run EditMode tests and clear Console errors.
- Verify song picker + CDN audio, then one headset round.
- Prepare one clean block prefab and a known-good scene copy.
- Charge controllers, define the play boundary, and prepare cleaning supplies.
- Put students in pairs and assign headset rotation times.

## Facilitation rhythm

Demonstrate one visible outcome, ask students to predict the responsible component, then let pairs change one thing. Stop at each checkpoint before adding another concept.

Useful prompts:

- “Is this a rule, an input adapter, or presentation?”
- “What value crossed the boundary between these two components?”
- “Can we reproduce this with the same seed?”
- “Can a test prove this without wearing a headset?”

## Recovery table

| Symptom | First check |
|---|---|
| Empty Game view | Open `Assets/Scenes/StartMenu.unity` (or `Solo` / `Multiplayer`), not a `Temp/__Backupscenes` recovery scene |
| No blocks | Prefab and spawn point assigned on `BlockSpawner` |
| Block moves away | Spawn rotation and camera target |
| VR does nothing | `PunchGlove` on the collider that actually enters the trigger |
| Hook is reversed | Block local X faces or glove hand setting |
| Every hit is a miss | Block local `-Z` does not face player |
| Round never ends | Block misses are not expiring or active blocks remain |
| Music is silent | CDN base URL, snake_case `.mp3` name, network, AudioListener volume |

## Assessment rubric

| Weight | Evidence |
|---:|---|
| 40% | Complete playable loop on PC or VR |
| 25% | Correct prefab, physics, and scene wiring |
| 20% | Clear explanation of one design decision |
| 15% | Accessibility/safety check and reflection |

Grade the playable VR loop; desktop Editor play can still verify spawn, charts, and CDN audio.

## Strict completion gate

- No Console compile errors.
- EditMode rules tests pass.
- One wrong-hand, wrong-face, duplicate-contact, and missed-block check performed.
- Seed replay confirmed.
- Student can explain why networking and SoundCloud are not embedded credentials.
- Any device-specific or CI result not run is marked `UNVERIFIED`.
