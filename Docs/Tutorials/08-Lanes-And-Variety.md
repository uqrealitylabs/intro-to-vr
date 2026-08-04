# 08 — Music and Local Multiplayer

## Music selection

The in-ring song picker uses the same liquid-glass accents as the Start Menu (thought bubble, `<` / `>` chevrons, DIFF + LET'S GO). Tracks come from `Resources/StartMenu/soundcloud_tracks.json`; audio streams from the CDN in `Resources/Solo/music_cdn.json` as snake_case `.mp3` files (`Eye Of The Tiger` → `eye_of_the_tiger.mp3`). CDN miss falls back to a generated groove.

## Local challenge mode

Set `GameSession.Mode` to **Local Challenge**. Player one completes the round, then player two receives the same seed and sequence. This gives the workshop a working multiplayer mode without adding cloud accounts or pretending unverified networking is complete.

Online play should later send only host-authoritative seed, start time, block IDs, and accepted scores—not raw hand physics.

Next: [09 — Workshop Task](09-Misses-And-Polish.md)
