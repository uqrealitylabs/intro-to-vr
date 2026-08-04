# Medium solution: how to solve the tutorial

Instructor copy. Mirrors `../Task/README.md` with the working answers filled in.
Student task sheet stays clean. This folder stays hidden (dot name).

Answer snippets: `PartA_PatternTest.answer.cs`, `PartB_ThrowSeconds.answer.cs`, `PartC_GradeCopy.answer.cs`.
Automated lock: `WorkshopSolutionTests` (Medium_*).

## Goal

Prove pattern scoring with a test, tune throw timing, and keep the end grade readable.

## Read first (10 minutes)

Skim comments only in:

1. `ScoreState` inside `Assets/Scripts/Solo/BoxingCore.cs`
2. `Assets/Scripts/Solo/BlockMover.cs`
3. `Assets/Scripts/Solo/GameSession.cs`

Python map: `ScoreState` is a score dict. `RegisterHit` is a pure rule. `Update` on `BlockMover` is the game loop body.

## Part A: Prove the pattern maths

1. Open `Assets/Tests/EditMode/BoxingCoreTests.cs` (or rely on `WorkshopSolutionTests`, already green on the presentation build).
2. Add this test (keep the TODO marker in a comment above it):

```csharp
// TODO: student pattern test (Medium Part A)
[Test]
public void StudentPatternSliceAndMissZeroesMultiplier()
{
    var score = new ScoreState();
    score.BeginPattern(4);
    Assert.That(score.RegisterHit(100), Is.EqualTo(25));
    score.RegisterMiss();
    Assert.That(score.Multiplier, Is.Zero);
}
```

3. Save. In Unity: **Window → General → Test Runner → EditMode**.
4. Run the new test. It must be green.
5. Why `25`: pattern length `4`, base `100`, so each cue is `100 / 4`.

## Part B: Tune the throw

1. Open `Assets/Scripts/Solo/BlockSpawner.cs`.
2. Find `m_ThrowSeconds` (near the TODO marker).
3. Set a value in the hittable band `0.7f` to `1.6f`. Reference answer:

```csharp
// TODO: student throw seconds (Medium Part B)
float m_ThrowSeconds = 1.15f;
```

4. Optional: in `SpawnCue`, after `mover.speed` is set, nudge `mover.arcHeight` slightly (for example `0.22f`).
5. Play Solo. Blocks should feel snappier or floatier but still punchable on keyboard.

## Part C: Grade copy

1. Open `Assets/Scripts/Solo/BoxingCore.cs`.
2. Find `GradeReport.FormatSummary`.
3. You may reword lines, but letter, score, hit share, and miss share must remain. Reference answer (shipped text is already valid):

```csharp
// TODO: student grade copy (Medium Part C)
public string FormatSummary()
{
    return $"GRADE {Letter}\n" +
           $"Score {Score}\n" +
           $"Hits {(HitShare * 100f):0.#}%   Miss {(MissShare * 100f):0.#}%";
}
```

4. Play a short round to the end (or KO). Confirm the session text still shows a letter and percentages.

## New script rule

Prefer editing existing files. If a new script is required, tell the tutor and leave a `// TODO:` at the seam.

## Check you are done

1. Pattern test is green.
2. Throw change is obvious in Play Mode.
3. End of round text still shows grade letter and hit / miss percentages.
4. EditMode: run `WorkshopSolutionTests` Medium_* methods green.

## Marking

Fail if the pattern test is missing or red, if throws are unfair (`throwSeconds` below about `0.7f`), or if the grade summary drops letter / shares.
