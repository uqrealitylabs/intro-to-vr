#!/usr/bin/env python3
"""Bake MagicaVoxel multi-model .vox → OBJ + palette PNG (as-is, CC BY-ND)."""
from __future__ import annotations
import struct, zlib, binascii
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
VOX = ROOT / "Assets/Art/StartMenu/VoxelGym/BoxingGym.vox"
OUT = ROOT / "Assets/Art/StartMenu/VoxelGym/Baked"
SCALE = 0.06


def read_dict(buf, pos, end):
    n = struct.unpack_from("<i", buf, pos)[0]
    pos += 4
    d = {}
    for _ in range(n):
        klen = struct.unpack_from("<i", buf, pos)[0]
        pos += 4
        key = buf[pos : pos + klen].decode("utf-8", "replace")
        pos += klen
        vlen = struct.unpack_from("<i", buf, pos)[0]
        pos += 4
        val = buf[pos : pos + vlen].decode("utf-8", "replace")
        pos += vlen
        d[key] = val
    return d, pos


def rot_matrix(rbyte: int):
    index1 = rbyte & 0b11
    index2 = (rbyte >> 2) & 0b11
    remaining = [a for a in (0, 1, 2) if a != index1 and a != index2]
    index3 = remaining[0] if remaining else 0
    signs = [
        -1 if (rbyte & (1 << 4)) else 1,
        -1 if (rbyte & (1 << 5)) else 1,
        -1 if (rbyte & (1 << 6)) else 1,
    ]
    mat = [[0, 0, 0], [0, 0, 0], [0, 0, 0]]
    mat[0][index1] = signs[0]
    mat[1][index2] = signs[1]
    mat[2][index3] = signs[2]
    return mat


def mul(m, v):
    return (
        m[0][0] * v[0] + m[0][1] * v[1] + m[0][2] * v[2],
        m[1][0] * v[0] + m[1][1] * v[1] + m[1][2] * v[2],
        m[2][0] * v[0] + m[2][1] * v[1] + m[2][2] * v[2],
    )


def matmul(a, b):
    return [
        [
            a[r][0] * b[0][c] + a[r][1] * b[1][c] + a[r][2] * b[2][c]
            for c in range(3)
        ]
        for r in range(3)
    ]


def parse_t(s):
    parts = s.replace(",", " ").split()
    return tuple(int(p) for p in parts[:3]) if len(parts) >= 3 else (0, 0, 0)


def write_png_rgba(path: Path, width: int, height: int, pixels):
    def chunk(tag, data):
        return struct.pack(">I", len(data)) + tag + data + struct.pack(
            ">I", binascii.crc32(tag + data) & 0xFFFFFFFF
        )

    raw = b""
    for y in range(height):
        raw += b"\x00"
        for x in range(width):
            raw += bytes(pixels[y * width + x])
    png = (
        b"\x89PNG\r\n\x1a\n"
        + chunk(b"IHDR", struct.pack(">IIBBBBB", width, height, 8, 6, 0, 0, 0))
        + chunk(b"IDAT", zlib.compress(raw, 9))
        + chunk(b"IEND", b"")
    )
    path.write_bytes(png)


