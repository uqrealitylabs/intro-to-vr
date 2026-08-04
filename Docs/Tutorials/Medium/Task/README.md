# Medium: Make the rooftop throw hands

Easy was graffiti. Medium is feel. You are going to prove the combo maths, stop the blocks from floating in like tired pigeons, and make the end of round sound like a result, not a spreadsheet dump.

You already know lists and loops from COMP2002 energy. A boxing combo is just a short list. Each clean cue is `1 / length` of the pot. Botch it and the multiplier drops to zero like your WiFi in the labs.

## Spy on the machinery (10 minutes, comments only)

1. `ScoreState` in `Assets/Scripts/Solo/BoxingCore.cs` (the rules brain)
2. `BlockMover.cs` (the thing that actually flies at your face)
3. `GameSession.cs` (who yells KO or CLEAR at the end)

Python map, no mysticism:

```text
ScoreState   ~  a score dict with methods
RegisterHit  ~  pure function, perfect for a unit test
BlockMover   ~  the body of your game loop
```

## Quest A: Catch the cheat with a test

Do not trust vibes. Force the maths to confess.

1. Open `Assets/Tests/EditMode/BoxingCoreTests.cs`.
2. There is a stub called `TemplatePatternSliceAndMissZeroesMultiplier` that currently taps out with `Inconclusive`.
3. Make it real:

- `BeginPattern(4)`
- one hit with base `100`
- expect `25` points (because `100 / 4`)
- miss, then expect multiplier `0`

```csharp
// TODO: Template pattern test (Medium Part A)
```

4. **Window → General → Test Runner → EditMode**. Green or it did not happen.

## Quest B: Stop the sleepy throws

Right now the template throws are floaty on purpose. You are the rival coach. Tighten them until they feel tossed on the beat.

1. Open `Assets/Scripts/Solo/BlockSpawner.cs`.
2. Find `m_ThrowSeconds` next to the TODO.
3. Put it somewhere your hands can actually win (about `0.7` to `1.6` seconds). Snappy is fun. Unfair is not.

```csharp
// TODO: Template throw seconds (Medium Part B)
```

Optional flex: nudge `mover.arcHeight` in `SpawnCue` so uppercuts have a little more drama.

Win condition: you can feel the difference in Play Mode without needing a stopwatch sermon.

## Quest C: Make the final card smack

End of round already knows your letter grade, score, and hit versus miss share. The template only prints the letter. Finish the roast.

1. Open `GradeReport.FormatSummary` in `BoxingCore.cs`.
2. Keep letter, score, hit share, and miss share on screen. Wording can be yours. Do not delete the numbers.

```csharp
// TODO: Template grade copy (Medium Part C)
```

Win condition: after CLEAR or KO you still see a letter and percentages, not a blank stare.

## House rules

Prefer editing these files over inventing `AwesomeManager.cs`. New script? Leave a `// TODO:` at the top saying why.

## You are done when

1. Your pattern test is green.
2. Throws feel intentional.
3. The end card still shows grade letter and hit / miss shares.
