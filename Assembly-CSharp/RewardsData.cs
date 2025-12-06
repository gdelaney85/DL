using System;

// Token: 0x02000AC6 RID: 2758
public class RewardsData
{
	// Token: 0x170008FD RID: 2301
	// (get) Token: 0x06005183 RID: 20867 RVA: 0x00177988 File Offset: 0x00175B88
	public int TotalCoinsEarned
	{
		get
		{
			int itemsCollected = EndLevelInfo.Instance.GameMode.GetItemsCollected();
			int num = this.CoinsCollectedInLevel - itemsCollected;
			return num + (int)((float)num * this.CoinsGainedByDragonSkin);
		}
	}

	// Token: 0x170008FE RID: 2302
	// (get) Token: 0x06005184 RID: 20868 RVA: 0x001779BC File Offset: 0x00175BBC
	public int PartialCoinsEarned
	{
		get
		{
			int itemsCollected = EndLevelInfo.Instance.GameMode.GetItemsCollected();
			return this.CoinsCollectedInLevel - itemsCollected;
		}
	}

	// Token: 0x170008FF RID: 2303
	// (get) Token: 0x06005185 RID: 20869 RVA: 0x001779E4 File Offset: 0x00175BE4
	public float CoinsGainedByDragonSkin
	{
		get
		{
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID);
			SkinsDragon dragonSkinByDragonIdAndSkinId = GameData.Instance.GetDragonSkinByDragonIdAndSkinId(UserState.Instance.CurrentDragonID, dragonOwnedById.SelectedSkin);
			return (dragonSkinByDragonIdAndSkinId.BonusType != DragonBonusEffects.GOLD) ? 0f : dragonSkinByDragonIdAndSkinId.Bonus;
		}
	}

	// Token: 0x17000900 RID: 2304
	// (get) Token: 0x06005186 RID: 20870 RVA: 0x00177A40 File Offset: 0x00175C40
	public int GemsCollected
	{
		get
		{
			int result = 0;
			if (EndLevelInfo.Instance.collectedItemsGenericCatched.ContainsKey(GameResourcesManager.ResourceType.GEMS))
			{
				result = EndLevelInfo.Instance.collectedItemsGenericCatched[GameResourcesManager.ResourceType.GEMS].Count;
			}
			return result;
		}
	}

	// Token: 0x0400420B RID: 16907
	public float LevelCompletionTime;

	// Token: 0x0400420C RID: 16908
	public int PlayerCoins;

	// Token: 0x0400420D RID: 16909
	public int CoinsCollectedInLevel;
}
