using UnityEngine;

namespace AutoSim.Vehicle
{
    public sealed class HornSpamCounter : MonoBehaviour
    {
        public int PressesThisRide { get; private set; }

        public void Register() => PressesThisRide++;

        public int Consume()
        {
            int value = PressesThisRide;
            PressesThisRide = 0;
            return value;
        }
    }
}