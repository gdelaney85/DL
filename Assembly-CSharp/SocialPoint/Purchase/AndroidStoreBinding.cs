using System;
using UnityEngine;

namespace SocialPoint.Purchase
{
	// Token: 0x02000545 RID: 1349
	public static class AndroidStoreBinding
	{
		// Token: 0x06002DC5 RID: 11717 RVA: 0x000CEF34 File Offset: 0x000CD134
		public static void Init(string listenerObjectName)
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				AndroidStoreBinding._notifClass = new AndroidJavaClass("es.socialpoint.sparta.purchase.SPPurchaseStore");
				AndroidStoreBinding._notifClass.CallStatic("Init", new object[]
				{
					listenerObjectName
				});
			}
		}

		// Token: 0x06002DC6 RID: 11718 RVA: 0x000CEF78 File Offset: 0x000CD178
		public static void EnableHighDetailLogs(bool shouldEnable)
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				AndroidStoreBinding._notifClass.CallStatic("EnableHighDetailLogs", new object[]
				{
					shouldEnable
				});
			}
		}

		// Token: 0x06002DC7 RID: 11719 RVA: 0x000CEFB0 File Offset: 0x000CD1B0
		public static void RequestProductData(string[] productIdentifiers)
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				AndroidStoreBinding._notifClass.CallStatic("RequestProductData", new object[]
				{
					string.Join(",", productIdentifiers)
				});
			}
		}

		// Token: 0x06002DC8 RID: 11720 RVA: 0x000CEFEC File Offset: 0x000CD1EC
		public static void PurchaseProduct(string productIdentifier)
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				AndroidStoreBinding._notifClass.CallStatic("PurchaseProduct", new object[]
				{
					productIdentifier
				});
			}
		}

		// Token: 0x06002DC9 RID: 11721 RVA: 0x000CF014 File Offset: 0x000CD214
		public static void FinishPendingTransaction(string productIdentifier)
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				AndroidStoreBinding._notifClass.CallStatic("FinishPendingTransaction", new object[]
				{
					productIdentifier
				});
			}
		}

		// Token: 0x06002DCA RID: 11722 RVA: 0x000CF03C File Offset: 0x000CD23C
		public static void ForceFinishPendingTransactions()
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				AndroidStoreBinding._notifClass.CallStatic("ForceFinishPendingTransactions", new object[0]);
			}
		}

		// Token: 0x06002DCB RID: 11723 RVA: 0x000CF060 File Offset: 0x000CD260
		public static void Unbind()
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				AndroidStoreBinding._notifClass.CallStatic("Unbind", new object[0]);
			}
		}

		// Token: 0x0400209C RID: 8348
		private const string FullClassName = "es.socialpoint.sparta.purchase.SPPurchaseStore";

		// Token: 0x0400209D RID: 8349
		private const string FunctionInit = "Init";

		// Token: 0x0400209E RID: 8350
		private const string FunctionEnableHighDetailLogs = "EnableHighDetailLogs";

		// Token: 0x0400209F RID: 8351
		private const string FunctionRequestProductData = "RequestProductData";

		// Token: 0x040020A0 RID: 8352
		private const string FunctionPurchaseProduct = "PurchaseProduct";

		// Token: 0x040020A1 RID: 8353
		private const string FunctionFinishPendingTransaction = "FinishPendingTransaction";

		// Token: 0x040020A2 RID: 8354
		private const string FunctionForceFinishPendingTransactions = "ForceFinishPendingTransactions";

		// Token: 0x040020A3 RID: 8355
		private const string FunctionUnbind = "Unbind";

		// Token: 0x040020A4 RID: 8356
		private static AndroidJavaClass _notifClass;
	}
}
