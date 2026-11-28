using AutoSim.Core.Events;
using AutoSim.Core.Logging;
using UnityEngine;

namespace AutoSim.Economy
{
    /// <summary>Soft-currency balance with credit/debit API and change event.</summary>
    public sealed class Wallet : MonoBehaviour
    {
        [SerializeField] FloatEventChannel _walletChangedChannel;
        [SerializeField] int _balance;

        public int Balance => _balance;

        public void Configure(FloatEventChannel walletChangedChannel, int startingBalance = 0)
        {
            _walletChangedChannel = walletChangedChannel;
            _balance = Mathf.Max(0, startingBalance);
            RaiseChanged();
        }

        public void SetBalance(int amount, bool raiseEvent = true)
        {
            _balance = Mathf.Max(0, amount);
            if (raiseEvent)
                RaiseChanged();
        }

        public void Credit(int amount, string reason = null)
        {
            if (amount <= 0)
                return;
            _balance += amount;
            Log.Info("Wallet", $"+{amount} ({reason ?? "credit"}) → {_balance}");
            RaiseChanged();
        }

        public bool TryDebit(int amount, string reason = null)
        {
            if (amount <= 0)
                return true;
            if (_balance < amount)
            {
                Log.Warn("Wallet", $"Debit {amount} failed ({reason ?? "debit"}); balance {_balance}");
                return false;
            }

            _balance -= amount;
            Log.Info("Wallet", $"-{amount} ({reason ?? "debit"}) → {_balance}");
            RaiseChanged();
            return true;
        }

        void RaiseChanged() => _walletChangedChannel?.Raise(_balance);
    }
}
