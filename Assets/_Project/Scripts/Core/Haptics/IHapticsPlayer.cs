namespace AutoSim.Core.Haptics
{
    public interface IHapticsPlayer
    {
        void Play(HapticPattern pattern);
        bool Enabled { get; set; }
    }
}
