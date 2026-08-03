using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Title screen that picks Single Player or Multiplayer before a round starts.
    ///
    /// Teaching notes (PC + VR share this one script):
    /// 1. Selection state lives in <see cref="ModeCarousel"/> — pure C#, easy to test.
    /// 2. This component only reads input and updates UI, then calls <see cref="GameSession"/>.
    /// 3. We avoid XR UI raycasts so the boxing assembly stays free of XRI dependencies.
    ///    Keyboard / mouse / XR thumbsticks all drive the same Move / Confirm methods.
    ///
    /// Controls:
    /// - Swipe / drag horizontally, ← → keys, or XR stick left/right to change mode.
    /// - Space, Enter, mouse click, or XR trigger / primary button to start.
    /// </summary>
    public class StartMenu : MonoBehaviour
    {
        // How far (in screen pixels) a drag must travel before it counts as a swipe.
        const float k_MouseSwipePixels = 80f;

        // XR stick must pass this to count as one discrete swipe (then wait for release).
        const float k_StickSwipe = 0.65f;

        // How far in front of the camera the world-space panel sits (metres).
        const float k_PanelDistance = 1.8f;

        static readonly List<XRDisplaySubsystem> s_XrDisplays = new();

        [SerializeField]
        GameSession m_Session;

        [SerializeField]
        Transform m_Head;

        [SerializeField]
        DesktopPunchInput m_DesktopInput;

        // Two cards only: solo vs same-seed local multiplayer (not online netcode).
        readonly ModeCarousel m_Carousel = new(GameMode.SinglePlayer, GameMode.LocalChallenge);

        Canvas m_Canvas;
        TMP_Text m_ModeLabel;
        TMP_Text m_DetailLabel;
        TMP_Text m_HintLabel;
        Vector2 m_DragStart;
        bool m_Dragging;
        bool m_StickLatched;
        bool m_XrConfirmHeld;
        bool m_Started;

        /// <summary>
        /// Wires references created by <see cref="BoxingDemoBootstrap"/>.
        /// </summary>
        public void Configure(GameSession session, Transform head, DesktopPunchInput desktopInput)
        {
            m_Session = session;
            m_Head = head;
            m_DesktopInput = desktopInput;
        }

        void Start()
        {
            if (m_Session == null)
                m_Session = FindAnyObjectByType<GameSession>();
            if (m_Head == null && Camera.main != null)
                m_Head = Camera.main.transform;

            // Punch bindings include A/S/D — disable them while the menu owns left/right.
            if (m_DesktopInput != null)
                m_DesktopInput.enabled = false;

            BuildPanel();
            RefreshLabels();

            // Ignore a trigger that was already held when the menu appeared.
            m_XrConfirmHeld = IsNodeButtonPressed(XRNode.RightHand)
                || IsNodeButtonPressed(XRNode.LeftHand);
        }

        void Update()
        {
            if (m_Started || m_Canvas == null)
                return;

            // Keep the panel in front of the player (works for seated PC and headset).
            FollowHead();

            ReadKeyboard();
            ReadMouseGesture();
            ReadXrStick();
            if (ReadConfirm())
                Confirm();
        }

        void FollowHead()
        {
            if (m_Head == null)
                return;

            Vector3 target = m_Head.position + (m_Head.forward * k_PanelDistance);
            m_Canvas.transform.position = target;
            // Face the player: look from panel toward the head.
            m_Canvas.transform.rotation = Quaternion.LookRotation(
                m_Canvas.transform.position - m_Head.position, m_Head.up);
        }

        void ReadKeyboard()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            // Arrow keys only — letter keys stay reserved for punches after confirm.
            if (keyboard.leftArrowKey.wasPressedThisFrame)
                ApplySwipe(-1);
            else if (keyboard.rightArrowKey.wasPressedThisFrame)
                ApplySwipe(1);
        }

        void ReadMouseGesture()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null)
                return;

            // One press→release gesture: long travel = swipe, short travel = confirm.
            // Works for a desktop window and when clicking the headset mirror view.
            if (mouse.leftButton.wasPressedThisFrame)
            {
                m_Dragging = true;
                m_DragStart = mouse.position.ReadValue();
            }

            if (!m_Dragging || !mouse.leftButton.wasReleasedThisFrame)
                return;

            m_Dragging = false;
            float deltaX = mouse.position.ReadValue().x - m_DragStart.x;
            if (Mathf.Abs(deltaX) >= k_MouseSwipePixels)
            {
                // Cursor moved left → next card (classic carousel direction).
                ApplySwipe(deltaX < 0f ? 1 : -1);
                return;
            }

            Confirm();
        }

        void ReadXrStick()
        {
            // XR Common Usages work on controllers without referencing XR Interaction Toolkit.
            if (!TryReadStick(out Vector2 stick))
                return;

            if (Mathf.Abs(stick.x) < 0.35f)
            {
                m_StickLatched = false;
                return;
            }

            if (m_StickLatched)
                return;

            if (stick.x <= -k_StickSwipe)
            {
                ApplySwipe(1);
                m_StickLatched = true;
            }
            else if (stick.x >= k_StickSwipe)
            {
                ApplySwipe(-1);
                m_StickLatched = true;
            }
        }

        static bool TryReadStick(out Vector2 stick)
        {
            stick = Vector2.zero;
            bool found = false;

            // Prefer the right stick; fall back to left so either hand can swipe.
            if (ReadNodeStick(XRNode.RightHand, out stick))
                found = true;
            else if (ReadNodeStick(XRNode.LeftHand, out stick))
                found = true;

            return found;
        }

        static bool ReadNodeStick(XRNode node, out Vector2 stick)
        {
            stick = Vector2.zero;
            // Qualify XR types — Input System also defines InputDevice / CommonUsages.
            UnityEngine.XR.InputDevice device = InputDevices.GetDeviceAtXRNode(node);
            return device.isValid
                && device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primary2DAxis, out stick);
        }

        bool ReadConfirm()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null &&
                (keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame))
                return true;

            // XR buttons have no wasPressedThisFrame — edge-detect so holding does not re-fire.
            bool xrDown = IsNodeButtonPressed(XRNode.RightHand) || IsNodeButtonPressed(XRNode.LeftHand);
            bool xrPressed = xrDown && !m_XrConfirmHeld;
            m_XrConfirmHeld = xrDown;
            return xrPressed;
        }

        static bool IsNodeButtonPressed(XRNode node)
        {
            UnityEngine.XR.InputDevice device = InputDevices.GetDeviceAtXRNode(node);
            if (!device.isValid)
                return false;

            // Trigger or primary face button — whichever the runtime exposes.
            if (device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.triggerButton, out bool trigger)
                && trigger)
                return true;
            return device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primaryButton, out bool primary)
                && primary;
        }

        void ApplySwipe(int direction)
        {
            m_Carousel.Move(direction);
            RefreshLabels();
        }

        void Confirm()
        {
            if (m_Started || m_Session == null)
                return;

            m_Started = true;
            m_Session.SetMode((int)m_Carousel.Selected);
            m_Session.StartSession();

            if (m_DesktopInput != null)
                m_DesktopInput.enabled = true;

            if (m_Canvas != null)
                m_Canvas.gameObject.SetActive(false);
        }

        void RefreshLabels()
        {
            bool solo = m_Carousel.Selected == GameMode.SinglePlayer;
            if (m_ModeLabel != null)
                m_ModeLabel.text = solo ? "SINGLE PLAYER" : "MULTIPLAYER";
            if (m_DetailLabel != null)
            {
                m_DetailLabel.text = solo
                    ? "One round. Beat your own score."
                    : "Local Challenge — same seed, two turns on this machine.";
            }

            if (m_HintLabel == null)
                return;

            m_HintLabel.text = IsXrRunning()
                ? "Stick ← → to switch · Trigger to start"
                : "Swipe or ← → to switch · Space / click to start";
        }

        static bool IsXrRunning()
        {
            s_XrDisplays.Clear();
            SubsystemManager.GetSubsystems(s_XrDisplays);
            foreach (XRDisplaySubsystem display in s_XrDisplays)
            {
                if (display.running)
                    return true;
            }

            return false;
        }

        void BuildPanel()
        {
            // World Space canvas: readable in a headset and still fine on a flat monitor.
            var canvasObject = new GameObject(
                "Start Menu", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);

            m_Canvas = canvasObject.GetComponent<Canvas>();
            m_Canvas.renderMode = RenderMode.WorldSpace;

            RectTransform canvasRect = canvasObject.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(900f, 520f);
            // ~2 mm per UI unit keeps text comfortable at k_PanelDistance.
            canvasObject.transform.localScale = Vector3.one * 0.002f;

            Image backdrop = CreateUiObject("Backdrop", canvasObject.transform)
                .AddComponent<Image>();
            backdrop.color = new Color(0.05f, 0.07f, 0.12f, 0.92f);
            Stretch(backdrop.rectTransform);

            CreateCenteredLabel(canvasObject.transform, "Title", "INTRO TO VR · BOXING",
                42f, new Vector2(0f, 170f), out _);
            CreateCenteredLabel(canvasObject.transform, "Mode", "SINGLE PLAYER",
                54f, new Vector2(0f, 40f), out m_ModeLabel);
            CreateCenteredLabel(canvasObject.transform, "Detail", string.Empty,
                26f, new Vector2(0f, -50f), out m_DetailLabel);
            CreateCenteredLabel(canvasObject.transform, "Hint", string.Empty,
                22f, new Vector2(0f, -160f), out m_HintLabel);

            m_DetailLabel.color = new Color(0.75f, 0.85f, 1f);
            m_HintLabel.color = new Color(0.65f, 0.7f, 0.8f);
        }

        static GameObject CreateUiObject(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        static void CreateCenteredLabel(
            Transform parent, string name, string text, float size, Vector2 anchored, out TMP_Text label)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            RectTransform rect = tmp.rectTransform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchored;
            rect.sizeDelta = new Vector2(820f, 80f);
            label = tmp;
        }
    }
}
