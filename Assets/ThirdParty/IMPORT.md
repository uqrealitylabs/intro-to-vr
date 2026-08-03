# Third-party StartMenu packs

Canonical layout after import:

```
Assets/ThirdParty/Mannequin/     # Asset Store 303269 (AssetHunts kit)
Assets/ThirdParty/AiryUI/        # Asset Store 135898
Assets/Art/StartMenu/VoxelGym/   # Max Parata .vox (CC BY-ND 4.0)
Assets/Textures/StartMenu/       # CC0 Poly Haven textures (optional polish)
Assets/Resources/StartMenu/      # Runtime-only: punch.wav
Assets/Prefabs/StartMenu/        # Optional convenience copies
```

## 1. Mannequin | GameDev Essential Kit [Free Edition]

- https://assetstore.unity.com/packages/3d/characters/humanoids/mannequin-gamedev-essential-kit-free-edition-303269
- Lives at `Assets/ThirdParty/Mannequin/` (prefab: `Asset/Mannequin_Man.prefab`).
- Optional: copy that prefab to `Assets/Prefabs/StartMenu/Mannequin.prefab`.

## 2. Airy UI | No Code Animation

- https://assetstore.unity.com/packages/tools/gui/airy-ui-no-code-animation-135898
- Lives at `Assets/ThirdParty/AiryUI/`.
- `AiryMenuAnimator` binds by reflection when scripts are present.

## 3. Voxel Boxing Gym (Max Parata)

- https://maxparata.itch.io/voxelboxinggym (CC BY-ND 4.0 — no mesh edits)
- Drop / keep `.vox` at `Assets/Art/StartMenu/VoxelGym/` (current: `BoxingGym.vox`).
- Credit Max Parata in `Docs/Licenses/StartScene-Assets.md`.
