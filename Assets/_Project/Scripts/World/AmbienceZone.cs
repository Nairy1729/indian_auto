using UnityEngine;

namespace AutoSim.World
{
    /// <summary>Trigger volume. Registers with AmbienceService — no scene search.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class AmbienceZone : MonoBehaviour
    {
        [SerializeField] AmbienceZoneKind _kind = AmbienceZoneKind.Market;

        public AmbienceZoneKind Kind => _kind;

        public void Configure(AmbienceZoneKind kind) => _kind = kind;

        void Reset()
        {
            var box = GetComponent<BoxCollider>();
            if (box != null)
                box.isTrigger = true;
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.attachedRigidbody == null)
                return;
            AmbienceService.NotifyEnter(this);
        }

        void OnTriggerExit(Collider other)
        {
            if (other.attachedRigidbody == null)
                return;
            AmbienceService.NotifyExit(this);
        }
    }
}
