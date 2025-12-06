using System;
using System.Collections.Generic;

// Token: 0x02000B22 RID: 2850
public class GamePlayExperienceController
{
	// Token: 0x0600554A RID: 21834 RVA: 0x001850B0 File Offset: 0x001832B0
	public void AddXP(int dragonID, GAMEPLAY_ITEM item)
	{
		if (!this._dragonXp.ContainsKey(dragonID))
		{
			this._dragonXp.Add(dragonID, 0);
		}
		this._dragonXp[dragonID] = this._dragonXp[dragonID] + GameData.Instance.GamePlayExperienceData.DicItems[item];
		if (!this._objectXp.ContainsKey(item))
		{
			this._objectXp.Add(item, 0);
		}
		this._objectXp[item] = this._objectXp[item] + GameData.Instance.GamePlayExperienceData.DicItems[item];
	}

	// Token: 0x0600554B RID: 21835 RVA: 0x00185158 File Offset: 0x00183358
	public int GetDragonXp(int dragonID)
	{
		if (this._dragonXp.ContainsKey(dragonID))
		{
			return this._dragonXp[dragonID];
		}
		return 0;
	}

	// Token: 0x0600554C RID: 21836 RVA: 0x0018517C File Offset: 0x0018337C
	public int GetObjectExp(GAMEPLAY_ITEM item)
	{
		if (this._objectXp.ContainsKey(item))
		{
			return this._objectXp[item];
		}
		return 0;
	}

	// Token: 0x0600554D RID: 21837 RVA: 0x001851A0 File Offset: 0x001833A0
	public int GetAllExp()
	{
		int num = 0;
		for (int i = 0; i < 14; i++)
		{
			if (this._objectXp.ContainsKey((GAMEPLAY_ITEM)i))
			{
				num += this._objectXp[(GAMEPLAY_ITEM)i];
			}
		}
		return num;
	}

	// Token: 0x0600554E RID: 21838 RVA: 0x001851E4 File Offset: 0x001833E4
	public bool ApplyXpToDragons(int dragonID)
	{
		if (!this._dragonXp.ContainsKey(dragonID))
		{
			this._dragonXp.Add(dragonID, 0);
		}
		return UserState.Instance.AddExperienceToDragon(dragonID, false, true, this._dragonXp[dragonID], "Stage", EventTrackerHelper.GetStageSessionUID(), 1);
	}

	// Token: 0x040045E9 RID: 17897
	private Dictionary<int, int> _dragonXp = new Dictionary<int, int>();

	// Token: 0x040045EA RID: 17898
	private Dictionary<GAMEPLAY_ITEM, int> _objectXp = new Dictionary<GAMEPLAY_ITEM, int>();
}
