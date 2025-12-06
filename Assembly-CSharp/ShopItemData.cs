using System;

// Token: 0x02000B2E RID: 2862
public class ShopItemData
{
	// Token: 0x06005598 RID: 21912 RVA: 0x00185D18 File Offset: 0x00183F18
	public ShopItemData(int id, string type, string name, int gems, int coins, string image_name, int amount, string extraInfo)
	{
		this.Id = id;
		this.Type = (GameResourcesManager.ResourceType)((int)Enum.Parse(typeof(GameResourcesManager.ResourceType), type));
		this.Name = name;
		this.Gems = gems;
		this.Coins = coins;
		this.ImageName = image_name;
		this.Amount = amount;
		this.ExtraInfo = extraInfo;
		this.BuyUsing = this.useToBuy();
	}

	// Token: 0x170009EB RID: 2539
	// (get) Token: 0x06005599 RID: 21913 RVA: 0x00185D88 File Offset: 0x00183F88
	// (set) Token: 0x0600559A RID: 21914 RVA: 0x00185D90 File Offset: 0x00183F90
	public int Id { get; private set; }

	// Token: 0x170009EC RID: 2540
	// (get) Token: 0x0600559B RID: 21915 RVA: 0x00185D9C File Offset: 0x00183F9C
	// (set) Token: 0x0600559C RID: 21916 RVA: 0x00185DA4 File Offset: 0x00183FA4
	public GameResourcesManager.ResourceType Type { get; private set; }

	// Token: 0x170009ED RID: 2541
	// (get) Token: 0x0600559D RID: 21917 RVA: 0x00185DB0 File Offset: 0x00183FB0
	// (set) Token: 0x0600559E RID: 21918 RVA: 0x00185DB8 File Offset: 0x00183FB8
	public string Name { get; private set; }

	// Token: 0x170009EE RID: 2542
	// (get) Token: 0x0600559F RID: 21919 RVA: 0x00185DC4 File Offset: 0x00183FC4
	// (set) Token: 0x060055A0 RID: 21920 RVA: 0x00185DCC File Offset: 0x00183FCC
	public int Gems { get; private set; }

	// Token: 0x170009EF RID: 2543
	// (get) Token: 0x060055A1 RID: 21921 RVA: 0x00185DD8 File Offset: 0x00183FD8
	// (set) Token: 0x060055A2 RID: 21922 RVA: 0x00185DE0 File Offset: 0x00183FE0
	public int Coins { get; private set; }

	// Token: 0x170009F0 RID: 2544
	// (get) Token: 0x060055A3 RID: 21923 RVA: 0x00185DEC File Offset: 0x00183FEC
	// (set) Token: 0x060055A4 RID: 21924 RVA: 0x00185DF4 File Offset: 0x00183FF4
	public string ImageName { get; private set; }

	// Token: 0x170009F1 RID: 2545
	// (get) Token: 0x060055A5 RID: 21925 RVA: 0x00185E00 File Offset: 0x00184000
	// (set) Token: 0x060055A6 RID: 21926 RVA: 0x00185E08 File Offset: 0x00184008
	public int Amount { get; private set; }

	// Token: 0x170009F2 RID: 2546
	// (get) Token: 0x060055A7 RID: 21927 RVA: 0x00185E14 File Offset: 0x00184014
	// (set) Token: 0x060055A8 RID: 21928 RVA: 0x00185E1C File Offset: 0x0018401C
	public PayMethod BuyUsing { get; private set; }

	// Token: 0x170009F3 RID: 2547
	// (get) Token: 0x060055A9 RID: 21929 RVA: 0x00185E28 File Offset: 0x00184028
	// (set) Token: 0x060055AA RID: 21930 RVA: 0x00185E30 File Offset: 0x00184030
	public string ExtraInfo { get; private set; }

	// Token: 0x060055AB RID: 21931 RVA: 0x00185E3C File Offset: 0x0018403C
	public bool CanBuyItem()
	{
		if (this.BuyUsing == PayMethod.COINS)
		{
			if (UserState.Instance.Coins >= this.Coins)
			{
				return true;
			}
		}
		else if (this.BuyUsing == PayMethod.GEMS && UserState.Instance.Gems >= this.Gems)
		{
			return true;
		}
		return false;
	}

	// Token: 0x060055AC RID: 21932 RVA: 0x00185E94 File Offset: 0x00184094
	public void BuyItem()
	{
		UserState.Instance.BuyCrystal(this);
	}

	// Token: 0x060055AD RID: 21933 RVA: 0x00185EA4 File Offset: 0x001840A4
	private PayMethod useToBuy()
	{
		if (this.Coins == 0)
		{
			return PayMethod.GEMS;
		}
		if (this.Gems == 0)
		{
			return PayMethod.COINS;
		}
		return PayMethod.NONE;
	}
}
