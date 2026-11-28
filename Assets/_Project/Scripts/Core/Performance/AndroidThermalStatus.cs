using UnityEngine;

namespace AutoSim.Core.Performance
{
    /// <summary>PowerManager thermal status. Editor and non-Android return none.</summary>
    public static class AndroidThermalStatus
    {
        public const int None = 0;
        public const int Severe = 3;

        public static int Read()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using var pm = activity.Call<AndroidJavaObject>("getSystemService", "power");
                if (pm == null)
                    return None;
                int sdk = new AndroidJavaClass("android.os.Build$VERSION").GetStatic<int>("SDK_INT");
                if (sdk < 29)
                    return None;
                return pm.Call<int>("getCurrentThermalStatus");
            }
            catch (System.Exception)
            {
                return None;
            }
#else
            return None;
#endif
        }
    }
}
