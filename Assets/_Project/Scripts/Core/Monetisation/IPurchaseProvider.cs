using System;

namespace AutoSim.Core.Monetisation
{
    public interface IPurchaseProvider
    {
        void Initialize();
        void Purchase(string sku);
        void Restore();
        event Action<string> Purchased;
        event Action<string> Failed;
    }
}
