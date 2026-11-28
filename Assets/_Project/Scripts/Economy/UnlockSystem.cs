using System.Collections.Generic;
using AutoSim.Core.Logging;
using UnityEngine;

namespace AutoSim.Economy
{
    /// <summary>Gates content and upgrades by unlock id. Persisted via save Owned/Unlocked lists.</summary>
    public sealed class UnlockSystem : MonoBehaviour
    {
        readonly HashSet<string> _unlocked = new HashSet<string>();

        public IReadOnlyCollection<string> UnlockedIds => _unlocked;

        public void Hydrate(IEnumerable<string> ids)
        {
            _unlocked.Clear();
            if (ids != null)
            {
                foreach (string id in ids)
                {
                    if (!string.IsNullOrEmpty(id))
                        _unlocked.Add(id);
                }
            }

            if (_unlocked.Count == 0)
                _unlocked.Add("unlock_base");
        }

        public bool IsUnlocked(string id)
        {
            if (string.IsNullOrEmpty(id))
                return true;
            if (id == "premium_queue")
            {
                if (_unlocked.Contains(id))
                    return true;
                return ReputationSystem.Active != null && ReputationSystem.Active.CanUsePremiumQueue();
            }

            return _unlocked.Contains(id);
        }

        public bool Unlock(string id)
        {
            if (string.IsNullOrEmpty(id))
                return false;
            if (_unlocked.Add(id))
            {
                Log.Info("Unlock", $"Unlocked '{id}'");
                return true;
            }

            return false;
        }

        public string[] ToArray()
        {
            var arr = new string[_unlocked.Count];
            _unlocked.CopyTo(arr);
            return arr;
        }
    }
}
