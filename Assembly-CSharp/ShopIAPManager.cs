using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using SocialPoint.Utils;

// Token: 0x02000B65 RID: 2917
public class ShopIAPManager
{
	// Token: 0x06005824 RID: 22564 RVA: 0x00191550 File Offset: 0x0018F750
	public ShopIAPManager(Dictionary<int, IAPData> IAPs)
	{
		this.IsActive = false;
		this.normalGemIAPList = new List<IAPData>();
		this.normalGoldIAPList = new List<IAPData>();
		Dictionary<int, IAPData>.Enumerator enumerator = IAPs.GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<int, IAPData> keyValuePair = enumerator.Current;
			IAPData value = keyValuePair.Value;
			if (value.IsGemIAP())
			{
				this.normalGemIAPList.Add(value);
			}
			if (value.IsGoldIAP())
			{
				this.normalGoldIAPList.Add(value);
			}
		}
		enumerator.Dispose();
	}

	// Token: 0x17000ABA RID: 2746
	// (get) Token: 0x06005825 RID: 22565 RVA: 0x001915E0 File Offset: 0x0018F7E0
	// (set) Token: 0x06005826 RID: 22566 RVA: 0x001915E8 File Offset: 0x0018F7E8
	public bool IsActive { get; private set; }

	// Token: 0x17000ABB RID: 2747
	// (get) Token: 0x06005827 RID: 22567 RVA: 0x001915F4 File Offset: 0x0018F7F4
	// (set) Token: 0x06005828 RID: 22568 RVA: 0x001915FC File Offset: 0x0018F7FC
	public int DiscountNumber { get; private set; }

	// Token: 0x17000ABC RID: 2748
	// (get) Token: 0x06005829 RID: 22569 RVA: 0x00191608 File Offset: 0x0018F808
	// (set) Token: 0x0600582A RID: 22570 RVA: 0x00191610 File Offset: 0x0018F810
	public ShopOfferType OfferType { get; private set; }

	// Token: 0x17000ABD RID: 2749
	// (get) Token: 0x0600582B RID: 22571 RVA: 0x0019161C File Offset: 0x0018F81C
	// (set) Token: 0x0600582C RID: 22572 RVA: 0x00191624 File Offset: 0x0018F824
	public int StartTS { get; private set; }

	// Token: 0x17000ABE RID: 2750
	// (get) Token: 0x0600582D RID: 22573 RVA: 0x00191630 File Offset: 0x0018F830
	// (set) Token: 0x0600582E RID: 22574 RVA: 0x00191638 File Offset: 0x0018F838
	public int FinishTS { get; private set; }

	// Token: 0x17000ABF RID: 2751
	// (get) Token: 0x0600582F RID: 22575 RVA: 0x00191644 File Offset: 0x0018F844
	// (set) Token: 0x06005830 RID: 22576 RVA: 0x0019164C File Offset: 0x0018F84C
	public List<IAPData> normalGemIAPList { get; private set; }

	// Token: 0x17000AC0 RID: 2752
	// (get) Token: 0x06005831 RID: 22577 RVA: 0x00191658 File Offset: 0x0018F858
	// (set) Token: 0x06005832 RID: 22578 RVA: 0x00191660 File Offset: 0x0018F860
	public List<IAPData> normalGoldIAPList { get; private set; }

	// Token: 0x17000AC1 RID: 2753
	// (get) Token: 0x06005833 RID: 22579 RVA: 0x0019166C File Offset: 0x0018F86C
	// (set) Token: 0x06005834 RID: 22580 RVA: 0x00191674 File Offset: 0x0018F874
	public List<IAPData> offerIAPList { get; private set; }

	// Token: 0x06005835 RID: 22581 RVA: 0x00191680 File Offset: 0x0018F880
	public void Init(AttrDic node)
	{
		if (node.ContainsKey("shop_offer"))
		{
			GameData.Instance.OfferManager.IsActive = false;
			this.IsActive = true;
			this.offerIAPList = new List<IAPData>();
			string value = node["shop_offer"].AsDic["type"].AsValue.ToString();
			this.OfferType = (ShopOfferType)((!Enum.IsDefined(typeof(ShopOfferType), value)) ? 0 : ((int)Enum.Parse(typeof(ShopOfferType), value)));
			this.StartTS = node["shop_offer"].AsDic["starts_at"].AsValue.ToInt();
			this.FinishTS = node["shop_offer"].AsDic["ends_at"].AsValue.ToInt();
			this.DiscountNumber = node["shop_offer"].AsDic["discount"].AsValue.ToInt();
			AttrList asList = node["shop_offer"].AsDic["ids"].AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				IAPData iapdataByInternalId = GameData.Instance.GetIAPDataByInternalId(asList[i].AsValue.ToInt());
				if (iapdataByInternalId != null)
				{
					this.offerIAPList.Add(iapdataByInternalId);
				}
			}
		}
	}

	// Token: 0x06005836 RID: 22582 RVA: 0x00191800 File Offset: 0x0018FA00
	public string GetOfferTypeImage()
	{
		ShopOfferType offerType = this.OfferType;
		if (offerType == ShopOfferType.gold_offer)
		{
			return GameResourcesManager.GetIconResource(GameResourcesManager.ResourceType.GOLD, 0);
		}
		if (offerType != ShopOfferType.cash_offer)
		{
			return string.Empty;
		}
		return GameResourcesManager.GetIconResource(GameResourcesManager.ResourceType.GEMS, 0);
	}

	// Token: 0x06005837 RID: 22583 RVA: 0x0019183C File Offset: 0x0018FA3C
	public int GetRemainingTime()
	{
		int num = this.FinishTS - (int)TimeUtils.GetTimestampDouble(TimeUtils.Now);
		if (num <= 0)
		{
			this.IsActive = false;
		}
		return num;
	}

	// Token: 0x06005838 RID: 22584 RVA: 0x0019186C File Offset: 0x0018FA6C
	public int GetTotalTime()
	{
		return this.FinishTS - this.StartTS;
	}

	// Token: 0x0400498E RID: 18830
	private const string shopOfferKey = "shop_offer";

	// Token: 0x0400498F RID: 18831
	private const string typeKey = "type";

	// Token: 0x04004990 RID: 18832
	private const string startsAtKey = "starts_at";

	// Token: 0x04004991 RID: 18833
	private const string endsAtKey = "ends_at";

	// Token: 0x04004992 RID: 18834
	private const string idsKey = "ids";

	// Token: 0x04004993 RID: 18835
	private const string discountKey = "discount";
}
