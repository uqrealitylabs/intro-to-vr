# 02 — Create the Block Prefab

## Goals

- Build a reusable **Block** prefab that can move, be punched, and score hits.
- Configure colliders for trigger-based punch detection.
- Create the `Glove` tag used by hit detection.

## Editor setup

### 1. Create the `Glove` tag

1. **Edit → Project Settings → Tags and Layers**.
2. Under **Tags**, add a new tag named exactly: `Glove`.
3. Later (Tutorial 05 / 07) you will assign this tag to controller / hand colliders.

### 2. Create a block GameObject

1. In a working scene (e.g. `BasicScene`), create **3D Object → Cube**.
2. Rename it `Block`.
3. Scale it to something punchable, e.g. `(0.3, 0.3, 0.3)`.
4. Optionally change the material color so it stands out.

### 3. Collider setup

1. Select `Block`.
2. On the **Box Collider**, enable **Is Trigger**.
3. (Optional) Add a second non-trigger collider only if you want physics push — for this tutorial, **one trigger collider is enough**.

> Trigger + kinematic / no Rigidbody is fine for `OnTriggerEnter` **if** the glove has a Rigidbody (XR controllers often do) **or** you add a kinematic Rigidbody on the block.  
> **Recommended:** Add a **Rigidbody** to the block, check **Is Kinematic**, leave **Use Gravity** off. This makes trigger messages reliable with moving colliders.

### 4. Attach scripts (solution components)

With the playable solution scripts already in `Assets/Scripts/Boxing/`:

1. Add component **Block Mover** (`IntroToVR.Boxing.BlockMover`).
2. Add component **Block Hit Detector** (`IntroToVR.Boxing.BlockHitDetector`).
3. Leave **Glove Tag** as `Glove`.

### 5. Make a prefab

1. Create folder `Assets/Prefabs/Boxing/` (if it does not exist).
2. Drag `Block` from the Hierarchy into that folder.
3. Delete the scene instance (the spawner will instantiate the prefab).

## Student tasks

- [ ] Tag `Glove` exists
- [ ] Prefab has trigger collider + kinematic Rigidbody
- [ ] Prefab has `BlockMover` + `BlockHitDetector`
- [ ] Prefab saved under `Assets/Prefabs/Boxing/Block.prefab`

## Template / solution

No C# for this lesson — prefab work is Editor-only. Script behaviour is filled in during lessons 03–06.

## Common mistakes

| Problem | Fix |
|---------|-----|
| Punches never register | Missing `Glove` tag, or collider not a trigger |
| `OnTriggerEnter` never fires | Add kinematic Rigidbody on the block |
| Block falls through the world | Turn off Use Gravity / use kinematic Rigidbody |

## Next

→ [03 — Moving Blocks](03-Moving-Blocks.md)
