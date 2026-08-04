# Unity Boxing Workshop

This workshop teaches Unity through a small rhythm boxing game students can see, hear, and punch. The `done` branch is the complete game. Lab tasks add small things on top.

Audience vibe: Aussie uni students who know COMP1001 / COMP2002 style Python and maybe QTAC stress. Facilitator script: [`../Flow.md`](../Flow.md).

## Choose a difficulty

| Path | Folder | Best for |
|---|---|---|
| Easy | [Tutorials/Easy/Task](Tutorials/Easy/Task/README.md) | New to Unity. Tint, labels, find components. |
| Medium | [Tutorials/Medium/Task](Tutorials/Medium/Task/README.md) | Pattern maths, throw feel, grade copy, tests. |
| Hard | [Tutorials/Hard/Task](Tutorials/Hard/Task/README.md) | Lives, KO, grade thresholds, Bonus Quest assets. |

Instructor answers sit in each difficulty's hidden `.Solutions/` folder. Students stay out during the lab.

If you create a new script, tell your tutor and leave a `// TODO:` at the edit seam so it stays searchable.

## Choose a route (legacy track)

| Route | Best for | Expected work |
|---|---|---|
| Guided | New programmers and non STEM students | Follow editor steps, explain each component, customise assets |
| Builder | First to third year Engineering or CS | Complete selected TODOs, inspect the rules core, run tests |
| Extension | Confident Unity/C# students | Timing task, online mode proposal, Bonus Quest |

Students may switch routes at any checkpoint.

## Three hour plan

| Time | Activity | Checkpoint |
|---:|---|---|
| 0:00 | Welcome, safety, demo reel from Flow.md | Project opens without compile errors |
| 0:20 | Easy task | One visual change ships in Play Mode |
| 0:50 | Medium task | Pattern test green, throw feels intentional |
| 1:30 | Break | Wipe headsets |
| 1:40 | Hard task or Bonus Quest | KO path or asset swap demoed |
| 2:25 | Showcase | Students explain one design decision |
| 2:55 | Exit ticket | Seed, shared rules, verified vs vibes |

## Lessons

| Lesson | Outcome |
|---|---|
| [00 Overview](Tutorials/00-Course-Overview.md) | Game loop, difficulties, safety |
| [01 Project tour](Tutorials/01-Project-Tour.md) | Find the core, adapters, tests, assets |
| [02 Block prefab](Tutorials/02-Create-Block-Prefab.md) | Build one correctly oriented cue block |
| [03 Movement](Tutorials/03-Moving-Blocks.md) | Move and expire blocks safely |
| [04 Seeded spawning](Tutorials/04-Spawning-Blocks.md) | Generate repeatable combo rounds |
| [05 VR contact](Tutorials/05-Detecting-Hits.md) | Map first contact cube faces to punches |
| [06 Score and combo](Tutorials/06-Hit-Counter.md) | Hits, misses, pattern slices, lives, grade |
| [07 Scene wiring](Tutorials/07-Scene-Wiring.md) | Assemble the playable PC/VR scene |
| [08 Music and local play](Tutorials/08-Lanes-And-Variety.md) | CDN music picker and two player turns |
| [09 Workshop task](Tutorials/09-Misses-And-Polish.md) | Timing grades with tests |
| [10 Instructor guide](Tutorials/10-Instructor-Guide.md) | Prepare, facilitate, assess, recover |

## Code workflow

Working reference code lives in `Assets/Scripts/{StartMenu,Solo,Multiplayer}/`. Student templates live in [`Code/`](Code/). Do not replace working files during the workshop. Edit a branch, one TODO at a time, and use the diff to discuss what changed.

## Safety and access

Clear play space. Seated option. Keyboard is first class. Stop word. No hard punches.
