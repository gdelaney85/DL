using System;
using SocialPoint.Attributes;

namespace SocialPoint.Purchase
{
	// Token: 0x02000555 RID: 1365
	public class PurchaseGameInfo
	{
		// Token: 0x06002E8F RID: 11919 RVA: 0x000D0800 File Offset: 0x000CEA00
		public PurchaseGameInfo(string name, string resource, int amount, AttrDic data)
		{
			this.OfferName = name;
			this.ResourceName = resource;
			this.ResourceAmount = amount;
			this.AdditionalData = data;
		}

		// Token: 0x0400210D RID: 8461
		public string OfferName;

		// Token: 0x0400210E RID: 8462
		public string ResourceName;

		// Token: 0x0400210F RID: 8463
		public int ResourceAmount;

		// Token: 0x04002110 RID: 8464
		public AttrDic AdditionalData;
	}
}
