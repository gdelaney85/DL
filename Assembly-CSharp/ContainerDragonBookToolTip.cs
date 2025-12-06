using System;
using UnityEngine;

// Token: 0x02000CDC RID: 3292
public class ContainerDragonBookToolTip : MonoBehaviour
{
	// Token: 0x06006118 RID: 24856 RVA: 0x001C3568 File Offset: 0x001C1768
	private void OnEnable()
	{
		this._dragonData = GameData.Instance.GetDragonById(this.dragonId);
		this.ShowSkill();
		this.ShowSpecialAttack();
		this.lifeLabel.SetText(((int)this._dragonData.GetBaseLevelStat(STATS_DRAGON.HEALTH, this._dragonData.StartLevel)).ToString(), false);
		this.attackDMGLabel.SetText(((int)this._dragonData.GetBaseLevelStat(STATS_DRAGON.ATTACK_DMG, this._dragonData.StartLevel)).ToString(), false);
		this.StartLevelInfo.SetKey("tid_dragon_shop_start_with", false, new string[]
		{
			this._dragonData.StartLevel.ToString()
		});
	}

	// Token: 0x06006119 RID: 24857 RVA: 0x001C361C File Offset: 0x001C181C
	private void ShowSkill()
	{
		this.skillIcon.mainTexture = (Resources.Load("SpecialSkills/" + GameData.Instance.GetSpecialSkillByDragonId(this._dragonData.Id).IconName) as Texture);
		this.skillDescription.SetKey("tid_dragon_skill_name_" + GameData.Instance.GetSpecialSkillByDragonId(this._dragonData.Id).Name, false);
	}

	// Token: 0x0600611A RID: 24858 RVA: 0x001C3694 File Offset: 0x001C1894
	private void ShowSpecialAttack()
	{
		if (this._dragonData != null)
		{
			this.specialAttackIcon.spriteName = this._dragonData.SpecialAttackIcon;
			this.specialAttackDescription.SetKey(this._dragonData.SpecialAttackName, false);
		}
		else
		{
			this.specialAttackIcon.spriteName = string.Empty;
			this.specialAttackDescription.Clear();
		}
	}

	// Token: 0x040052BF RID: 21183
	public UITexture skillIcon;

	// Token: 0x040052C0 RID: 21184
	public UILabel skillDescription;

	// Token: 0x040052C1 RID: 21185
	public UISprite specialAttackIcon;

	// Token: 0x040052C2 RID: 21186
	public UILabel specialAttackDescription;

	// Token: 0x040052C3 RID: 21187
	public UILabel lifeLabel;

	// Token: 0x040052C4 RID: 21188
	public UILabel attackDMGLabel;

	// Token: 0x040052C5 RID: 21189
	public GameObject AttackSpriteGO;

	// Token: 0x040052C6 RID: 21190
	public GameObject skillSpriteGO;

	// Token: 0x040052C7 RID: 21191
	public UILabel StartLevelInfo;

	// Token: 0x040052C8 RID: 21192
	[HideInInspector]
	public int dragonId;

	// Token: 0x040052C9 RID: 21193
	private DragonData _dragonData;
}
