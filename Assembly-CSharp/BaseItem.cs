using System;

// Token: 0x02000BCD RID: 3021
public abstract class BaseItem
{
	// Token: 0x06005ADF RID: 23263 RVA: 0x0019DC88 File Offset: 0x0019BE88
	public BaseItem(ItemData itemData)
	{
		this.ItemDataRef = itemData;
	}

	// Token: 0x17000AED RID: 2797
	// (get) Token: 0x06005AE0 RID: 23264 RVA: 0x0019DC98 File Offset: 0x0019BE98
	// (set) Token: 0x06005AE1 RID: 23265 RVA: 0x0019DCA0 File Offset: 0x0019BEA0
	private protected ItemData ItemDataRef { protected get; private set; }

	// Token: 0x17000AEE RID: 2798
	// (get) Token: 0x06005AE2 RID: 23266 RVA: 0x0019DCAC File Offset: 0x0019BEAC
	public int Id
	{
		get
		{
			return this.ItemDataRef.Id;
		}
	}

	// Token: 0x17000AEF RID: 2799
	// (get) Token: 0x06005AE3 RID: 23267 RVA: 0x0019DCBC File Offset: 0x0019BEBC
	public PayMethod BuyUsing
	{
		get
		{
			return this.ItemDataRef.BuyUsing;
		}
	}

	// Token: 0x17000AF0 RID: 2800
	// (get) Token: 0x06005AE4 RID: 23268 RVA: 0x0019DCCC File Offset: 0x0019BECC
	public int Price
	{
		get
		{
			return this.ItemDataRef.Price();
		}
	}

	// Token: 0x17000AF1 RID: 2801
	// (get) Token: 0x06005AE5 RID: 23269 RVA: 0x0019DCDC File Offset: 0x0019BEDC
	public string Name
	{
		get
		{
			return this.ItemDataRef.Name;
		}
	}

	// Token: 0x17000AF2 RID: 2802
	// (get) Token: 0x06005AE6 RID: 23270 RVA: 0x0019DCEC File Offset: 0x0019BEEC
	public int ShopOrder
	{
		get
		{
			return this.ItemDataRef.Order;
		}
	}

	// Token: 0x17000AF3 RID: 2803
	// (get) Token: 0x06005AE7 RID: 23271 RVA: 0x0019DCFC File Offset: 0x0019BEFC
	public PowerUpType ItemType
	{
		get
		{
			return this.ItemDataRef.ItemType;
		}
	}

	// Token: 0x17000AF4 RID: 2804
	// (get) Token: 0x06005AE8 RID: 23272 RVA: 0x0019DD0C File Offset: 0x0019BF0C
	public PowerUpCategory ItemCategory
	{
		get
		{
			return this.ItemDataRef.ItemCategory;
		}
	}

	// Token: 0x17000AF5 RID: 2805
	// (get) Token: 0x06005AE9 RID: 23273 RVA: 0x0019DD1C File Offset: 0x0019BF1C
	public string PrefabName
	{
		get
		{
			return this.ItemDataRef.PrefabName;
		}
	}

	// Token: 0x17000AF6 RID: 2806
	// (get) Token: 0x06005AEA RID: 23274 RVA: 0x0019DD2C File Offset: 0x0019BF2C
	public string PrefabGUIName
	{
		get
		{
			return this.ItemDataRef.PrefabGUIName;
		}
	}

	// Token: 0x17000AF7 RID: 2807
	// (get) Token: 0x06005AEB RID: 23275 RVA: 0x0019DD3C File Offset: 0x0019BF3C
	public string SpriteName
	{
		get
		{
			return this.ItemDataRef.SpriteName;
		}
	}

	// Token: 0x17000AF8 RID: 2808
	// (get) Token: 0x06005AEC RID: 23276 RVA: 0x0019DD4C File Offset: 0x0019BF4C
	public bool ItemInShop
	{
		get
		{
			return this.ItemDataRef.InShop;
		}
	}

	// Token: 0x17000AF9 RID: 2809
	// (get) Token: 0x06005AED RID: 23277 RVA: 0x0019DD5C File Offset: 0x0019BF5C
	public virtual bool CanBuyItem
	{
		get
		{
			return UserState.Instance.CanBuyItem(this.Id);
		}
	}

	// Token: 0x17000AFA RID: 2810
	// (get) Token: 0x06005AEE RID: 23278 RVA: 0x0019DD70 File Offset: 0x0019BF70
	public virtual bool ShopButtonCanBuyItem
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000AFB RID: 2811
	// (get) Token: 0x06005AEF RID: 23279 RVA: 0x0019DD74 File Offset: 0x0019BF74
	public virtual bool CanUseItem
	{
		get
		{
			return this.Amount > 0;
		}
	}

	// Token: 0x17000AFC RID: 2812
	// (get) Token: 0x06005AF0 RID: 23280
	public abstract int Amount { get; }

	// Token: 0x06005AF1 RID: 23281 RVA: 0x0019DD80 File Offset: 0x0019BF80
	public virtual bool UsePowerUp()
	{
		return this.CanUseItem && UserState.Instance.UseItem(this.Id);
	}

	// Token: 0x06005AF2 RID: 23282 RVA: 0x0019DDAC File Offset: 0x0019BFAC
	public virtual bool BuyItem()
	{
		return UserState.Instance.BuyStorageItem(this.Id, "Store", string.Empty, true);
	}
}
