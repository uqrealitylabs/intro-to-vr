# Medium solution: Make the rooftop throw hands

Instructor copy for `../Task/README.md`.
Applying these on **workshop** makes Medium seams match **done**.
Hidden folder on purpose.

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

## Quest A: Catch the cheat with a test

Fill `TemplatePatternSliceAndMissZeroesMultiplier` in `BoxingCoreTests.cs` (remove `Inconclusive`). Reference:

```csharp
// TODO: Template pattern test (Medium Part A)
[Test]
public void TemplatePatternSliceAndMissZeroesMultiplier()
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

## Quest B: Stop the sleepy throws

In `BlockSpawner`, replace the floaty Template `2.4f` with a value in the `0.7f` to `1.6f` band. Reference:

```csharp
// TODO: Template throw seconds (Medium Part B)
float m_ThrowSeconds = 1.15f;
```

4. Optional: in `SpawnCue`, after `mover.speed` is set, nudge `mover.arcHeight` slightly (for example `0.22f`).
5. Play Solo. Blocks should feel snappier or floatier but still punchable on keyboard.

## Quest C: Make the final card smack

`GradeReport.FormatSummary` must keep letter, score, hit share, miss share. Reference:

```csharp
// TODO: Template grade copy (Medium Part C)
public string FormatSummary()
{
    return $"GRADE {Letter}\n" +
           $"Score {Score}\n" +
           $"Hits {(HitShare * 100f):0.#}%   Miss {(MissShare * 100f):0.#}%";
}
```

4. Play a short round to the end (or KO). Confirm the session text still shows a letter and percentages.

## New script rule

Prefer editing existing files. If a new script is required, leave a `// TODO:` at the seam saying why.

## Check you are done

1. Pattern test is green.
2. Throw change is obvious in Play Mode.
3. End of round text still shows grade letter and hit / miss percentages.
4. EditMode: run `WorkshopSolutionTests` Medium_* methods green.

## Marking

Fail if the pattern test is missing or red, if throws are unfair (`throwSeconds` below about `0.7f`), or if the grade summary drops letter / shares.
