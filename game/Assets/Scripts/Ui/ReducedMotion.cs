#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif
using UnityEngine;

namespace Starflare.Ui
{
    /// <summary>
    /// Whether the phone asks for less motion: iOS's Reduce Motion, or Android with its
    /// animations switched off. Screens ask as a scene starts and, if so, fade without rising,
    /// scaling or pulsing. Read from the system each time, never kept.
    /// </summary>
    public static class ReducedMotion
    {
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")]
        static extern bool _starflareReduceMotion();
#endif

        public static bool Asked()
        {
#if UNITY_IOS && !UNITY_EDITOR
            return _starflareReduceMotion();
#elif UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using var resolver = activity.Call<AndroidJavaObject>("getContentResolver");
                using var global = new AndroidJavaClass("android.provider.Settings$Global");
                return global.CallStatic<float>("getFloat", resolver, "animator_duration_scale", 1f) == 0f;
            }
            catch (AndroidJavaException)
            {
                return false;
            }
#else
            return false;
#endif
        }
    }
}
