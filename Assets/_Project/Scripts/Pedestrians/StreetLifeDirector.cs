using AutoSim.Core.Events;
using AutoSim.Core.Pooling;
using UnityEngine;

namespace AutoSim.Pedestrians
{
    /// <summary>Pools at most 2 stray dogs and 4 hawker carts with a small standing cluster.</summary>
    public sealed class StreetLifeDirector : MonoBehaviour
    {
        public const int MaxDogs = 2;
        public const int MaxHawkers = 4;
        const int PedsPerHawker = 3;

        [SerializeField] GameObject _dogPrefab;
        [SerializeField] GameObject _hawkerPrefab;
        [SerializeField] GameObject _clusterPedPrefab;
        [SerializeField] HornPulseEventChannel _playerHorn;
        [SerializeField] Vector3 _origin = new Vector3(0f, 0f, 40f);

        ObjectPool _dogs;
        ObjectPool _hawkers;
        ObjectPool _clusterPeds;

        void Start()
        {
            if (_dogPrefab != null)
            {
                _dogs = new ObjectPool(_dogPrefab, transform, MaxDogs, MaxDogs);
                for (int i = 0; i < MaxDogs; i++)
                {
                    if (!_dogs.TryGet(out GameObject go))
                        break;
                    StrayDogAgent dog = go.GetComponent<StrayDogAgent>();
                    if (dog == null)
                        continue;
                    dog.BindHorn(_playerHorn);
                    dog.Activate(_origin + new Vector3(-6f + i * 12f, 0f, 8f));
                }
            }

            if (_hawkerPrefab == null)
                return;

            _hawkers = new ObjectPool(_hawkerPrefab, transform, MaxHawkers, MaxHawkers);
            if (_clusterPedPrefab != null)
                _clusterPeds = new ObjectPool(_clusterPedPrefab, transform, MaxHawkers * PedsPerHawker, 0);

            for (int i = 0; i < MaxHawkers; i++)
            {
                if (!_hawkers.TryGet(out GameObject cartGo))
                    break;
                HawkerCart cart = cartGo.GetComponent<HawkerCart>();
                if (cart == null)
                    continue;
                cart.Activate(_origin + new Vector3(-18f + i * 12f, 0f, -6f));
                if (_clusterPeds == null)
                    continue;
                for (int c = 0; c < PedsPerHawker; c++)
                {
                    if (!_clusterPeds.TryGet(out GameObject pedGo))
                        break;
                    PedestrianAgent ped = pedGo.GetComponent<PedestrianAgent>();
                    if (ped == null)
                        continue;
                    ped.BindHorn(_playerHorn);
                    ped.ResetForPool(cart.ClusterPoint(c), Quaternion.identity);
                }
            }
        }
    }
}