# 07 — Wire the Playable Scene

Use `Assets/Scenes/Solo.unity` unless your class has a prepared scene.

## Play the reference first

1. Select `Boxing Demo Bootstrap` in the Hierarchy and keep **Create Demo** enabled.
2. Press **Play**, hold the right mouse button to look around, and wait for the first cue.
3. Use `A/S/D` or `J/K/L`; confirm the matching visible glove punches and the block shatters.
4. Press `F1`, change one key, close the panel, and confirm the new key works.

The bootstrap creates and wires the required objects at runtime, so this route has no missing Inspector references. Stop Play Mode before continuing.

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

### PC input

- Add `DesktopPunchInput` to a manager object.
- Assign `Assets/Input/Solo/Boxing.inputactions`.
- Assign Main Camera as Punch Origin.
- Keep desktop glove visuals non-physical; keyboard input uses the shared reach rule.

### VR input

- Under `XR Origin Hands (XR Rig)`, add `PunchGlove` to the active `Left Controller` and `Right Controller` collision objects. Use tracked hand objects instead when testing hand tracking.
- Set each Hand field correctly.
- Add a Sphere Collider of about `0.08` radius if that object has no collider.
- Keep movements small while testing.

### Music

- Add `MusicSelector`; its required AudioSource is added automatically.
- Add only audio you have permission to distribute or ask students to supply local clips.

## End-to-end checks

1. Seed `2026` produces the same opening sequence after restart.
2. Keyboard uses `A/S/D` and `J/K/L`.
3. VR first-contact face and hand both matter.
4. Wrong hit and missed block reset combo.
5. A 32-cue solo round ends automatically.
6. Local Challenge gives player two the same seed, then shows both scores.

Save the scene only after all six pass.

Next: [08 — Settings and Local Play](08-Lanes-And-Variety.md)
