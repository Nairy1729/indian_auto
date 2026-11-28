using AutoSim.Core.Services;
using AutoSim.Core.Tutorial;
using UnityEngine;

namespace AutoSim.UI
{
    public sealed class TutorialOverlay : MonoBehaviour
    {
        [SerializeField] GameObject _root;
        [SerializeField] LocalizedLabel _title;
        [SerializeField] LocalizedLabel _body;

        void Update()
        {
            ITutorialService tutorial = GameServices.Tutorial;
            bool show = tutorial != null && tutorial.IsActive;
            if (_root != null)
                _root.SetActive(show);
            if (!show)
                return;
            _title?.SetKey(tutorial.TitleKey);
            _body?.SetKey(tutorial.BodyKey);
        }

        public void OnClickSkip() => GameServices.Tutorial?.Skip();
    }
}
