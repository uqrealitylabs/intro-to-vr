# 08 — Lanes and Variety (Stretch)

## Goals

- Add left / center / right spawn lanes like rhythm boxing games.
- Understand how `BlockSpawner`’s random offset already adds variety.

## Built-in variety (already in the spawner)

`BlockSpawner` applies `m_RandomSpawnOffset` on X and Y. Raising those values makes punches less predictable without new code.

## Optional: `LanePicker`

Solution script: `Assets/Scripts/Boxing/LanePicker.cs` (also in `Docs/Code/Solutions/`).

```csharp
int lane = Random.Range(-1, 2); // -1, 0, or 1
return lane * m_LaneSpacing;
```

### Editor setup

1. Add **Lane Picker** to the same object as `BlockSpawner` (or a child).
2. Set **Lane Spacing** to `0.5`.

### Student challenge

Extend `SpawnBlock()` so that instead of (or in addition to) continuous random X offset, it uses `LanePicker.GetRandomLaneOffsetX()` for discrete lanes.

**Template sketch** (edit your `BlockSpawner`):

```csharp
// TODO: If a LanePicker is present on this GameObject, add its lane offset to position.x
LanePicker lanes = GetComponent<LanePicker>();
if (lanes != null)
    position.x += lanes.GetRandomLaneOffsetX();
```

Compare with the continuous random approach and discuss trade-offs in class.

## Checkpoint

- [ ] Blocks appear in distinct left / center / right positions
- [ ] Spacing feels comfortable to punch in VR (~0.4–0.6 m)

## Next

→ [09 — Misses and Polish](09-Misses-And-Polish.md)
