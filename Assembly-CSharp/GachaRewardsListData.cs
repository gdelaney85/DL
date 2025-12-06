using System;
using System.Collections.Generic;

// Token: 0x02000B16 RID: 2838
public class GachaRewardsListData
{
	// Token: 0x0600540E RID: 21518 RVA: 0x0018097C File Offset: 0x0017EB7C
	public GachaRewardsListData(List<GachaRewardListData> freeGacha)
	{
		this._gachaFreeRewardsList = freeGacha;
	}

	// Token: 0x0600540F RID: 21519 RVA: 0x00180998 File Offset: 0x0017EB98
	public List<GachaRewardListData> GetFreeGachaRewards()
	{
		return this._gachaFreeRewardsList;
	}

	// Token: 0x0400446E RID: 17518
	private List<GachaRewardListData> _gachaFreeRewardsList = new List<GachaRewardListData>();
}
