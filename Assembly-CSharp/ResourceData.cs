using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using UnityEngine;

// Token: 0x02000B63 RID: 2915
public class ResourceData
{
	// Token: 0x06005807 RID: 22535 RVA: 0x00190ED8 File Offset: 0x0018F0D8
	public ResourceData(GameResourcesManager.ResourceType typeResource, int quantity, int tier = 0, int itemType = 0)
	{
		this.TypeResource = typeResource;
		this.Value = quantity;
		this.Type = itemType;
		this.Tier = (DragonTier)tier;
	}

	// Token: 0x06005808 RID: 22536 RVA: 0x00190F08 File Offset: 0x0018F108
	public ResourceData(string type, int quantity, int tier = 0, int itemType = 0) : this(ResourceData.GetTypeResource(type), quantity, tier, itemType)
	{
	}

	// Token: 0x06005809 RID: 22537 RVA: 0x00190F1C File Offset: 0x0018F11C
	public ResourceData(AttrDic node)
	{
		if (node.Count > 0)
		{
			KeyValuePair<string, Attr> keyValuePair = node.ElementAt(0);
			string key = keyValuePair.Key;
			this.TypeResource = ResourceData.GetTypeResource(key);
			switch (this.TypeResource)
			{
			case GameResourcesManager.ResourceType.GOLD:
			case GameResourcesManager.ResourceType.GEMS:
			case GameResourcesManager.ResourceType.BRICKS:
			case GameResourcesManager.ResourceType.LIVES:
			case GameResourcesManager.ResourceType.POTION:
			case GameResourcesManager.ResourceType.ENERGY:
			case GameResourcesManager.ResourceType.RED_CRYSTAL:
			case GameResourcesManager.ResourceType.BLUE_CRYSTAL:
			case GameResourcesManager.ResourceType.KEY:
			case GameResourcesManager.ResourceType.MULTIPLE_GOLD:
				this.Type = 0;
				this.Value = keyValuePair.Value.AsValue.ToInt();
				this.Multiplier = keyValuePair.Value.AsValue.ToFloat();
				break;
			case GameResourcesManager.ResourceType.BOOSTER:
			{
				AttrDic asDic = keyValuePair.Value.AsDic;
				this.Type = asDic["type"].AsValue.ToInt();
				this.Value = asDic["amount"].AsValue.ToInt();
				break;
			}
			case GameResourcesManager.ResourceType.DRAGON:
			case GameResourcesManager.ResourceType.SKIN:
			{
				AttrDic asDic2 = keyValuePair.Value.AsDic;
				this.Type = ((!asDic2.ContainsKey("type")) ? -1 : asDic2["type"].AsValue.ToInt());
				this.Value = 1;
				this.Tier = (DragonTier)((!asDic2.ContainsKey("tier")) ? 0 : asDic2["tier"].AsValue.ToInt());
				this.Multiplier = 0f;
				break;
			}
			}
		}
		else
		{
			Debug.LogError("Error parsing resource data. JSON info is null or incorrect");
		}
	}

	// Token: 0x17000AB1 RID: 2737
	// (get) Token: 0x0600580B RID: 22539 RVA: 0x001910D0 File Offset: 0x0018F2D0
	// (set) Token: 0x0600580A RID: 22538 RVA: 0x001910C4 File Offset: 0x0018F2C4
	public int Type { get; private set; }

	// Token: 0x17000AB2 RID: 2738
	// (get) Token: 0x0600580D RID: 22541 RVA: 0x001910E4 File Offset: 0x0018F2E4
	// (set) Token: 0x0600580C RID: 22540 RVA: 0x001910D8 File Offset: 0x0018F2D8
	public DragonTier Tier { get; private set; }

	// Token: 0x17000AB3 RID: 2739
	// (get) Token: 0x0600580F RID: 22543 RVA: 0x001910F8 File Offset: 0x0018F2F8
	// (set) Token: 0x0600580E RID: 22542 RVA: 0x001910EC File Offset: 0x0018F2EC
	public int Value { get; set; }

	// Token: 0x17000AB4 RID: 2740
	// (get) Token: 0x06005811 RID: 22545 RVA: 0x0019110C File Offset: 0x0018F30C
	// (set) Token: 0x06005810 RID: 22544 RVA: 0x00191100 File Offset: 0x0018F300
	public float Multiplier { get; private set; }

	// Token: 0x17000AB5 RID: 2741
	// (get) Token: 0x06005813 RID: 22547 RVA: 0x00191120 File Offset: 0x0018F320
	// (set) Token: 0x06005812 RID: 22546 RVA: 0x00191114 File Offset: 0x0018F314
	public GameResourcesManager.ResourceType TypeResource { get; private set; }

	// Token: 0x06005814 RID: 22548 RVA: 0x00191128 File Offset: 0x0018F328
	public void SetType(int type)
	{
		this.Type = type;
	}

