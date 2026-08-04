# Song charts

JSON charts live under `Assets/Resources/Solo/Charts/` (`.json` only — do not put README files there; Unity loads every TextAsset).

```json
{
  "trackUrl": "https://cdn.local/eye_of_the_tiger",
  "displayName": "Eye Of The Tiger",
  "duration": 60,
  "notes": [
    { "time": 2.0, "hand": "left", "punch": "jab" },
    { "time": 2.5, "hand": "right", "punch": "hook" },
    { "time": 3.0, "hand": "left", "punch": "uppercut" }
  ]
}
```

- `hand`: `left` | `right`
- `punch`: `jab` | `hook` | `uppercut`
- `time`: seconds from song start

Tracks without a matching JSON file get a seeded fallback groove at 120 BPM.
