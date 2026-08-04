# Intro to AR/VR: Fight Club Workshop

Unity 6 rhythm boxing on the Creed rooftop. Plastic cue boxes get thrown at you on the beat. You punch them with red/blue gloves (keyboard or VR). Let three boxes clip you and the world goes red. You are hurt. Then KO.

Built for Aussie uni students who know COMP1001 / COMP2002 style Python and maybe a bit of QTAC stress. You do not need prior Unity. You do need curiosity and a willingness to miss a punch in front of your lab partner.

Facilitator running sheet: [`Flow.md`](Flow.md)  
Lab sheets: [`Docs/README.md`](Docs/README.md)

## Branches

| Branch | What it is |
|---|---|
| `workshop` | **Template.** Playable Fight Club with Easy / Medium / Hard TODO seams left open. |
| `done` | **Completed game.** Same project with every tutorial seam already filled in. |

Lab sheets: `Docs/Tutorials/{Easy,Medium,Hard}/Task/`  
Solve path: each difficulty's hidden `.Solutions/README.md`  

Follow `.Solutions` on `workshop` and the game behaves like `done`.

## Open the project

1. Install Unity `6000.5.6f1` in Unity Hub.
2. Add Android Build Support if you will deploy to a headset.
3. Open this repo folder from Hub.
4. Open `Assets/Scenes/StartMenu.unity` (or `Solo` / `Multiplayer`).
5. Wait for compile, press **Play**.
6. Pick Solo or Multiplayer, then a track. Punch.

`SoloBootstrap` builds the ring, boxes, gloves, HUD, injury veil, and round at runtime.

## Controls

### Desktop (first class, not a fallback)

| Input | Action |
|---|---|
| `A` `S` `D` | Left glove: jab / hook / uppercut |
| `J` `K` `L` | Right glove: jab / hook / uppercut |
| Right mouse drag | Look around the rooftop |
| `Esc` | Pause (Resume / Setting / Menu) |

You should see red (left) and blue (right) gloves on screen throw when you press the keys.

### VR

| Input | Action |
|---|---|
| Controller / hand collider | Punch the matching face of a box |
| Trigger | Also fires a reach punch from that hand |
| Start / menu | Pause |

Keep swings compact. Seated play is fine. Clear the carpet.

## Cues (how to hit a box)

Each box shows one symbol on thick enamel plastic:

| Symbol | Meaning | Hit with | Face / motion |
|---|---|---|---|
| `O` | Jab (straight) | Either hand | Front face |
| `>` | Left hook | Left glove only | Left face |
| `<` | Right hook | Right glove only | Right face |
| `^` | Uppercut | Either hand | Upward / bottom |

First contact resolves the box. Correct hit scores a slice of the current boxing pattern. Wrong punch zeroes the multiplier. A box that sails past you costs a **life**.

### Lives and injury

- You start with **3 lives**.
- Each pass through costs one life. The screen tints redder.
- At **0 lives** the veil goes blood red, you look injured, and the round ends **KO**.
- Surviving the chart still earns a letter grade plus hit / miss share (Beat Saber vibes).

### Pattern scoring (short version)

A combo like One Two has length 2. Each correct cue is worth about `1 / length` of the pot, times your multiplier. Miss and the multiplier drops to **0**.

## Project structure

```text
Assets/
  Scenes/                 StartMenu, Solo, Multiplayer
  Scripts/
    StartMenu/            Ring lobby, mode cards, mannequins
    Solo/                 Fight rules, spawn, gloves, charts, HUD
    Multiplayer/          Local challenge boot (same seed / chart)
  Resources/Solo/         music_cdn.json, Charts/, visuals
  Prefabs/                Shared prefabs (rooftop, boxing kit)
  Tests/EditMode/         Pure rule tests (no headset required)
Docs/
  README.md               Workshop hub
  Tutorials/              Numbered lessons + Easy/Medium/Hard tasks
  Code/                   Templates and timing exercise
Flow.md                   Facilitator demo script (Scopes, XR Origin, …)
Packages/                 URP, XR, Input System, TMP, …
ProjectSettings/          Unity project config
tools/scripts/check       Format / structure gate
```

### Scripts the Template quests touch most

| Script | Job |
|---|---|
| `BoxingCore.cs` | Pure rules: cues, combos, score, lives, grade |
| `BlockSpawner.cs` | Throws boxes on lanes / chart times |
| `BlockMover.cs` | Arc flight toward the player |
| `BlockHitDetector.cs` | Glove contact and resolve |
| `HitCounter.cs` | Scoreboard + lives UI |
| `FightGloveVisuals.cs` | Visible desktop gloves |
| `InjuryFeedback.cs` | Red hurt veil after boxes hit you |
| `GameSession.cs` | Round flow, KO, letter grade |
| `PunchInput.cs` | ASD / JKL and VR trigger reach |
| `PunchGlove.cs` | Which hand owns a collider |

Python brain map: `ScoreState` is your score dict. `Update()` is the game loop body. A Scene is the loaded level. XR Origin is the player root in VR.

## Workshop paths

| Path | Folder |
|---|---|
| Easy | [`Docs/Tutorials/Easy/Task`](Docs/Tutorials/Easy/Task/README.md) |
| Medium | [`Docs/Tutorials/Medium/Task`](Docs/Tutorials/Medium/Task/README.md) |
| Hard | [`Docs/Tutorials/Hard/Task`](Docs/Tutorials/Hard/Task/README.md) |

If you add a **new** `.cs` file, leave a `// TODO:` at the edit seam so it stays searchable. Prefer small edits on the files above.

### Bonus Quest

Swap box and / or glove meshes to any asset you like. Keep `BlockHitDetector`, `BlockMover`, trigger collider, and `PunchGlove`. Details in `Flow.md`.

## What works in the finished build

- Seeded boxing combinations and song chart schedules
- Five lane arc throws with thick enamel cue symbols
- Visible gloves punching boxes (desktop) / VR glove colliders
- Score, pattern progress, multiplier, lives
- Red injury veil; KO after three clips
- End screen letter grade with hit / miss share
- CDN music picker (`Resources/Solo/music_cdn.json`)
- EditMode tests and CI checks

Online matchmaking is not bundled. Issue drafts: [`Docs/Issue-Drafts.md`](Docs/Issue-Drafts.md).

## Customise without breaking the fight

- Retint plastic in `SoloBootstrap.CreateBlockTemplate` (see Easy task TODO)
- Replace glove or box mesh; keep components listed in Bonus Quest
- Host cleared `.mp3` files on the R2 CDN using snake_case titles
- Nudge throw seconds or grade thresholds (Medium / Hard tasks)

## Verification

Run EditMode tests from **Window → General → Test Runner**.  
Repo gate: `bash tools/scripts/check`.

For GameCI with Unity Personal, set `UNITY_LICENSE`, `UNITY_EMAIL`, and `UNITY_PASSWORD` as Actions secrets. Tagged release builds stay blocked until `RELEASE_READY` is `true`.

## Safety

Clear play space. Seated option on. No hard punches. Stop word. Keyboard is a full path, not a punishment.
