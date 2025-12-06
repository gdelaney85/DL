using System;

// Token: 0x02000B24 RID: 2852
public class GameResourcesManager
{
	// Token: 0x06005563 RID: 21859 RVA: 0x0018535C File Offset: 0x0018355C
	public static float InGameGetLocalScale(GameResourcesManager.ResourceType type)
	{
		GameResourcesData resourceFromType = GameData.Instance.GetResourceFromType(type);
		return resourceFromType.LocalScale;
	}

	// Token: 0x06005564 RID: 21860 RVA: 0x0018537C File Offset: 0x0018357C
	public static bool UseLabelToNotificate(GameResourcesManager.ResourceType type)
	{
		GameResourcesData resourceFromType = GameData.Instance.GetResourceFromType(type);
		return resourceFromType.UseLabelWhenCatch;
	}

	// Token: 0x06005565 RID: 21861 RVA: 0x0018539C File Offset: 0x0018359C
	public static string GetResourceLocalized(ResourceData resourceData)
	{
		return (resourceData.Value != 1) ? GameResourcesManager.GetResourceNameLocalizedPlural(resourceData) : GameResourcesManager.GetResourceNameLocalizedSingular(resourceData);
	}

	// Token: 0x06005566 RID: 21862 RVA: 0x001853BC File Offset: 0x001835BC
	public static string GetResourceNameLocalizedSingular(ResourceData resourceData)
	{
		string result = string.Empty;
		if (resourceData.TypeResource == GameResourcesManager.ResourceType.BOOSTER)
		{
			ItemData itemById = GameData.Instance.GetItemById(resourceData.Type);
			result = ServiceLocator.Instance.LocalizationManager.GetWord(itemById.Name, null);
		}
		else
		{
			GameResourcesData resourceFromType = GameData.Instance.GetResourceFromType(resourceData.TypeResource);
			result = ServiceLocator.Instance.LocalizationManager.GetWord(resourceFromType.LocalizationStringSingular, null);
		}
		return result;
	}

	// Token: 0x06005567 RID: 21863 RVA: 0x00185434 File Offset: 0x00183634
	public static string GetResourceNameLocalizedPlural(ResourceData resourceData)
	{
		string result = string.Empty;
		if (resourceData.TypeResource == GameResourcesManager.ResourceType.BOOSTER)
		{
			ItemData itemById = GameData.Instance.GetItemById(resourceData.Type);
			result = ServiceLocator.Instance.LocalizationManager.GetWord(itemById.Name, null);
		}
		else
		{
			GameResourcesData resourceFromType = GameData.Instance.GetResourceFromType(resourceData.TypeResource);
			result = ServiceLocator.Instance.LocalizationManager.GetWord(resourceFromType.LocalizationStringPlural, null);
		}
		return result;
	}

	// Token: 0x06005568 RID: 21864 RVA: 0x001854AC File Offset: 0x001836AC
	public static string GetResourceNotLocalized(ResourceData resourceData)
	{
		return (resourceData.Value != 1) ? GameResourcesManager.GetResourceNameNotLocalizedPlural(resourceData) : GameResourcesManager.GetResourceNameNotLocalizedSingular(resourceData);
	}

	// Token: 0x06005569 RID: 21865 RVA: 0x001854CC File Offset: 0x001836CC
	public static string GetResourceNameNotLocalized(ResourceData resourceData, int value)
	{
		return (value != 1) ? GameResourcesManager.GetResourceNameNotLocalizedPlural(resourceData) : GameResourcesManager.GetResourceNameNotLocalizedSingular(resourceData);
	}

	// Token: 0x0600556A RID: 21866 RVA: 0x001854E8 File Offset: 0x001836E8
	public static string GetResourceNameNotLocalizedSingular(ResourceData resourceData)
	{
		string result = string.Empty;
		if (resourceData.TypeResource == GameResourcesManager.ResourceType.BOOSTER)
		{
			ItemData itemById = GameData.Instance.GetItemById(resourceData.Type);
			result = itemById.Name;
		}
		else
		{
			GameResourcesData resourceFromType = GameData.Instance.GetResourceFromType(resourceData.TypeResource);
			result = resourceFromType.LocalizationStringSingular;
		}
		return result;
	}

