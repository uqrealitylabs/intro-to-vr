# Hard solution: how to solve the tutorial

Instructor copy. Mirrors `../Task/README.md` with the working answers filled in.
Student task sheet stays clean. This folder stays hidden (dot name).

Answer snippets: `PartA_Lives.answer.cs`, `PartB_GradeThresholds.answer.cs`, `PartC_MissBanner.answer.cs`.
Bonus notes: `BonusQuest.md`.
Automated lock: `WorkshopSolutionTests` (Hard_*).

## Goal

Tune lives and KO feel, keep grade thresholds honest with tests, and make a broken streak obvious on the HUD.

## Context for students

Blocks that pass you cost lives. At zero lives, `GameSession` ends with `KO` and a letter grade. Accuracy is hits over hits plus misses.

## Part A: Life pressure

1. Open `Assets/Scripts/Solo/BoxingCore.cs`.
2. Find `ScoreState.DefaultLives` and the TODO marker.
3. Chill lab answer (recommended):

```csharp
// TODO: student starting lives (Hard Part A)
public const int DefaultLives = 5;
```

Chaos hour alternate: `2`. Shipped default before the student edit is `3`.

4. Save. Play Solo. Let three or five boxes pass you (depending on the value you set) without punching.
5. Confirm the screen goes redder each clip, then end text shows `KO` plus a grade block.

`LoseLife` must stay as is. Only change the constant.

## Part B: Grade thresholds

1. Still in `BoxingCore.cs`, find `GradeReport.From` and the TODO marker.
2. Keep the shipped ladder unless the whole cohort is stuck on `E`. Verified shipped answer:

```csharp
// TODO: student grade thresholds (Hard Part B)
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

## Part C: Miss banner

1. Open `Assets/Scripts/Solo/HitCounter.cs`.
2. Find `RefreshUI` and the Hard Part C TODO.
3. Reference answer (already wired on the presentation build via `MissBannerTag`):

```csharp
// TODO: student miss banner (Hard Part C)
string missTag = HitCounter.MissBannerTag(multiplier, missCount);
// same as:
// string missTag = multiplier <= 0 && missCount > 0 ? "\nSTREAK BROKEN" : string.Empty;
m_ComboText.text = $"{title}\n{combo}  ×{multiplier}\nPATTERN {step}/{len}{missTag}";
```

4. Play. Land a few hits, then miss on purpose. HUD should show `STREAK BROKEN` when multiplier is `0` and misses are above zero.

## Bonus Quest (optional)

Full outline: `BonusQuest.md`.

Short path:

1. Swap the block mesh in `SoloBootstrap.CreateBlockTemplate` and / or glove mesh under `FightGloveVisuals` / controller gloves.
2. Keep `BlockMover`, `BlockHitDetector`, trigger collider, kinematic Rigidbody, and `PunchGlove`.
3. Demo: one good keyboard hit, one life loss, grade still prints.
4. If they add a new script, they tell the tutor and leave a `// TODO:` at the seam.

## Check you are done

1. You can KO yourself and see `KO` plus grade text.
2. Grade tests match your thresholds.
3. Miss state is obvious on the HUD (`STREAK BROKEN`).
4. EditMode: Hard_* methods in `WorkshopSolutionTests` are green.

## Marking

Pass if KO works, tests match thresholds, and the miss banner appears after a broken streak. Bonus Quest is extra credit, not required for Hard.
