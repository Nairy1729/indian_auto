using AutoSim.Vehicle;
using UnityEngine;

namespace AutoSim.Passenger
{
    /// <summary>Finds or creates a seat transform on the player rickshaw without Vehicle→Passenger deps.</summary>
    public static class PassengerSeatResolver
    {
        public static Transform Resolve(Transform vehicleRoot, Transform explicitSeat = null)
        {
            if (explicitSeat != null)
                return explicitSeat;

            if (vehicleRoot == null)
                return null;

            Transform existing = FindDeep(vehicleRoot, VehicleHierarchyNames.PassengerSeat);
            if (existing != null)
                return existing;

            Transform body = FindDeep(vehicleRoot, VehicleHierarchyNames.Body) ?? vehicleRoot;
            var seatGo = new GameObject(VehicleHierarchyNames.PassengerSeat);
            Transform seat = seatGo.transform;
            seat.SetParent(body, false);
            seat.localPosition = new Vector3(0f, 0.55f, -0.35f);
            seat.localRotation = Quaternion.identity;
            return seat;
        }

        static Transform FindDeep(Transform root, string name)
        {
            if (root.name == name)
                return root;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform found = FindDeep(root.GetChild(i), name);
                if (found != null)
                    return found;
            }

            return null;
        }
    }
}
