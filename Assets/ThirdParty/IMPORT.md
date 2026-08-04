# Third-party StartMenu packs

Canonical layout:

```
Assets/ThirdParty/
  Mannequin/                 # Asset Store 303269 (AssetHunts kit)
  AiryUI/                    # Asset Store 135898
  FightingMotionsVol1/       # Asset Store 76699 — Magicpot Fighting Motions Vol.1
  ThoseWhoFighter/           # Asset Store 318132 — EEJANAI Free Fighter Animations
  FighterPackBundleFree/     # Asset Store 36286 — Explosive Fighter Pack Bundle FREE
Assets/Art/StartMenu/CreedRooftop/
Assets/Resources/StartMenu/  # Creed prefab, FightingMotionCatalog, punch.wav
Assets/Prefabs/StartMenu/    # CreedRooftop.prefab
```

Do **not** leave publisher roots (`Assets/ExplosiveLLC/`, `Assets/EEJANAI_Team/`,
`Assets/FightingMotionsVolume1/`) at the Assets top level. Building the Start Menu scene
(`IntroToVR → Build Scene → Start Menu`) moves strays under ThirdParty and rebakes
`Assets/Resources/StartMenu/FightingMotionCatalog.asset`.

## Fighting animation packs (ring staging mocap)

1. Package Manager → My Assets → Download the three free packs (if needed).
2. Import / unpack, then **IntroToVR → Build Scene → Start Menu**.

| Pack | Store ID | ThirdParty folder |
|---|---|---|
| [Fighting Motions Vol.1](https://assetstore.unity.com/packages/3d/animations/fighting-motions-vol-1-76699) | 76699 | `FightingMotionsVol1/` |
| [Free Those Who Fighter Animations](https://assetstore.unity.com/packages/3d/animations/free-those-who-fighter-animations-318132) | 318132 | `ThoseWhoFighter/` |
| [Fighter Pack Bundle FREE](https://assetstore.unity.com/packages/3d/animations/fighter-pack-bundle-free-36286) | 36286 | `FighterPackBundleFree/` |

## Other packs

### Mannequin | GameDev Essential Kit [Free Edition]

- https://assetstore.unity.com/packages/3d/characters/humanoids/mannequin-gamedev-essential-kit-free-edition-303269
- `Assets/ThirdParty/Mannequin/` (prefab: `Asset/Mannequin_Man.prefab`)

### Airy UI | No Code Animation

- https://assetstore.unity.com/packages/tools/gui/airy-ui-no-code-animation-135898
- `Assets/ThirdParty/AiryUI/` — enter-scale bounce on the StartMenu panel only

### Creed Rooftop Bar

- Source under `Assets/Art/StartMenu/CreedRooftop/Source~/`
- See `Assets/Art/StartMenu/CreedRooftop/README.md`
- Credit: `Docs/Licenses/StartScene-Assets.md`
