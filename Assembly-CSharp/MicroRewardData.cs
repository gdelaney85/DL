using System;

// Token: 0x02000B49 RID: 2889
public class MicroRewardData
{
	// Token: 0x060056DD RID: 22237 RVA: 0x00188E3C File Offset: 0x0018703C
	public MicroRewardData(int checkpoint, ResourceData reward)
	{
		this.WayPoint = checkpoint;
		this.Reward = reward;
	}

	// Token: 0x17000A74 RID: 2676
	// (get) Token: 0x060056DE RID: 22238 RVA: 0x00188E54 File Offset: 0x00187054
	// (set) Token: 0x060056DF RID: 22239 RVA: 0x00188E5C File Offset: 0x0018705C
	public int WayPoint { get; private set; }

	// Token: 0x17000A75 RID: 2677
	// (get) Token: 0x060056E0 RID: 22240 RVA: 0x00188E68 File Offset: 0x00187068
	// (set) Token: 0x060056E1 RID: 22241 RVA: 0x00188E70 File Offset: 0x00187070
	public ResourceData Reward { get; private set; }

	// Token: 0x060056E2 RID: 22242 RVA: 0x00188E7C File Offset: 0x0018707C
	public void UpdateRewardValue(int goldValue)
	{
		if (this.Reward.TypeResource == GameResourcesManager.ResourceType.GOLD)
		{
			this.Reward.Value = (int)(this.Reward.Multiplier * (float)goldValue);
		}
	}

	// Token: 0x060056E3 RID: 22243 RVA: 0x00188EB4 File Offset: 0x001870B4
	public int GetGoldValue()
	{
		if (this.Reward.TypeResource == GameResourcesManager.ResourceType.GOLD)
		{
			return (int)(this.Reward.Multiplier * (float)GameData.Instance.GetMicroWayPointsGoldRewardsByNode(UserState.Instance.MaxLevelReachedAnyEpisode));
		}
		return this.Reward.Value;
	}

	// Token: 0x060056E4 RID: 22244 RVA: 0x00188F00 File Offset: 0x00187100
	public string GetRewardIcon()
	{
		return GameResourcesManager.GetIconResource(this.Reward);
	}

	// Token: 0x04004750 RID: 18256
	public const int NextWayPointNotExists = -1;

	// Token: 0x04004751 RID: 18257
	public const int DefaultNextWayPointCoins = 0;
}
