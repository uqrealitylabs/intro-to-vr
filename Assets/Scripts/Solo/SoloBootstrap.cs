using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Boots a playable boxing round for the Solo scene (one player) on the Creed ring.
    /// Multiplayer subclasses this and overrides <see cref="Mode"/>.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public class SoloBootstrap : MonoBehaviour
    {
        protected virtual GameMode Mode => GameMode.SinglePlayer;

        void Awake()
        {
            if (FindAnyObjectByType<BlockSpawner>() != null)
                return;

            GameObject arena = ArenaEnvironment.EnsureCreed(transform, out Vector3 ringCenter, out float deckY);
            Camera playerCamera = EnsureCamera();
            ArenaEnvironment.PlantCamera(playerCamera, ringCenter, deckY);
            DesktopLook.Attach(playerCamera);
            InstallKnownRigGloves();
            EnsureEventSystem();

            var root = new GameObject("Play Runtime");
            root.transform.SetParent(transform, false);
            root.SetActive(false);

            BlockVisualConfig visuals = BlockVisualConfig.Load();
            BlockHitDetector.SetVisualConfig(visuals);

            GameObject blockTemplate = CreateBlockTemplate(root.transform);
            BlockSpawner spawner = CreateSpawner(root.transform, blockTemplate, playerCamera.transform, ringCenter);
            HitCounter score = CreateScore(root.transform, out TMP_Text sessionText);

            var musicObject = new GameObject("Chart Audio");
            musicObject.transform.SetParent(root.transform, false);
            AudioSource audioSource = musicObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
            audioSource.volume = 0.8f;
            SongChartPlayer chartPlayer = musicObject.AddComponent<SongChartPlayer>();
            chartPlayer.Configure(audioSource);
            if (Object.FindAnyObjectByType<AudioListener>() == null)
                playerCamera.gameObject.AddComponent<AudioListener>();

            GameSession session = root.AddComponent<GameSession>();
            session.Configure(spawner, score, sessionText, Mode, autoStart: false, chartPlayer);

            PunchInput.Create(root.transform);
            FightGloveVisuals.Create(root.transform, playerCamera);
            InjuryFeedback.Create(root.transform);

            SongChartCatalog catalog = SongChartCatalog.Load();
            SongPickerHost.Create(
                root.transform, ringCenter, deckY, catalog, chartPlayer, spawner, session);
            PauseMenuHost.Create(root.transform, chartPlayer);

            if (arena != null)
                arena.transform.SetParent(transform, true);

            root.SetActive(true);
        }

        static Camera EnsureCamera()
        {
            if (Camera.main != null)
                return Camera.main;

            var camObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camObject.tag = "MainCamera";
            camObject.transform.position = new Vector3(0f, 1.4f, 0f);
            return camObject.GetComponent<Camera>();
        }

        static void EnsureEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null)
                return;

            var go = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            go.transform.SetParent(null, false);
        }

        static GameObject CreateBlockTemplate(Transform parent)
        {
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = "Punch Block Template";
            block.transform.SetParent(parent);
            block.SetActive(false);

            MeshFilter filter = block.GetComponent<MeshFilter>();
            // Rounder slab so the enamel cue sits on something that feels thick, not sharp.
            filter.sharedMesh = GlassBlockMesh.RoundedCube(0.24f);
            block.transform.localScale = new Vector3(0.46f, 0.46f, 0.38f);

            Renderer blockRenderer = block.GetComponent<Renderer>();
            // TODO: Template tint (Easy Part A)
            Material blockMaterial = GlassBlockMesh.CreateGlass(new Color(0.42f, 0.88f, 1f, 0.78f));
            if (blockMaterial != null)
                blockRenderer.sharedMaterial = blockMaterial;

            block.GetComponent<BoxCollider>().isTrigger = true;
            Rigidbody body = block.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            block.AddComponent<BlockMover>();
            BlockHitDetector detector = block.AddComponent<BlockHitDetector>();

            // Front face (+Z toward player when block looks at them). TMP faces -Z, so yaw 180.
            var cueObject = new GameObject("Cue");
            cueObject.transform.SetParent(block.transform, false);
            cueObject.transform.localPosition = new Vector3(0f, 0f, 0.52f);
            cueObject.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            TextMeshPro cueText = cueObject.AddComponent<TextMeshPro>();
            if (TMP_Settings.defaultFontAsset != null)
                cueText.font = TMP_Settings.defaultFontAsset;
            cueText.alignment = TextAlignmentOptions.Center;
            cueText.fontSize = 12f;
            cueText.fontStyle = FontStyles.Bold;
            cueText.color = new Color(1f, 0.97f, 0.92f, 1f);
            if (cueText.font != null)
            {
                cueText.outlineWidth = 0.55f;
                cueText.outlineColor = new Color(0.08f, 0.05f, 0.12f, 0.92f);
            }

            cueText.rectTransform.sizeDelta = new Vector2(1f, 1f);
            detector.ConfigureCueText(cueText);
            return block;
        }

        static BlockSpawner CreateSpawner(
            Transform parent, GameObject blockTemplate, Transform player, Vector3 ringCenter)
        {
            var spawnObject = new GameObject("Block Spawner");
            spawnObject.transform.SetParent(parent);
            Vector3 spawnPos = ringCenter + new Vector3(0f, 1.4f, 5.5f);
            spawnObject.transform.position = spawnPos;
            Vector3 flat = player.position - spawnPos;
            flat.y = 0f;
            if (flat.sqrMagnitude > 1e-4f)
                spawnObject.transform.rotation = Quaternion.LookRotation(flat.normalized, Vector3.up);
            else
                spawnObject.transform.rotation = player.rotation;

            BlockSpawner spawner = spawnObject.AddComponent<BlockSpawner>();
            spawner.Configure(blockTemplate, spawnObject.transform, player, 2026, autoStart: false);
            return spawner;
        }

        static HitCounter CreateScore(Transform parent, out TMP_Text sessionText)
        {
            var canvasObject = new GameObject(
                "Boxing HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(parent);
            canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            RectTransform scorePanel = SoloGlassUi.BuildPanel(
                canvasObject.transform, "Score Panel", new Vector2(320f, 150f), SoloGlassUi.NeonBlue);
            scorePanel.anchorMin = scorePanel.anchorMax = new Vector2(0f, 1f);
            scorePanel.pivot = new Vector2(0f, 1f);
            scorePanel.anchoredPosition = new Vector2(24f, -24f);

            TMP_Text scoreText = SoloGlassUi.CreateLabel(scorePanel, "Score", 26f);
            SoloGlassUi.StyleNeon(scoreText, "SCORE  0", 26f, SoloGlassUi.NeonBlue, 2f);
            RectTransform scoreRt = scoreText.rectTransform;
            scoreRt.anchorMin = new Vector2(0f, 0.45f);
            scoreRt.anchorMax = new Vector2(1f, 1f);
            scoreRt.offsetMin = new Vector2(18f, 0f);
            scoreRt.offsetMax = new Vector2(-18f, -14f);
            scoreText.alignment = TextAlignmentOptions.Left;

            TMP_Text comboText = SoloGlassUi.CreateLabel(scorePanel, "Combo", 22f);
            SoloGlassUi.StyleNeon(comboText, "COMBO", 22f, SoloGlassUi.NeonRed, 2f);
            RectTransform comboRt = comboText.rectTransform;
            comboRt.anchorMin = new Vector2(0f, 0f);
            comboRt.anchorMax = new Vector2(1f, 0.5f);
            comboRt.offsetMin = new Vector2(18f, 12f);
            comboRt.offsetMax = new Vector2(-18f, -4f);
            comboText.alignment = TextAlignmentOptions.Left;

            RectTransform sessionPanel = SoloGlassUi.BuildPanel(
                canvasObject.transform, "Session Panel", new Vector2(280f, 72f), SoloGlassUi.NeonRed);
            sessionPanel.anchorMin = sessionPanel.anchorMax = new Vector2(1f, 1f);
            sessionPanel.pivot = new Vector2(1f, 1f);
            sessionPanel.anchoredPosition = new Vector2(-24f, -24f);

            sessionText = SoloGlassUi.CreateLabel(sessionPanel, "Session", 22f);
            SoloGlassUi.StyleNeon(sessionText, "", 22f, SoloGlassUi.NeonRed, 2f);
            SoloGlassUi.Stretch(sessionText.rectTransform, new Vector2(16f, 10f), new Vector2(-16f, -10f));
            sessionText.alignment = TextAlignmentOptions.Center;

            HitCounter score = canvasObject.AddComponent<HitCounter>();
            score.Configure(scoreText, comboText);
            return score;
        }

        public static void InstallKnownRigGloves()
        {
            Transform[] transforms = FindObjectsByType<Transform>(FindObjectsInactive.Include);
            foreach (Transform candidate in transforms)
            {
                string n = candidate.name;
                if (n == "Left Controller" || n == "LeftHand Controller" || n == "Left Hand"
                    || n == "LeftHand" || n == "Hand_L")
                    AddGlove(candidate.gameObject, HandSide.Left);
                else if (n == "Right Controller" || n == "RightHand Controller" || n == "Right Hand"
                    || n == "RightHand" || n == "Hand_R")
                    AddGlove(candidate.gameObject, HandSide.Right);
            }
        }

        static void AddGlove(GameObject target, HandSide hand)
        {
            PunchGlove glove = target.GetComponent<PunchGlove>();
            if (glove == null)
                glove = target.AddComponent<PunchGlove>();
            glove.Configure(hand);

            if (target.GetComponentInChildren<Collider>() == null)
            {
                SphereCollider collider = target.AddComponent<SphereCollider>();
                collider.isTrigger = true;
                collider.radius = 0.09f;
            }

            // Trigger contact needs a Rigidbody on one side. Block is kinematic. Glove too.
            if (target.GetComponent<Rigidbody>() == null)
            {
                Rigidbody body = target.AddComponent<Rigidbody>();
                body.isKinematic = true;
                body.useGravity = false;
            }

            EnsureVisibleGloveMesh(target, hand);
        }

        static void EnsureVisibleGloveMesh(GameObject target, HandSide hand)
        {
            if (target.GetComponentInChildren<MeshFilter>() != null)
                return;

            GameObject mesh = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            mesh.name = hand == HandSide.Left ? "Left Glove Mesh" : "Right Glove Mesh";
            Object.Destroy(mesh.GetComponent<Collider>());
            mesh.transform.SetParent(target.transform, false);
            mesh.transform.localPosition = Vector3.zero;
            mesh.transform.localScale = new Vector3(0.11f, 0.09f, 0.13f);

            Color colour = hand == HandSide.Left
                ? new Color(0.85f, 0.12f, 0.18f)
                : new Color(0.15f, 0.35f, 0.95f);
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                return;

            var mat = new Material(shader);
            mat.SetColor("_BaseColor", colour);
            mat.SetFloat("_Smoothness", 0.45f);
            mesh.GetComponent<Renderer>().sharedMaterial = mat;
        }
    }
}
