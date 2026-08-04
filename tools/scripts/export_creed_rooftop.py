# Headless Blender: export Creed rooftop to FBX + packed textures next to the .blend
# Usage: blender -b Creed_RooftopBar.blend -P tools/scripts/export_creed_rooftop.py

import bpy
import os
from pathlib import Path

blend_path = Path(bpy.data.filepath)
# Blend may live under Source~ (Unity-ignored); export next to Art/CreedRooftop.
out_dir = blend_path.parent
if out_dir.name.endswith("~"):
    out_dir = out_dir.parent
fbx_path = out_dir / "CreedRooftop.fbx"
tex_dir = out_dir / "Textures"
tex_dir.mkdir(exist_ok=True)

# Unpack packed images so Unity can import them.
for image in bpy.data.images:
    if image.packed_file is None:
        continue
    name = image.name
    # Keep a sensible extension.
    ext = Path(image.filepath or name).suffix or ".png"
    if not name.lower().endswith(ext.lower()):
        dest = tex_dir / f"{name}{ext}"
    else:
        dest = tex_dir / name
    try:
        image.filepath_raw = str(dest)
        image.save()
        print("Unpacked:", dest)
    except Exception as exc:
        print("Skip unpack", name, exc)

# Make sure everything is visible for export.
for obj in bpy.data.objects:
    obj.hide_set(False)
    obj.hide_viewport = False
    obj.hide_render = False

bpy.ops.object.select_all(action="SELECT")

bpy.ops.export_scene.fbx(
    filepath=str(fbx_path),
    use_selection=False,
    use_active_collection=False,
    global_scale=1.0,
    apply_unit_scale=True,
    apply_scale_options="FBX_SCALE_ALL",
    bake_space_transform=True,
    object_types={"MESH", "EMPTY", "ARMATURE", "OTHER"},
    use_mesh_modifiers=True,
    mesh_smooth_type="FACE",
    use_tspace=True,
    path_mode="COPY",
    embed_textures=False,
    batch_mode="OFF",
)

print("Exported:", fbx_path)
