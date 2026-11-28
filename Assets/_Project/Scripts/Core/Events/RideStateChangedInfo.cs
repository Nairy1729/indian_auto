using System;
using UnityEngine;

namespace AutoSim.Core.Events
{
    [Serializable]
    public struct RideStateChangedInfo
    {
        public int MissionId;
        public RideMissionStateId State;
        public Vector3 NavigationTarget;
        public float Progress01;
        public string Message;

        public RideStateChangedInfo(
            int missionId,
            RideMissionStateId state,
            Vector3 navigationTarget,
            float progress01 = 0f,
            string message = null)
        {
            MissionId = missionId;
            State = state;
            NavigationTarget = navigationTarget;
            Progress01 = progress01;
            Message = message;
        }
    }
}
