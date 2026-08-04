# 06 Score, Combo, Lives, and Grade

`ScoreState` holds values. `HitCounter` displays them. Keeping rules out of TextMeshPro code makes the multiplier easy to test.

## Rules

| Combo after hit | Multiplier | Notes |
|---:|---:|---|
| 0 | `x0` | After a miss. Streak is dead. |
| 1 to 10 | `x1` | |
| 11 to 20 | `x2` | |
| 21 to 30 | `x3` | |
| 31+ | `x4` | |

Pattern scoring: if the current boxing pattern has length `N`, each correct cue awards about `basePoints / N` times the multiplier. Miss resets pattern step and sets multiplier to 0.

Pass through (block clips past you): lose a life and reset the streak. At 0 lives the round ends KO.

End of round: `GradeReport` builds a letter grade plus hit share and miss share.

## Scene setup

1. Choose **GameObject → UI → Text - TextMeshPro**. Unity creates a Canvas if one is missing.
2. Rename the label `Score`, anchor it top left, and duplicate it as `Combo`.
3. Add `HitCounter` to the Canvas.
4. Drag the `Score` label into **Score Text** and `Combo` into **Combo Text**.
5. Keep one `HitCounter` in the scene. It is the active round score source.

The reference bootstrap creates this HUD at runtime. These steps are for the build it yourself route.

## Read the tests

Open `Assets/Tests/EditMode/BoxingCoreTests.cs` and find:

- `ComboMultiplierIncreasesAndMissResetsIt`
- `PatternHitAwardsOneSliceAndPassThroughCostsLife`
- `GradeReportUsesHitMissShare`

Next: [07 Scene Wiring](07-Scene-Wiring.md)
