using System;
using UnityEngine;

// Token: 0x02000C25 RID: 3109
public class ContainerSkinDragonController : MonoBehaviour
{
	// Token: 0x1400009E RID: 158
	// (add) Token: 0x06005CF9 RID: 23801 RVA: 0x001A8FE0 File Offset: 0x001A71E0
	// (remove) Token: 0x06005CFA RID: 23802 RVA: 0x001A8FFC File Offset: 0x001A71FC
	public event EventHandler<OnSelectDragon> OnSelectDragon;

	// Token: 0x06005CFB RID: 23803 RVA: 0x001A9018 File Offset: 0x001A7218
	public void setInfo(DragonUserState dragon)
	{
		this.dragonID = dragon.Id;
		int dragonId = 0;
		int skinId = 0;
		if (!OverrideDragonHelper.NeedOverrideDragon(UserState.Instance.CurrentLevel, ref dragonId))
		{
			dragonId = dragon.Id;
			skinId = dragon.SelectedSkin;
		}
		this.dragonBookSkin.SetSkinDragon(GameData.Instance.GetDragonSkinByDragonIdAndSkinId(dragonId, skinId));
		if (this.labelLevel != null)
		{
			this.labelLevel.SetText(dragon.Level.ToString(), false);
		}
	}

	// Token: 0x06005CFC RID: 23804 RVA: 0x001A909C File Offset: 0x001A729C
	public void setInfo(int dragonId)
	{
		this.dragonID = dragonId;
		bool flag = UserState.Instance.OwnsDragon(GameData.Instance.GetDragonById(dragonId));
		int skinId = 0;
		float num;
		if (flag)
		{
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(dragonId);
			num = dragonOwnedById.MaxHealth();
			skinId = dragonOwnedById.SelectedSkin;
		}
		else
		{
			DragonData dragonById = GameData.Instance.GetDragonById(dragonId);
			num = dragonById.GetBaseLevelStat(STATS_DRAGON.HEALTH, dragonById.StartLevel);
		}
		this.dragonBookSkin.SetSkinDragon(GameData.Instance.GetDragonSkinByDragonIdAndSkinId(dragonId, skinId));
		if (this.labelLife != null)
		{
			this.labelLife.SetText(num.ToString(), false);
		}
	}

	// Token: 0x06005CFD RID: 23805 RVA: 0x001A914C File Offset: 0x001A734C
	public void SelectDragon(bool select)
	{
		this.spriteSelected.gameObject.SetActive(select);
	}

	// Token: 0x06005CFE RID: 23806 RVA: 0x001A9160 File Offset: 0x001A7360
	public void OnPressButton()
	{
		this.OnSelectDragon(this, new OnSelectDragon(this.dragonID));
	}

	// Token: 0x04004DC3 RID: 19907
	public ContainerDragonBookSkin dragonBookSkin;

	// Token: 0x04004DC4 RID: 19908
	public UILabel labelLevel;

	// Token: 0x04004DC5 RID: 19909
	public UILabel labelLife;

	// Token: 0x04004DC6 RID: 19910
	public UISprite spriteSelected;

	// Token: 0x04004DC7 RID: 19911
	public int dragonID;
}
