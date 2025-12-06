using System;
using System.Collections.Generic;

// Token: 0x02000B07 RID: 2823
public class DragonBoostCost
{
	// Token: 0x06005394 RID: 21396 RVA: 0x0017FBA4 File Offset: 0x0017DDA4
	public DragonBoostCost(List<BoosterCostInfo> upgradeList)
	{
		this._boostList = upgradeList;
	}

	// Token: 0x17000966 RID: 2406
	// (get) Token: 0x06005395 RID: 21397 RVA: 0x0017FBB4 File Offset: 0x0017DDB4
	public List<BoosterCostInfo> BoostList
	{
		get
		{
			return this._boostList;
		}
	}

	// Token: 0x06005396 RID: 21398 RVA: 0x0017FBBC File Offset: 0x0017DDBC
	public BoosterCostInfo GetBoostInfo(int level)
	{
		if (level < 0)
		{
			return new BoosterCostInfo(0, 0f, new ResourceData(GameResourcesManager.ResourceType.GEMS, 0, 0, 0));
		}
		if (level >= this._boostList.Count)
		{
			return null;
		}
		return this._boostList[level];
	}

	// Token: 0x06005397 RID: 21399 RVA: 0x0017FBFC File Offset: 0x0017DDFC
	public bool IsAtMax(int levelBoost)
	{
		return this._boostList[this._boostList.Count - 1].Level == levelBoost;
	}

	// Token: 0x040043F9 RID: 17401
	private List<BoosterCostInfo> _boostList;
}
