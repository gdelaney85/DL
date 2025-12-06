using System;
using System.Collections.Generic;

// Token: 0x02000B05 RID: 2821
public class DragonLevelExperience
{
	// Token: 0x06005386 RID: 21382 RVA: 0x0017F95C File Offset: 0x0017DB5C
	public DragonLevelExperience(List<int> expList)
	{
		this._experienceList = expList;
	}

	// Token: 0x06005387 RID: 21383 RVA: 0x0017F96C File Offset: 0x0017DB6C
	public int GetExpNeededForLevel(int level)
	{
		return this._experienceList[level - 1];
	}

	// Token: 0x06005388 RID: 21384 RVA: 0x0017F97C File Offset: 0x0017DB7C
	public int GetExpForMaxLevel(int level)
	{
		int num = 0;
		for (int i = 0; i < this._experienceList.Count; i++)
		{
			num += this._experienceList[i];
			if (i >= level)
			{
				break;
			}
		}
		return num;
	}

	// Token: 0x06005389 RID: 21385 RVA: 0x0017F9C4 File Offset: 0x0017DBC4
	public int GetExpNeededForLevel(DragonUserState dragon, int level)
	{
		int num = this.GetDragonLevel(dragon.Id, dragon.Experience) - 1;
		int num2 = level - 1;
		int num3 = 0;
		for (int i = num; i < this._experienceList.Count; i++)
		{
			if (i >= num2)
			{
				break;
			}
			num3 += this._experienceList[i];
		}
		return num3;
	}

	// Token: 0x0600538A RID: 21386 RVA: 0x0017FA24 File Offset: 0x0017DC24
	public int GetDragonLevel(int dragonID, int exp)
	{
		int result = GameData.Instance.GetDragonById(dragonID).MaxLevel;
		int num = 0;
		for (int i = 0; i < this._experienceList.Count; i++)
		{
			num += this._experienceList[i];
			if (exp < num)
			{
				result = i + 1;
				break;
			}
		}
		return result;
	}

	// Token: 0x0600538B RID: 21387 RVA: 0x0017FA80 File Offset: 0x0017DC80
	public int GetRemainingExpForNextLevel(int dragonID)
	{
		int experience = UserState.Instance.GetDragonOwnedById(dragonID).Experience;
		int num = 0;
		for (int i = 0; i < this._experienceList.Count; i++)
		{
			num += this._experienceList[i];
			if (experience < num)
			{
				break;
			}
		}
		return num - experience;
	}

	// Token: 0x0600538C RID: 21388 RVA: 0x0017FADC File Offset: 0x0017DCDC
	public int GetActualLevelExperience(int dragonID)
	{
		int num = UserState.Instance.GetDragonOwnedById(dragonID).Experience;
		for (int i = 0; i < this._experienceList.Count; i++)
		{
			if (num - this._experienceList[i] < 0)
			{
				break;
			}
			num -= this._experienceList[i];
		}
		return num;
	}

	// Token: 0x040043F5 RID: 17397
	private List<int> _experienceList;
}
