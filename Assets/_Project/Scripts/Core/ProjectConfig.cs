using UnityEngine;

namespace AutoSim.Core
{
    /// <summary>
    /// Android / product identity for Editor Setup menus. Never store keystore passwords here —
    /// enter those in Player Settings → Publishing Settings (human only).
    /// </summary>
    [CreateAssetMenu(menuName = "AutoSim/Settings/Project Config", fileName = "SO_ProjectConfig")]
    public sealed class ProjectConfig : ScriptableObject
    {
        public const string PlaceholderPackageFragment = "yourstudio";

        [Header("Identity")]
        public string companyName = "";
        public string productName = "AutoSim";
        [Tooltip("Replace com.yourstudio.autosim before any store build.")]
        public string packageName = "com.yourstudio.autosim";
        public string versionName = "0.1.0";
        public int bundleVersionCode = 1;

        [Header("Android")]
        [Tooltip("Minimum Android API. Configure Android applies at least 26.")]
        public int minSdk = 26;

        [Tooltip("Target Android API. Play requires 36+ for new apps and updates from 31 Aug 2026.")]
        public int targetSdk = 36;

        [Tooltip("Play Console category. Not an APK field — copied into the store listing draft.")]
        public string storeCategory = "Game";
        [Tooltip("Relative path from project root, e.g. UserSettings/android.keystore (do not commit).")]
        public string keystoreRelativePath = "UserSettings/android.keystore";
        public string keyAlias = "autosim";

        /// <summary>Returns an error message if invalid; otherwise null.</summary>
        public string GetValidationError()
        {
            if (string.IsNullOrWhiteSpace(packageName))
                return "packageName is empty.";

            if (packageName.IndexOf(PlaceholderPackageFragment, System.StringComparison.OrdinalIgnoreCase) >= 0)
                return $"packageName still contains '{PlaceholderPackageFragment}' placeholder — replace before release builds.";

            if (string.IsNullOrWhiteSpace(productName))
                return "productName is empty.";

            if (minSdk < 26)
                return "minSdk must be >= 26.";

            if (targetSdk < 36)
                return "targetSdk must be >= 36 (Play requirement from 31 Aug 2026).";

            return null;
        }

        public bool HasPlaceholderPackage =>
            !string.IsNullOrEmpty(packageName) &&
            packageName.IndexOf(PlaceholderPackageFragment, System.StringComparison.OrdinalIgnoreCase) >= 0;

#if UNITY_EDITOR
        void OnValidate()
        {
            if (HasPlaceholderPackage)
            {
                Debug.LogError(
                    "[AutoSim] ProjectConfig.packageName still contains 'yourstudio'. " +
                    "Replace with your studio id before shipping (passwords stay in Editor Publishing Settings only).",
                    this);
            }
        }
#endif
    }
}
