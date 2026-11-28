using UnityEngine;

namespace AutoSim.Pedestrians
{
    /// <summary>
    /// Optional zebra / junction volume. On trigger enter, asks PedestrianAgent to cross to FarSide.
    /// Wire FarSide to the opposite sidewalk marker. Signal gating is inside PedestrianAgent.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class PedestrianCrossingTrigger : MonoBehaviour
    {
        [SerializeField] Transform _farSide;
        [SerializeField] bool _autoHailChance;

        [Range(0f, 1f)]
        [SerializeField] float _hailChance = 0.15f;

        void Reset()
        {
            Collider col = GetComponent<Collider>();
            col.isTrigger = true;
        }

        void OnTriggerEnter(Collider other)
        {
            PedestrianAgent agent = other.GetComponentInParent<PedestrianAgent>();
            if (agent == null)
                return;

            if (_farSide != null)
                agent.RequestCross(_farSide.position);

            if (_autoHailChance && Random.value < _hailChance)
                agent.BeginHail();
        }
    }
}
