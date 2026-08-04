# Bonus Quest outline (instructor)

Goal: student swaps block and / or glove visuals without breaking hit rules.

## Safe swap path

1. Duplicate the punch block template GameObject or edit the mesh on the template created in `SoloBootstrap.CreateBlockTemplate`.
2. Keep these components on the playable root (or a child with a trigger collider the detector can see):
   - `BlockMover`
   - `BlockHitDetector`
   - Trigger `Collider`
   - Kinematic `Rigidbody`
3. Cue text can stay a child TMP on the front face.
4. Gloves: replace mesh under the hand visuals used by `PunchGlove`. Do not delete `PunchGlove`.

## Common failure modes

1. Collider left as non trigger: punches feel sticky.
2. Detector moved to a child without a collider: hits never resolve.
3. Scale so huge the lane arc clips the camera.
4. Opaque black material: enamel cue disappears.

## Accept demo

One correct keyboard hit, one deliberate pass through that costs a life, end screen still grades.
