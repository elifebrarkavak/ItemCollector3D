using UnityEngine;

namespace ItemCollector3D.Platform
{
    /// <summary>
    /// iOS and Android (device builds): asks for 60 frames per second. Unity does not request a frame rate on its own on a phone (nothing in the game sets one), so an iPhone would
    /// fall back to its default pacing instead of the smooth 60 fps the joystick and camera are tuned for. The iPhone 15 Pro Max can go to 120 Hz, but that
    /// also needs an Info.plist key and costs battery; 60 is the sensible test target. Android is included only for device builds (not in the Editor, even
    /// when Android is the active build target); Standalone and the Editor behave exactly as before. The class keeps its original name so nothing else changes.
    /// </summary>
    public static class IosFrameRate
    {
        public const int TargetFrameRate = 60;

#if UNITY_IOS || (UNITY_ANDROID && !UNITY_EDITOR)
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Apply()
        {
            Application.targetFrameRate = TargetFrameRate;
        }
#endif
    }
}
