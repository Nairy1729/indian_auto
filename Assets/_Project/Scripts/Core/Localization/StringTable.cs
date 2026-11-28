using System;
using UnityEngine;

namespace AutoSim.Core.Localization
{
    [Serializable]
    public struct StringEntry
    {
        public string Key;
        public string En;
        public string Hi;
    }

    [CreateAssetMenu(menuName = "AutoSim/Localization/String Table", fileName = "SO_Strings")]
    public sealed class StringTable : ScriptableObject
    {
        public StringEntry[] Entries = Array.Empty<StringEntry>();

        public bool TryGet(string key, LocaleId locale, out string value)
        {
            value = null;
            if (Entries == null || string.IsNullOrEmpty(key))
                return false;

            for (int i = 0; i < Entries.Length; i++)
            {
                if (Entries[i].Key != key)
                    continue;
                value = locale == LocaleId.Hi ? Entries[i].Hi : Entries[i].En;
                if (string.IsNullOrEmpty(value))
                    value = Entries[i].En;
                return !string.IsNullOrEmpty(value);
            }

            return false;
        }
    }
}
