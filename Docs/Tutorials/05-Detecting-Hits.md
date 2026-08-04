# 05 — Detecting VR Punches

## Add explicit glove identity

Do not infer a hand from a tag or object name.

1. Find the collider that represents the left controller or hand.
2. Add `PunchGlove` and choose **Left**.
3. Repeat for the right collider and choose **Right**.
4. Ensure the glove collider or block has a Rigidbody so trigger messages fire.

`BlockHitDetector` looks up `PunchGlove` on the collider or its parent.

In the supplied rig, expand `XR Origin Hands (XR Rig)`. Use the active objects named `Left Controller` and `Right Controller`, or the tracked `Left Hand` and `Right Hand` objects. The reference bootstrap adds `PunchGlove` and a small Sphere Collider when an active hand object has no collider.

## First-contact rule

When a glove first enters the block trigger, the detector finds the closest point on the block and converts it into block-local coordinates. The dominant axis identifies the touched face:

| Face | Accepted cue |
|---|---|
| Front (`-Z`) | Jab from the displayed hand |
| Left (`-X`) | Left hook |
| Right (`+X`) | Right hook |
| Bottom (`-Y`) | Uppercut from the displayed hand |
| Back or top | Miss |

The detector resolves immediately and disables its collider. Simultaneous controller contacts therefore score at most once.

After resolution, the reference block hides and creates eight detached shards. The shards are presentation only: they have no active colliders and cannot change score or combo state.

## Test matrix

- Correct hand + correct face: score.
- Correct hand + wrong face: miss.
- Wrong hand + correct face: miss.
- Second contact after resolution: ignored.
- Passing the player untouched: one miss.

Use controlled movements. Contact speed is deliberately not graded.

Next: [06 — Score and Combo](06-Hit-Counter.md)
