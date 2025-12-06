using System;
using System.Collections.Generic;

namespace SocialPoint.Purchase
{
	// Token: 0x02000557 RID: 1367
	public class EmptyGamePurchaseStore : IGamePurchaseStore
	{
		// Token: 0x14000072 RID: 114
		// (add) Token: 0x06002E9B RID: 11931 RVA: 0x000D083C File Offset: 0x000CEA3C
		// (remove) Token: 0x06002E9C RID: 11932 RVA: 0x000D0858 File Offset: 0x000CEA58
		public event ProductsUpdatedDelegate ProductsUpdated;

		// Token: 0x14000073 RID: 115
		// (add) Token: 0x06002E9D RID: 11933 RVA: 0x000D0874 File Offset: 0x000CEA74
		// (remove) Token: 0x06002E9E RID: 11934 RVA: 0x000D0890 File Offset: 0x000CEA90
		public event PurchaseUpdatedDelegate PurchaseUpdated;

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06002E9F RID: 11935 RVA: 0x000D08AC File Offset: 0x000CEAAC
		public Product[] ProductList
		{
			get
			{
				return this._productList;
			}
		}

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06002EA0 RID: 11936 RVA: 0x000D08B4 File Offset: 0x000CEAB4
		public bool HasProductsLoaded
		{
			get
			{
				return this._productsLoaded;
			}
		}

		// Token: 0x06002EA1 RID: 11937 RVA: 0x000D08BC File Offset: 0x000CEABC
		public void LoadProducts(string[] productIds)
		{
			if (this.ProductsUpdated != null)
			{
				this.ProductsUpdated(LoadProductsState.Success, null);
			}
			this._productsLoaded = true;
		}

		// Token: 0x06002EA2 RID: 11938 RVA: 0x000D08E0 File Offset: 0x000CEAE0
		public void SetProductMockList(IEnumerable<Product> productMockList)
		{
		}

		// Token: 0x06002EA3 RID: 11939 RVA: 0x000D08E4 File Offset: 0x000CEAE4
		public bool Purchase(string productId)
		{
			if (this.PurchaseUpdated != null)
			{
				this.PurchaseUpdated(PurchaseState.PurchaseFailed, productId);
			}
			if (this._purchaseCompleted != null)
			{
				this._purchaseCompleted(default(Receipt), PurchaseResponseType.Complete);
			}
			return true;
		}

		// Token: 0x06002EA4 RID: 11940 RVA: 0x000D092C File Offset: 0x000CEB2C
		public void ForceFinishPendingTransactions()
		{
		}

		// Token: 0x17000773 RID: 1907
		// (set) Token: 0x06002EA5 RID: 11941 RVA: 0x000D0930 File Offset: 0x000CEB30
		public PurchaseCompletedDelegate PurchaseCompleted
		{
			set
			{
				if (this._purchaseCompleted != null && this._purchaseCompleted != value)
				{
					throw new Exception("Only one delegate allowed!");
				}
				if (this._purchaseCompleted == null)
				{
					this._purchaseCompleted = value;
				}
				else if (this._purchaseCompleted == value)
				{
					this._purchaseCompleted = value;
				}
			}
		}

		// Token: 0x04002111 RID: 8465
		private Product[] _productList = new Product[0];

		// Token: 0x04002112 RID: 8466
		private bool _productsLoaded;

		// Token: 0x04002113 RID: 8467
		private PurchaseCompletedDelegate _purchaseCompleted;
	}
}
