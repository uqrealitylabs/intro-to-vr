# 02 — Create the Block Prefab

## Goal

Create one reusable block whose local faces line up with the punch rules.

## Build it

1. In the Hierarchy, create **3D Object → Cube** and name it `Punch Block`.
2. Set its scale to roughly `(0.3, 0.3, 0.3)`.
3. Keep the cube's local `-Z` face pointing toward the player. This is the jab face.
4. Enable **Is Trigger** on its Box Collider.
5. Add a Rigidbody, enable **Is Kinematic**, and disable gravity.
6. Add `BlockMover` and `BlockHitDetector`.
7. Right-click `Punch Block` and choose **3D Object → Text - TextMeshPro**. Import TMP Essentials if Unity asks.
8. Name the child `Cue`, centre it on the local `-Z` face, rotate it to face the player, and set centred alignment.
9. Drag `Cue` from the Hierarchy into `BlockHitDetector`'s **Cue Text** field.
10. Drag `Punch Block` into `Assets/Prefabs/Solo/`, then delete the scene copy.

## Face map

```text
front (-Z): jab       left/right (X): hook       bottom (-Y): uppercut
```

The collider and visible mesh must share the same orientation. A rotated child mesh is fine; rotating only the collider makes the cue misleading.

## Checkpoint

- The prefab has one trigger and one kinematic Rigidbody.
- `BlockHitDetector` shows hand, punch, and cue-text fields.
- The visible front faces the player when spawned.

Next: [03 — Moving Blocks](03-Moving-Blocks.md)