	// Token: 0x06005815 RID: 22549 RVA: 0x00191134 File Offset: 0x0018F334
	public static GameResourcesManager.ResourceType GetTypeResource(string type)
	{
		switch (type)
		{
		case "g":
			return GameResourcesManager.ResourceType.GOLD;
		case "c":
			return GameResourcesManager.ResourceType.GEMS;
		case "bricks":
			return GameResourcesManager.ResourceType.BRICKS;
		case "lives":
			return GameResourcesManager.ResourceType.LIVES;
		case "energy":
			return GameResourcesManager.ResourceType.ENERGY;
		case "booster":
			return GameResourcesManager.ResourceType.BOOSTER;
		case "dragon":
			return GameResourcesManager.ResourceType.DRAGON;
		case "skin":
			return GameResourcesManager.ResourceType.SKIN;
		case "rc":
			return GameResourcesManager.ResourceType.RED_CRYSTAL;
		case "bc":
			return GameResourcesManager.ResourceType.BLUE_CRYSTAL;
		case "key":
			return GameResourcesManager.ResourceType.KEY;
		case "potion":
			return GameResourcesManager.ResourceType.POTION;
		case "xp":
			return GameResourcesManager.ResourceType.POTION_EXPERIENCE;
		case "mg":
			return GameResourcesManager.ResourceType.MULTIPLE_GOLD;
		}
		return GameResourcesManager.ResourceType.GOLD;
	}

	// Token: 0x06005816 RID: 22550 RVA: 0x00191288 File Offset: 0x0018F488
	public static string GetStringResource(GameResourcesManager.ResourceType resourceType)
	{
		switch (resourceType)
		{
		case GameResourcesManager.ResourceType.GOLD:
			return "g";
		case GameResourcesManager.ResourceType.GEMS:
			return "c";
		case GameResourcesManager.ResourceType.BRICKS:
			return "bricks";
		case GameResourcesManager.ResourceType.LIVES:
			return "lives";
		case GameResourcesManager.ResourceType.POTION:
			return "potion";
		case GameResourcesManager.ResourceType.ENERGY:
			return "energy";
		case GameResourcesManager.ResourceType.BOOSTER:
			return "booster";
		case GameResourcesManager.ResourceType.DRAGON:
			return "dragon";
		case GameResourcesManager.ResourceType.SKIN:
			return "skin";
		case GameResourcesManager.ResourceType.RED_CRYSTAL:
			return "rc";
		case GameResourcesManager.ResourceType.BLUE_CRYSTAL:
			return "bc";
		case GameResourcesManager.ResourceType.KEY:
			return "key";
		case GameResourcesManager.ResourceType.POTION_EXPERIENCE:
			return "xp";
		case GameResourcesManager.ResourceType.MULTIPLE_GOLD:
			return "mg";
		}
		return string.Empty;
	}

	// Token: 0x06005817 RID: 22551 RVA: 0x00191338 File Offset: 0x0018F538
	public bool CanGetDragonRewardByTier()
	{
		bool result = false;
		List<SkinsDragon> dragonsByTier = this.GetDragonsByTier();
		if (dragonsByTier.Count > 0)
		{
			result = true;
		}
		return result;
	}

	// Token: 0x06005818 RID: 22552 RVA: 0x00191360 File Offset: 0x0018F560
	private List<SkinsDragon> GetDragonsByTier()
	{
		List<SkinsDragon> dragonsByTier = GameData.Instance.GetDragonsByTier(this.Tier);
		for (int i = dragonsByTier.Count - 1; i >= 0; i--)
		{
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(dragonsByTier[i].DragonID);
			if (dragonOwnedById != null)
			{
				dragonsByTier.RemoveAt(i);
			}
		}
		return dragonsByTier;
	}

	// Token: 0x06005819 RID: 22553 RVA: 0x001913BC File Offset: 0x0018F5BC
	public bool CanGetDragonSkinRewardByTier()
	{
		List<SkinsDragon> skinsByTier = this.GetSkinsByTier();
		return skinsByTier.Count > 0;
	}

	// Token: 0x0600581A RID: 22554 RVA: 0x001913DC File Offset: 0x0018F5DC
	private List<SkinsDragon> GetSkinsByTier()
	{
		List<SkinsDragon> dragonSkinsByTier = GameData.Instance.GetDragonSkinsByTier(this.Tier);
		for (int i = 0; i < dragonSkinsByTier.Count; i++)
		{
			DragonData dragonById = GameData.Instance.GetDragonById(dragonSkinsByTier[i].DragonID);
			if (UserState.Instance.HasSkinOwned(dragonById, dragonSkinsByTier[i].SkinID))
			{
				dragonSkinsByTier.RemoveAt(i);
			}
		}
		return dragonSkinsByTier;
	}

	// Token: 0x0600581B RID: 22555 RVA: 0x0019144C File Offset: 0x0018F64C
	public void GetDragonResourceRewardByTier()
	{
		List<SkinsDragon> dragonsByTier = this.GetDragonsByTier();
		if (dragonsByTier.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, dragonsByTier.Count);
			this.SetType(dragonsByTier[index].SkinUniqueID);
		}
	}

	// Token: 0x0600581C RID: 22556 RVA: 0x0019148C File Offset: 0x0018F68C
	public void GetSkinResourceRewardByTier()
	{
		List<SkinsDragon> skinsByTier = this.GetSkinsByTier();
		if (skinsByTier.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, skinsByTier.Count);
			this.SetType(skinsByTier[index].SkinUniqueID);
		}
	}

	// Token: 0x0600581D RID: 22557 RVA: 0x001914CC File Offset: 0x0018F6CC
	public bool HasValidDragonOrSkin()
	{
		return this.Type != -1;
	}

	// Token: 0x04004980 RID: 18816
	public const int NoDragonskinSelected = -1;

	// Token: 0x04004981 RID: 18817
	private const string TypeKey = "type";

	// Token: 0x04004982 RID: 18818
	private const string AmountKey = "amount";

	// Token: 0x04004983 RID: 18819
	private const string TierKey = "tier";
}
