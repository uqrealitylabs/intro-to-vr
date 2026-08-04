# Easy: Claim the rooftop

You are not building a calculator with fists. The ring already works. Your job is to make it look like *your* Fight Club so when your lab partner glances over they know whose build is whose.

Same brain you used in COMP1001: find the thing, change one value, check it still runs.

## Warm up (2 minutes)

1. Branch: `workshop`. `done` is spoilers.
2. Play. ASD left glove, JKL right, Esc pause.
3. Punch one block. Miss one on purpose. Feel the red creep in. That is the game. You are only decorating it today.

## Quest A: Recolour the ammo

Those flying slabs are cheap plastic with enamel symbols. Right now they all look like the same icy cyan. Make them yours.

1. Open `Assets/Scripts/Solo/SoloBootstrap.cs`.
2. Find `CreateBlockTemplate` and the `GlassBlockMesh.CreateGlass(...)` colour.
3. Pick a tint that still reads in bright lab lights. Hot pink, mango, toxic green, whatever. Just not "I spilled ink on the camera".
4. Leave the breadcrumb:

```csharp
// TODO: Template tint (Easy Part A)
```

Win condition: from the player view you can tell your blocks from the default without squinting.

## Quest B: Rename the pride meter

The top left readouts already track points, hits, misses, and lives. You are not inventing a score system. You are giving the board a nickname so it feels like a gym chalk board, not an ERP dashboard.

1. Open `Assets/Scripts/Solo/HitCounter.cs` and find `RefreshUI`.
2. Change the `SCORE` word only. Keep `HITS`, `MISS`, and `LIVES` so the board still makes sense.
3. Ideas: `RING`, `CLUB`, `HYPE`, your group code in ALL CAPS (max 8 letters).

```csharp
// TODO: Template scoreboard label (Easy Part B)
```

Win condition: you can read your label in Play Mode and lives still show.

## Rules of the house

- No new `.cs` file unless you leave a `// TODO:` at the top explaining why it exists.
- If Play Mode dies, undo and try a smaller colour change.

## You are done when

1. Play Mode boots clean.
2. Blocks still shatter when you nail them.
3. Lives still show.
4. Your tint and label are obvious across the room.

## Optional cheeky stretch

Rename pause buttons in `PauseMenuHost` if you find them in under five minutes. Otherwise leave it. The rooftop does not care.
