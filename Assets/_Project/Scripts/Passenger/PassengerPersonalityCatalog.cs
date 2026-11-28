using UnityEngine;

namespace AutoSim.Passenger
{
    [CreateAssetMenu(menuName = "AutoSim/Passenger/Personality Catalog", fileName = "SO_Passenger_Catalog")]
    public sealed class PassengerPersonalityCatalog : ScriptableObject
    {
        public PassengerPersonality[] Personalities;

        public PassengerPersonality Pick(string preferredTag = null)
        {
            if (Personalities == null || Personalities.Length == 0)
                return null;

            if (!string.IsNullOrEmpty(preferredTag))
            {
                for (int i = 0; i < Personalities.Length; i++)
                {
                    PassengerPersonality p = Personalities[i];
                    if (p == null || p.PreferredDestinationTags == null)
                        continue;
                    for (int t = 0; t < p.PreferredDestinationTags.Length; t++)
                    {
                        if (p.PreferredDestinationTags[t] == preferredTag)
                            return p;
                    }
                }
            }

            return Personalities[Random.Range(0, Personalities.Length)];
        }

        public PassengerPersonality Find(string id)
        {
            if (Personalities == null || string.IsNullOrEmpty(id))
                return null;
            for (int i = 0; i < Personalities.Length; i++)
            {
                if (Personalities[i] != null && Personalities[i].Id == id)
                    return Personalities[i];
            }

            return null;
        }
    }
}
