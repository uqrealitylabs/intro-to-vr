# Third-party StartMenu packs

Canonical layout after import:

```
Assets/ThirdParty/Mannequin/     # Asset Store 303269 (AssetHunts kit)
Assets/ThirdParty/AiryUI/        # Asset Store 135898
Assets/Art/StartMenu/CreedRooftop/  # Creed Rooftop Bar (FBX + textures)
Assets/Resources/StartMenu/      # Runtime: Creed prefab, Mannequin_Man.mat, punch.wav
Assets/Prefabs/StartMenu/        # CreedRooftop.prefab
```

## 1. Mannequin | GameDev Essential Kit [Free Edition]

- https://assetstore.unity.com/packages/3d/characters/humanoids/mannequin-gamedev-essential-kit-free-edition-303269
- Lives at `Assets/ThirdParty/Mannequin/` (prefab: `Asset/Mannequin_Man.prefab`).

## 2. Airy UI | No Code Animation

- https://assetstore.unity.com/packages/tools/gui/airy-ui-no-code-animation-135898
- Lives at `Assets/ThirdParty/AiryUI/`.
- Used only for enter-scale bounce on the StartMenu panel (`AnimatedElement`); visuals are liquid-glass.

## 3. Creed Rooftop Bar

- Source `.blend` under `Assets/Art/StartMenu/CreedRooftop/Source~/`.
- Export / bake: see `Assets/Art/StartMenu/CreedRooftop/README.md`.
- Credit in `Docs/Licenses/StartScene-Assets.md`.
