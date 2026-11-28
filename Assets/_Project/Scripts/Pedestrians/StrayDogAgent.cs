using AutoSim.Core.Events;
using UnityEngine;

namespace AutoSim.Pedestrians
{
    /// <summary>Erratic road crosser. Pauses mid-road and flees a nearby horn. Pooled, max 2.</summary>
    public sealed class StrayDogAgent : MonoBehaviour
    {
        [SerializeField] HornPulseEventChannel _playerHorn;
        [SerializeField] float _speed = 2.4f;

        bool _active;
        Vector3 _target;
        float _pause;

        public bool IsActive => _active;

        void OnEnable()
        {
            if (_playerHorn != null)
                _playerHorn.Raised += OnHorn;
        }

        void OnDisable()
        {
            if (_playerHorn != null)
                _playerHorn.Raised -= OnHorn;
        }

        public void BindHorn(HornPulseEventChannel channel)
        {
            if (_playerHorn == channel)
                return;
            if (isActiveAndEnabled && _playerHorn != null)
                _playerHorn.Raised -= OnHorn;
            _playerHorn = channel;
            if (isActiveAndEnabled && _playerHorn != null)
                _playerHorn.Raised += OnHorn;
        }

        public void Activate(Vector3 position)
        {
            transform.position = position;
            PickTarget(position);
            _pause = 0f;
            _active = true;
            gameObject.SetActive(true);
        }

        public void Deactivate()
        {
            _active = false;
            gameObject.SetActive(false);
        }

        void Update()
        {
            if (!_active)
                return;
            if (_pause > 0f)
            {
                _pause -= Time.deltaTime;
                return;
            }

            Vector3 pos = transform.position;
            Vector3 next = Vector3.MoveTowards(pos, _target, _speed * Time.deltaTime);
            transform.position = next;
            if ((next - _target).sqrMagnitude < 0.15f)
            {
                if (Random.value < 0.45f)
                    _pause = Random.Range(0.6f, 2.2f);
                PickTarget(next);
            }
        }

        void OnHorn(Vector3 position)
        {
            if (!_active)
                return;
            if ((position - transform.position).sqrMagnitude > 12f * 12f)
                return;
            Vector3 away = transform.position - position;
            away.y = 0f;
            if (away.sqrMagnitude < 0.01f)
                away = Vector3.right;
            _target = transform.position + away.normalized * 8f;
            _pause = 0f;
            _speed = 4.2f;
        }

        void PickTarget(Vector3 origin)
        {
            Vector3 offset = new Vector3(Random.Range(-8f, 8f), 0f, Random.Range(-8f, 8f));
            _target = origin + offset;
            _speed = Random.Range(1.4f, 3.1f);
        }
    }
}