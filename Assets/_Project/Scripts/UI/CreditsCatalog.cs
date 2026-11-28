using System;
using UnityEngine;

namespace AutoSim.UI
{
    [Serializable]
    public struct CreditsEntry
    {
        public string Package;
        public string Body;
    }

    [CreateAssetMenu(menuName = "AutoSim/UI/Credits Catalog", fileName = "SO_Credits")]
    public sealed class CreditsCatalog : ScriptableObject
    {
        public CreditsEntry[] Entries = Array.Empty<CreditsEntry>();
    }
}
