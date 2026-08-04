using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Boots the same playable round as Solo, but as a local two-player challenge.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public class MultiplayerBootstrap : SoloBootstrap
    {
        protected override GameMode Mode => GameMode.LocalChallenge;
    }
}
