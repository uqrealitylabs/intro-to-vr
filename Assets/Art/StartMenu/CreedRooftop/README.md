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

- **Keep hand-edits:** **IntroToVR → Refresh Creed Rooftop Dressing**
  (LED lights only; strips Ring Boundary; does not reimport the FBX)
- **Wipe + rebuild from FBX:** **IntroToVR → Rebuild Creed Rooftop From FBX (wipes hand-edits)**
- Scene: **IntroToVR → Build Start Menu Scene**
- Batch / request file still call a full FBX rebuild when the prefab is missing;
  otherwise the request file refreshes dressing only.
