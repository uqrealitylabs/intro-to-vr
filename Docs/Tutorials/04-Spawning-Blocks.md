# 04 — Spawning Blocks

## Goals

- Spawn a new block about **every 1 second**.
- Wire each spawned block’s `BlockMover.target` to the player.
- Optionally jitter spawn position on X/Y so punches are not identical.

## Concepts

```text
m_Timer += Time.deltaTime
if m_Timer >= m_SpawnInterval:
    m_Timer = 0
    Instantiate(blockPrefab)
    assign BlockMover.target = player
```

## Editor setup

1. Create an empty GameObject named `BlockSpawner`.
2. Place it **2–4 meters in front of** the XR Origin / player, at about chest height.
3. Add component **Block Spawner**.
4. Assign:
   - **Block Prefab** → your `Block` prefab
   - **Spawn Interval** → `1`
   - **Spawn Point** → this transform (or leave empty)
   - **Player Target** → Main Camera or XR Origin camera
5. Optional: set **Random Spawn Offset** to `(0.4, 0.3)`.

## Student tasks

1. Copy `Docs/Code/Templates/BlockSpawner.cs` over `Assets/Scripts/Boxing/BlockSpawner.cs`.
2. Implement the timer in `Update()`.
3. Implement `SpawnBlock()` (`Instantiate` + assign target).
4. Press Play — a new block should appear roughly once per second and fly toward you.

## Template code

See [`../Code/Templates/BlockSpawner.cs`](../Code/Templates/BlockSpawner.cs).

```csharp
void Update()
{
    // TODO: accumulate time, spawn when interval elapsed
}

public void SpawnBlock()
{
    // TODO: randomize position, Instantiate, set BlockMover.target
}
```

## Solution code

See [`../Code/Solutions/BlockSpawner.cs`](../Code/Solutions/BlockSpawner.cs).

```csharp
m_Timer += Time.deltaTime;
if (m_Timer < m_SpawnInterval)
    return;

m_Timer = 0f;
SpawnBlock();
```

```csharp
Vector3 position = m_SpawnPoint.position;
position.x += Random.Range(-m_RandomSpawnOffset.x, m_RandomSpawnOffset.x);
position.y += Random.Range(-m_RandomSpawnOffset.y, m_RandomSpawnOffset.y);

GameObject block = Instantiate(m_BlockPrefab, position, m_SpawnPoint.rotation);

if (block.TryGetComponent(out BlockMover mover) && m_PlayerTarget != null)
    mover.target = m_PlayerTarget;
```

## Checkpoint

- [ ] Blocks spawn ~every second
- [ ] Each block moves toward the player
- [ ] Missing prefab logs a clear warning

## Next

→ [05 — Detecting Hits](05-Detecting-Hits.md)
