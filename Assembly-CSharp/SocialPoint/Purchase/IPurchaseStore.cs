using System;
using SocialPoint.Attributes;

namespace SocialPoint.Purchase
{
	// Token: 0x0200054E RID: 1358
	public interface IPurchaseStore : IDisposable
	{
		// Token: 0x1400006B RID: 107
		// (add) Token: 0x06002E45 RID: 11845
		// (remove) Token: 0x06002E46 RID: 11846
		event ProductsUpdatedDelegate ProductsUpdated;

		// Token: 0x1400006C RID: 108
		// (add) Token: 0x06002E47 RID: 11847
		// (remove) Token: 0x06002E48 RID: 11848
		event PurchaseUpdatedDelegate PurchaseUpdated;

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x06002E49 RID: 11849
		Product[] ProductList { get; }

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x06002E4A RID: 11850
		bool HasProductsLoaded { get; }

		// Token: 0x06002E4B RID: 11851
		void Setup(AttrDic settings);

		// Token: 0x06002E4C RID: 11852
		void LoadProducts(string[] productIds);

		// Token: 0x06002E4D RID: 11853
		bool Purchase(string productId);

		// Token: 0x1700075B RID: 1883
		// (set) Token: 0x06002E4E RID: 11854
		ValidatePurchaseDelegate ValidatePurchase { set; }

		// Token: 0x1700075C RID: 1884
		// (set) Token: 0x06002E4F RID: 11855
		GetUserIdDelegate GetUserId { set; }

		// Token: 0x06002E50 RID: 11856
		void ForceFinishPendingTransactions();

		// Token: 0x06002E51 RID: 11857
		void PurchaseStateChanged(PurchaseState state, string productID);
	}
}
