# 05 — Detecting Hits

## Goals

- Detect when a punch collider tagged `Glove` overlaps a block.
- Register the hit once, then destroy the block.
- Connect detection to the score system (`HitCounter`).

## Concepts

Unity calls `OnTriggerEnter(Collider other)` when another collider enters a **trigger**.

```text
OnTriggerEnter(other):
  if already hit → ignore
  if other.tag != "Glove" → ignore
  mark hit, notify HitCounter, Destroy(block)
```

## Editor setup

### Glove colliders on controllers / hands

1. Find your XR Origin controller objects (or hand visuals used for interaction).
2. Add a **Sphere Collider** (small radius, e.g. `0.08`) on each hand / controller tip.
3. Enable **Is Trigger** on that collider **or** keep it solid — either works if the **block** is the trigger. Easiest: block = trigger, glove = non-trigger with Rigidbody.
4. Set the GameObject’s **Tag** to `Glove` (created in Tutorial 02).
5. Ensure a **Rigidbody** exists on the glove object (or a parent XR controller). Kinematic is fine.

### Block prefab

Confirm `BlockHitDetector` is on the prefab and **Glove Tag** is `Glove`.

## Student tasks

1. Copy `Docs/Code/Templates/BlockHitDetector.cs` over `Assets/Scripts/Boxing/BlockHitDetector.cs`.
2. Implement `OnTriggerEnter` and `RegisterHit`.
3. Temporarily add a `HitCounter` empty object to the scene (full UI in Tutorial 06) so hits can register.
4. Punch a block in Play Mode — it should disappear.

## Template code

See [`../Code/Templates/BlockHitDetector.cs`](../Code/Templates/BlockHitDetector.cs).

```csharp
void OnTriggerEnter(Collider other)
{
    // TODO: tag check, RegisterHit, Destroy
}

void RegisterHit()
{
    // TODO: HitCounter.Instance?.RegisterHit()
}
```

## Solution code

See [`../Code/Solutions/BlockHitDetector.cs`](../Code/Solutions/BlockHitDetector.cs).

```csharp
if (m_HasBeenHit)
    return;

if (!other.CompareTag(m_GloveTag))
    return;

m_HasBeenHit = true;
RegisterHit();

if (m_DestroyOnHit)
    Destroy(gameObject);
```

## Checkpoint

- [ ] Punching a block destroys it
- [ ] Touching a block with a non-`Glove` collider does nothing
- [ ] Each block only scores once (`m_HasBeenHit`)

## Next

→ [06 — Hit Counter](06-Hit-Counter.md)