	// Token: 0x0600556B RID: 21867 RVA: 0x00185540 File Offset: 0x00183740
	public static string GetResourceNameNotLocalizedPlural(ResourceData resourceData)
	{
		string result = string.Empty;
		if (resourceData.TypeResource == GameResourcesManager.ResourceType.BOOSTER)
		{
			ItemData itemById = GameData.Instance.GetItemById(resourceData.Type);
			result = itemById.Name;
		}
		else
		{
			GameResourcesData resourceFromType = GameData.Instance.GetResourceFromType(resourceData.TypeResource);
			result = resourceFromType.LocalizationStringPlural;
		}
		return result;
	}

	// Token: 0x0600556C RID: 21868 RVA: 0x00185598 File Offset: 0x00183798
	public static string GetPrefab(GameResourcesManager.ResourceType type, int id = 0)
	{
		string text = string.Empty;
		if (type == GameResourcesManager.ResourceType.BOOSTER)
		{
			ItemData itemById = GameData.Instance.GetItemById(id);
			text = ResourcesFolderPathHelper.GetFullPath(itemById.PrefabName, ResourcesFolderPathHelper.BOOSTERS);
		}
		else
		{
			GameResourcesData resourceFromType = GameData.Instance.GetResourceFromType(type);
			text = resourceFromType.Prefab;
		}
		if (!string.IsNullOrEmpty(text))
		{
			text = ResourcesFolderPathHelper.GetFullPath(text, ResourcesFolderPathHelper.COLLECTABLES);
		}
		return text;
	}

	// Token: 0x0600556D RID: 21869 RVA: 0x00185600 File Offset: 0x00183800
	public static string GetUIPrefab(GameResourcesManager.ResourceType type, int id = 0)
	{
		string namePrefab = string.Empty;
		if (type == GameResourcesManager.ResourceType.BOOSTER)
		{
			ItemData itemById = GameData.Instance.GetItemById(id);
			namePrefab = itemById.PrefabGUIName;
		}
		else
		{
			GameResourcesData resourceFromType = GameData.Instance.GetResourceFromType(type);
			namePrefab = resourceFromType.PrefabUI;
		}
		return ResourcesFolderPathHelper.GetFullPath(namePrefab, ResourcesFolderPathHelper.COLLECTABLES);
	}

	// Token: 0x0600556E RID: 21870 RVA: 0x00185654 File Offset: 0x00183854
	public static string GetGachaPrefab(GameResourcesManager.ResourceType type, int id = 0)
	{
		string namePrefab = string.Empty;
		if (type == GameResourcesManager.ResourceType.BOOSTER)
		{
			ItemData itemById = GameData.Instance.GetItemById(id);
			namePrefab = itemById.PrefabGUIName;
		}
		else
		{
			GameResourcesData resourceFromType = GameData.Instance.GetResourceFromType(type);
			namePrefab = resourceFromType.PrefabGacha;
		}
		return ResourcesFolderPathHelper.GetFullPath(namePrefab, ResourcesFolderPathHelper.COLLECTABLES);
	}

	// Token: 0x0600556F RID: 21871 RVA: 0x001856A8 File Offset: 0x001838A8
	public static string GetBoosterIconResourceByType(PowerUpType itemType)
	{
		string result = string.Empty;
		PowerUpItem powerUpItem = GameData.Instance.ItemManager.FindPowerUpByTypeAndCategory(itemType, PowerUpCategory.PREMIUM);
		if (powerUpItem != null)
		{
			result = powerUpItem.SpriteName;
		}
		return result;
	}

