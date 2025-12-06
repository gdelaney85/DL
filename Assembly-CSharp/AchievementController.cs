using System;
using System.Collections.Generic;

// Token: 0x020008AC RID: 2220
public class AchievementController
{
	// Token: 0x06003F19 RID: 16153 RVA: 0x0010E4D0 File Offset: 0x0010C6D0
	public AchievementController()
	{
		this._achievement = new AndroidAchievement();
	}

	// Token: 0x17000846 RID: 2118
	// (get) Token: 0x06003F1B RID: 16155 RVA: 0x0010E4E8 File Offset: 0x0010C6E8
	public static AchievementController Instance
	{
		get
		{
			if (AchievementController._instance == null)
			{
				AchievementController._instance = new AchievementController();
			}
			return AchievementController._instance;
		}
	}

	// Token: 0x06003F1C RID: 16156 RVA: 0x0010E504 File Offset: 0x0010C704
	public void CheckSkillsUnlock()
	{
		Dictionary<int, DragonUserState> getDragonsOwned = UserState.Instance.GetDragonsOwned;
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, DragonUserState> keyValuePair in getDragonsOwned)
		{
			DragonData dragonById = GameData.Instance.GetDragonById(keyValuePair.Value.Id);
			if (!list.Contains(dragonById.SpecialSkillId))
			{
				list.Add(dragonById.SpecialSkillId);
			}
		}
		if (list.Count >= (int)GameData.Instance.GetGlobalSettingsByKey("different_skills_achivement", 5f))
		{
			this.DoAchivement(Achievement.UNLOCK_SKILLS);
		}
	}

	// Token: 0x06003F1D RID: 16157 RVA: 0x0010E5D0 File Offset: 0x0010C7D0
	public void CheckFastrack(int number)
	{
		if (number >= (int)GameData.Instance.GetGlobalSettingsByKey("different_fastracks_achivement", 6f))
		{
			this.DoAchivement(Achievement.PASS_FASTRACK);
		}
	}

	// Token: 0x06003F1E RID: 16158 RVA: 0x0010E600 File Offset: 0x0010C800
	public void UnlockNode()
	{
		this.DoAchivement(Achievement.LOCKED_NODE);
	}

	// Token: 0x06003F1F RID: 16159 RVA: 0x0010E60C File Offset: 0x0010C80C
	public void WinMultiplayerRace()
	{
		this.DoAchivement(Achievement.WIN_MULTIPLAYER);
	}

	// Token: 0x06003F20 RID: 16160 RVA: 0x0010E618 File Offset: 0x0010C818
	public void MakeCombo(int number)
	{
		if (number >= (int)GameData.Instance.GetGlobalSettingsByKey("make_combo_achivement", 5f))
		{
			this.DoAchivement(Achievement.MAKE_COMBO);
		}
	}

	// Token: 0x06003F21 RID: 16161 RVA: 0x0010E648 File Offset: 0x0010C848
	public void CheckGetSkin()
	{
		this.DoAchivement(Achievement.GET_SKIN);
	}

	// Token: 0x06003F22 RID: 16162 RVA: 0x0010E654 File Offset: 0x0010C854
	private void UnlockEarthDragon()
	{
		this.DoAchivement(Achievement.UNLOCK_ROCKY);
	}

	// Token: 0x06003F23 RID: 16163 RVA: 0x0010E660 File Offset: 0x0010C860
	private void UnlockPlantDragon()
	{
		this.DoAchivement(Achievement.UNLOCK_FLORA);
	}

	// Token: 0x06003F24 RID: 16164 RVA: 0x0010E66C File Offset: 0x0010C86C
	private void UnlockBlizzardDragon()
	{
		this.DoAchivement(Achievement.UNLOCK_BLIZZY);
	}

	// Token: 0x06003F25 RID: 16165 RVA: 0x0010E678 File Offset: 0x0010C878
	private void UnlockIceCubeDragon()
	{
		this.DoAchivement(Achievement.UNLOCK_ICE_CUBE);
	}

	// Token: 0x06003F26 RID: 16166 RVA: 0x0010E684 File Offset: 0x0010C884
	public void CheckUnlockDragon(int id)
	{
		switch (id)
		{
		case 1:
			this.UnlockEarthDragon();
			break;
		case 3:
			this.UnlockPlantDragon();
			break;
		case 6:
			this.UnlockBlizzardDragon();
			break;
		case 8:
			this.UnlockIceCubeDragon();
			break;
		}
	}

	// Token: 0x06003F27 RID: 16167 RVA: 0x0010E6EC File Offset: 0x0010C8EC
	private void DoAchivement(Achievement type)
	{
		string achivementId = GameData.Instance.GetAchivementId(type);
		if (achivementId != string.Empty)
		{
			this._achievement.DoAchievement(type, achivementId);
		}
	}

	// Token: 0x06003F28 RID: 16168 RVA: 0x0010E724 File Offset: 0x0010C924
	public void CompleteAchievementAdminPanel(Achievement type)
	{
		this.DoAchivement(type);
	}

	// Token: 0x04003162 RID: 12642
	private static AchievementController _instance;

	// Token: 0x04003163 RID: 12643
	private ISendAchievement _achievement;
}
