#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace IntroToVR.Boxing.Editor
{
    /// <summary>
    /// Imports the three free fighting animation Asset Store packs into ThirdParty and bakes a catalog.
    /// </summary>
    public static class FightingPackImporter
    {
        const string k_ThirdParty = "Assets/ThirdParty";
        const string k_CatalogAsset = "Assets/Resources/StartMenu/FightingMotionCatalog.asset";
        const string k_ReorgRequest = "Temp/reorganize-fighting-packs.request";
        const string k_ReorgDone = "Temp/reorganize-fighting-packs.done";
        const string k_BakeRequest = "Temp/bake-fighting-catalog.request";
        const string k_BakeDone = "Temp/bake-fighting-catalog.done";

        static readonly PackSpec[] s_Packs =
        {
            new(
                "Fighting Motions Vol.1",
                76699,
                "FightingMotionsVol1",
                new[] { "Fighting Motions", "FightingMotions", "76699" }),
            new(
                "Free Those Who Fighter Animations",
                318132,
                "ThoseWhoFighter",
                new[] { "Those Who Fighter", "ThoseWho", "318132" }),
            new(
                "Fighter Pack Bundle FREE",
                36286,
                "FighterPackBundleFree",
                new[] { "Fighter Pack Bundle", "Fighter Pack", "36286", "Explosive" }),
        };

        /// <summary>Canonical homes under ThirdParty, plus legacy publisher roots if still present.</summary>
        static readonly string[] s_ScanRoots =
        {
            "Assets/ThirdParty/FightingMotionsVol1",
            "Assets/ThirdParty/ThoseWhoFighter",
            "Assets/ThirdParty/FighterPackBundleFree",
            // Legacy unpack locations (pre-reorg)
            "Assets/FightingMotionsVolume1",
            "Assets/EEJANAI_Team",
            "Assets/ExplosiveLLC",
        };

        [InitializeOnLoadMethod]
        static void AutoFromRequestFiles()
        {
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode)
                    return;

                Directory.CreateDirectory("Temp");

                if (File.Exists(k_ReorgRequest))
                {
                    try
                    {
                        string report = ReorganizeIntoThirdParty();
                        BakeCatalog();
                        File.Delete(k_ReorgRequest);
                        File.WriteAllText(k_ReorgDone, "ok " + DateTime.UtcNow.ToString("o") + "\n" + report);
                        Debug.Log("Fighting packs reorganized into ThirdParty.\n" + report);
                    }
                    catch (Exception ex)
                    {
                        File.WriteAllText(k_ReorgDone, "fail " + ex.Message);
                        Debug.LogException(ex);
                    }
                }

                if (File.Exists(k_BakeRequest))
                {
                    try
                    {
                        AssetDatabase.Refresh();
                        FightingMotionCatalog catalog = BakeCatalog();
                        File.Delete(k_BakeRequest);
                        File.WriteAllText(
                            k_BakeDone,
                            "ok " + DateTime.UtcNow.ToString("o")
                            + $" clips={catalog?.ClipCount ?? 0} prefabs={catalog?.HumanoidPrefabs.Count ?? 0}");
                        Debug.Log("FightingMotionCatalog bake finished.");
                    }
                    catch (Exception ex)
                    {
                        File.WriteAllText(k_BakeDone, "fail " + ex.Message);
                        Debug.LogException(ex);
                    }
                }
            };
        }

        /// <summary>
        /// Moves publisher unpack roots into <c>Assets/ThirdParty/{Pack}/</c> and keeps IMPORT.md.
        /// Called from Start Menu scene build — no separate menu.
        /// </summary>
        public static string ReorganizeIntoThirdParty()
        {
            var log = new StringBuilder();
            AssetDatabase.StartAssetEditing();
            try
            {
                MoveFolderContents(
                    "Assets/FightingMotionsVolume1",
                    $"{k_ThirdParty}/FightingMotionsVol1",
                    log);
                MoveFolderContents(
                    "Assets/EEJANAI_Team",
                    $"{k_ThirdParty}/ThoseWhoFighter",
                    log);
                // Explosive ships a nested "Fighter Pack Bundle FREE" — flatten that into ThirdParty.
                if (AssetDatabase.IsValidFolder("Assets/ExplosiveLLC/Fighter Pack Bundle FREE"))
                {
                    MoveFolderContents(
                        "Assets/ExplosiveLLC/Fighter Pack Bundle FREE",
                        $"{k_ThirdParty}/FighterPackBundleFree",
                        log);
                    DeleteFolderIfEmpty("Assets/ExplosiveLLC", log);
                }
                else
                {
                    MoveFolderContents(
                        "Assets/ExplosiveLLC",
                        $"{k_ThirdParty}/FighterPackBundleFree",
                        log);
                }

                DeleteFolderIfEmpty("Assets/FightingMotionsVolume1", log);
                DeleteFolderIfEmpty("Assets/EEJANAI_Team", log);
                DeleteFolderIfEmpty("Assets/ExplosiveLLC", log);
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
                AssetDatabase.Refresh();
            }

            if (log.Length == 0)
                log.AppendLine("Nothing to move (already under ThirdParty).");
            return log.ToString().TrimEnd();
        }

        static void MoveFolderContents(string source, string dest, StringBuilder log)
        {
            if (!AssetDatabase.IsValidFolder(source) && !Directory.Exists(source))
                return;

            if (!AssetDatabase.IsValidFolder(dest))
            {
                string parent = Path.GetDirectoryName(dest)?.Replace('\\', '/');
                string name = Path.GetFileName(dest);
                if (!string.IsNullOrEmpty(parent) && !string.IsNullOrEmpty(name))
                {
                    if (!AssetDatabase.IsValidFolder(parent))
                        Directory.CreateDirectory(parent);
                    AssetDatabase.Refresh();
                    if (!AssetDatabase.IsValidFolder(dest))
                        AssetDatabase.CreateFolder(parent, name);
                }
            }

            string[] guids = AssetDatabase.FindAssets(string.Empty, new[] { source });
            // Move immediate children only (folders + loose files).
            foreach (string child in AssetDatabase.GetSubFolders(source))
            {
                string childName = Path.GetFileName(child);
                if (string.IsNullOrEmpty(childName))
                    continue;
                string target = $"{dest}/{childName}";
                if (AssetDatabase.IsValidFolder(target) || File.Exists(target))
                {
                    // Merge: move grandchildren.
                    MoveFolderContents(child, target, log);
                    DeleteFolderIfEmpty(child, log);
                    continue;
                }

                string err = AssetDatabase.MoveAsset(child, target);
                log.AppendLine(string.IsNullOrEmpty(err)
                    ? $"Moved folder {child} → {target}"
                    : $"FAIL folder {child}: {err}");
            }

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (string.IsNullOrEmpty(path) || path == source)
                    continue;
                // Only direct file children (not nested — those move with folders).
                string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
                if (parent != source)
                    continue;
                if (AssetDatabase.IsValidFolder(path))
                    continue;

                string fileName = Path.GetFileName(path);
                string target = $"{dest}/{fileName}";
                if (path == target)
                    continue;
                if (File.Exists(target) || !string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(target)))
                {
                    // Keep dest IMPORT.md; skip overwrite of identical marker files.
                    if (fileName.Equals("IMPORT.md", StringComparison.OrdinalIgnoreCase))
                    {
                        AssetDatabase.DeleteAsset(path);
                        log.AppendLine($"Removed duplicate {path}");
                        continue;
                    }

                    log.AppendLine($"SKIP exists: {target}");
                    continue;
                }

                string err = AssetDatabase.MoveAsset(path, target);
                log.AppendLine(string.IsNullOrEmpty(err)
                    ? $"Moved {path} → {target}"
                    : $"FAIL {path}: {err}");
            }
        }

        static void DeleteFolderIfEmpty(string folder, StringBuilder log)
        {
            if (!AssetDatabase.IsValidFolder(folder) && !Directory.Exists(folder))
                return;

            bool hasAssets = AssetDatabase.FindAssets(string.Empty, new[] { folder }).Length > 0;
            bool hasSub = AssetDatabase.IsValidFolder(folder) && AssetDatabase.GetSubFolders(folder).Length > 0;
            if (hasAssets || hasSub)
                return;

            if (AssetDatabase.DeleteAsset(folder))
                log.AppendLine($"Removed empty {folder}");
            else if (Directory.Exists(folder))
            {
                // Folder may only contain leftover .meta after moves.
                try
                {
                    Directory.Delete(folder, true);
                    string meta = folder + ".meta";
                    if (File.Exists(meta))
                        File.Delete(meta);
                    log.AppendLine($"Removed empty {folder} (filesystem)");
                }
                catch (Exception ex)
                {
                    log.AppendLine($"Could not remove {folder}: {ex.Message}");
                }
            }
        }

        public static int ImportFromAssetStoreCache()
        {
            string cacheRoot = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Personal),
                "Library/Unity/Asset Store-5.x");
            if (!Directory.Exists(cacheRoot))
            {
                Debug.LogWarning("Asset Store cache not found: " + cacheRoot);
                return 0;
            }

            int count = 0;
            foreach (PackSpec pack in s_Packs)
            {
                string unityPackage = FindCachedPackage(cacheRoot, pack);
                if (string.IsNullOrEmpty(unityPackage))
                {
                    Debug.LogWarning($"[{pack.Title}] not in Asset Store cache yet.");
                    continue;
                }

                string dest = $"{k_ThirdParty}/{pack.Folder}";
                Directory.CreateDirectory(dest);
                Debug.Log($"Importing {pack.Title} from\n  {unityPackage}\n→ {dest}");
                AssetDatabase.ImportPackage(unityPackage, false);
                RelocateLooseImports(pack);
                count++;
            }

            AssetDatabase.Refresh();
            return count;
        }

        public static FightingMotionCatalog BakeCatalog()
        {
            AssetDatabase.Refresh();

            var guards = new List<AnimationClip>();
            var jabs = new List<AnimationClip>();
            var hooks = new List<AnimationClip>();
            var uppercuts = new List<AnimationClip>();
            var straights = new List<AnimationClip>();
            var bag = new List<AnimationClip>();
            var allPunch = new List<AnimationClip>();
            var humanoids = new List<GameObject>();
            var usedRoots = new List<string>();

            foreach (string root in s_ScanRoots)
            {
                if (!Directory.Exists(root))
                    continue;
                usedRoots.Add(root);
                CollectClips(root, guards, jabs, hooks, uppercuts, straights, bag, allPunch);
                CollectHumanoidPrefabs(root, humanoids);
            }

            // Always scan ThirdParty fighting folders (covers filesystem moves before DB catch-up).
            CollectFromThirdPartyOrigins(guards, jabs, hooks, uppercuts, straights, bag, allPunch, humanoids);
            CollectByProductId(guards, jabs, hooks, uppercuts, straights, bag, allPunch, humanoids, usedRoots);

            Directory.CreateDirectory("Assets/Resources/StartMenu");
            var catalog = AssetDatabase.LoadAssetAtPath<FightingMotionCatalog>(k_CatalogAsset);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<FightingMotionCatalog>();
                AssetDatabase.CreateAsset(catalog, k_CatalogAsset);
            }

            catalog.EditorSet(
                Distinct(guards), Distinct(jabs), Distinct(hooks), Distinct(uppercuts),
                Distinct(straights), Distinct(bag), Distinct(allPunch), Distinct(humanoids),
                usedRoots.ToArray());
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            Debug.Log(
                $"FightingMotionCatalog: {catalog.ClipCount} clips, {catalog.HumanoidPrefabs.Count} prefabs → {k_CatalogAsset}");
            return catalog;
        }

        static void RelocateLooseImports(PackSpec pack)
        {
            // Packages often unpack to publisher folders. Leave them; catalog scans known + ThirdParty.
            // If the pack created a top-level folder matching product name, copy a marker README.
            string dest = $"{k_ThirdParty}/{pack.Folder}";
            Directory.CreateDirectory(dest);
            string readme = Path.Combine(dest, "IMPORT.md");
            if (!File.Exists(readme))
            {
                File.WriteAllText(
                    readme,
                    $"# {pack.Title}\n\n"
                    + $"Asset Store: https://assetstore.unity.com/packages/slug/{pack.ProductId}\n\n"
                    + "Clips/prefabs may live under publisher folders; the motion catalog scans those paths.\n",
                    Encoding.UTF8);
                AssetDatabase.Refresh();
            }
        }

        static string FindCachedPackage(string cacheRoot, PackSpec pack)
        {
            foreach (string file in Directory.EnumerateFiles(cacheRoot, "*.unitypackage", SearchOption.AllDirectories))
            {
                string name = Path.GetFileNameWithoutExtension(file);
                foreach (string key in pack.CacheKeys)
                {
                    if (name.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0)
                        return file;
                }
            }

            return null;
        }

        static void EnsureHumanoidOnAnimationFbxs()
        {
            foreach (string root in s_ScanRoots)
            {
                if (!Directory.Exists(root))
                    continue;
                string[] guids = AssetDatabase.FindAssets("t:Model", new[] { root });
                foreach (string guid in guids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    var importer = AssetImporter.GetAtPath(path) as ModelImporter;
                    if (importer == null)
                        continue;
                    if (importer.animationType == ModelImporterAnimationType.Human
                        && importer.avatarSetup != ModelImporterAvatarSetup.NoAvatar)
                        continue;

                    // Animation-only FBXs: Humanoid + Copy From Other Avatar is fine if they ship with one;
                    // otherwise Create From This Model.
                    importer.animationType = ModelImporterAnimationType.Human;
                    if (importer.avatarSetup == ModelImporterAvatarSetup.NoAvatar)
                        importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                    importer.SaveAndReimport();
                }
            }
        }

        static void CollectClips(
            string root,
            List<AnimationClip> guards,
            List<AnimationClip> jabs,
            List<AnimationClip> hooks,
            List<AnimationClip> uppercuts,
            List<AnimationClip> straights,
            List<AnimationClip> bag,
            List<AnimationClip> allPunch)
        {
            var seen = new HashSet<AnimationClip>();

            if (AssetDatabase.IsValidFolder(root))
            {
                foreach (string guid in AssetDatabase.FindAssets("t:AnimationClip", new[] { root }))
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    TryAddClipAtPath(path, seen, guards, jabs, hooks, uppercuts, straights, bag, allPunch);
                }
            }

            // Filesystem fallback — reliable after git/mv reorg before AssetDatabase catches up.
            if (!Directory.Exists(root))
                return;

            foreach (string file in Directory.EnumerateFiles(root, "*.*", SearchOption.AllDirectories))
            {
                string ext = Path.GetExtension(file);
                if (!ext.Equals(".fbx", StringComparison.OrdinalIgnoreCase)
                    && !ext.Equals(".anim", StringComparison.OrdinalIgnoreCase))
                    continue;

                string assetPath = file.Replace('\\', '/');
                int assetsIdx = assetPath.IndexOf("Assets/", StringComparison.Ordinal);
                if (assetsIdx < 0)
                    continue;
                assetPath = assetPath.Substring(assetsIdx);
                TryAddClipAtPath(assetPath, seen, guards, jabs, hooks, uppercuts, straights, bag, allPunch);
            }
        }

        static void TryAddClipAtPath(
            string assetPath,
            HashSet<AnimationClip> seen,
            List<AnimationClip> guards,
            List<AnimationClip> jabs,
            List<AnimationClip> hooks,
            List<AnimationClip> uppercuts,
            List<AnimationClip> straights,
            List<AnimationClip> bag,
            List<AnimationClip> allPunch)
        {
            UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath(assetPath);
            for (int i = 0; i < assets.Length; i++)
            {
                if (assets[i] is not AnimationClip clip)
                    continue;
                if (clip.legacy || clip.empty)
                    continue;
                if (clip.name.StartsWith("__preview", StringComparison.Ordinal)
                    || clip.name.Equals("Take 001", StringComparison.OrdinalIgnoreCase))
                    continue;
                if (!seen.Add(clip))
                    continue;
                Classify(clip, assetPath, guards, jabs, hooks, uppercuts, straights, bag, allPunch);
            }
        }

        static void CollectHumanoidPrefabs(string root, List<GameObject> humanoids)
        {
            var seen = new HashSet<GameObject>();

            void Consider(GameObject go, string assetPath)
            {
                if (go == null || !seen.Add(go))
                    return;
                if (string.IsNullOrEmpty(assetPath)
                    || !assetPath.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
                    return;
                // Skip demo/controller-only prefabs.
                string leaf = Path.GetFileNameWithoutExtension(assetPath);
                if (leaf.IndexOf("Controller", StringComparison.OrdinalIgnoreCase) >= 0)
                    return;
                Animator animator = go.GetComponentInChildren<Animator>(true);
                if (animator == null)
                    return;
                if (animator.avatar != null && animator.avatar.isHuman)
                    humanoids.Add(go);
            }

            if (AssetDatabase.IsValidFolder(root))
            {
                foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { root }))
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    Consider(AssetDatabase.LoadAssetAtPath<GameObject>(path), path);
                }
            }

            if (!Directory.Exists(root))
                return;

            foreach (string file in Directory.EnumerateFiles(root, "*.prefab", SearchOption.AllDirectories))
            {
                string assetPath = file.Replace('\\', '/');
                int assetsIdx = assetPath.IndexOf("Assets/", StringComparison.Ordinal);
                if (assetsIdx < 0)
                    continue;
                assetPath = assetPath.Substring(assetsIdx);
                Consider(AssetDatabase.LoadAssetAtPath<GameObject>(assetPath), assetPath);
            }
        }

        static void CollectFromThirdPartyOrigins(
            List<AnimationClip> guards,
            List<AnimationClip> jabs,
            List<AnimationClip> hooks,
            List<AnimationClip> uppercuts,
            List<AnimationClip> straights,
            List<AnimationClip> bag,
            List<AnimationClip> allPunch,
            List<GameObject> humanoids)
        {
            if (!AssetDatabase.IsValidFolder("Assets/ThirdParty"))
                return;
            CollectClips("Assets/ThirdParty", guards, jabs, hooks, uppercuts, straights, bag, allPunch);
            CollectHumanoidPrefabs("Assets/ThirdParty", humanoids);
        }

        static void CollectByProductId(
            List<AnimationClip> guards,
            List<AnimationClip> jabs,
            List<AnimationClip> hooks,
            List<AnimationClip> uppercuts,
            List<AnimationClip> straights,
            List<AnimationClip> bag,
            List<AnimationClip> allPunch,
            List<GameObject> humanoids,
            List<string> usedRoots)
        {
            var productIds = new HashSet<string>(s_Packs.Select(p => p.ProductId.ToString()));
            var folders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (string guid in AssetDatabase.FindAssets("t:AnimationClip"))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (string.IsNullOrEmpty(path) || !path.StartsWith("Assets/", StringComparison.Ordinal))
                    continue;

                string originMeta = FindNearestMetaWithOrigin(path);
                if (originMeta == null)
                    continue;
                string text = File.ReadAllText(originMeta);
                bool match = false;
                foreach (string id in productIds)
                {
                    if (text.Contains("productId: " + id))
                    {
                        match = true;
                        break;
                    }
                }

                if (!match)
                    continue;

                string folder = path;
                int slash = path.LastIndexOf('/');
                if (slash > 0)
                    folder = path.Substring(0, slash);
                // Prefer a stable pack root (first 3 segments).
                string[] parts = folder.Split('/');
                string root = parts.Length >= 3 ? string.Join("/", parts.Take(3)) : folder;
                folders.Add(root);
            }

            foreach (string root in folders)
            {
                if (!usedRoots.Contains(root))
                    usedRoots.Add(root);
                CollectClips(root, guards, jabs, hooks, uppercuts, straights, bag, allPunch);
                CollectHumanoidPrefabs(root, humanoids);
            }
        }

        static string FindModelMeta(string assetPath)
        {
            // Walk up looking for an FBX/model .meta that owns this sub-asset.
            string dir = Path.GetDirectoryName(assetPath)?.Replace('\\', '/');
            while (!string.IsNullOrEmpty(dir) && dir.StartsWith("Assets", StringComparison.Ordinal))
            {
                foreach (string fbx in Directory.Exists(dir)
                             ? Directory.GetFiles(dir, "*.fbx")
                             : Array.Empty<string>())
                {
                    string meta = fbx.Replace('\\', '/') + ".meta";
                    if (File.Exists(meta))
                        return meta;
                }

                int slash = dir.LastIndexOf('/');
                if (slash <= 0)
                    break;
                dir = dir.Substring(0, slash);
            }

            return assetPath + ".meta";
        }

        static string FindNearestMetaWithOrigin(string assetPath)
        {
            string candidate = assetPath + ".meta";
            if (File.Exists(candidate) && File.ReadAllText(candidate).Contains("AssetOrigin:"))
                return candidate;

            string modelMeta = FindModelMeta(assetPath);
            if (File.Exists(modelMeta) && File.ReadAllText(modelMeta).Contains("AssetOrigin:"))
                return modelMeta;

            string dir = Path.GetDirectoryName(assetPath)?.Replace('\\', '/');
            while (!string.IsNullOrEmpty(dir) && dir.StartsWith("Assets", StringComparison.Ordinal))
            {
                // Check any .meta in folder for AssetOrigin (package root markers).
                if (Directory.Exists(dir))
                {
                    foreach (string meta in Directory.GetFiles(dir, "*.meta"))
                    {
                        string text = File.ReadAllText(meta);
                        if (text.Contains("AssetOrigin:") && text.Contains("productId:"))
                            return meta;
                    }
                }

                int slash = dir.LastIndexOf('/');
                if (slash <= 0)
                    break;
                dir = dir.Substring(0, slash);
            }

            return null;
        }

        static void Classify(
            AnimationClip clip,
            string assetPath,
            List<AnimationClip> guards,
            List<AnimationClip> jabs,
            List<AnimationClip> hooks,
            List<AnimationClip> uppercuts,
            List<AnimationClip> straights,
            List<AnimationClip> bag,
            List<AnimationClip> allPunch)
        {
            // Include file path — Magicpot names live on the FBX (`hp_hook_left_A.fbx`),
            // while Explosive clips are often just `Punch` / `Idle` inside `Male@Punch.FBX`.
            string n = (clip.name + " " + Path.GetFileNameWithoutExtension(assetPath)).ToLowerInvariant();
            if (n.Contains("kick") || n.Contains("death") || n.Contains("knockdown")
                || n.Contains("getup") || n.Contains("walk") || n.Contains("move_"))
                return;

            // Magicpot Vol.1: hp_/bp_/lp_ = high/body/low punch; idle_*; *_hook_*; *_upper_*; *_straight_*
            bool isIdle = n.Contains("idle") || n.Contains("guard") || n.Contains("stance")
                || n.Contains("wait") || n.Contains("ready") || n.Contains("fightidle");
            bool isHook = n.Contains("hook");
            bool isUpper = n.Contains("upper");
            bool isJab = n.Contains("jab");
            bool isStraight = n.Contains("straight") || n.Contains("cross")
                || n.Contains("hp_") || n.Contains("bp_") || n.Contains("lp_")
                || (n.Contains("punch") && !isHook && !isUpper);
            bool isBag = n.Contains("bag") || n.Contains("combo")
                || (n.Contains("punch") && (n.Contains("loop") || n.Contains("@punch")));

            if (isIdle)
                guards.Add(clip);
            if (isJab)
                jabs.Add(clip);
            if (isHook)
                hooks.Add(clip);
            if (isUpper)
                uppercuts.Add(clip);
            if (isStraight && !isHook && !isUpper && !isJab)
                straights.Add(clip);
            if (isBag || (isStraight && !isIdle))
                bag.Add(clip);
            if (isJab || isHook || isUpper || isStraight || n.Contains("attack") || n.Contains("fist"))
                allPunch.Add(clip);

            if (n.Contains("idle") || n is "idle" or "idling" or "stand")
                guards.Add(clip);
        }

        static AnimationClip[] Distinct(List<AnimationClip> list) =>
            list.Where(c => c != null).Distinct().ToArray();

        static GameObject[] Distinct(List<GameObject> list) =>
            list.Where(g => g != null).Distinct().ToArray();

        readonly struct PackSpec
        {
            public readonly string Title;
            public readonly int ProductId;
            public readonly string Folder;
            public readonly string[] CacheKeys;

            public PackSpec(string title, int productId, string folder, string[] cacheKeys)
            {
                Title = title;
                ProductId = productId;
                Folder = folder;
                CacheKeys = cacheKeys;
            }
        }
    }
}
#endif
