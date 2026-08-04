# Hard solution: Bleed, grade, swagger

Instructor copy for `../Task/README.md`.
Applying these on **workshop** makes Hard seams match **done**.
Hidden folder on purpose.

Answer snippets: `PartA_Lives.answer.cs`, `PartB_GradeThresholds.answer.cs`, `PartC_MissBanner.answer.cs`.
Bonus notes: `BonusQuest.md`.
Automated lock: `WorkshopSolutionTests` (Hard_*).

## Goal

Tune lives and KO feel, keep grade thresholds honest with tests, and make a broken streak obvious on the HUD.

## Context

Blocks that pass you cost lives. At zero lives, `GameSession` ends with `KO` and a letter grade. Accuracy is hits over hits plus misses.

## Quest A: Set the blood budget

In `ScoreState`, chill lab answer:

```csharp
// TODO: Template starting lives (Hard Part A)
public const int DefaultLives = 5;
```

Chaos hour alternate: `2`. Template default before the edit is `3`.

4. Save. Play Solo. Let three or five boxes pass you (depending on the value you set) without punching.
5. Confirm the screen goes redder each clip, then end text shows `KO` plus a grade block.

`LoseLife` must stay as is. Only change the constant.

## Quest B: Fix the report card curve

Shipped ladder (keep tests green unless the cohort is drowning in `E`):

```csharp
// TODO: Template grade thresholds (Hard Part B)
string letter =
    accuracy >= 0.98f ? "SSS" :
    accuracy >= 0.94f ? "SS" :
    accuracy >= 0.88f ? "S" :
    accuracy >= 0.78f ? "A" :
    accuracy >= 0.65f ? "B" :
    accuracy >= 0.50f ? "C" :
    accuracy >= 0.35f ? "D" : "E";
```

3. If you soften the ladder, update the grade tests in the same change. Never leave thresholds and tests disagreeing.
4. Run EditMode tests. `WorkshopSolutionTests.Hard_ShippedGradeThresholdsMatchSolutionsReadme` must stay green for the shipped ladder.

## Quest C: Make a miss feel personal

In `HitCounter.MissBannerTag` (called from `RefreshUI`):

```csharp
// TODO: Template miss banner (Hard Part C)
public static string MissBannerTag(int multiplierValue, int misses)
{
    return multiplierValue <= 0 && misses > 0 ? "\nSTREAK BROKEN" : string.Empty;
}
```

4. Play. Land a few hits, then miss on purpose. HUD should show `STREAK BROKEN` when multiplier is `0` and misses are above zero.

## Bonus Quest (optional)

Full outline: `BonusQuest.md`.

Short path:

1. Swap the block mesh in `SoloBootstrap.CreateBlockTemplate` and / or glove mesh under `FightGloveVisuals` / controller gloves.
2. Keep `BlockMover`, `BlockHitDetector`, trigger collider, kinematic Rigidbody, and `PunchGlove`.
3. Demo: one good keyboard hit, one life loss, grade still prints.
4. If a new script appears, leave a `// TODO:` at the seam saying why.

## Check you are done

1. You can KO yourself and see `KO` plus grade text.
2. Grade tests match your thresholds.
3. Miss state is obvious on the HUD (`STREAK BROKEN`).
4. EditMode: Hard_* methods in `WorkshopSolutionTests` are green.

## Marking

Pass if KO works, tests match thresholds, and the miss banner appears after a broken streak. Bonus Quest is extra credit, not required for Hard.