	// Token: 0x06005570 RID: 21872 RVA: 0x001856DC File Offset: 0x001838DC
	public static string GetIconResource(ResourceData resourceData)
	{
		string empty = string.Empty;
		GameResourcesData resourceFromType = GameData.Instance.GetResourceFromType(resourceData.TypeResource);
		return resourceFromType.IconResource;
	}

	// Token: 0x06005571 RID: 21873 RVA: 0x00185708 File Offset: 0x00183908
	public static string GetIconResource(GameResourcesManager.ResourceType type, int id = 0)
	{
		string empty = string.Empty;
		GameResourcesData resourceFromType = GameData.Instance.GetResourceFromType(type);
		return resourceFromType.IconResource;
	}

	// Token: 0x06005572 RID: 21874 RVA: 0x00185730 File Offset: 0x00183930
	public static GameResourcesManager.ResourceType ConversionJsonToResource(string key)
	{
		if ("g".Equals(key))
		{
			return GameResourcesManager.ResourceType.GOLD;
		}
		if ("c".Equals(key))
		{
			return GameResourcesManager.ResourceType.GEMS;
		}
		return GameResourcesManager.ResourceType.GOLD;
	}

	// Token: 0x06005573 RID: 21875 RVA: 0x00185758 File Offset: 0x00183958
	public static string GetResourceByKey(string key)
	{
		return GameResourcesManager.GetIconResource(GameResourcesManager.ConversionJsonToResource(key), 0);
	}

	// Token: 0x040045F4 RID: 17908
	public const string GOLD = "g";

	// Token: 0x040045F5 RID: 17909
	public const string GEMS = "c";

	// Token: 0x040045F6 RID: 17910
	public const string BOOSTER = "booster";

	// Token: 0x040045F7 RID: 17911
	public const string BRICKS = "bricks";

	// Token: 0x040045F8 RID: 17912
	public const string LIVES = "lives";

	// Token: 0x040045F9 RID: 17913
	public const string ENERGY = "energy";

	// Token: 0x040045FA RID: 17914
	public const string DRAGON = "dragon";

	// Token: 0x040045FB RID: 17915
	public const string SKIN = "skin";

	// Token: 0x040045FC RID: 17916
	public const string RED_CRYSTAL = "rc";

	// Token: 0x040045FD RID: 17917
	public const string BLUE_CRYSTAL = "bc";

	// Token: 0x040045FE RID: 17918
	public const string POTION = "potion";

	// Token: 0x040045FF RID: 17919
	public const string KEY = "key";

	// Token: 0x04004600 RID: 17920
	public const string POTION_EXPERIENCE = "xp";

	// Token: 0x04004601 RID: 17921
	public const string MULTIPLE_GOLD = "mg";

	// Token: 0x02000B25 RID: 2853
	public enum ResourceType
	{
		// Token: 0x04004603 RID: 17923
		NONE = -1,
		// Token: 0x04004604 RID: 17924
		GOLD,
		// Token: 0x04004605 RID: 17925
		GEMS,
		// Token: 0x04004606 RID: 17926
		BRICKS,
		// Token: 0x04004607 RID: 17927
		LIVES,
		// Token: 0x04004608 RID: 17928
		POTION,
		// Token: 0x04004609 RID: 17929
		ENERGY,
		// Token: 0x0400460A RID: 17930
		BOOSTER,
		// Token: 0x0400460B RID: 17931
		DRAGON,
		// Token: 0x0400460C RID: 17932
		SKIN,
		// Token: 0x0400460D RID: 17933
		RED_CRYSTAL,
		// Token: 0x0400460E RID: 17934
		BLUE_CRYSTAL,
		// Token: 0x0400460F RID: 17935
		KEY,
		// Token: 0x04004610 RID: 17936
		POTION_EXPERIENCE,
		// Token: 0x04004611 RID: 17937
		CHALLENGE_POINT,
		// Token: 0x04004612 RID: 17938
		MULTIPLE_GOLD
	}
}
