# 06 — Hit Counter

## Goals

- Keep a running count of successful punches.
- Display the score with TextMeshPro.
- Use a simple singleton so any `BlockHitDetector` can find the counter.

## Concepts

```text
HitCounter.Instance.RegisterHit()
  → m_HitCount++
  → scoreText = "Hits: " + count
```

A singleton is enough for this intro game. (Later courses can replace it with events / ScriptableObjects.)

## Editor setup

### 1. Counter object

1. Create empty GameObject `HitCounter`.
2. Add component **Hit Counter**.

### 2. World-space score UI (VR-friendly)

1. **GameObject → UI → Text - TextMeshPro** (import TMP essentials if prompted).
2. Prefer a **World Space** Canvas in front of the player:
   - Canvas **Render Mode** = World Space
   - Scale ≈ `(0.01, 0.01, 0.01)`
   - Place the canvas where the headset can read it (e.g. above the play area)
3. Assign the TMP text component to **Score Text** on `HitCounter`.
4. Set **Score Prefix** to `Hits: `.

### 3. Verify

Punch blocks — the number should increase by one each hit.

## Student tasks

1. Copy `Docs/Code/Templates/HitCounter.cs` over `Assets/Scripts/Boxing/HitCounter.cs`.
2. Implement singleton `Awake`, `RegisterHit`, `ResetScore`, and `RefreshUI`.
3. Confirm the UI updates in Play Mode.

## Template code

See [`../Code/Templates/HitCounter.cs`](../Code/Templates/HitCounter.cs).

```csharp
void Awake()
{
    // TODO: singleton assignment
}

public void RegisterHit()
{
    // TODO: increment + RefreshUI
}

void RefreshUI()
{
    // TODO: m_ScoreText.text = m_ScorePrefix + m_HitCount
}
```

## Solution code

See [`../Code/Solutions/HitCounter.cs`](../Code/Solutions/HitCounter.cs).

```csharp
public void RegisterHit()
{
    m_HitCount++;
    RefreshUI();
}

void RefreshUI()
{
    if (m_ScoreText != null)
        m_ScoreText.text = m_ScorePrefix + m_HitCount;
}
```

## Checkpoint

- [ ] Score starts at `Hits: 0`
- [ ] Each punch increments by 1
- [ ] Only one `HitCounter` exists in the scene

## Next

→ [07 — Scene Wiring](07-Scene-Wiring.md)
