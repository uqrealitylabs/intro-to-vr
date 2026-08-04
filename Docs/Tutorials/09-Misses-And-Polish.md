# 09 — Workshop Task: Timing Grades

This medium task adds rhythm accuracy without changing VR and PC input separately.

## Brief

Create a pure `TimingJudge` that receives absolute timing error in seconds and returns:

| Error | Grade | Base points |
|---:|---|---:|
| `≤ 0.05` | Perfect | 115 |
| `≤ 0.10` | Great | 100 |
| `≤ 0.15` | Good | 70 |
| `> 0.15` | Miss | 0 |

The core task ends at the tested judge. Scene integration is a stretch task so the exercise fits the workshop slot.

## Work in layers

1. In Unity's Project window, select `Docs/Code/Templates/TimingJudge.cs` and `TimingJudgeTests.cs`.
2. Copy both files into `Assets/Tests/EditMode/`. They now belong to the existing EditMode test assembly.
3. Complete the TODOs in the copied `TimingJudge.cs` without using Unity scene APIs.
4. Open **Window → General → Test Runner → EditMode** and run `TimingJudgeTests`.
5. Confirm all six boundary cases pass; do not change the tests to make a wrong implementation green.

## Stretch: connect it to play

1. Store each cue's scheduled time in the spawner.
2. Compare actual contact time with scheduled time in one place.
3. Pass non-miss base points into `HitCounter.RegisterHit(basePoints)`; call `RegisterMiss()` for Miss.
4. Show grade text without changing the core thresholds.

## Acceptance criteria

- Exact boundaries return the documented grade.
- Negative input is handled by absolute value.
- Existing deterministic tests still pass.

Stretch acceptance: VR and PC use the same judge, multiplier applies after base score, and a timing miss cannot score twice.

Compare only after trying: `Docs/Code/Solutions/TimingJudge.cs`.

Next: [10 — Instructor Guide](10-Instructor-Guide.md)
