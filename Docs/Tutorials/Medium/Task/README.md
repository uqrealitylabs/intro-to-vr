# Medium: Pattern points and throw feel

You know lists and loops from COMP2002 energy. A boxing combo is just a short list of cues. Each correct cue is worth `1 / length` of the combo pot. Miss the pattern and the multiplier drops to 0.

## Read first (10 minutes)

Open these and skim comments only:

1. `ScoreState` inside `Assets/Scripts/Solo/BoxingCore.cs`
2. `BlockMover.cs` (the arc throw)
3. `GameSession.cs` (letter grade at the end)

Python map:

```text
ScoreState  ~  a small class holding score dict fields
RegisterHit ~  pure rule, easy to unit test
BlockMover  ~  each frame moves an object (your game loop body)
```

## Part A: Prove the pattern maths

Open `Assets/Tests/EditMode/BoxingCoreTests.cs`.

Add a test that:

1. Calls `BeginPattern(4)`
2. Registers one hit with base `100`
3. Expects `25` points
4. Registers a miss and expects multiplier `0`

```csharp
// TODO: student pattern test (Medium Part A)
```

Run EditMode tests from Unity Test Runner or your tutor's `tools/scripts/check` path.

## Part B: Tune the throw

In `BlockSpawner`, find `m_ThrowSeconds` (Inspector or the SerializeField default).

Make throws feel snappier or floatier for your song. Keep them hittable.

```csharp
// TODO: student throw seconds (Medium Part B)
```

Optional: nudge `arcHeight` in `SpawnCue` when the mover is configured.

## Part C: Grade copy

In `GradeReport.FormatSummary`, change the wording so it still shows letter, score, hit share, miss share. Keep it readable on the rooftop UI.

```csharp
// TODO: student grade copy (Medium Part C)
```

## New script rule

Need a new script? Tell your tutor. Add `// TODO:` at the customisation seam. Prefer editing `ScoreState` or `BlockMover` over inventing `AwesomeManager.cs`.

## Done when

1. Your new test is green.
2. You can feel the throw change in Play Mode.
3. End of round text still shows a letter grade and percentages.
