using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// MagicaVoxel .vox reader → Unity mesh. Supports multi-model scenes (nTRN/nGRP/nSHP).
    /// Does not modify voxel data (CC BY-ND safe) — only places models as authored.
    /// </summary>
    public static class VoxMeshBuilder
    {
        struct Voxel
        {
            public byte X, Y, Z, ColorIndex;
        }

        struct Model
        {
            public int SizeX, SizeY, SizeZ;
            public List<Voxel> Voxels;
        }

        struct Placement
        {
            public int ModelId;
            public Vector3 Translation;
            public Matrix4x4 Rotation;
        }

        public static GameObject BuildFromFile(string path, Transform parent, float scale = 0.08f)
            => BuildSceneFromFile(path, parent, scale);

        public static GameObject BuildFromBytes(byte[] data, Transform parent, string name, float scale = 0.08f)
            => BuildSceneFromBytes(data, parent, name, scale);

        public static GameObject BuildSceneFromFile(string path, Transform parent, float scale = 0.06f)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
                return null;

            return BuildSceneFromBytes(
                File.ReadAllBytes(path), parent, Path.GetFileNameWithoutExtension(path), scale);
        }

        public static GameObject BuildSceneFromBytes(
            byte[] data, Transform parent, string name, float scale = 0.06f)
        {
            if (data == null || data.Length < 8)
                return null;

            if (!TryParseScene(data, out List<Model> models, out List<Placement> placements, out Color32[] palette))
                return null;

            Dictionary<Vector3Int, byte> world = ComposeWorld(models, placements);
            if (world.Count == 0)
                return null;

            var go = new GameObject(name);
            go.transform.SetParent(parent, false);

            Mesh mesh = BuildWorldMesh(world, palette, scale);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = MakePaletteMaterial(palette);
            return go;
        }

        static Dictionary<Vector3Int, byte> ComposeWorld(List<Model> models, List<Placement> placements)
        {
            var world = new Dictionary<Vector3Int, byte>();
            if (placements.Count == 0)
            {
                for (int i = 0; i < models.Count; i++)
                    placements.Add(new Placement
                    {
                        ModelId = i,
                        Translation = Vector3.zero,
                        Rotation = Matrix4x4.identity,
                    });
            }

            foreach (Placement place in placements)
            {
                if (place.ModelId < 0 || place.ModelId >= models.Count)
                    continue;

                Model model = models[place.ModelId];
                foreach (Voxel v in model.Voxels)
                {
                    Vector3 local = new(v.X, v.Y, v.Z);
                    Vector3 worldF = place.Rotation.MultiplyPoint3x4(local) + place.Translation;
                    var key = new Vector3Int(
                        Mathf.RoundToInt(worldF.x),
                        Mathf.RoundToInt(worldF.y),
                        Mathf.RoundToInt(worldF.z));
                    world[key] = v.ColorIndex;
                }
            }

            return world;
        }

        static bool TryParseScene(
            byte[] data, out List<Model> models, out List<Placement> placements, out Color32[] palette)
        {
            models = new List<Model>();
            placements = new List<Placement>();
            palette = DefaultPalette();

            var trn = new Dictionary<int, TrnNode>();
            var grp = new Dictionary<int, int[]>();
            var shp = new Dictionary<int, int[]>();
            int? sizeX = null, sizeY = null, sizeZ = null;

            using var stream = new MemoryStream(data);
            using var reader = new BinaryReader(stream, Encoding.UTF8);
            if (new string(reader.ReadChars(4)) != "VOX ")
                return false;

            reader.ReadInt32(); // version
            while (stream.Position + 12 <= stream.Length)
            {
                string id = new string(reader.ReadChars(4));
                int content = reader.ReadInt32();
                reader.ReadInt32(); // children size
                long contentEnd = stream.Position + content;

                switch (id)
                {
                    case "SIZE":
                        sizeX = reader.ReadInt32();
                        sizeY = reader.ReadInt32();
                        sizeZ = reader.ReadInt32();
                        break;
                    case "XYZI":
                        if (sizeX == null)
                            break;
                        int count = reader.ReadInt32();
                        var voxels = new List<Voxel>(count);
                        for (int i = 0; i < count; i++)
                        {
                            voxels.Add(new Voxel
                            {
                                X = reader.ReadByte(),
                                Y = reader.ReadByte(),
                                Z = reader.ReadByte(),
                                ColorIndex = reader.ReadByte(),
                            });
                        }

                        models.Add(new Model
                        {
                            SizeX = sizeX.Value,
                            SizeY = sizeY.Value,
                            SizeZ = sizeZ.Value,
                            Voxels = voxels,
                        });
                        break;
                    case "RGBA":
                        palette = new Color32[256];
                        palette[0] = new Color32(0, 0, 0, 0);
                        for (int i = 0; i < 255; i++)
                        {
                            palette[i + 1] = new Color32(
                                reader.ReadByte(), reader.ReadByte(), reader.ReadByte(), reader.ReadByte());
                        }

                        break;
                    case "nTRN":
                        ParseTrn(reader, contentEnd, trn);
                        break;
                    case "nGRP":
                        ParseGrp(reader, contentEnd, grp);
                        break;
                    case "nSHP":
                        ParseShp(reader, contentEnd, shp);
                        break;
                }

                stream.Position = Math.Max(stream.Position, contentEnd);
            }

            placements = ResolvePlacements(trn, grp, shp);
            return models.Count > 0;
        }

        struct TrnNode
        {
            public int Child;
            public Vector3 Translation;
            public Matrix4x4 Rotation;
        }

        static void ParseTrn(BinaryReader reader, long contentEnd, Dictionary<int, TrnNode> trn)
        {
            int nodeId = reader.ReadInt32();
            ReadDict(reader, contentEnd);
            int child = reader.ReadInt32();
            reader.ReadInt32(); // reserved
            reader.ReadInt32(); // layer
            int frames = reader.ReadInt32();
            Vector3 translation = Vector3.zero;
            Matrix4x4 rotation = Matrix4x4.identity;
            for (int i = 0; i < frames; i++)
            {
                Dictionary<string, string> frame = ReadDict(reader, contentEnd);
                if (frame.TryGetValue("_t", out string t))
                    translation = ParseVec3(t);
                if (frame.TryGetValue("_r", out string r) && int.TryParse(r, out int rByte))
                    rotation = RotationFromByte(rByte);
            }

            trn[nodeId] = new TrnNode { Child = child, Translation = translation, Rotation = rotation };
        }

        static void ParseGrp(BinaryReader reader, long contentEnd, Dictionary<int, int[]> grp)
        {
            int nodeId = reader.ReadInt32();
            ReadDict(reader, contentEnd);
            int count = reader.ReadInt32();
            var kids = new int[count];
            for (int i = 0; i < count; i++)
                kids[i] = reader.ReadInt32();
            grp[nodeId] = kids;
        }

        static void ParseShp(BinaryReader reader, long contentEnd, Dictionary<int, int[]> shp)
        {
            int nodeId = reader.ReadInt32();
            ReadDict(reader, contentEnd);
            int count = reader.ReadInt32();
            var models = new int[count];
            for (int i = 0; i < count; i++)
            {
                models[i] = reader.ReadInt32();
                ReadDict(reader, contentEnd);
            }

            shp[nodeId] = models;
        }

        static List<Placement> ResolvePlacements(
            Dictionary<int, TrnNode> trn, Dictionary<int, int[]> grp, Dictionary<int, int[]> shp)
        {
            var placements = new List<Placement>();
            if (trn.Count == 0)
                return placements;

            var childIds = new HashSet<int>();
            foreach (TrnNode node in trn.Values)
                childIds.Add(node.Child);
            foreach (int[] kids in grp.Values)
            {
                foreach (int kid in kids)
                    childIds.Add(kid);
            }

            foreach (int id in trn.Keys)
            {
                if (!childIds.Contains(id))
                    Walk(id, Vector3.zero, Matrix4x4.identity, trn, grp, shp, placements);
            }

            foreach (int id in grp.Keys)
            {
                if (!childIds.Contains(id))
                    Walk(id, Vector3.zero, Matrix4x4.identity, trn, grp, shp, placements);
            }

            return placements;
        }

        static void Walk(
            int nodeId, Vector3 translation, Matrix4x4 rotation,
            Dictionary<int, TrnNode> trn, Dictionary<int, int[]> grp, Dictionary<int, int[]> shp,
            List<Placement> placements)
        {
            if (trn.TryGetValue(nodeId, out TrnNode node))
            {
                Vector3 localT = rotation.MultiplyPoint3x4(node.Translation);
                Vector3 nextT = translation + localT;
                Matrix4x4 nextR = rotation * node.Rotation;
                Walk(node.Child, nextT, nextR, trn, grp, shp, placements);
                return;
            }

            if (grp.TryGetValue(nodeId, out int[] kids))
            {
                foreach (int kid in kids)
                    Walk(kid, translation, rotation, trn, grp, shp, placements);
                return;
            }

            if (!shp.TryGetValue(nodeId, out int[] models))
                return;

            foreach (int modelId in models)
            {
                placements.Add(new Placement
                {
                    ModelId = modelId,
                    Translation = translation,
                    Rotation = rotation,
                });
            }
        }

        static Dictionary<string, string> ReadDict(BinaryReader reader, long contentEnd)
        {
            var dict = new Dictionary<string, string>();
            if (reader.BaseStream.Position + 4 > contentEnd)
                return dict;

            int count = reader.ReadInt32();
            for (int i = 0; i < count; i++)
            {
                string key = ReadMvString(reader);
                string value = ReadMvString(reader);
                dict[key] = value;
            }

            return dict;
        }

        static string ReadMvString(BinaryReader reader)
        {
            int len = reader.ReadInt32();
            byte[] bytes = reader.ReadBytes(len);
            return Encoding.UTF8.GetString(bytes);
        }

        static Vector3 ParseVec3(string value)
        {
            string[] parts = value.Replace(',', ' ').Split(
                (char[])null, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 3)
                return Vector3.zero;
            float.TryParse(parts[0], out float x);
            float.TryParse(parts[1], out float y);
            float.TryParse(parts[2], out float z);
            return new Vector3(x, y, z);
        }

        static Matrix4x4 RotationFromByte(int rByte)
        {
            // MagicaVoxel packed rotation (see ephtracy voxel-model docs).
            int index1 = rByte & 0b11;
            int index2 = (rByte >> 2) & 0b11;
            int index3 = 3 - index1 - index2;
            if (index1 == index2 || index3 < 0 || index3 > 2)
                return Matrix4x4.identity;

            float s0 = (rByte & (1 << 4)) != 0 ? -1f : 1f;
            float s1 = (rByte & (1 << 5)) != 0 ? -1f : 1f;
            float s2 = (rByte & (1 << 6)) != 0 ? -1f : 1f;

            var m = Matrix4x4.zero;
            m[0, index1] = s0;
            m[1, index2] = s1;
            m[2, index3] = s2;
            m.m33 = 1f;
            return m;
        }

        static Mesh BuildWorldMesh(Dictionary<Vector3Int, byte> world, Color32[] palette, float scale)
        {
            int minX = int.MaxValue, minY = int.MaxValue, minZ = int.MaxValue;
            int maxX = int.MinValue, maxY = int.MinValue, maxZ = int.MinValue;
            foreach (Vector3Int p in world.Keys)
            {
                minX = Mathf.Min(minX, p.x);
                minY = Mathf.Min(minY, p.y);
                minZ = Mathf.Min(minZ, p.z);
                maxX = Mathf.Max(maxX, p.x);
                maxY = Mathf.Max(maxY, p.y);
                maxZ = Mathf.Max(maxZ, p.z);
            }

            float cx = (minX + maxX) * 0.5f;
            float cy = (minY + maxY) * 0.5f;
            float cz = minZ;

            var verts = new List<Vector3>();
            var norms = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();

            foreach (KeyValuePair<Vector3Int, byte> kv in world)
            {
                Vector3Int p = kv.Key;
                float u = (Mathf.Clamp(kv.Value, 0, 255) + 0.5f) / 256f;
                Vector2 uv = new(u, 0.5f);
                TryWorldFace(world, p, 1, 0, 0, cx, cy, cz, scale, verts, norms, uvs, tris, uv);
                TryWorldFace(world, p, -1, 0, 0, cx, cy, cz, scale, verts, norms, uvs, tris, uv);
                TryWorldFace(world, p, 0, 1, 0, cx, cy, cz, scale, verts, norms, uvs, tris, uv);
                TryWorldFace(world, p, 0, -1, 0, cx, cy, cz, scale, verts, norms, uvs, tris, uv);
                TryWorldFace(world, p, 0, 0, 1, cx, cy, cz, scale, verts, norms, uvs, tris, uv);
                TryWorldFace(world, p, 0, 0, -1, cx, cy, cz, scale, verts, norms, uvs, tris, uv);
            }

            var mesh = new Mesh { name = "VoxSceneMesh" };
            if (verts.Count > 65000)
                mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(verts);
            mesh.SetNormals(norms);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        static void TryWorldFace(
            Dictionary<Vector3Int, byte> world, Vector3Int p, int dx, int dy, int dz,
            float cx, float cy, float cz, float scale,
            List<Vector3> verts, List<Vector3> norms, List<Vector2> uvs, List<int> tris, Vector2 uv)
        {
            if (world.ContainsKey(new Vector3Int(p.x + dx, p.y + dy, p.z + dz)))
                return;

            // MagicaVoxel Z-up → Unity Y-up.
            Vector3 ToUnity(float x, float y, float z)
                => new((x - cx) * scale, (z - cz) * scale, (y - cy) * scale);

            Vector3 n = new(dx, dz, dy);
            int i = verts.Count;
            int x = p.x, y = p.y, z = p.z;
            if (dx == 1)
            {
                Add(verts, norms, uvs, ToUnity(x + 1, y, z), n, uv);
                Add(verts, norms, uvs, ToUnity(x + 1, y + 1, z), n, uv);
                Add(verts, norms, uvs, ToUnity(x + 1, y + 1, z + 1), n, uv);
                Add(verts, norms, uvs, ToUnity(x + 1, y, z + 1), n, uv);
            }
            else if (dx == -1)
            {
                Add(verts, norms, uvs, ToUnity(x, y, z + 1), n, uv);
                Add(verts, norms, uvs, ToUnity(x, y + 1, z + 1), n, uv);
                Add(verts, norms, uvs, ToUnity(x, y + 1, z), n, uv);
                Add(verts, norms, uvs, ToUnity(x, y, z), n, uv);
            }
            else if (dy == 1)
            {
                Add(verts, norms, uvs, ToUnity(x, y + 1, z), n, uv);
                Add(verts, norms, uvs, ToUnity(x, y + 1, z + 1), n, uv);
                Add(verts, norms, uvs, ToUnity(x + 1, y + 1, z + 1), n, uv);
                Add(verts, norms, uvs, ToUnity(x + 1, y + 1, z), n, uv);
            }
            else if (dy == -1)
            {
                Add(verts, norms, uvs, ToUnity(x, y, z + 1), n, uv);
                Add(verts, norms, uvs, ToUnity(x, y, z), n, uv);
                Add(verts, norms, uvs, ToUnity(x + 1, y, z), n, uv);
                Add(verts, norms, uvs, ToUnity(x + 1, y, z + 1), n, uv);
            }
            else if (dz == 1)
            {
                Add(verts, norms, uvs, ToUnity(x, y, z + 1), n, uv);
                Add(verts, norms, uvs, ToUnity(x + 1, y, z + 1), n, uv);
                Add(verts, norms, uvs, ToUnity(x + 1, y + 1, z + 1), n, uv);
                Add(verts, norms, uvs, ToUnity(x, y + 1, z + 1), n, uv);
            }
            else
            {
                Add(verts, norms, uvs, ToUnity(x + 1, y, z), n, uv);
                Add(verts, norms, uvs, ToUnity(x, y, z), n, uv);
                Add(verts, norms, uvs, ToUnity(x, y + 1, z), n, uv);
                Add(verts, norms, uvs, ToUnity(x + 1, y + 1, z), n, uv);
            }

            tris.Add(i);
            tris.Add(i + 1);
            tris.Add(i + 2);
            tris.Add(i);
            tris.Add(i + 2);
            tris.Add(i + 3);
        }

        static void Add(
            List<Vector3> verts, List<Vector3> norms, List<Vector2> uvs, Vector3 v, Vector3 n, Vector2 uv)
        {
            verts.Add(v);
            norms.Add(n);
            uvs.Add(uv);
        }

        static Material MakePaletteMaterial(Color32[] palette)
        {
            var tex = new Texture2D(256, 1, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };
            tex.SetPixels32(palette);
            tex.Apply(false, false);

            Shader shader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Texture");
            var mat = new Material(shader);
            if (mat.HasProperty("_BaseMap"))
                mat.SetTexture("_BaseMap", tex);
            mat.mainTexture = tex;
            return mat;
        }

        static Color32[] DefaultPalette()
        {
            var palette = new Color32[256];
            for (int i = 0; i < 256; i++)
                palette[i] = new Color32((byte)i, (byte)i, (byte)i, 255);
            return palette;
        }
    }
}
