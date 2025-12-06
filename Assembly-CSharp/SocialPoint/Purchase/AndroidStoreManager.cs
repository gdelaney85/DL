using System;
using System.Collections.Generic;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Purchase
{
	// Token: 0x02000546 RID: 1350
	public class AndroidStoreManager : MonoBehaviour
	{
		// Token: 0x06002DCD RID: 11725 RVA: 0x000CF08C File Offset: 0x000CD28C
		static AndroidStoreManager()
		{
			GameObject gameObject = new GameObject("AndroidStoreManager");
			gameObject.AddComponent<AndroidStoreManager>();
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			AndroidStoreBinding.Init("AndroidStoreManager");
		}

		// Token: 0x1400005E RID: 94
		// (add) Token: 0x06002DCE RID: 11726 RVA: 0x000CF0BC File Offset: 0x000CD2BC
		// (remove) Token: 0x06002DCF RID: 11727 RVA: 0x000CF0D4 File Offset: 0x000CD2D4
		public static event Action BillingSupportedEvent;

		// Token: 0x1400005F RID: 95
		// (add) Token: 0x06002DD0 RID: 11728 RVA: 0x000CF0EC File Offset: 0x000CD2EC
		// (remove) Token: 0x06002DD1 RID: 11729 RVA: 0x000CF104 File Offset: 0x000CD304
		public static event Action<Error> BillingNotSupportedEvent;

		// Token: 0x14000060 RID: 96
		// (add) Token: 0x06002DD2 RID: 11730 RVA: 0x000CF11C File Offset: 0x000CD31C
		// (remove) Token: 0x06002DD3 RID: 11731 RVA: 0x000CF134 File Offset: 0x000CD334
		public static event Action<List<AndroidStoreProduct>> QueryInventorySucceededEvent;

		// Token: 0x14000061 RID: 97
		// (add) Token: 0x06002DD4 RID: 11732 RVA: 0x000CF14C File Offset: 0x000CD34C
		// (remove) Token: 0x06002DD5 RID: 11733 RVA: 0x000CF164 File Offset: 0x000CD364
		public static event Action<Error> QueryInventoryFailedEvent;

		// Token: 0x14000062 RID: 98
		// (add) Token: 0x06002DD6 RID: 11734 RVA: 0x000CF17C File Offset: 0x000CD37C
		// (remove) Token: 0x06002DD7 RID: 11735 RVA: 0x000CF194 File Offset: 0x000CD394
		public static event Action<AndroidStoreTransaction> PurchaseSucceededEvent;

		// Token: 0x14000063 RID: 99
		// (add) Token: 0x06002DD8 RID: 11736 RVA: 0x000CF1AC File Offset: 0x000CD3AC
		// (remove) Token: 0x06002DD9 RID: 11737 RVA: 0x000CF1C4 File Offset: 0x000CD3C4
		public static event Action<Error> PurchaseFailedEvent;

		// Token: 0x14000064 RID: 100
		// (add) Token: 0x06002DDA RID: 11738 RVA: 0x000CF1DC File Offset: 0x000CD3DC
		// (remove) Token: 0x06002DDB RID: 11739 RVA: 0x000CF1F4 File Offset: 0x000CD3F4
		public static event Action<Error> PurchaseCancelledEvent;

		// Token: 0x14000065 RID: 101
		// (add) Token: 0x06002DDC RID: 11740 RVA: 0x000CF20C File Offset: 0x000CD40C
		// (remove) Token: 0x06002DDD RID: 11741 RVA: 0x000CF224 File Offset: 0x000CD424
		public static event Action<AndroidStoreTransaction> ConsumePurchaseSucceededEvent;

		// Token: 0x14000066 RID: 102
		// (add) Token: 0x06002DDE RID: 11742 RVA: 0x000CF23C File Offset: 0x000CD43C
		// (remove) Token: 0x06002DDF RID: 11743 RVA: 0x000CF254 File Offset: 0x000CD454
		public static event Action<Error> ConsumePurchaseFailedEvent;

		// Token: 0x06002DE0 RID: 11744 RVA: 0x000CF26C File Offset: 0x000CD46C
		private void OnBillingSupported()
		{
			if (AndroidStoreManager.BillingSupportedEvent != null)
			{
				AndroidStoreManager.BillingSupportedEvent();
			}
		}

		// Token: 0x06002DE1 RID: 11745 RVA: 0x000CF284 File Offset: 0x000CD484
		private void OnBillingNotSupported(string error)
		{
			if (AndroidStoreManager.BillingNotSupportedEvent != null)
			{
				AndroidStoreManager.BillingNotSupportedEvent(new Error(error));
			}
		}

		// Token: 0x06002DE2 RID: 11746 RVA: 0x000CF2A0 File Offset: 0x000CD4A0
		private void OnQueryInventorySucceeded(string json)
		{
			if (AndroidStoreManager.QueryInventorySucceededEvent != null)
			{
				AndroidStoreManager.QueryInventorySucceededEvent(AndroidStoreProduct.ProductsFromJson(json));
			}
		}

		// Token: 0x06002DE3 RID: 11747 RVA: 0x000CF2BC File Offset: 0x000CD4BC
		private void OnQueryInventoryFailed(string error)
		{
			if (AndroidStoreManager.QueryInventoryFailedEvent != null)
			{
				AndroidStoreManager.QueryInventoryFailedEvent(new Error(error));
			}
		}

		// Token: 0x06002DE4 RID: 11748 RVA: 0x000CF2D8 File Offset: 0x000CD4D8
		private void OnPurchaseSucceeded(string json)
		{
			if (AndroidStoreManager.PurchaseSucceededEvent != null)
			{
				AndroidStoreManager.PurchaseSucceededEvent(AndroidStoreTransaction.TransactionFromJson(json));
			}
		}

		// Token: 0x06002DE5 RID: 11749 RVA: 0x000CF2F4 File Offset: 0x000CD4F4
		private void OnPurchaseFailed(string message)
		{
			if (AndroidStoreManager.PurchaseFailedEvent != null)
			{
				AndroidStoreManager.PurchaseFailedEvent(new Error(message));
			}
		}

		// Token: 0x06002DE6 RID: 11750 RVA: 0x000CF310 File Offset: 0x000CD510
		private void OnPurchaseCancelled(string message)
		{
			if (AndroidStoreManager.PurchaseFailedEvent != null)
			{
				AndroidStoreManager.PurchaseCancelledEvent(new Error(message));
			}
		}

		// Token: 0x06002DE7 RID: 11751 RVA: 0x000CF32C File Offset: 0x000CD52C
		private void OnConsumePurchaseSucceeded(string json)
		{
			if (AndroidStoreManager.ConsumePurchaseSucceededEvent != null)
			{
				AndroidStoreManager.ConsumePurchaseSucceededEvent(AndroidStoreTransaction.TransactionFromJson(json));
			}
		}

		// Token: 0x06002DE8 RID: 11752 RVA: 0x000CF348 File Offset: 0x000CD548
		private void OnConsumePurchaseFailed(string error)
		{
			if (AndroidStoreManager.ConsumePurchaseFailedEvent != null)
			{
				AndroidStoreManager.ConsumePurchaseFailedEvent(new Error(error));
			}
		}

		// Token: 0x06002DE9 RID: 11753 RVA: 0x000CF364 File Offset: 0x000CD564
		public void StoreDebugLog(string logMsg)
		{
			Debug.Log(logMsg);
		}

		// Token: 0x040020A5 RID: 8357
		private const string instanceName = "AndroidStoreManager";
	}
}
