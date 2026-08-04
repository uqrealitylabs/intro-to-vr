# Easy solutions (instructor)

Do not hand this folder to students. Finder hides dot folders on macOS. That is intentional.

## Part A

In `SoloBootstrap.CreateBlockTemplate`, any readable bright tint is fine. Example:

```csharp
// TODO: student tint (Easy Part A)
Material blockMaterial = GlassBlockMesh.CreateGlass(new Color(1f, 0.55f, 0.35f, 0.78f));
```

## Part B

In `HitCounter.RefreshUI`:

```csharp
// TODO: student scoreboard label (Easy Part B)
m_ScoreText.text =
    $"RING  {score}\nHITS {hitCount}   MISS {missCount}\nLIVES {lives}";
```

## Marking vibe

Pass if Play Mode works and both markers exist. Style points for readable contrast, not for neon soup.
