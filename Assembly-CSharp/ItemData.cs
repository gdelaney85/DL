using System;
using System.Collections.Generic;

// Token: 0x02000B36 RID: 2870
public class ItemData
{
	// Token: 0x060055FB RID: 22011 RVA: 0x0018703C File Offset: 0x0018523C
	public ItemData(int id, int order, string name, bool onStorage, string prefabName, string prefabGUIName, int coins, int gems, bool inShop, bool canStore, string type, string category, int priority, Dictionary<string, string> extra, string spriteName)
	{
		this.Id = id;
		this.Order = order;
		this.Name = name;
		this.PrefabName = prefabName;
		this.PrefabGUIName = prefabGUIName;
		this.SpriteName = spriteName;
		this.PriceCoins = coins;
		this.InShop = inShop;
		this.CanStore = canStore;
		this.Priority = priority;
		this.ExtraData = extra;
		this.BuyUsing = this.useToBuy();
		this.PriceGems = gems;
		this.ShowOnStorage = onStorage;
		if (string.IsNullOrEmpty(type))
		{
			this.ItemType = PowerUpType.NONE;
		}
		else
		{
			this.ItemType = (PowerUpType)((int)Enum.Parse(typeof(PowerUpType), type));
		}
		if (string.IsNullOrEmpty(category))
		{
			this.ItemCategory = PowerUpCategory.NONE;
		}
		else
		{
			this.ItemCategory = (PowerUpCategory)((int)Enum.Parse(typeof(PowerUpCategory), category));
		}
	}

	// Token: 0x17000A0E RID: 2574
	// (get) Token: 0x060055FC RID: 22012 RVA: 0x00187128 File Offset: 0x00185328
	// (set) Token: 0x060055FD RID: 22013 RVA: 0x00187130 File Offset: 0x00185330
	public int Id { get; private set; }

	// Token: 0x17000A0F RID: 2575
	// (get) Token: 0x060055FE RID: 22014 RVA: 0x0018713C File Offset: 0x0018533C
	// (set) Token: 0x060055FF RID: 22015 RVA: 0x00187144 File Offset: 0x00185344
	public int Order { get; private set; }

	// Token: 0x17000A10 RID: 2576
	// (get) Token: 0x06005600 RID: 22016 RVA: 0x00187150 File Offset: 0x00185350
	// (set) Token: 0x06005601 RID: 22017 RVA: 0x00187158 File Offset: 0x00185358
	public string Name { get; private set; }

	// Token: 0x17000A11 RID: 2577
	// (get) Token: 0x06005602 RID: 22018 RVA: 0x00187164 File Offset: 0x00185364
	// (set) Token: 0x06005603 RID: 22019 RVA: 0x0018716C File Offset: 0x0018536C
	public string PrefabName { get; private set; }

	// Token: 0x17000A12 RID: 2578
	// (get) Token: 0x06005604 RID: 22020 RVA: 0x00187178 File Offset: 0x00185378
	// (set) Token: 0x06005605 RID: 22021 RVA: 0x00187180 File Offset: 0x00185380
	public string SpriteName { get; private set; }

	// Token: 0x17000A13 RID: 2579
	// (get) Token: 0x06005606 RID: 22022 RVA: 0x0018718C File Offset: 0x0018538C
	// (set) Token: 0x06005607 RID: 22023 RVA: 0x00187194 File Offset: 0x00185394
	public string PrefabGUIName { get; private set; }

	// Token: 0x17000A14 RID: 2580
	// (get) Token: 0x06005608 RID: 22024 RVA: 0x001871A0 File Offset: 0x001853A0
	// (set) Token: 0x06005609 RID: 22025 RVA: 0x001871A8 File Offset: 0x001853A8
	public bool InShop { get; private set; }

	// Token: 0x17000A15 RID: 2581
	// (get) Token: 0x0600560A RID: 22026 RVA: 0x001871B4 File Offset: 0x001853B4
	// (set) Token: 0x0600560B RID: 22027 RVA: 0x001871BC File Offset: 0x001853BC
	public bool CanStore { get; private set; }

