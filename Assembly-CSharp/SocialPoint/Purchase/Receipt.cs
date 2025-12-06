using System;
using SocialPoint.Attributes;

namespace SocialPoint.Purchase
{
	// Token: 0x02000554 RID: 1364
	public struct Receipt
	{
		// Token: 0x06002E7F RID: 11903 RVA: 0x000D05C0 File Offset: 0x000CE7C0
		public Receipt(Attr data)
		{
			AttrDic assertDic = data.AssertDic;
			this.OrderId = assertDic.GetValue(Receipt.OrderIdKey).ToString();
			this.ProductId = assertDic.GetValue(Receipt.ProductIdKey).ToString();
			this.State = (PurchaseState)assertDic.GetValue(Receipt.PurchaseStateKey).ToInt();
			this.OriginalJson = assertDic.GetValue(Receipt.OriginalJsonKey).ToString();
			this.Store = assertDic.GetValue(Receipt.StoreKey).ToString();
			this.DataSignature = assertDic.GetValue(Receipt.DataSignatureKey).ToString();
		}

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06002E81 RID: 11905 RVA: 0x000D06A4 File Offset: 0x000CE8A4
		// (set) Token: 0x06002E82 RID: 11906 RVA: 0x000D06AC File Offset: 0x000CE8AC
		public string OrderId { get; private set; }

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06002E83 RID: 11907 RVA: 0x000D06B8 File Offset: 0x000CE8B8
		// (set) Token: 0x06002E84 RID: 11908 RVA: 0x000D06C0 File Offset: 0x000CE8C0
		public string ProductId { get; private set; }

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x06002E85 RID: 11909 RVA: 0x000D06CC File Offset: 0x000CE8CC
		// (set) Token: 0x06002E86 RID: 11910 RVA: 0x000D06D4 File Offset: 0x000CE8D4
		public PurchaseState State { get; private set; }

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06002E87 RID: 11911 RVA: 0x000D06E0 File Offset: 0x000CE8E0
		// (set) Token: 0x06002E88 RID: 11912 RVA: 0x000D06E8 File Offset: 0x000CE8E8
		public string OriginalJson { get; private set; }

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06002E89 RID: 11913 RVA: 0x000D06F4 File Offset: 0x000CE8F4
		// (set) Token: 0x06002E8A RID: 11914 RVA: 0x000D06FC File Offset: 0x000CE8FC
		public string Store { get; private set; }

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06002E8B RID: 11915 RVA: 0x000D0708 File Offset: 0x000CE908
		// (set) Token: 0x06002E8C RID: 11916 RVA: 0x000D0710 File Offset: 0x000CE910
		public string DataSignature { get; private set; }

		// Token: 0x06002E8D RID: 11917 RVA: 0x000D071C File Offset: 0x000CE91C
		public Attr ToAttr()
		{
			AttrDic attrDic = new AttrDic(null);
			attrDic.SetValue(Receipt.OrderIdKey, this.OrderId);
			attrDic.SetValue(Receipt.ProductIdKey, this.ProductId);
			attrDic.SetValue(Receipt.PurchaseStateKey, (int)this.State);
			attrDic.SetValue(Receipt.OriginalJsonKey, this.OriginalJson);
			attrDic.SetValue(Receipt.StoreKey, this.Store);
			attrDic.SetValue(Receipt.DataSignatureKey, this.DataSignature);
			return attrDic;
		}

		// Token: 0x06002E8E RID: 11918 RVA: 0x000D07A0 File Offset: 0x000CE9A0
		public override string ToString()
		{
			return string.Format("[Receipt details: Id = {0}, Product = {1}, State = {2}, original = {3}, store = {4}, dataSignature = {5}]", new object[]
			{
				this.OrderId,
				this.ProductId,
				this.State.ToString(),
				this.OriginalJson,
				this.Store,
				this.DataSignature
			});
		}

		// Token: 0x04002101 RID: 8449
		public static readonly string OrderIdKey = "OrderId";

		// Token: 0x04002102 RID: 8450
		public static readonly string ProductIdKey = "ProductId";

		// Token: 0x04002103 RID: 8451
		public static readonly string PurchaseStateKey = "PurchaseState";

		// Token: 0x04002104 RID: 8452
		public static readonly string OriginalJsonKey = "OriginalJson";

		// Token: 0x04002105 RID: 8453
		public static readonly string StoreKey = "Store";

		// Token: 0x04002106 RID: 8454
		public static readonly string DataSignatureKey = "DataSignature";
	}
}
