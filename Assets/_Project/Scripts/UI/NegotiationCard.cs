using AutoSim.Core.Events;
using AutoSim.Core.Services;
using UnityEngine;
using UnityEngine.UI;

namespace AutoSim.UI
{
    /// <summary>Offer card. Reads the negotiation snapshot channel and raises command channel events.</summary>
    public sealed class NegotiationCard : MonoBehaviour
    {
        [SerializeField] NegotiationSnapshotChannel _snapshots;
        [SerializeField] NegotiationCommandChannel _commands;
        [SerializeField] GameObject _root;
        [SerializeField] Text _body;
        [SerializeField] Image _portrait;

        NegotiationSnapshot _latest;

        void OnEnable()
        {
            if (_snapshots != null)
                _snapshots.Raised += OnSnapshot;
        }

        void OnDisable()
        {
            if (_snapshots != null)
                _snapshots.Raised -= OnSnapshot;
        }

        void OnSnapshot(NegotiationSnapshot snapshot)
        {
            _latest = snapshot;
            if (_root != null)
                _root.SetActive(snapshot.Active);
            if (!snapshot.Active || _body == null)
                return;

            string kind = snapshot.Kind == FareOfferKind.Flat
                ? $"₹{snapshot.FlatOffer:0}"
                : $"₹{snapshot.MeterEstimate:0}";
            string greet = GameServices.Localization != null
                ? GameServices.Localization.Get(snapshot.GreetingKey)
                : snapshot.GreetingKey;
            _body.text = $"{snapshot.PassengerName}\n{greet}\n{kind}\n{snapshot.SecondsLeft:0.0}s";
            if (_portrait != null)
                _portrait.color = PortraitColour(snapshot.PortraitKey);
        }

        public void OnClickAccept() => _commands?.Raise(NegotiationCommand.Accept);
        public void OnClickCounter15() => _commands?.Raise(NegotiationCommand.Counter15);
        public void OnClickCounter30() => _commands?.Raise(NegotiationCommand.Counter30);
        public void OnClickInsistMeter() => _commands?.Raise(NegotiationCommand.InsistMeter);
        public void OnClickDecline() => _commands?.Raise(NegotiationCommand.Decline);

        static Color PortraitColour(string id)
        {
            int hash = string.IsNullOrEmpty(id) ? 1 : id.GetHashCode();
            var rng = new System.Random(hash);
            return new Color(0.35f + rng.Next(0, 40) / 100f, 0.3f + rng.Next(0, 30) / 100f, 0.25f);
        }
    }
}
