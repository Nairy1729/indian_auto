namespace AutoSim.Pedestrians
{
    public enum PedestrianState : byte
    {
        Idle = 0,
        Walk = 1,
        WaitAtCrossing = 2,
        CrossWhenGreen = 3,
        HailAuto = 4
    }
}
