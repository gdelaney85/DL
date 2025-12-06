using System;

namespace Facebook.Unity.Canvas
{
	// Token: 0x02000073 RID: 115
	internal interface ICanvasFacebook : IFacebook
	{
		// Token: 0x060004D4 RID: 1236
		void Pay(string product, string action, int quantity, int? quantityMin, int? quantityMax, string requestId, string pricepointId, string testCurrency, FacebookDelegate<IPayResult> callback);
	}
}
