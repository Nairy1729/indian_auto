using AutoSim.Core.Events;
using AutoSim.Core.Save;
using AutoSim.Core.Services;
using UnityEngine;
using UnityEngine.UI;

namespace AutoSim.UI
{
    public sealed class RatingStars : MonoBehaviour
    {
        [SerializeField] FloatEventChannel _ratingChanged;
        [SerializeField] Image[] _stars;

        void OnEnable()
        {
            if (_ratingChanged != null)
                _ratingChanged.Raised += SetRating;
            float rating = 3.5f;
            if (GameServices.TryGetSave(out ISaveService save) && save.Data?.Settings != null)
                rating = save.Data.Settings.DriverRating;
            SetRating(rating);
        }

        void OnDisable()
        {
            if (_ratingChanged != null)
                _ratingChanged.Raised -= SetRating;
        }

        public void SetRating(float rating)
        {
            if (_stars == null)
                return;
            for (int i = 0; i < _stars.Length; i++)
            {
                if (_stars[i] == null)
                    continue;
                _stars[i].fillAmount = Mathf.Clamp01(rating - i);
            }
        }
    }
}
