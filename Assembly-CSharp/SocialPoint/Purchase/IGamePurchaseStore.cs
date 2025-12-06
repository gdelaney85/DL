using System;
using System.Collections.Generic;

namespace SocialPoint.Purchase
{
	// Token: 0x02000556 RID: 1366
	public interface IGamePurchaseStore
	{
		// Token: 0x14000070 RID: 112
		// (add) Token: 0x06002E90 RID: 11920
		// (remove) Token: 0x06002E91 RID: 11921
		event ProductsUpdatedDelegate ProductsUpdated;

		// Token: 0x14000071 RID: 113
		// (add) Token: 0x06002E92 RID: 11922
		// (remove) Token: 0x06002E93 RID: 11923
		event PurchaseUpdatedDelegate PurchaseUpdated;

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x06002E94 RID: 11924
		Product[] ProductList { get; }

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x06002E95 RID: 11925
		bool HasProductsLoaded { get; }

		// Token: 0x06002E96 RID: 11926
		void LoadProducts(string[] productIds);

		// Token: 0x06002E97 RID: 11927
		void SetProductMockList(IEnumerable<Product> productMockList);

		// Token: 0x06002E98 RID: 11928
		bool Purchase(string productId);

		// Token: 0x06002E99 RID: 11929
		void ForceFinishPendingTransactions();
	}
}
