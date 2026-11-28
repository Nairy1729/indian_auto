using UnityEngine;

namespace AutoSim.Input
{
    /// <summary>Android VibrationEffect with Handheld.Vibrate fallback. No third-party plugin.</summary>
    public static class AndroidVibration
    {
        public static void Play(int milliseconds, int amplitude)
        {
            milliseconds = Mathf.Clamp(milliseconds, 10, 400);
            amplitude = Mathf.Clamp(amplitude, 1, 255);

#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                using var vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                if (vibrator == null)
                {
                    Handheld.Vibrate();
                    return;
                }

                using var effectClass = new AndroidJavaClass("android.os.VibrationEffect");
                int sdk = new AndroidJavaClass("android.os.Build$VERSION").GetStatic<int>("SDK_INT");
                if (sdk >= 26)
                {
                    using AndroidJavaObject effect = effectClass.CallStatic<AndroidJavaObject>(
                        "createOneShot", (long)milliseconds, amplitude);
                    vibrator.Call("vibrate", effect);
                }
                else
                {
                    vibrator.Call("vibrate", (long)milliseconds);
                }

                return;
            }
            catch (System.Exception)
            {
                Handheld.Vibrate();
                return;
            }
#else
            if (milliseconds >= 40)
                Handheld.Vibrate();
#endif
        }
    }
}
