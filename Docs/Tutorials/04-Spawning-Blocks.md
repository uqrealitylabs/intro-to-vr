# 04 — Seeded Spawning

## Why a seed?

A seed turns procedural choice into a repeatable round. Player one and player two can receive the same sequence, tests can reproduce failures, and a future network host only needs to share compact session data.

## Ten combinations

`BoxingCatalog` contains ten short combinations made from left/right jabs, hooks, and uppercuts. `PunchSequenceGenerator` uses a small fixed algorithm, not `UnityEngine.Random`, so the same seed produces the same cue order.

## Scene setup

1. Create an empty object named `Block Spawner` about `4–6 m` in front of Main Camera.
2. Copy Main Camera's rotation to it. This makes each block's local `-Z` face point back at the player.
3. Add `BlockSpawner`.
4. Assign the `Punch Block` prefab.
5. Drag `Block Spawner` into **Spawn Point** and Main Camera into **Player Target**.
6. Start with interval `0.8`, lane offset `0.45`, `32` cues, and seed `2026`.

Left cues use the left lane, right cues use the right lane, and uppercuts are slightly lower. No random centre lane is used because it would hide which hand is expected.

## Reproducibility check

Run seed `2026`, write down the first six symbols, restart, and confirm they match. Change the seed and confirm the sequence changes.

Next: [05 — VR Contact](05-Detecting-Hits.md)