	// Token: 0x17000A16 RID: 2582
	// (get) Token: 0x0600560C RID: 22028 RVA: 0x001871C8 File Offset: 0x001853C8
	// (set) Token: 0x0600560D RID: 22029 RVA: 0x001871D0 File Offset: 0x001853D0
	public PowerUpType ItemType { get; private set; }

	// Token: 0x17000A17 RID: 2583
	// (get) Token: 0x0600560E RID: 22030 RVA: 0x001871DC File Offset: 0x001853DC
	// (set) Token: 0x0600560F RID: 22031 RVA: 0x001871E4 File Offset: 0x001853E4
	public PowerUpCategory ItemCategory { get; private set; }

	// Token: 0x17000A18 RID: 2584
	// (get) Token: 0x06005610 RID: 22032 RVA: 0x001871F0 File Offset: 0x001853F0
	// (set) Token: 0x06005611 RID: 22033 RVA: 0x001871F8 File Offset: 0x001853F8
	public int Priority { get; private set; }

	// Token: 0x17000A19 RID: 2585
	// (get) Token: 0x06005612 RID: 22034 RVA: 0x00187204 File Offset: 0x00185404
	// (set) Token: 0x06005613 RID: 22035 RVA: 0x0018720C File Offset: 0x0018540C
	public Dictionary<string, string> ExtraData { get; private set; }

	// Token: 0x17000A1A RID: 2586
	// (get) Token: 0x06005614 RID: 22036 RVA: 0x00187218 File Offset: 0x00185418
	// (set) Token: 0x06005615 RID: 22037 RVA: 0x00187220 File Offset: 0x00185420
	public PayMethod BuyUsing { get; private set; }

	// Token: 0x17000A1B RID: 2587
	// (get) Token: 0x06005616 RID: 22038 RVA: 0x0018722C File Offset: 0x0018542C
	// (set) Token: 0x06005617 RID: 22039 RVA: 0x00187234 File Offset: 0x00185434
	public int PriceCoins { get; private set; }

	// Token: 0x17000A1C RID: 2588
	// (get) Token: 0x06005618 RID: 22040 RVA: 0x00187240 File Offset: 0x00185440
	// (set) Token: 0x06005619 RID: 22041 RVA: 0x00187248 File Offset: 0x00185448
	public int PriceGems { get; private set; }

	// Token: 0x17000A1D RID: 2589
	// (get) Token: 0x0600561A RID: 22042 RVA: 0x00187254 File Offset: 0x00185454
	// (set) Token: 0x0600561B RID: 22043 RVA: 0x0018725C File Offset: 0x0018545C
	public string GUITextureImageName { get; private set; }

	// Token: 0x17000A1E RID: 2590
	// (get) Token: 0x0600561C RID: 22044 RVA: 0x00187268 File Offset: 0x00185468
	// (set) Token: 0x0600561D RID: 22045 RVA: 0x00187270 File Offset: 0x00185470
	public bool ShowOnStorage { get; private set; }

	// Token: 0x0600561E RID: 22046 RVA: 0x0018727C File Offset: 0x0018547C
	public int Price()
	{
		if (this.PriceCoins == 0)
		{
			return this.PriceGems;
		}
		if (this.PriceGems == 0)
		{
			return this.PriceCoins;
		}
		return 0;
	}

	// Token: 0x0600561F RID: 22047 RVA: 0x001872B0 File Offset: 0x001854B0
	public int PriceSoft()
	{
		return this.PriceCoins;
	}

	// Token: 0x06005620 RID: 22048 RVA: 0x001872B8 File Offset: 0x001854B8
	public int PriceHard()
	{
		return this.PriceGems;
	}

	// Token: 0x06005621 RID: 22049 RVA: 0x001872C0 File Offset: 0x001854C0
	private PayMethod useToBuy()
	{
		if (this.PriceCoins == 0)
		{
			return PayMethod.GEMS;
		}
		if (this.PriceGems == 0)
		{
			return PayMethod.COINS;
		}
		return PayMethod.NONE;
	}

	// Token: 0x04004675 RID: 18037
	public const int ItemLifeId = 6;

	// Token: 0x04004676 RID: 18038
	public const int ItemEnergyId = 7;

	// Token: 0x04004677 RID: 18039
	public const int ItemHealthId = 8;

	// Token: 0x04004678 RID: 18040
	public const int ItemReviveId = 100;
}
