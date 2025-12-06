using System;
using UnityEngine;

// Token: 0x02000A66 RID: 2662
public class ExperienceCellController : MonoBehaviour
{
	// Token: 0x06004E59 RID: 20057 RVA: 0x00161650 File Offset: 0x0015F850
	private int GetExperience()
	{
		if (this.cellType == TYPE_EXP_CELL.COIN)
		{
			return EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.COIN);
		}
		if (this.cellType == TYPE_EXP_CELL.CRYSTALS)
		{
			return EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.BLUE_CRYSTAL) + EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.RED_CRYSTAL) + EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.LIVE) + EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.KEY) + EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.POTION) + EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.GEM);
		}
		if (this.cellType == TYPE_EXP_CELL.ENEMIES)
		{
			return EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.ENEMY_TIER_1) + EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.ENEMY_TIER_2) + EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.BIG_DADDY);
		}
		if (this.cellType == TYPE_EXP_CELL.BOX)
		{
			return EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.BOX);
		}
		if (this.cellType == TYPE_EXP_CELL.BOOSTER)
		{
			return EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.BOOSTER_USE) + EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.BOOSTER_COLLECT);
		}
		if (this.cellType == TYPE_EXP_CELL.BOSS)
		{
			return EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.BOSS);
		}
		if (this.cellType == TYPE_EXP_CELL.TOTAL)
		{
			return EndLevelInfo.Instance.GamePlayeExperienceController.GetAllExp();
		}
		return 0;
	}

	// Token: 0x06004E5A RID: 20058 RVA: 0x001617B4 File Offset: 0x0015F9B4
	public void Start()
	{
		int experience = this.GetExperience();
		this.label.SetText(PrototypeHelper.FormatValueWithPoints(experience), false);
	}

	// Token: 0x04003DC5 RID: 15813
	public TYPE_EXP_CELL cellType;

	// Token: 0x04003DC6 RID: 15814
	public UILabel label;
}
