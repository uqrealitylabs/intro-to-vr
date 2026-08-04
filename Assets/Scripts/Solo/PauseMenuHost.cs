using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace IntroToVR.Boxing
{
    /// <summary>In-round pause: Resume / Setting / Menu with neon Pause title.</summary>
    public sealed class PauseMenuHost : MonoBehaviour
    {
        const string k_MenuScene = "StartMenu";

        SongChartPlayer m_Player;
        DesktopLook m_Look;
        CanvasGroup m_Group;
        GameObject m_RootPanel;
        GameObject m_SettingsSheet;
        TMP_Text m_DiffLabel;
        bool m_Open;

        public static PauseMenuHost Create(Transform parent, SongChartPlayer player)
        {
            var go = new GameObject("Pause Menu", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(PauseMenuHost));
            go.transform.SetParent(parent, false);
            Canvas canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 200;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            PauseMenuHost host = go.GetComponent<PauseMenuHost>();
            host.m_Player = player;
            host.m_Look = Object.FindAnyObjectByType<DesktopLook>();
            host.Build();
            host.SetOpen(false);
            return host;
        }

        void Build()
        {
            var dimGo = new GameObject("Dim", typeof(RectTransform), typeof(Image));
            dimGo.transform.SetParent(transform, false);
            Image dim = dimGo.GetComponent<Image>();
            dim.color = new Color(0.12f, 0.12f, 0.14f, 0.45f);
            SoloGlassUi.Stretch(dim.rectTransform);

            RectTransform panel = SoloGlassUi.BuildPanel(
                transform, "Pause Panel", new Vector2(440f, 520f),
                new Color(0.65f, 0.66f, 0.7f, 1f), SoloGlassUi.PauseGrey);
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0.5f);
            panel.anchoredPosition = Vector2.zero;
            m_RootPanel = panel.gameObject;

            SoloPauseBlur.Create(panel, SoloGlassUi.RoundedPanel(), Camera.main);

            TMP_Text title = SoloGlassUi.CreateLabel(panel, "Title", 64f);
            SoloGlassUi.StyleNeon(title, "PAUSE", 64f, SoloGlassUi.NeonRed, 8f);
            RectTransform titleRt = title.rectTransform;
            titleRt.anchorMin = titleRt.anchorMax = new Vector2(0.5f, 1f);
            titleRt.pivot = new Vector2(0.5f, 1f);
            titleRt.anchoredPosition = new Vector2(0f, -36f);
            titleRt.sizeDelta = new Vector2(360f, 80f);
            title.alignment = TextAlignmentOptions.Center;

            // Clear vertical gaps between Resume / Setting / Menu.
            const float gap = 96f;
            float y0 = 70f;
            SoloGlassUi.CreateNeonButton(
                panel, "Resume", "RESUME", new Vector2(0f, y0), 280f,
                SoloGlassUi.NeonBlue, Resume);
            SoloGlassUi.CreateNeonButton(
                panel, "Setting", "SETTING", new Vector2(0f, y0 - gap), 280f,
                SoloGlassUi.NeonRed, ToggleSettings);
            SoloGlassUi.CreateNeonButton(
                panel, "Menu", "MENU", new Vector2(0f, y0 - gap * 2f), 280f,
                SoloGlassUi.NeonBlue, GoMenu);

            m_SettingsSheet = BuildSettings(panel);
            m_SettingsSheet.SetActive(false);

            m_Group = gameObject.AddComponent<CanvasGroup>();
            m_Group.interactable = false;
            m_Group.blocksRaycasts = false;
        }

        GameObject BuildSettings(RectTransform parent)
        {
            RectTransform sheet = SoloGlassUi.BuildPanel(
                parent, "Settings", new Vector2(300f, 170f),
                SoloGlassUi.NeonBlue, SoloGlassUi.PauseGrey);
            sheet.anchoredPosition = new Vector2(0f, -230f);

            TMP_Text label = SoloGlassUi.CreateLabel(sheet, "Diff", 22f);
            SoloGlassUi.StyleNeon(label, "DIFFICULTY", 22f, SoloGlassUi.NeonBlue, 3f);
            RectTransform labelRt = label.rectTransform;
            labelRt.anchorMin = labelRt.anchorMax = new Vector2(0.5f, 1f);
            labelRt.pivot = new Vector2(0.5f, 1f);
            labelRt.anchoredPosition = new Vector2(0f, -16f);
            labelRt.sizeDelta = new Vector2(260f, 36f);
            label.alignment = TextAlignmentOptions.Center;

            Button btn = SoloGlassUi.CreateNeonButton(
                sheet, "DiffBtn", DifficultySettings.Label, new Vector2(0f, -28f), 220f,
                SoloGlassUi.NeonBlue, CycleDiff);
            m_DiffLabel = btn.GetComponentInChildren<TMP_Text>();
            return sheet.gameObject;
        }

        void Update()
        {
            Keyboard kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame)
                Toggle();
            Gamepad pad = Gamepad.current;
            if (pad != null && pad.startButton.wasPressedThisFrame)
                Toggle();
        }

        void Toggle()
        {
            if (m_Open)
                Resume();
            else
                Pause();
        }

        public void Pause()
        {
            if (m_Open)
                return;
            SetOpen(true);
            Time.timeScale = 0f;
            m_Player?.PauseAudio();
            m_Look?.SetLocked(true);
        }

        public void Resume()
        {
            if (!m_Open)
                return;
            if (m_SettingsSheet != null)
                m_SettingsSheet.SetActive(false);
            SetOpen(false);
            Time.timeScale = 1f;
            m_Player?.ResumeAudio();
            m_Look?.SetLocked(false);
        }

        void ToggleSettings()
        {
            if (m_SettingsSheet == null)
                return;
            bool next = !m_SettingsSheet.activeSelf;
            m_SettingsSheet.SetActive(next);
            if (m_DiffLabel != null)
                m_DiffLabel.text = DifficultySettings.Label;
        }

        void CycleDiff()
        {
            DifficultySettings.Cycle(1);
            if (m_DiffLabel != null)
                m_DiffLabel.text = DifficultySettings.Label;
        }

        void GoMenu()
        {
            Time.timeScale = 1f;
            m_Look?.SetLocked(false);
            m_Player?.Stop();
            SceneManager.LoadScene(k_MenuScene);
        }

        void SetOpen(bool open)
        {
            m_Open = open;
            if (m_Group != null)
            {
                m_Group.alpha = open ? 1f : 0f;
                m_Group.interactable = open;
                m_Group.blocksRaycasts = open;
            }

            if (m_RootPanel != null)
                m_RootPanel.SetActive(open);
        }

        void OnDestroy()
        {
            if (m_Open)
                Time.timeScale = 1f;
        }
    }
}
