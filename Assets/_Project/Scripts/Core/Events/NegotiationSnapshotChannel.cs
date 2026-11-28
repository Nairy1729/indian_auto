using System;
using UnityEngine;

namespace AutoSim.Core.Events
{
    [CreateAssetMenu(menuName = "AutoSim/Events/Negotiation Snapshot", fileName = "EVT_Mission_Negotiation")]
    public sealed class NegotiationSnapshotChannel : ScriptableObject
    {
        public event Action<NegotiationSnapshot> Raised;

        public void Raise(NegotiationSnapshot snapshot) => Raised?.Invoke(snapshot);
    }
}
