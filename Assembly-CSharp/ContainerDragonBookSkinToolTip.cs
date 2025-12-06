using System;
using UnityEngine;

// Token: 0x02000CDB RID: 3291
public class ContainerDragonBookSkinToolTip : MonoBehaviour
{
	// Token: 0x06006116 RID: 24854 RVA: 0x001C34EC File Offset: 0x001C16EC
	private void OnEnable()
	{
		SkinsDragon dragonSkinByDragonIdAndSkinId = GameData.Instance.GetDragonSkinByDragonIdAndSkinId(this.dragonId, this.skinId);
		if (dragonSkinByDragonIdAndSkinId.BonusType == DragonBonusEffects.GOLD)
		{
			this.SkinDescription.SetKey("tid_tooltip_goldBonus", false);
		}
		this.goldStatDescription.SetText("+" + string.Format("{0:###}", dragonSkinByDragonIdAndSkinId.GetSkinBonus()) + "%", false);
	}

	// Token: 0x040052BB RID: 21179
	public UILabel SkinDescription;

	// Token: 0x040052BC RID: 21180
	public UILabel goldStatDescription;

	// Token: 0x040052BD RID: 21181
	[HideInInspector]
	public int dragonId;

	// Token: 0x040052BE RID: 21182
	[HideInInspector]
	public int skinId;
}
