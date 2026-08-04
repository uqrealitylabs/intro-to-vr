# Hard: Bleed, grade, swagger

This is the "I actually opened the call stack" tier. Still not a thesis. Still meant to be fun.

You already have punches, patterns, and a board that brags. Hard is about pressure: how fast the rooftop kills you, how mean the letter grades are, and whether a broken streak feels like a gut punch.

## What the ring already does

Miss a block on purpose and it clips you. Lives drop. Screen goes redder. At zero you KO and still get a letter grade based on hit share versus miss share. That distribution is the tiny Beat Saber style report card. You are tuning the drama, not inventing accounting software.

## Quest A: Set the blood budget

1. Open `ScoreState` in `Assets/Scripts/Solo/BoxingCore.cs`.
2. `DefaultLives` starts at `3`.
3. Chill lab: try `5`. Chaos hour: try `2`. Keep `LoseLife` alone. Only the constant.

```csharp
// TODO: Template starting lives (Hard Part A)
```

4. Play. Let boxes eat you. Confirm `KO` and the grade block still show up.

Win condition: dying on purpose feels like a choice you made, not a mystery crash.

## Quest B: Fix the report card curve

1. In the same file, find `GradeReport.From` and the letter ladder.
2. Nudge thresholds so a normal clear lands on `A` or `B`, not a parade of `E`s that makes everyone hate Unity.
3. Update or add a unit test that locks *your* ladder. Thresholds without tests are just opinions.

```csharp
// TODO: Template grade thresholds (Hard Part B)
```

Win condition: EditMode agrees with the curve you shipped.

## Quest C: Make a miss feel personal

The combo panel already shows pattern step. When your multiplier dies, the board should say so without a TED talk.

1. Open `HitCounter.RefreshUI`.
2. When multiplier is `0` and you have misses, show a short sting (text only). Tasteful. No rainbow crime.

```csharp
// TODO: Template miss banner (Hard Part C)
```

Win condition: land a few hits, whiff on purpose, and the HUD calls you out.

## Bonus Quest: Fashion week on the rooftop

Swap the block mesh and / or gloves to any asset you like (Asset Store, Blender export, cursed rubber duck).

Keep the fight brain attached:

- `BlockMover`, `BlockHitDetector`, trigger collider, kinematic Rigidbody
- `PunchGlove` on gloves

Write a three line lab note: mesh used, components kept, proof (screenshot or 10 second clip).

New script? Leave a `// TODO:` at the seam saying why. Details also live in `Flow.md` under Bonus Quest.

## You are done when

1. You can KO yourself and still get a grade.
2. Tests match your thresholds.
3. A dead streak is obvious on the HUD.
4. (Bonus) Your custom look still punches clean.
