# Medium solutions (instructor)

## Part A test sketch

```csharp
[Test]
public void StudentPatternSliceAndMissZeroesMultiplier()
{
    // TODO: student pattern test (Medium Part A)
    var score = new ScoreState();
    score.BeginPattern(4);
    Assert.That(score.RegisterHit(100), Is.EqualTo(25));
    score.RegisterMiss();
    Assert.That(score.Multiplier, Is.Zero);
}
```

Note: the `done` branch already ships a similar test (`PatternHitAwardsOneSliceAndPassThroughCostsLife`). Students on a stripped workshop branch may need to write this themselves.

## Part B

`m_ThrowSeconds` around `1.0f` to `1.6f` is the sweet band. Below `0.7f` becomes unfair on keyboard.

## Part C

Any clear summary string is fine if it still exposes letter, score, and both shares.
