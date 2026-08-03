# Creed Rooftop Bar (StartMenu environment)

Source archive: `Creed_RooftopBar.7z` → `Source~/Creed_RooftopBar.blend`
(Unity ignores `*~` folders, so the heavy `.blend` is not imported.)

## Rebuild FBX

```bash
/Applications/Blender.app/Contents/MacOS/Blender -b \
  Assets/Art/StartMenu/CreedRooftop/Source~/Creed_RooftopBar.blend \
  -P tools/scripts/export_creed_rooftop.py
```

## Unity bake

Menu **IntroToVR → Bake Creed Rooftop Prefab**, then **IntroToVR → Build Start Menu Scene**
(or batch `CreedRooftopBaker.BakeBatch`, or drop a file at `Temp/creed-rooftop-bake.request`).