def main():
    if not VOX.exists():
        raise SystemExit(f"Missing {VOX}")
    OUT.mkdir(parents=True, exist_ok=True)
    data = VOX.read_bytes()
    assert data[:4] == b"VOX "

    pos = 8
    models, current_size = [], None
    palette = [(i, i, i, 255) for i in range(256)]
    nodes_trn, nodes_grp, nodes_shp = {}, {}, {}

    while pos + 12 <= len(data):
        cid = data[pos : pos + 4]
        content, _children = struct.unpack_from("<ii", data, pos + 4)
        pos += 12
        cend = pos + content
        if cid == b"SIZE":
            current_size = struct.unpack_from("<iii", data, pos)
        elif cid == b"XYZI":
            n = struct.unpack_from("<i", data, pos)[0]
            p = pos + 4
            voxels = [tuple(data[p + i * 4 : p + i * 4 + 4]) for i in range(n)]
            models.append({"size": current_size, "voxels": voxels})
        elif cid == b"RGBA":
            palette = [(0, 0, 0, 0)]
            p = pos
            for _ in range(255):
                palette.append(tuple(data[p : p + 4]))
                p += 4
            while len(palette) < 256:
                palette.append((0, 0, 0, 0))
        elif cid == b"nTRN":
            p = pos
            node_id = struct.unpack_from("<i", data, p)[0]
            p += 4
            _, p = read_dict(data, p, cend)
            child = struct.unpack_from("<i", data, p)[0]
            p += 4
            p += 8  # reserved + layer
            nframes = struct.unpack_from("<i", data, p)[0]
            p += 4
            frames = []
            for _ in range(max(0, nframes)):
                fd, p = read_dict(data, p, cend)
                frames.append(fd)
            nodes_trn[node_id] = {"child": child, "frames": frames}
        elif cid == b"nGRP":
            p = pos
            node_id = struct.unpack_from("<i", data, p)[0]
            p += 4
            _, p = read_dict(data, p, cend)
            nchild = struct.unpack_from("<i", data, p)[0]
            p += 4
            kids = [struct.unpack_from("<i", data, p + i * 4)[0] for i in range(nchild)]
            nodes_grp[node_id] = kids
        elif cid == b"nSHP":
            p = pos
            node_id = struct.unpack_from("<i", data, p)[0]
            p += 4
            _, p = read_dict(data, p, cend)
            nmodels = struct.unpack_from("<i", data, p)[0]
            p += 4
            mids = []
            for _ in range(nmodels):
                mid = struct.unpack_from("<i", data, p)[0]
                p += 4
                _, p = read_dict(data, p, cend)
                mids.append(mid)
            nodes_shp[node_id] = mids
        pos = cend

    children_ids = {t["child"] for t in nodes_trn.values()}
    for kids in nodes_grp.values():
        children_ids.update(kids)
    roots = [i for i in list(nodes_trn) + list(nodes_grp) if i not in children_ids]
    placements = []
    ident = [[1, 0, 0], [0, 1, 0], [0, 0, 1]]

    def walk(node_id, ox, oy, oz, rot):
        if node_id in nodes_trn:
            t = nodes_trn[node_id]
            frame = t["frames"][0] if t["frames"] else {}
            local_t = parse_t(frame.get("_t", "0 0 0"))
            local_r = rot_matrix(int(frame["_r"])) if "_r" in frame else ident
            lt = mul(rot, local_t)
            nx, ny, nz = ox + lt[0], oy + lt[1], oz + lt[2]
            walk(t["child"], nx, ny, nz, matmul(rot, local_r))
        elif node_id in nodes_grp:
            for c in nodes_grp[node_id]:
                walk(c, ox, oy, oz, rot)
        elif node_id in nodes_shp:
            for mid in nodes_shp[node_id]:
                placements.append((mid, ox, oy, oz, rot))

    if roots:
        for r in roots:
            walk(r, 0, 0, 0, ident)
    else:
        for i in range(len(models)):
            placements.append((i, 0, 0, 0, ident))

    world = {}
    for mid, tx, ty, tz, rot in placements:
        if mid < 0 or mid >= len(models):
            continue
        for x, y, z, c in models[mid]["voxels"]:
            wx, wy, wz = mul(rot, (float(x), float(y), float(z)))
            key = (int(round(wx + tx)), int(round(wy + ty)), int(round(wz + tz)))
            world[key] = c

    xs, ys, zs = zip(*world)
    minx, maxx = min(xs), max(xs)
    miny, maxy = min(ys), max(ys)
    minz, maxz = min(zs), max(zs)
    occ = set(world)
    dirs = [(1, 0, 0), (-1, 0, 0), (0, 1, 0), (0, -1, 0), (0, 0, 1), (0, 0, -1)]

    def face_verts(x, y, z, dx, dy, dz):
        if dx == 1:
            return [(x + 1, y, z), (x + 1, y + 1, z), (x + 1, y + 1, z + 1), (x + 1, y, z + 1)]
        if dx == -1:
            return [(x, y, z + 1), (x, y + 1, z + 1), (x, y + 1, z), (x, y, z)]
        if dy == 1:
            return [(x, y + 1, z), (x, y + 1, z + 1), (x + 1, y + 1, z + 1), (x + 1, y + 1, z)]
        if dy == -1:
            return [(x, y, z + 1), (x, y, z), (x + 1, y, z), (x + 1, y, z + 1)]
        if dz == 1:
            return [(x, y, z + 1), (x + 1, y, z + 1), (x + 1, y + 1, z + 1), (x, y + 1, z + 1)]
        return [(x + 1, y, z), (x, y, z), (x, y + 1, z), (x + 1, y + 1, z)]

    faces = []
    for (x, y, z), c in world.items():
        for dx, dy, dz in dirs:
            if (x + dx, y + dy, z + dz) in occ:
                continue
            faces.append((face_verts(x, y, z, dx, dy, dz), (dx, dy, dz), c))

    pal = OUT / "BoxingGym_Palette.png"
    write_png_rgba(pal, 256, 1, [palette[i] for i in range(256)])
    (OUT / "BoxingGym.mtl").write_text(
        "newmtl BoxingGymPalette\nKa 1 1 1\nKd 1 1 1\nmap_Kd BoxingGym_Palette.png\n"
    )
    obj = OUT / "BoxingGym.obj"
    cx, cy, cz = (minx + maxx) * 0.5, (miny + maxy) * 0.5, minz
    with obj.open("w") as f:
        f.write("# Max Parata Voxel Boxing Gym — as-is bake (CC BY-ND 4.0)\n")
        f.write("mtllib BoxingGym.mtl\nusemtl BoxingGymPalette\n")
        vi = 1
        for verts, normal, c in faces:
            u = (min(max(c, 0), 255) + 0.5) / 256.0
            nx, ny, nz = normal
            for vx, vy, vz in verts:
                f.write(
                    f"v {(vx - cx) * SCALE:.5f} {(vz - cz) * SCALE:.5f} {(vy - cy) * SCALE:.5f}\n"
                )
                f.write(f"vt {u:.6f} 0.5\n")
                f.write(f"vn {nx} {nz} {ny}\n")
            f.write(f"f {vi}/{vi}/{vi} {vi+1}/{vi+1}/{vi+1} {vi+2}/{vi+2}/{vi+2}\n")
            f.write(f"f {vi}/{vi}/{vi} {vi+2}/{vi+2}/{vi+2} {vi+3}/{vi+3}/{vi+3}\n")
            vi += 4
    print(f"wrote {obj} ({obj.stat().st_size/1e6:.1f} MB), faces={len(faces)}")


if __name__ == "__main__":
    main()
