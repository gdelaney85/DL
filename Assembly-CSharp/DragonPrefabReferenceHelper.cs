using System;
using UnityEngine;

// Token: 0x02000D52 RID: 3410
public static class DragonPrefabReferenceHelper
{
	// Token: 0x0600653C RID: 25916 RVA: 0x001DB5E4 File Offset: 0x001D97E4
	public static void SetupDragonAndSkin(ref int dragonId, ref int skinId)
	{
		DragonData dragonById = GameData.Instance.GetDragonById(dragonId);
		if (dragonById != null)
		{
			if (!AssetBundleManager.Instance.IsAssetReady(dragonById.Bundle))
			{
				DragonPrefabReferenceHelper.SetupDefaultDragon(ref dragonId, ref skinId);
			}
		}
		else
		{
			DragonPrefabReferenceHelper.SetupDefaultDragon(ref dragonId, ref skinId);
		}
	}

	// Token: 0x0600653D RID: 25917 RVA: 0x001DB630 File Offset: 0x001D9830
	public static void SetupDefaultDragon(ref int dragonId, ref int skinId)
	{
		dragonId = 0;
		skinId = 1;
	}

	// Token: 0x0600653E RID: 25918 RVA: 0x001DB638 File Offset: 0x001D9838
	public static void PrepareDefaultDragon(GameObject dragonPrefab)
	{
		if (dragonPrefab == null)
		{
			return;
		}
		DragonPrefabReferenceHelper.PrepareScale(dragonPrefab);
		DragonPrefabReferenceHelper.AddSpriteSheetAnimation(dragonPrefab, "ctr_fire_sml_hig_fire_animated_wings");
		DragonPrefabReferenceHelper.AddSpriteSheetAnimation(dragonPrefab, "ctr_fire_sml_hig_fire_animated_tail");
	}

	// Token: 0x0600653F RID: 25919 RVA: 0x001DB664 File Offset: 0x001D9864
	public static void PrepareScale(GameObject dragonPrefab)
	{
		if (dragonPrefab.transform.parent != null)
		{
			dragonPrefab.transform.parent.localScale = Vector3.one;
		}
	}

	// Token: 0x06006540 RID: 25920 RVA: 0x001DB69C File Offset: 0x001D989C
	public static void AddSpriteSheetAnimation(GameObject dragonPrefab, string childName)
	{
		Transform transform = dragonPrefab.transform.Find(childName);
		if (transform != null)
		{
			transform.gameObject.AddComponent<SpriteSheetAnimation>();
		}
	}
}
