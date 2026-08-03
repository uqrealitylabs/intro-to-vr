using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Boots the title menu scene (judge-POV gym + mode carousel).
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public class StartMenuBootstrap : MonoBehaviour
    {
        void Awake()
        {
            if (FindAnyObjectByType<StartMenuController>() != null)
                return;

            Camera headCamera = Camera.main;
            if (headCamera == null)
            {
                var camObject = new GameObject("Start Camera", typeof(Camera), typeof(AudioListener));
                camObject.tag = "MainCamera";
                camObject.transform.position = new Vector3(0f, 1.4f, -1.2f);
                camObject.transform.rotation = Quaternion.Euler(8f, 0f, 0f);
                headCamera = camObject.GetComponent<Camera>();
            }

            // Desktop freelook is intentionally off — JudgeDofRig owns the cinematic view.

            var root = new GameObject("Start Menu Showcase");
            root.AddComponent<StartMenuController>().Configure(headCamera.transform);
        }
    }
}
