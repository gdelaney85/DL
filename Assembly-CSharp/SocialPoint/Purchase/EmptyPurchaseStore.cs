using System;
using SocialPoint.Attributes;
using SocialPoint.Base;

namespace SocialPoint.Purchase
{
	// Token: 0x0200054A RID: 1354
	public class EmptyPurchaseStore : IDisposable, IPurchaseStore
	{
		// Token: 0x14000069 RID: 105
		// (add) Token: 0x06002E35 RID: 11829 RVA: 0x000CFE7C File Offset: 0x000CE07C
		// (remove) Token: 0x06002E36 RID: 11830 RVA: 0x000CFE98 File Offset: 0x000CE098
		public event ProductsUpdatedDelegate ProductsUpdated;

		// Token: 0x1400006A RID: 106
		// (add) Token: 0x06002E37 RID: 11831 RVA: 0x000CFEB4 File Offset: 0x000CE0B4
		// (remove) Token: 0x06002E38 RID: 11832 RVA: 0x000CFED0 File Offset: 0x000CE0D0
		public event PurchaseUpdatedDelegate PurchaseUpdated;

		// Token: 0x06002E39 RID: 11833 RVA: 0x000CFEEC File Offset: 0x000CE0EC
		protected virtual void OnProductsUpdated(LoadProductsState state, Error error)
		{
			ProductsUpdatedDelegate productsUpdated = this.ProductsUpdated;
			if (productsUpdated != null)
			{
				productsUpdated(state, error);
			}
		}

		// Token: 0x06002E3A RID: 11834 RVA: 0x000CFF10 File Offset: 0x000CE110
		protected virtual void OnPurchaseUpdated(PurchaseState state, string productId)
		{
			PurchaseUpdatedDelegate purchaseUpdated = this.PurchaseUpdated;
			if (purchaseUpdated != null)
			{
				purchaseUpdated(state, productId);
			}
		}

		// Token: 0x17000755 RID: 1877
		// (set) Token: 0x06002E3B RID: 11835 RVA: 0x000CFF34 File Offset: 0x000CE134
		public GetUserIdDelegate GetUserId
		{
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06002E3C RID: 11836 RVA: 0x000CFF3C File Offset: 0x000CE13C
		public void Setup(AttrDic settings)
		{
		}

		// Token: 0x06002E3D RID: 11837 RVA: 0x000CFF40 File Offset: 0x000CE140
		public void LoadProducts(string[] productIds)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002E3E RID: 11838 RVA: 0x000CFF48 File Offset: 0x000CE148
		public bool Purchase(string productId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002E3F RID: 11839 RVA: 0x000CFF50 File Offset: 0x000CE150
		public void ForceFinishPendingTransactions()
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06002E40 RID: 11840 RVA: 0x000CFF58 File Offset: 0x000CE158
		public bool HasProductsLoaded
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06002E41 RID: 11841 RVA: 0x000CFF60 File Offset: 0x000CE160
		public Product[] ProductList
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000758 RID: 1880
		// (set) Token: 0x06002E42 RID: 11842 RVA: 0x000CFF68 File Offset: 0x000CE168
		public ValidatePurchaseDelegate ValidatePurchase
		{
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06002E43 RID: 11843 RVA: 0x000CFF70 File Offset: 0x000CE170
		public void PurchaseStateChanged(PurchaseState state, string productID)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002E44 RID: 11844 RVA: 0x000CFF78 File Offset: 0x000CE178
		public virtual void Dispose()
		{
		}
	}
}
