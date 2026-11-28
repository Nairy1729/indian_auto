using UnityEngine;

namespace AutoSim.Core.Logging
{
    public static class Log
    {
        public static void Info(string tag, string message) =>
            Debug.Log($"[AutoSim:{tag}] {message}");

        public static void Warn(string tag, string message) =>
            Debug.LogWarning($"[AutoSim:{tag}] {message}");

        public static void Error(string tag, string message) =>
            Debug.LogError($"[AutoSim:{tag}] {message}");
    }
}
