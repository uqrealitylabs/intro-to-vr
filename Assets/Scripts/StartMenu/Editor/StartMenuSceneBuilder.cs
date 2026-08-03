#if UNITY_EDITOR
using UnityEditor;

namespace IntroToVR.Boxing.Editor
{
    /// <summary>Legacy entry — StartMenu now builds via <see cref="CreedRooftopBaker"/>.</summary>
    public static class StartMenuSceneBuilder
    {
        /// <summary>Batchmode: -executeMethod IntroToVR.Boxing.Editor.StartMenuSceneBuilder.BuildBatch</summary>
        public static void BuildBatch() => CreedRooftopBaker.BakeBatch();
    }
}
#endif
