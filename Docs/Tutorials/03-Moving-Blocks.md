# 03 — Moving Blocks

## Goals

- Implement Beat Saber–style motion: blocks travel toward the player each frame.
- Destroy blocks that pass the player (a miss).

## Concepts

```text
on enable / when target assigned:
  m_MoveDirection = normalize(playerPosition - blockPosition)   // locked in

each frame:
  blockPosition += m_MoveDirection * speed * deltaTime
  if block has passed player by N meters → Destroy
```

Direction is **cached** so blocks keep flying forward (Beat Saber style) instead of homing and turning around after a miss.

## Editor setup

1. Ensure your Block prefab has **Block Mover**.
2. Set **Speed** to about `3`.
3. You can leave **Target** empty for now — `BlockSpawner` assigns it at runtime.

## Student tasks

1. Copy `Docs/Code/Templates/BlockMover.cs` over `Assets/Scripts/Boxing/BlockMover.cs`.
2. Implement `GetMoveDirection()` and the movement / miss logic in `Update()`.
3. Enter Play Mode, place one Block in front of the camera, assign **Target** to Main Camera, and verify it flies toward you.

## Template code

See [`../Code/Templates/BlockMover.cs`](../Code/Templates/BlockMover.cs).

Key blanks:

```csharp
void Update()
{
    // TODO: move along m_MoveDirection with m_Speed * Time.deltaTime
    // TODO: destroy if past target along that direction
}

void CacheMoveDirection()
{
    // TODO: toward m_Target, or Vector3.back
}
```

## Solution code

See [`../Code/Solutions/BlockMover.cs`](../Code/Solutions/BlockMover.cs) and `Assets/Scripts/Boxing/BlockMover.cs`.

Core idea:

```csharp
// Direction is cached once (OnEnable / when target is assigned) so the block
// keeps flying forward instead of turning around after it passes the player.
transform.position += m_MoveDirection * (m_Speed * Time.deltaTime);

float distanceAlongPath = Vector3.Dot(transform.position - m_Target.position, m_MoveDirection);
if (distanceAlongPath > 0f)
    m_HasPassedTarget = true;

if (m_HasPassedTarget && distanceAlongPath > m_DestroyPastTargetDistance)
    Destroy(gameObject);
```

The cached direction + dot-product check detects when the block has crossed past the player.

## Checkpoint

- [ ] Block moves smoothly toward the camera
- [ ] Block destroys itself after passing the player
- [ ] Speed is tunable in the Inspector

## Next

→ [04 — Spawning Blocks](04-Spawning-Blocks.md)
