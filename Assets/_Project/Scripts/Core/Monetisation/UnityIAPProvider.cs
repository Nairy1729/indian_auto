#if AUTOSIM_IAP
using System;
using AutoSim.Core.Logging;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;

namespace AutoSim.Core.Monetisation
{
    /// <summary>
    /// Unity Purchasing adapter for the non-consumable remove_ads sku.
    /// Compiled only when AUTOSIM_IAP is set and com.unity.purchasing 4.x
    /// (IStoreListener) is installed. Do not enable the define on IAP 5.
    /// </summary>
    public sealed class UnityIAPProvider : IPurchaseProvider, IDetailedStoreListener
    {
        IStoreController _controller;
        IExtensionProvider _extensions;
        bool _starting;

        public event Action<string> Purchased;
        public event Action<string> Failed;

        public void Initialize()
        {
            if (_controller != null || _starting)
                return;

            _starting = true;
            var module = StandardPurchasingModule.Instance();
            var builder = ConfigurationBuilder.Instance(module);
            builder.AddProduct(Skus.RemoveAds, ProductType.NonConsumable);
            UnityPurchasing.Initialize(this, builder);
        }

        public void Purchase(string sku)
        {
            if (_controller == null)
            {
                Log.Warn("IAP", "Purchase before store initialised.");
                Failed?.Invoke(sku);
                return;
            }

            _controller.InitiatePurchase(sku);
        }

        public void Restore()
        {
            if (_extensions == null)
            {
                Log.Warn("IAP", "Restore before store initialised.");
                return;
            }

            _extensions.GetExtension<IGooglePlayStoreExtensions>()
                .RestoreTransactions((ok, message) =>
                    Log.Info("IAP", $"Restore {(ok ? "ok" : "failed")} {message}"));
        }

        public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
        {
            _controller = controller;
            _extensions = extensions;
            _starting = false;
            Product product = controller.products.WithID(Skus.RemoveAds);
            if (product != null && product.hasReceipt)
                Purchased?.Invoke(Skus.RemoveAds);
            Log.Info("IAP", "Unity IAP initialised.");
        }

        public void OnInitializeFailed(InitializationFailureReason error) =>
            OnInitializeFailed(error, null);

        public void OnInitializeFailed(InitializationFailureReason error, string message)
        {
            _starting = false;
            Log.Warn("IAP", $"Init failed: {error} {message}");
        }

        public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
        {
            string id = args.purchasedProduct.definition.id;
            Purchased?.Invoke(id);
            return PurchaseProcessingResult.Complete;
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureReason reason) =>
            OnPurchaseFailed(product, new PurchaseFailureDescription(
                product != null ? product.definition.id : Skus.RemoveAds,
                reason,
                reason.ToString()));

        public void OnPurchaseFailed(Product product, PurchaseFailureDescription description)
        {
            string id = description != null ? description.productId : Skus.RemoveAds;
            Log.Warn("IAP", $"Purchase failed {id}: {description?.reason} {description?.message}");
            Failed?.Invoke(id);
        }
    }
}
#endif
