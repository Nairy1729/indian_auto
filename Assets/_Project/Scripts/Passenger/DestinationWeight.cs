using System;
using UnityEngine;

namespace AutoSim.Passenger
{
    [Serializable]
    public struct DestinationWeight
    {
        public Transform Destination;
        [Min(0.01f)] public float Weight;

        public Vector3 ResolvePosition(Vector3 fallback)
        {
            return Destination != null ? Destination.position : fallback;
        }
    }
}
