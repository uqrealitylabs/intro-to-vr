# Bonus Quest outline (instructor)

Goal: student swaps block and / or glove visuals without breaking hit rules.

## Safe swap path

1. Edit the mesh on the template created in `SoloBootstrap.CreateBlockTemplate`, or swap `FightGloveVisuals` / controller glove mesh.
2. Keep these on the playable root (or a child with a trigger the detector can see):
   - `BlockMover`
   - `BlockHitDetector`
   - Trigger `Collider`
   - Kinematic `Rigidbody`
3. Cue text can stay a child TMP on the front face.
4. Gloves: keep `PunchGlove`. Do not delete it.

## Common failure modes

1. Collider left as non trigger: punches feel sticky.
2. Detector moved to a child without a collider: hits never resolve.
3. Scale so huge the lane arc clips the camera.
4. Opaque black material: enamel cue disappears.

## Accept demo (tried in lab)

1. One correct keyboard hit (ASD / JKL).
2. One deliberate pass through that costs a life (red veil ticks up).
3. End screen still prints a letter grade.
