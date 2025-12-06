using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using SocialPoint.Attributes;

namespace SocialPoint.Purchase
{
	// Token: 0x02000551 RID: 1361
	public class MockPurchaseStore : IDisposable, IPurchaseStore
	{
		// Token: 0x06002E54 RID: 11860 RVA: 0x000CFF84 File Offset: 0x000CE184
		public MockPurchaseStore()
		{
			this._allProducts = new List<Product>();
		}

		// Token: 0x1400006D RID: 109
		// (add) Token: 0x06002E56 RID: 11862 RVA: 0x000CFFA0 File Offset: 0x000CE1A0
		// (remove) Token: 0x06002E57 RID: 11863 RVA: 0x000CFFBC File Offset: 0x000CE1BC
		public event ProductsUpdatedDelegate ProductsUpdated;

		// Token: 0x1400006E RID: 110
		// (add) Token: 0x06002E58 RID: 11864 RVA: 0x000CFFD8 File Offset: 0x000CE1D8
		// (remove) Token: 0x06002E59 RID: 11865 RVA: 0x000CFFF4 File Offset: 0x000CE1F4
		public event PurchaseUpdatedDelegate PurchaseUpdated;

		// Token: 0x1400006F RID: 111
		// (add) Token: 0x06002E5A RID: 11866 RVA: 0x000D0010 File Offset: 0x000CE210
		// (remove) Token: 0x06002E5B RID: 11867 RVA: 0x000D002C File Offset: 0x000CE22C
		public event ValidatePurchaseDelegate ValidatePurchased;

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06002E5C RID: 11868 RVA: 0x000D0048 File Offset: 0x000CE248
		// (set) Token: 0x06002E5D RID: 11869 RVA: 0x000D0050 File Offset: 0x000CE250
		public int DelayUntilProductTransactionSecs { get; set; }

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06002E5E RID: 11870 RVA: 0x000D005C File Offset: 0x000CE25C
		// (set) Token: 0x06002E5F RID: 11871 RVA: 0x000D0064 File Offset: 0x000CE264
		public bool MakeTransationsFail { get; set; }

		// Token: 0x06002E60 RID: 11872 RVA: 0x000D0070 File Offset: 0x000CE270
		public virtual void Dispose()
		{
		}

		// Token: 0x17000760 RID: 1888
		// (set) Token: 0x06002E61 RID: 11873 RVA: 0x000D0074 File Offset: 0x000CE274
		public ValidatePurchaseDelegate ValidatePurchase
		{
			set
			{
				this.ValidatePurchased = (ValidatePurchaseDelegate)Delegate.Combine(this.ValidatePurchased, value);
			}
		}

		// Token: 0x17000761 RID: 1889
		// (set) Token: 0x06002E62 RID: 11874 RVA: 0x000D0090 File Offset: 0x000CE290
		public GetUserIdDelegate GetUserId
		{
			set
			{
			}
		}

		// Token: 0x06002E63 RID: 11875 RVA: 0x000D0094 File Offset: 0x000CE294
		public void Setup(AttrDic settings)
		{
		}

		// Token: 0x06002E64 RID: 11876 RVA: 0x000D0098 File Offset: 0x000CE298
		public void LoadProducts(string[] productIds)
		{
			this._productList = (this._allProducts.FindAll((Product p) => productIds.Contains(p.Id)) ?? new List<Product>());
			this._productList.Sort((Product p1, Product p2) => p1.Price.CompareTo(p2.Price));
			this.ProductsUpdated(LoadProductsState.Success, null);
		}

		// Token: 0x06002E65 RID: 11877 RVA: 0x000D0110 File Offset: 0x000CE310
		public bool Purchase(string productId)
		{
			if (this._productList == null)
			{
				this.PurchaseUpdated(PurchaseState.PurchaseFailed, productId);
				return false;
			}
			if (this._pendingPurchaseProduct != null)
			{
				return false;
			}
			if (this._productList.Exists((Product p) => p.Id == productId))
			{
				this._pendingPurchaseProduct = new Product?(this._productList.Find((Product p) => p.Id == productId));
				this.PurchaseUpdated(PurchaseState.PurchaseStarted, productId);
				this.ProcessPendingTransaction();
				return true;
			}
			this.PurchaseUpdated(PurchaseState.PurchaseFailed, productId);
			return false;
		}

