using UnityEngine;

namespace AutoSim.Passenger
{
    [CreateAssetMenu(menuName = "AutoSim/Passenger/Personality", fileName = "SO_Passenger_Personality")]
    public sealed class PassengerPersonality : ScriptableObject
    {
        public string Id = "hurried_office";
        public string DisplayNameEn = "Hurried Office-goer";
        public string DisplayNameHi = "जल्दी में ऑफिस जाने वाला";
        [Min(0.4f)] public float BoardingSeconds = 2f;
        [Range(0f, 1f)] public float Patience = 0.4f;
        [Range(0f, 1f)] public float TipChance = 0.1f;
        [Range(0.6f, 1.3f)] public float FlatOfferMultiplier = 0.85f;
        [Range(0f, 1f)] public float ScenicRouteBonus = 0f;
        public string GreetingKey = "dlg_hurried_office_greet";
        public string MidRideKey = "dlg_hurried_office_mid";
        public string ArrivalKey = "dlg_hurried_office_arrive";
        public string ComplaintKey = "dlg_hurried_office_complain";
        public string[] PreferredDestinationTags = { "office" };
        public bool BlocksRearView;
    }
}
