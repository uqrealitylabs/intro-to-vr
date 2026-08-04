# 07 — Wire the Playable Scene

Use `Assets/Scenes/Solo.unity` unless your class has a prepared scene.

## Play the reference first

1. Open `Assets/Scenes/Solo.unity` and press **Play**.
2. Confirm the song picker, pick a track, and start the round.
3. With a headset (or XR simulation), punch a block and confirm it shatters.

`SoloBootstrap` creates and wires the required objects at runtime. Stop Play Mode before continuing.

## Build it yourself

Clear **Create Demo** on `Boxing Demo Bootstrap`. Complete Tutorials 02–06, then use this checklist.

## Required objects

### Punch Block prefab

- Trigger Box Collider and kinematic Rigidbody.
- `BlockMover` and `BlockHitDetector`.
- Front-facing TMP cue label assigned to **Cue Text**.

### Block Spawner

- `BlockSpawner` with the prefab assigned.
- Drag the spawner itself into **Spawn Point** and Main Camera into **Player Target**.
- Place it `4–6 m` in front of Main Camera and copy the camera rotation.

### Score and session

- `HitCounter` with **Score Text** and **Combo Text** assigned.
- Add a third TMP UI label named `Session`.
- `GameSession` with **Spawner**, **Score**, and **Session Text** assigned.
- Use **Single Player** first; switch to **Local Challenge** after solo works.

### VR input

- Under `XR Origin Hands (XR Rig)`, add `PunchGlove` to the active `Left Controller` and `Right Controller` collision objects. Use tracked hand objects instead when testing hand tracking.
- Set each Hand field correctly.
- Add a Sphere Collider of about `0.08` radius if that object has no collider.
- Keep movements small while testing.

### Music

- Song picker + `SongChartPlayer` stream from the public CDN in `Resources/Solo/music_cdn.json`.
- Host cleared `.mp3` files named from track titles in snake_case.

## End-to-end checks

1. Seed `2026` produces the same opening sequence after restart.
2. Song picker confirms and CDN audio starts (or groove fallback).
3. VR first-contact face and hand both matter.
4. Wrong hit and missed block reset combo.
5. A 32-cue solo round ends automatically.
6. Local Challenge gives player two the same seed, then shows both scores.

Save the scene only after all six pass.

Next: [08 — Settings and Local Play](08-Lanes-And-Variety.md)
