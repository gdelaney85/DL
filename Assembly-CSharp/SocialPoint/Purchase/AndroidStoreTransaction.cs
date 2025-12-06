using System;
using System.Collections.Generic;
using SocialPoint.Attributes;

namespace SocialPoint.Purchase
{
	// Token: 0x02000548 RID: 1352
	public class AndroidStoreTransaction
	{
		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x06002E00 RID: 11776 RVA: 0x000CF62C File Offset: 0x000CD82C
		// (set) Token: 0x06002E01 RID: 11777 RVA: 0x000CF634 File Offset: 0x000CD834
		public string ItemType { get; private set; }

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06002E02 RID: 11778 RVA: 0x000CF640 File Offset: 0x000CD840
		// (set) Token: 0x06002E03 RID: 11779 RVA: 0x000CF648 File Offset: 0x000CD848
		public string OrderId { get; private set; }

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06002E04 RID: 11780 RVA: 0x000CF654 File Offset: 0x000CD854
		// (set) Token: 0x06002E05 RID: 11781 RVA: 0x000CF65C File Offset: 0x000CD85C
		public string PackageName { get; private set; }

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x06002E06 RID: 11782 RVA: 0x000CF668 File Offset: 0x000CD868
		// (set) Token: 0x06002E07 RID: 11783 RVA: 0x000CF670 File Offset: 0x000CD870
		public string Sku { get; private set; }

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06002E08 RID: 11784 RVA: 0x000CF67C File Offset: 0x000CD87C
		// (set) Token: 0x06002E09 RID: 11785 RVA: 0x000CF684 File Offset: 0x000CD884
		public long PurchaseTime { get; private set; }

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06002E0A RID: 11786 RVA: 0x000CF690 File Offset: 0x000CD890
		// (set) Token: 0x06002E0B RID: 11787 RVA: 0x000CF698 File Offset: 0x000CD898
		public int PurchaseState { get; private set; }

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06002E0C RID: 11788 RVA: 0x000CF6A4 File Offset: 0x000CD8A4
		// (set) Token: 0x06002E0D RID: 11789 RVA: 0x000CF6AC File Offset: 0x000CD8AC
		public string DeveloperPayload { get; private set; }

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06002E0E RID: 11790 RVA: 0x000CF6B8 File Offset: 0x000CD8B8
		// (set) Token: 0x06002E0F RID: 11791 RVA: 0x000CF6C0 File Offset: 0x000CD8C0
		public string Token { get; private set; }

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06002E10 RID: 11792 RVA: 0x000CF6CC File Offset: 0x000CD8CC
		// (set) Token: 0x06002E11 RID: 11793 RVA: 0x000CF6D4 File Offset: 0x000CD8D4
		public string OriginalJson { get; private set; }

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06002E12 RID: 11794 RVA: 0x000CF6E0 File Offset: 0x000CD8E0
		// (set) Token: 0x06002E13 RID: 11795 RVA: 0x000CF6E8 File Offset: 0x000CD8E8
		public string Signature { get; private set; }

		// Token: 0x06002E14 RID: 11796 RVA: 0x000CF6F4 File Offset: 0x000CD8F4
		public static List<AndroidStoreTransaction> TransactionsFromJson(string json)
		{
			return AndroidStoreAttrUtils.AndroidStoreListFromJson<AndroidStoreTransaction>(json, new AndroidStoreAttrUtils.AndroidStoreObjectFromAttrDic<AndroidStoreTransaction>(AndroidStoreTransaction.TransactionFromDictionary));
		}

		// Token: 0x06002E15 RID: 11797 RVA: 0x000CF708 File Offset: 0x000CD908
		public static AndroidStoreTransaction TransactionFromJson(string json)
		{
			return AndroidStoreAttrUtils.AndroidStoreObjectFromJson<AndroidStoreTransaction>(json, new AndroidStoreAttrUtils.AndroidStoreObjectFromAttrDic<AndroidStoreTransaction>(AndroidStoreTransaction.TransactionFromDictionary));
		}

