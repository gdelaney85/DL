using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000BD9 RID: 3033
public class ItemManager
{
	// Token: 0x06005B25 RID: 23333 RVA: 0x0019EC50 File Offset: 0x0019CE50
	public ItemManager(IEnumerable<ItemData> itemDataList)
	{
		this.ShopItems = new List<BaseItem>();
		this.PowerUpItems = new List<PowerUpItem>();
		foreach (ItemData itemData in itemDataList)
		{
			if (itemData.CanStore)
			{
				PowerUpItem item = this.ProcessPowerup(itemData);
				this.PowerUpItems.Add(item);
				this.ShopItems.Add(item);
			}
			else
			{
				this.ShopItems.Add(this.ProcessPowerup(itemData));
			}
		}
		this.ReorderShopItems();
	}

	// Token: 0x17000AFE RID: 2814
	// (get) Token: 0x06005B26 RID: 23334 RVA: 0x0019ED0C File Offset: 0x0019CF0C
	// (set) Token: 0x06005B27 RID: 23335 RVA: 0x0019ED14 File Offset: 0x0019CF14
	public List<BaseItem> NotShopItems { get; private set; }

	// Token: 0x17000AFF RID: 2815
	// (get) Token: 0x06005B28 RID: 23336 RVA: 0x0019ED20 File Offset: 0x0019CF20
	// (set) Token: 0x06005B29 RID: 23337 RVA: 0x0019ED28 File Offset: 0x0019CF28
	public List<BaseItem> ShopItems { get; private set; }

	// Token: 0x17000B00 RID: 2816
	// (get) Token: 0x06005B2A RID: 23338 RVA: 0x0019ED34 File Offset: 0x0019CF34
	// (set) Token: 0x06005B2B RID: 23339 RVA: 0x0019ED3C File Offset: 0x0019CF3C
	public List<PowerUpItem> PowerUpItems { get; private set; }

	// Token: 0x06005B2C RID: 23340 RVA: 0x0019ED48 File Offset: 0x0019CF48
	private PowerUpItem ProcessPowerup(ItemData itemData)
	{
		switch (itemData.ItemType)
		{
		case PowerUpType.ATTACK:
			return new ActivePowerUpItem(itemData);
		case PowerUpType.SPECIAL_ATTACK:
			return new ActivePowerUpItem(itemData);
		case PowerUpType.SHIELD:
			return new ShieldPowerUpItem(itemData);
		case PowerUpType.TURBO:
			return new PassivePowerUpItem(itemData);
		case PowerUpType.INVULNERABLE:
			return new InvulnerabilityPowerUpItem(itemData);
		case PowerUpType.EXTRA_JUMP:
			return new PassivePowerUpItem(itemData);
		case PowerUpType.LIFE:
			return new LifePowerUpItem(itemData);
		case PowerUpType.ENERGY:
			return new EnergyPowerUpItem(itemData);
		case PowerUpType.HEART:
			return new HeartPowerUpItem(itemData);
		case PowerUpType.MISSILE:
			return new ActivePowerUpItem(itemData);
		case PowerUpType.STORM:
			return new ActivePowerUpItem(itemData);
		case PowerUpType.TELEPORT:
			return new ActivePowerUpItem(itemData);
		case PowerUpType.HEALTH:
			return new HealthPowerUpItem(itemData);
		case PowerUpType.STAMINA:
			return new PassivePowerUpItem(itemData);
		default:
			throw new ArgumentException(string.Format("Unknown powerup named: {0}", itemData.Name));
		}
	}

	// Token: 0x06005B2D RID: 23341 RVA: 0x0019EE18 File Offset: 0x0019D018
	private void ReorderShopItems()
	{
		this.ShopItems.Sort((BaseItem x, BaseItem y) => x.ShopOrder.CompareTo(y.ShopOrder));
	}

	// Token: 0x06005B2E RID: 23342 RVA: 0x0019EE50 File Offset: 0x0019D050
	public BaseItem FindById(int id)
	{
		BaseItem baseItem = this.FindPowerUpById(id);
		if (baseItem == null)
		{
			baseItem = this.FindQuickUseItemById(id);
		}
		return baseItem;
	}

	// Token: 0x06005B2F RID: 23343 RVA: 0x0019EE74 File Offset: 0x0019D074
	public PowerUpItem FindPowerUpById(int id)
	{
		return this.PowerUpItems.Find((PowerUpItem i) => i.Id == id);
	}

	// Token: 0x06005B30 RID: 23344 RVA: 0x0019EEA8 File Offset: 0x0019D0A8
	public PowerUpItem FindPowerUpByTypeAndCategory(PowerUpType itemType, PowerUpCategory itemCategory)
	{
		for (int i = 0; i < this.PowerUpItems.Count; i++)
		{
			if (this.PowerUpItems[i].ItemType == itemType && this.PowerUpItems[i].ItemCategory == itemCategory)
			{
				return this.PowerUpItems[i];
			}
		}
		Debug.LogWarning("ItemManager : could not find item " + itemType.ToString() + " in category " + itemCategory.ToString());
		return null;
	}

	// Token: 0x06005B31 RID: 23345 RVA: 0x0019EF38 File Offset: 0x0019D138
	public BaseItem FindShopItemByTypeAndCategory(PowerUpType itemType, PowerUpCategory itemCategory)
	{
		for (int i = 0; i < this.ShopItems.Count; i++)
		{
			if (this.ShopItems[i].ItemInShop && this.ShopItems[i].ItemType == itemType && this.ShopItems[i].ItemCategory == itemCategory)
			{
				return this.ShopItems[i];
			}
		}
		Debug.LogWarning("ItemManager : could not find shop item " + itemType.ToString() + " in category " + itemCategory.ToString());
		return null;
	}

	// Token: 0x06005B32 RID: 23346 RVA: 0x0019EFE0 File Offset: 0x0019D1E0
	public BaseItem FindQuickUseItemById(int id)
	{
		return this.ShopItems.Find((BaseItem i) => i.Id == id);
	}

	// Token: 0x06005B33 RID: 23347 RVA: 0x0019F014 File Offset: 0x0019D214
	public List<ItemUserState> GetStorablePowerUpItemData()
	{
		return (from i in this.PowerUpItems
		select i.ItemStateRef).ToList<ItemUserState>();
	}
}
