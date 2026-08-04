# Easy: Make it yours (without breaking the fight)

Welcome. You already survived COMP1001 style thinking. Unity is just objects with little scripts glued on.

This task is small on purpose. You are not rewriting Beat Saber. You are leaving fingerprints on a finished ring.

## Before you edit

1. Open the project on the branch your tutor names (often a workshop branch). The `done` branch is the spoilers build.
2. Press Play once on keyboard. ASD is left hand. JKL is right hand. Esc pauses.
3. In Hierarchy, find the punch block template and the score text. Click around. Curiosity is free.

## What you will change

Two tiny presentation tweaks. Rules stay put.

### Part A: Plastic tint

Open `Assets/Scripts/Solo/SoloBootstrap.cs` and find `CreateBlockTemplate`.

Find the `GlassBlockMesh.CreateGlass(...)` colour.

Change it to a tint you like (still mostly bright so cues stay readable).

Leave a marker so your tutor can grep your work:

```csharp
// TODO: student tint (Easy Part A)
```

### Part B: Scoreboard wording

Open `Assets/Scripts/Solo/HitCounter.cs` and find `RefreshUI`.

Change the score line label from `SCORE` to something that still fits (examples: `PTS`, `RING`, your lab group name in ALL CAPS under 8 letters).

```csharp
// TODO: student scoreboard label (Easy Part B)
```

## New script rule

If you invent a brand new `.cs` file, tell your tutor before you sink an hour into it. Put a `// TODO:` at the top explaining why the new file exists. Most Easy work does not need a new file.

## Check you are done

1. Play Mode still launches.
2. Blocks still fly and shatter on a good punch.
3. Lives still show on the scoreboard.
4. Your tint and label are obvious from the player view.

## Stretch (optional, still Easy)

Rename the pause button labels in the pause UI host if you can find them without panic. If you cannot find them in five minutes, stop. That is fine.