		// Token: 0x06002E16 RID: 11798 RVA: 0x000CF71C File Offset: 0x000CD91C
		public static AndroidStoreTransaction TransactionFromDictionary(AttrDic dict)
		{
			AndroidStoreTransaction androidStoreTransaction = new AndroidStoreTransaction();
			if (dict.ContainsKey("itemType"))
			{
				androidStoreTransaction.ItemType = dict["itemType"].ToString();
			}
			if (dict.ContainsKey("orderId"))
			{
				androidStoreTransaction.OrderId = dict["orderId"].ToString();
			}
			if (dict.ContainsKey("packageName"))
			{
				androidStoreTransaction.PackageName = dict["packageName"].ToString();
			}
			if (dict.ContainsKey("sku"))
			{
				androidStoreTransaction.Sku = dict["sku"].ToString();
			}
			if (dict.ContainsKey("purchaseTime") && dict["purchaseTime"].IsValue)
			{
				androidStoreTransaction.PurchaseTime = dict["purchaseTime"].AsValue.ToLong();
			}
			if (dict.ContainsKey("purchaseState") && dict["purchaseState"].IsValue)
			{
				androidStoreTransaction.PurchaseState = dict["purchaseState"].AsValue.ToInt();
			}
			if (dict.ContainsKey("developerPayload"))
			{
				androidStoreTransaction.DeveloperPayload = dict["developerPayload"].ToString();
			}
			if (dict.ContainsKey("token"))
			{
				androidStoreTransaction.Token = dict["token"].ToString();
			}
			if (dict.ContainsKey("originalJson"))
			{
				androidStoreTransaction.OriginalJson = dict["originalJson"].ToString();
			}
			if (dict.ContainsKey("signature"))
			{
				androidStoreTransaction.Signature = dict["signature"].ToString();
			}
			return androidStoreTransaction;
		}

		// Token: 0x06002E17 RID: 11799 RVA: 0x000CF8E0 File Offset: 0x000CDAE0
		public static AndroidStoreTransaction CreateFromSku(string sku)
		{
			return AndroidStoreTransaction.CreateFromSku(sku, string.Empty);
		}

		// Token: 0x06002E18 RID: 11800 RVA: 0x000CF8F0 File Offset: 0x000CDAF0
		public static AndroidStoreTransaction CreateFromSku(string sku, string developerPayload)
		{
			return new AndroidStoreTransaction
			{
				Sku = sku,
				DeveloperPayload = developerPayload
			};
		}

		// Token: 0x06002E19 RID: 11801 RVA: 0x000CF914 File Offset: 0x000CDB14
		public override string ToString()
		{
			return string.Format("[AndroidStoreTransaction: SKU = {0}, OriginalJson = {1}", this.Sku, this.OriginalJson);
		}

		// Token: 0x040020BF RID: 8383
		private const string ItemTypeKey = "itemType";

		// Token: 0x040020C0 RID: 8384
		private const string OrderIdKey = "orderId";

		// Token: 0x040020C1 RID: 8385
		private const string PackageNameKey = "packageName";

		// Token: 0x040020C2 RID: 8386
		private const string SkuKey = "sku";

		// Token: 0x040020C3 RID: 8387
		private const string PurchaseTimeKey = "purchaseTime";

		// Token: 0x040020C4 RID: 8388
		private const string PurchaseStateKey = "purchaseState";

		// Token: 0x040020C5 RID: 8389
		private const string DeveloperPayloadKey = "developerPayload";

		// Token: 0x040020C6 RID: 8390
		private const string TokenKey = "token";

		// Token: 0x040020C7 RID: 8391
		private const string OriginalJsonKey = "originalJson";

		// Token: 0x040020C8 RID: 8392
		private const string SignatureKey = "signature";
	}
}