		// Token: 0x06002E66 RID: 11878 RVA: 0x000D01C8 File Offset: 0x000CE3C8
		public bool IsPendingTransaction(string productId)
		{
			return this._pendingPurchaseProduct != null && this._pendingPurchaseProduct.Value.Id == productId;
		}

		// Token: 0x06002E67 RID: 11879 RVA: 0x000D0204 File Offset: 0x000CE404
		public void ProductPurchaseConfirmed(string transactionIdentifier)
		{
			if (this._pendingPurchaseProduct == null)
			{
				return;
			}
			this.PurchaseUpdated(PurchaseState.PurchaseFinished, transactionIdentifier);
			this.PurchaseUpdated(PurchaseState.PurchaseConsumed, transactionIdentifier);
			this._pendingPurchaseProduct = null;
		}

		// Token: 0x06002E68 RID: 11880 RVA: 0x000D024C File Offset: 0x000CE44C
		public void ForceFinishPendingTransactions()
		{
			if (this._pendingPurchaseProduct == null)
			{
				return;
			}
			this.PurchaseUpdated(PurchaseState.PurchaseCanceled, this._pendingPurchaseProduct.Value.Id);
			this._pendingPurchaseProduct = null;
		}

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06002E69 RID: 11881 RVA: 0x000D0298 File Offset: 0x000CE498
		public bool HasProductsLoaded
		{
			get
			{
				return this._productList != null && this._productList.Count > 0;
			}
		}

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06002E6A RID: 11882 RVA: 0x000D02B8 File Offset: 0x000CE4B8
		public Product[] ProductList
		{
			get
			{
				return this._productList.ToArray();
			}
		}

		// Token: 0x06002E6B RID: 11883 RVA: 0x000D02C8 File Offset: 0x000CE4C8
		internal void SetProductMockList(IEnumerable<Product> productMockList)
		{
			this._allProducts = (productMockList.ToList<Product>() ?? new List<Product>());
		}

		// Token: 0x06002E6C RID: 11884 RVA: 0x000D02E4 File Offset: 0x000CE4E4
		private void ProcessPendingTransaction()
		{
			if (this._pendingPurchaseProduct == null)
			{
				return;
			}
			if (this.DelayUntilProductTransactionSecs > 0)
			{
				Thread.Sleep(this.DelayUntilProductTransactionSecs);
			}
			if (this.MakeTransationsFail)
			{
				this.PurchaseUpdated(PurchaseState.PurchaseFailed, this._pendingPurchaseProduct.Value.Id);
			}
			else
			{
				this.PurchaseUpdated(PurchaseState.PurchaseFinished, this._pendingPurchaseProduct.Value.Id);
				this.PurchaseUpdated(PurchaseState.PurchaseConsumed, this._pendingPurchaseProduct.Value.Id);
				AttrDic attrDic = new AttrDic(null);
				attrDic.SetValue(Receipt.OrderIdKey, MockPurchaseStore.nextOrderId++);
				attrDic.SetValue(Receipt.ProductIdKey, this._pendingPurchaseProduct.Value.Id);
				attrDic.SetValue(Receipt.PurchaseStateKey, string.Empty);
				attrDic.SetValue(Receipt.StoreKey, "MockPurchase");
				attrDic.SetValue(Receipt.OriginalJsonKey, null);
				this.ValidatePurchased(new Receipt(attrDic), delegate(PurchaseResponseType response)
				{
				});
			}
			this._pendingPurchaseProduct = null;
		}

		// Token: 0x06002E6D RID: 11885 RVA: 0x000D0434 File Offset: 0x000CE634
		public void PurchaseStateChanged(PurchaseState state, string productID)
		{
			PurchaseUpdatedDelegate purchaseUpdated = this.PurchaseUpdated;
			if (purchaseUpdated != null)
			{
				purchaseUpdated(state, productID);
			}
		}

		// Token: 0x040020ED RID: 8429
		private static int nextOrderId = 1;

		// Token: 0x040020EE RID: 8430
		private List<Product> _allProducts;

		// Token: 0x040020EF RID: 8431
		private List<Product> _productList;

		// Token: 0x040020F0 RID: 8432
		private Product? _pendingPurchaseProduct;
	}
}
