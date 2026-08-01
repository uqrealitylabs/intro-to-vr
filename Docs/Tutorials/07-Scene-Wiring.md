# 07 — Scene Wiring (Playable Checklist)

## Goals

- Connect every piece into one playable boxing scene.
- Use this page as a setup checklist for students and instructors.

## Full Editor checklist

### A. Tags

- [ ] Tag **`Glove`** exists (Project Settings → Tags and Layers)

### B. Block prefab (`Assets/Prefabs/Boxing/Block`)

- [ ] Scale punchable (e.g. `0.3` cube)
- [ ] **Box Collider** → **Is Trigger** = on
- [ ] **Rigidbody** → **Is Kinematic** = on, **Use Gravity** = off
- [ ] Component **Block Mover** (speed ≈ `3`)
- [ ] Component **Block Hit Detector** (glove tag = `Glove`)

### C. Spawner

- [ ] Empty object `BlockSpawner` placed ~2–4 m in front of the player
- [ ] Component **Block Spawner**
- [ ] **Block Prefab** assigned
- [ ] **Spawn Interval** = `1`
- [ ] **Player Target** = Main Camera / XR camera

### D. Gloves

- [ ] Left and right controller (or hand) objects have colliders
- [ ] Those objects (or children) tagged **`Glove`**
- [ ] Rigidbody present on glove or parent (kinematic OK)

### E. Score

- [ ] Object `HitCounter` with **Hit Counter** component
- [ ] World-space TMP text assigned to **Score Text**
- [ ] Prefix `Hits: `

### F. Play

- [ ] Enter Play Mode with headset or simulator
- [ ] Blocks spawn every second and fly toward you
- [ ] Punches destroy blocks and increase the counter
- [ ] Missed blocks despawn behind you

## Architecture reminder

```mermaid
flowchart LR
  Spawner[BlockSpawner] -->|Instantiate| Block[Block Prefab]
  Block --> Mover[BlockMover]
  Block --> Hit[BlockHitDetector]
  Hit -->|RegisterHit| Counter[HitCounter]
  Counter --> UI[TMP Score Text]
  Glove[Glove colliders] -->|OnTriggerEnter| Hit
```

## Restoring solutions

If student templates replaced the live scripts, copy from either:

- `Docs/Code/Solutions/*.cs` → `Assets/Scripts/Boxing/`
- or reset those files via git if they were tracked

## Next

→ [08 — Lanes and Variety](08-Lanes-And-Variety.md)
