using System;
using AutoSim.Core.Logging;

namespace AutoSim.Core.Monetisation
{
    /// <summary>Default store. Logs and does not grant ownership.</summary>
    public sealed class NullPurchaseProvider : IPurchaseProvider
    {
        public event Action<string> Purchased;
        public event Action<string> Failed;

        public void Initialize() => Log.Info("IAP", "NullPurchaseProvider.Initialize (no SDK).");

        public void Purchase(string sku)
        {
            Log.Info("IAP", $"NullPurchaseProvider.Purchase '{sku}' — store not compiled.");
            Failed?.Invoke(sku);
        }

        public void Restore() => Log.Info("IAP", "NullPurchaseProvider.Restore — store not compiled.");
    }
}
