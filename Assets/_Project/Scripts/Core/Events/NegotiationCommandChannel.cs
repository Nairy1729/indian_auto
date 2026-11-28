using System;
using UnityEngine;

namespace AutoSim.Core.Events
{
    public enum NegotiationCommand : byte
    {
        Accept = 0,
        Counter15 = 1,
        Counter30 = 2,
        InsistMeter = 3,
        Decline = 4
    }

    [CreateAssetMenu(menuName = "AutoSim/Events/Negotiation Command", fileName = "EVT_UI_NegotiationCommand")]
    public sealed class NegotiationCommandChannel : ScriptableObject
    {
        public event Action<NegotiationCommand> Raised;

        public void Raise(NegotiationCommand command) => Raised?.Invoke(command);
    }
}
