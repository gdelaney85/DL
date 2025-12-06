using System;

// Token: 0x02000B30 RID: 2864
public class IAPData
{
	// Token: 0x060055AE RID: 21934 RVA: 0x00185EC4 File Offset: 0x001840C4
	public IAPData(int id, string name, string iap_id, int gems, int coins, string image_name, string extra_info, bool payed_purchase, ResourceData rd, bool show, bool inGame, bool videoAd, string shopOfferType, int baseIAPId)
	{
		this.Id = id;
		this.Name = name;
		this.IapId = iap_id;
		this.Gems = gems;
		this.Coins = coins;
		this.ImageName = image_name;
		this.ExtraInfo = extra_info;
		this.PayedPurchase = payed_purchase;
		this.CostResource = rd;
		this.Show = show;
		this.InGame = inGame;
		this.VideoAd = videoAd;
		this.OfferType = (ShopOfferType)((!Enum.IsDefined(typeof(ShopOfferType), shopOfferType)) ? 0 : ((int)Enum.Parse(typeof(ShopOfferType), shopOfferType)));
		this.BaseIAPId = baseIAPId;
	}

	// Token: 0x170009F4 RID: 2548
	// (get) Token: 0x060055AF RID: 21935 RVA: 0x00185F74 File Offset: 0x00184174
	// (set) Token: 0x060055B0 RID: 21936 RVA: 0x00185F7C File Offset: 0x0018417C
	public int Id { get; private set; }

	// Token: 0x170009F5 RID: 2549
	// (get) Token: 0x060055B1 RID: 21937 RVA: 0x00185F88 File Offset: 0x00184188
	// (set) Token: 0x060055B2 RID: 21938 RVA: 0x00185F90 File Offset: 0x00184190
	public string Name { get; private set; }

	// Token: 0x170009F6 RID: 2550
	// (get) Token: 0x060055B3 RID: 21939 RVA: 0x00185F9C File Offset: 0x0018419C
	// (set) Token: 0x060055B4 RID: 21940 RVA: 0x00185FA4 File Offset: 0x001841A4
	public string IapId { get; private set; }

	// Token: 0x170009F7 RID: 2551
	// (get) Token: 0x060055B5 RID: 21941 RVA: 0x00185FB0 File Offset: 0x001841B0
	// (set) Token: 0x060055B6 RID: 21942 RVA: 0x00185FB8 File Offset: 0x001841B8
	public int Gems { get; private set; }

	// Token: 0x170009F8 RID: 2552
	// (get) Token: 0x060055B7 RID: 21943 RVA: 0x00185FC4 File Offset: 0x001841C4
	// (set) Token: 0x060055B8 RID: 21944 RVA: 0x00185FCC File Offset: 0x001841CC
	public int Coins { get; private set; }

	// Token: 0x170009F9 RID: 2553
	// (get) Token: 0x060055B9 RID: 21945 RVA: 0x00185FD8 File Offset: 0x001841D8
	// (set) Token: 0x060055BA RID: 21946 RVA: 0x00185FE0 File Offset: 0x001841E0
	public string ImageName { get; private set; }

	// Token: 0x170009FA RID: 2554
	// (get) Token: 0x060055BB RID: 21947 RVA: 0x00185FEC File Offset: 0x001841EC
	// (set) Token: 0x060055BC RID: 21948 RVA: 0x00185FF4 File Offset: 0x001841F4
	public string ExtraInfo { get; private set; }

	// Token: 0x170009FB RID: 2555
	// (get) Token: 0x060055BD RID: 21949 RVA: 0x00186000 File Offset: 0x00184200
	// (set) Token: 0x060055BE RID: 21950 RVA: 0x00186008 File Offset: 0x00184208
	public ResourceData CostResource { get; private set; }

	// Token: 0x170009FC RID: 2556
	// (get) Token: 0x060055BF RID: 21951 RVA: 0x00186014 File Offset: 0x00184214
	// (set) Token: 0x060055C0 RID: 21952 RVA: 0x0018601C File Offset: 0x0018421C
	public bool PayedPurchase { get; private set; }

	// Token: 0x170009FD RID: 2557
	// (get) Token: 0x060055C1 RID: 21953 RVA: 0x00186028 File Offset: 0x00184228
	// (set) Token: 0x060055C2 RID: 21954 RVA: 0x00186030 File Offset: 0x00184230
	public bool Show { get; private set; }

	// Token: 0x170009FE RID: 2558
	// (get) Token: 0x060055C3 RID: 21955 RVA: 0x0018603C File Offset: 0x0018423C
	// (set) Token: 0x060055C4 RID: 21956 RVA: 0x00186044 File Offset: 0x00184244
	public bool InGame { get; private set; }

	// Token: 0x170009FF RID: 2559
	// (get) Token: 0x060055C5 RID: 21957 RVA: 0x00186050 File Offset: 0x00184250
	// (set) Token: 0x060055C6 RID: 21958 RVA: 0x00186058 File Offset: 0x00184258
	public bool VideoAd { get; private set; }

	// Token: 0x17000A00 RID: 2560
	// (get) Token: 0x060055C7 RID: 21959 RVA: 0x00186064 File Offset: 0x00184264
	// (set) Token: 0x060055C8 RID: 21960 RVA: 0x0018606C File Offset: 0x0018426C
	public ShopOfferType OfferType { get; private set; }

	// Token: 0x17000A01 RID: 2561
	// (get) Token: 0x060055C9 RID: 21961 RVA: 0x00186078 File Offset: 0x00184278
	// (set) Token: 0x060055CA RID: 21962 RVA: 0x00186080 File Offset: 0x00184280
	public int BaseIAPId { get; private set; }

	// Token: 0x060055CB RID: 21963 RVA: 0x0018608C File Offset: 0x0018428C
	public bool IsGemIAP()
	{
		return (this.OfferType == ShopOfferType.cash || this.OfferType == ShopOfferType.videoads) && this.Gems > 0;
	}

	// Token: 0x060055CC RID: 21964 RVA: 0x001860C0 File Offset: 0x001842C0
	public bool IsGoldIAP()
	{
		return (this.OfferType == ShopOfferType.gold || this.OfferType == ShopOfferType.videoads) && this.Coins > 0;
	}

	// Token: 0x060055CD RID: 21965 RVA: 0x001860F4 File Offset: 0x001842F4
	public bool IsGemOfferIAP()
	{
		return this.OfferType == ShopOfferType.cash_offer && this.Gems > 0;
	}
}
