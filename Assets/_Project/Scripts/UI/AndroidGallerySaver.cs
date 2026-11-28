using System;
using System.IO;
using AutoSim.Core.Logging;
using UnityEngine;

namespace AutoSim.UI
{
    /// <summary>Copies a PNG into the Android gallery through MediaStore. No plugin.</summary>
    public static class AndroidGallerySaver
    {
        public static void TryInsert(string absolutePath)
        {
            if (string.IsNullOrEmpty(absolutePath) || !File.Exists(absolutePath))
                return;
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using var resolver = activity.Call<AndroidJavaObject>("getContentResolver");
                using var values = new AndroidJavaObject("android.content.ContentValues");
                using var media = new AndroidJavaClass("android.provider.MediaStore$Images$Media");
                values.Call("put", "_display_name", Path.GetFileName(absolutePath));
                values.Call("put", "mime_type", "image/png");
                int sdk = new AndroidJavaClass("android.os.Build$VERSION").GetStatic<int>("SDK_INT");
                if (sdk >= 29)
                {
                    values.Call("put", "relative_path", "Pictures/AutoSim");
                    values.Call("put", "is_pending", 1);
                }

                using AndroidJavaObject uri = resolver.Call<AndroidJavaObject>(
                    "insert",
                    media.GetStatic<AndroidJavaObject>("EXTERNAL_CONTENT_URI"),
                    values);
                if (uri == null)
                    return;

                using AndroidJavaObject stream = resolver.Call<AndroidJavaObject>("openOutputStream", uri);
                byte[] bytes = File.ReadAllBytes(absolutePath);
                stream.Call("write", bytes);
                stream.Call("flush");
                stream.Call("close");
                if (sdk >= 29)
                {
                    using var done = new AndroidJavaObject("android.content.ContentValues");
                    done.Call("put", "is_pending", 0);
                    resolver.Call<int>("update", uri, done, null, null);
                }
            }
            catch (Exception exception)
            {
                Log.Warn("UI", "Gallery save failed: " + exception.Message);
            }
#endif
        }
    }
}
