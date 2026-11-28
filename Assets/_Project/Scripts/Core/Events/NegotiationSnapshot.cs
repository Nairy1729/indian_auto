namespace AutoSim.Core.Events
{
    public enum FareOfferKind : byte
    {
        Meter = 0,
        Flat = 1
    }

    public struct NegotiationSnapshot
    {
        public bool Active;
        public string PassengerName;
        public string PortraitKey;
        public FareOfferKind Kind;
        public float MeterEstimate;
        public float FlatOffer;
        public float SecondsLeft;
        public string GreetingKey;
    }
}
