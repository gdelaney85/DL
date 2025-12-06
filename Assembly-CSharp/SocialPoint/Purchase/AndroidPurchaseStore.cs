using System;
using System.Collections.Generic;
using System.Diagnostics;
using SocialPoint.Attributes;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Purchase
{
	// Token: 0x02000549 RID: 1353
	public class AndroidPurchaseStore : IDisposable, IPurchaseStore
	{
		// Token: 0x06002E1A RID: 11802 RVA: 0x000CF92C File Offset: 0x000CDB2C
		public AndroidPurchaseStore()
		{
			if (Application.platform != RuntimePlatform.Android)
			{
				throw new NotImplementedException("AndroidPurchaseStore only works on Android");
			}
			AndroidStoreManager.BillingSupportedEvent += this.BillingSupported;
			AndroidStoreManager.BillingNotSupportedEvent += this.BillingNotSupported;
			AndroidStoreManager.QueryInventorySucceededEvent += this.ProductListReceived;
			AndroidStoreManager.QueryInventoryFailedEvent += this.QueryInventoryFailed;
			AndroidStoreManager.PurchaseSucceededEvent += this.PurchaseSucceeded;
			AndroidStoreManager.PurchaseFailedEvent += this.PurchaseFailed;
			AndroidStoreManager.PurchaseCancelledEvent += this.PurchaseCancelled;
			AndroidStoreManager.ConsumePurchaseSucceededEvent += this.ConsumePurchaseSucceeded;
			AndroidStoreManager.ConsumePurchaseFailedEvent += this.ConsumePurchaseFailed;
		}

		// Token: 0x14000067 RID: 103
		// (add) Token: 0x06002E1B RID: 11803 RVA: 0x000CF9FC File Offset: 0x000CDBFC
		// (remove) Token: 0x06002E1C RID: 11804 RVA: 0x000CFA18 File Offset: 0x000CDC18
		public event ProductsUpdatedDelegate ProductsUpdated;

		// Token: 0x14000068 RID: 104
		// (add) Token: 0x06002E1D RID: 11805 RVA: 0x000CFA34 File Offset: 0x000CDC34
		// (remove) Token: 0x06002E1E RID: 11806 RVA: 0x000CFA50 File Offset: 0x000CDC50
		public event PurchaseUpdatedDelegate PurchaseUpdated;

		// Token: 0x17000751 RID: 1873
		// (set) Token: 0x06002E1F RID: 11807 RVA: 0x000CFA6C File Offset: 0x000CDC6C
		public ValidatePurchaseDelegate ValidatePurchase
		{
			set
			{
				if (this._validatePurchase != null && value != null)
				{
					throw new Exception("only one callback allowed!");
				}
				this._validatePurchase = value;
			}
		}

		// Token: 0x17000752 RID: 1874
		// (set) Token: 0x06002E20 RID: 11808 RVA: 0x000CFA94 File Offset: 0x000CDC94
		public GetUserIdDelegate GetUserId
		{
			set
			{
			}
		}

		// Token: 0x06002E21 RID: 11809 RVA: 0x000CFA98 File Offset: 0x000CDC98
		public void Setup(AttrDic settings)
		{
			PlatformPuchaseSettings.SetBoolSetting(settings, "AndroidUseDetailedLogKey", new PlatformPuchaseSettings.SetBoolSettingDelegate(AndroidStoreBinding.EnableHighDetailLogs));
		}

		// Token: 0x06002E22 RID: 11810 RVA: 0x000CFAB4 File Offset: 0x000CDCB4
		public void LoadProducts(string[] productIds)
		{
			if (!this._isInitialized)
			{
				return;
			}
			AndroidStoreBinding.RequestProductData(productIds);
		}

		// Token: 0x06002E23 RID: 11811 RVA: 0x000CFAC8 File Offset: 0x000CDCC8
		public bool Purchase(string productId)
		{
			this._productId = productId;
			if (this._products == null)
			{
				this.PurchaseUpdated(PurchaseState.PurchaseFailed, productId);
				return false;
			}
			if (this._products.Exists((Product p) => p.Id == productId))
			{
				AndroidStoreBinding.PurchaseProduct(productId);
				this.PurchaseUpdated(PurchaseState.PurchaseStarted, productId);
				return true;
			}
			this.PurchaseUpdated(PurchaseState.PurchaseFailed, productId);
			return false;
		}

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06002E24 RID: 11812 RVA: 0x000CFB5C File Offset: 0x000CDD5C
		public bool HasProductsLoaded
		{
			get
			{
				return this._products != null && this._products.Count > 0;
			}
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06002E25 RID: 11813 RVA: 0x000CFB7C File Offset: 0x000CDD7C
		public Product[] ProductList
		{
			get
			{
				return this._products.ToArray();
			}
		}

		// Token: 0x06002E26 RID: 11814 RVA: 0x000CFB8C File Offset: 0x000CDD8C
		public void ForceFinishPendingTransactions()
		{
			AndroidStoreBinding.ForceFinishPendingTransactions();
		}

		// Token: 0x06002E27 RID: 11815 RVA: 0x000CFB94 File Offset: 0x000CDD94
		public virtual void Dispose()
		{
			this.UnregisterEvents();
		}

		// Token: 0x06002E28 RID: 11816 RVA: 0x000CFB9C File Offset: 0x000CDD9C
		[Conditional("DEBUG_SPPURCHASE")]
		private void DebugLog(string msg)
		{
		}

		// Token: 0x06002E29 RID: 11817 RVA: 0x000CFBA0 File Offset: 0x000CDDA0
		private void QueryInventoryFailed(Error error)
		{
			this.ProductsUpdated(LoadProductsState.Error, error);
		}

		// Token: 0x06002E2A RID: 11818 RVA: 0x000CFBB0 File Offset: 0x000CDDB0
		private void ProductListReceived(List<AndroidStoreProduct> products)
		{
			this._products = new List<Product>();
			try
			{
				int i = 0;
				int count = products.Count;
				while (i < count)
				{
					AndroidStoreProduct androidStoreProduct = products[i];
					Product item = new Product(androidStoreProduct.Sku, androidStoreProduct.Title, float.Parse(androidStoreProduct.PriceValue), androidStoreProduct.CurrencyCode, androidStoreProduct.Price);
					this._products.Add(item);
					i++;
				}
			}
			catch (Exception ex)
			{
				this.ProductsUpdated(LoadProductsState.Error, new Error(ex.Message));
			}
			this.ProductsUpdated(LoadProductsState.Success, null);
		}

		// Token: 0x06002E2B RID: 11819 RVA: 0x000CFC6C File Offset: 0x000CDE6C
		private void PurchaseSucceeded(AndroidStoreTransaction purchase)
		{
			AttrDic attrDic = new AttrDic(null);
			attrDic.SetValue(Receipt.OrderIdKey, purchase.OrderId);
			attrDic.SetValue(Receipt.ProductIdKey, purchase.Sku);
			attrDic.SetValue(Receipt.PurchaseStateKey, 1);
			attrDic.SetValue(Receipt.OriginalJsonKey, purchase.OriginalJson);
			attrDic.SetValue(Receipt.StoreKey, "google_play");
			attrDic.SetValue(Receipt.DataSignatureKey, purchase.Signature);
			if (this._validatePurchase != null)
			{
				Receipt receipt = new Receipt(attrDic);
				this._validatePurchase(receipt, delegate(PurchaseResponseType response)
				{
					if (response == PurchaseResponseType.Complete || response == PurchaseResponseType.Duplicated)
					{
						AndroidStoreBinding.FinishPendingTransaction(purchase.Sku);
						this.PurchaseUpdated(PurchaseState.PurchaseFinished, receipt.ProductId);
					}
				});
			}
		}

		// Token: 0x06002E2C RID: 11820 RVA: 0x000CFD58 File Offset: 0x000CDF58
		private void PurchaseFailed(Error error)
		{
			this.PurchaseUpdated(PurchaseState.PurchaseFailed, this._productId);
		}

		// Token: 0x06002E2D RID: 11821 RVA: 0x000CFD6C File Offset: 0x000CDF6C
		private void PurchaseCancelled(Error error)
		{
			this.PurchaseUpdated(PurchaseState.PurchaseCanceled, this._productId);
		}

		// Token: 0x06002E2E RID: 11822 RVA: 0x000CFD80 File Offset: 0x000CDF80
		private void BillingSupported()
		{
			this._isInitialized = true;
		}

		// Token: 0x06002E2F RID: 11823 RVA: 0x000CFD8C File Offset: 0x000CDF8C
		private void BillingNotSupported(Error error)
		{
		}

		// Token: 0x06002E30 RID: 11824 RVA: 0x000CFD90 File Offset: 0x000CDF90
		public void ConsumePurchaseSucceeded(AndroidStoreTransaction purchase)
		{
			this.PurchaseUpdated(PurchaseState.PurchaseConsumed, purchase.Sku);
		}

		// Token: 0x06002E31 RID: 11825 RVA: 0x000CFDA4 File Offset: 0x000CDFA4
		private void ConsumePurchaseFailed(Error error)
		{
			this.PurchaseUpdated(PurchaseState.PurchaseFailed, this._productId);
		}

		// Token: 0x06002E32 RID: 11826 RVA: 0x000CFDB8 File Offset: 0x000CDFB8
		private void UnregisterEvents()
		{
			AndroidStoreManager.BillingSupportedEvent -= this.BillingSupported;
			AndroidStoreManager.BillingNotSupportedEvent -= this.BillingNotSupported;
			AndroidStoreManager.QueryInventorySucceededEvent -= this.ProductListReceived;
			AndroidStoreManager.QueryInventoryFailedEvent -= this.QueryInventoryFailed;
			AndroidStoreManager.PurchaseSucceededEvent -= this.PurchaseSucceeded;
			AndroidStoreManager.PurchaseFailedEvent -= this.PurchaseFailed;
			AndroidStoreManager.PurchaseCancelledEvent -= this.PurchaseCancelled;
			AndroidStoreManager.ConsumePurchaseSucceededEvent -= this.ConsumePurchaseSucceeded;
			AndroidStoreManager.ConsumePurchaseFailedEvent -= this.ConsumePurchaseFailed;
			AndroidStoreBinding.Unbind();
		}

		// Token: 0x06002E33 RID: 11827 RVA: 0x000CFE64 File Offset: 0x000CE064
		public void PurchaseStateChanged(PurchaseState state, string productID)
		{
			this.PurchaseUpdated(state, productID);
		}

		// Token: 0x040020D3 RID: 8403
		private bool _isInitialized;

		// Token: 0x040020D4 RID: 8404
		private List<Product> _products;

		// Token: 0x040020D5 RID: 8405
		private string _productId = string.Empty;

		// Token: 0x040020D6 RID: 8406
		private ValidatePurchaseDelegate _validatePurchase;
	}
}
