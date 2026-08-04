// VERIFIED Medium Part A answer (instructor).
// Paste into Assets/Tests/EditMode/BoxingCoreTests.cs or rely on WorkshopSolutionTests.
// Run: Window → General → Test Runner → EditMode → WorkshopSolutionTests

using NUnit.Framework;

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
