# 03 Moving Blocks

`BlockMover` captures a direction when enabled, then moves along that direction every frame with a light throw arc. Capturing once matters: a block should not U turn after it passes a moving headset.

## Inspector setup

1. Open the `Punch Block` prefab.
2. Set **Speed** around `4` metres per second (spawner often overrides this from throw timing).
3. Set **Destroy Past Target Distance** to `2`.
4. Leave **Target** empty; the spawner assigns the current camera.

## Read the code

In `BlockMover.cs`, locate:

- `CacheMoveDirection()` computes a normalised spawn to player direction
- `Time.deltaTime` keeps movement independent of frame rate
- `Vector3.Dot` measures whether the block crossed the target plane
- `RegisterPassThrough()` costs a life and resets the streak once, before cleanup

## Quick test

Place one prefab instance several metres in front of the camera, assign the camera as Target, and enter Play Mode. It should arc through the target, cost one life, then disappear.

Next: [04 Seeded Spawning](04-Spawning-Blocks.md)
