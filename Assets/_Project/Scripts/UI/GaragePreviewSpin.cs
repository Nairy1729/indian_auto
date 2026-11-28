using UnityEngine;

namespace AutoSim.UI
{
    /// <summary>Slow Y rotation of the garage preview. Assign the visual root; physics stay off.</summary>
    public sealed class GaragePreviewSpin : MonoBehaviour
    {
        [SerializeField] Transform _preview;
        [SerializeField] float _degreesPerSecond = 18f;

        void Update()
        {
            if (_preview == null)
                return;
            _preview.Rotate(0f, _degreesPerSecond * Time.unscaledDeltaTime, 0f, Space.World);
        }
    }
}
