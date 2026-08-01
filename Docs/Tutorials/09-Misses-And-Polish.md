# 09 — Misses and Polish (Stretch)

## Goals

- Understand miss handling already present in `BlockMover`.
- Explore optional polish ideas for a more complete boxing feel.

## Misses (already implemented)

When a block travels past the player by `m_DestroyPastTargetDistance` meters, `BlockMover` destroys it. That prevents infinite blocks stacking behind the headset.

### Student challenge — miss counter

1. Add `RegisterMiss()` to `HitCounter` (mirror `RegisterHit`).
2. Call it from `BlockMover` just before `Destroy(gameObject)` on a miss.
3. Show `Misses: N` on a second TMP label.

There is no required template for this stretch — design the API yourself, then compare notes with classmates.

## Polish ideas (pick one)

| Idea | Hint |
|------|------|
| Punch sound | `AudioSource.PlayClipAtPoint` inside `BlockHitDetector.RegisterHit` |
| Hit particles | Instantiate a short VFX prefab, use `DestroyObject`-style lifetime |
| Faster rounds | Lower `m_SpawnInterval` over time in `BlockSpawner` |
| Color-coded blocks | Randomize material color in `SpawnBlock` |
| Haptics | Send impulse to XR controller on hit (XRI haptic APIs) |

## Coding conventions reminder

Match `Assets/VRTemplateAssets` style: `m_` fields, tooltips, XML summaries, namespace `IntroToVR.Boxing`.

## Next

→ [10 — Instructor Guide](10-Instructor-Guide.md)
