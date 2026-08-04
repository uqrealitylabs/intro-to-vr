# Hard: Lives, KO, and a grade that means something

This is the "you actually read the call stack" tier. Still not a thesis. Still fun.

## Context

Blocks that pass you cost lives. At zero lives, `GameSession` ends the turn with a KO line and a letter grade. Accuracy is hits over hits plus misses. The UI shows hit share and miss share like a tiny probability distribution.

## Part A: Life pressure

In `ScoreState`, default lives is `3`.

Change starting lives to `5` for a chill lab, or `2` for chaos hour. Keep `LoseLife` behaviour.

```csharp
// TODO: student starting lives (Hard Part A)
```

Play until you die on purpose. Confirm the end text says `KO` and still prints the grade block.

## Part B: Grade thresholds

In `GradeReport.From`, the letter thresholds are plain if ladder.

Nudge them so your cohort's average clear lands on `A` or `B`, not a sea of `E`.

Add or adjust a unit test that locks your new thresholds.

```csharp
// TODO: student grade thresholds (Hard Part B)
```

## Part C: Pattern aware UI

`HitCounter.RefreshUI` already shows `PATTERN step/length`.

Make the combo title flash something obvious when `multiplier` is `0` after a miss (text only is enough). Keep it tasteful. No rainbow crime.

```csharp
// TODO: student miss banner (Hard Part C)
```

## Bonus Quest (same session or take home)

Swap boxes and / or gloves to an asset of your choice.

Rules are in `Flow.md` under Bonus Quest. Write a short lab note:

1. What mesh you used
2. Which components you kept
3. Screenshot or 10 second phone clip

If you add a new script for the swap, tell your tutor and leave `// TODO:` at the seam.

## Done when

1. You can KO yourself and see the grade.
2. Tests cover your threshold change.
3. Miss state is obvious on the HUD.
