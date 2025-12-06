using System;

namespace SocialPoint.Purchase
{
	// Token: 0x0200054D RID: 1357
	public enum PurchaseState
	{
		// Token: 0x040020E3 RID: 8419
		PurchaseStarted,
		// Token: 0x040020E4 RID: 8420
		ValidateSuccess,
		// Token: 0x040020E5 RID: 8421
		ValidateFailed,
		// Token: 0x040020E6 RID: 8422
		ValidateFailedMissingNetwork,
		// Token: 0x040020E7 RID: 8423
		PurchaseFailed,
		// Token: 0x040020E8 RID: 8424
		PurchaseCanceled,
		// Token: 0x040020E9 RID: 8425
		PurchaseFinished,
		// Token: 0x040020EA RID: 8426
		PurchaseConsumed,
		// Token: 0x040020EB RID: 8427
		AlreadyBeingPurchased,
		// Token: 0x040020EC RID: 8428
		RemovedTransaction
	}
}
