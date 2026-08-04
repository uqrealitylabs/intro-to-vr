# Easy solution: Claim the rooftop

Instructor copy for `../Task/README.md`.
Applying these on **workshop** makes Easy seams match **done**.
Hidden folder on purpose. Keep it for the presentation build / facilitators.

Answer snippets: `PartA_Tint.answer.cs`, `PartB_ScoreLabel.answer.cs`.
Automated lock: `WorkshopSolutionTests` (Easy_*).

## Goal

Leave fingerprints on the Fight Club ring without breaking hit rules. Two small presentation tweaks only.

## Before you edit

1. Open the project on the workshop branch (or `done` if demoing spoilers).
2. Open `Assets/Scenes/StartMenu.unity` or `Solo.unity`.
3. Press Play once. Confirm keyboard punches work: ASD left, JKL right, Esc pause.
4. Stop Play before editing scripts.

## Quest A: Recolour the ammo

Open `Assets/Scripts/Solo/SoloBootstrap.cs`. Find `CreateBlockTemplate`. Keep the TODO marker and use a bright tint. Reference answer:

```csharp
// TODO: Template tint (Easy Part A)
Material blockMaterial = GlassBlockMesh.CreateGlass(new Color(1f, 0.55f, 0.35f, 0.78f));
```

5. Save. Return to Unity. Wait for compile.
6. Press Play. Blocks should look warmer / different but cues (`O` `>` `<` `^`) must stay readable.

Any bright tint is fine. Fail only if the block goes near-black or fully invisible.

## Quest B: Rename the pride meter

Open `Assets/Scripts/Solo/HitCounter.cs`, `RefreshUI`. Keep LIVES. Reference answer:

```csharp
// TODO: Template scoreboard label (Easy Part B)
m_ScoreText.text =
    $"RING  {score}\nHITS {hitCount}   MISS {missCount}\nLIVES {lives}";
```

5. Save. Play. Top left HUD should show your label and still show lives.

## New script rule

Do not add a new `.cs` file for Easy. If one appears anyway, leave a `// TODO:` at the top saying why.

## Check you are done

1. Play Mode launches with no red Console errors.
2. Blocks still fly and shatter on a good punch.
3. Lives still show on the scoreboard.
4. Tint and label are obvious from the player view.
5. Grep still finds both TODO markers:

```bash
rg "TODO: Template tint \\(Easy Part A\\)|TODO: Template scoreboard label \\(Easy Part B\\)" Assets/Scripts/Solo
```

## Stretch (optional)

In `PauseMenuHost.cs`, rename button labels (`RESUME` / `SETTING` / `MENU`) if you can find them in five minutes. Skip if not.

## Marking

Pass if Play Mode works, both markers exist, tint stays readable, and LIVES still shows.
