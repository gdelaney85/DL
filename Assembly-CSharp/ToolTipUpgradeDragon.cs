using System;
using UnityEngine;

// Token: 0x02000D3A RID: 3386
public class ToolTipUpgradeDragon : MonoBehaviour
{
	// Token: 0x0600647E RID: 25726 RVA: 0x001D8998 File Offset: 0x001D6B98
	private void Start()
	{
		this._dragonId = SharedDataDragon.Instance.dragonToUpgrade;
		this._dragonUserState = UserState.Instance.GetDragonOwnedById(this._dragonId);
		this.tooltip.SetActive(false);
		this._text = this.tooltip.transform.GetChild(0).FindChild("TextTooltip").GetComponent<UILabel>();
		this._textMaxStat = this.tooltip.transform.GetChild(0).FindChild("TextTooltipStat").GetComponent<UILabel>();
		this._tooltipSprite = this.tooltip.transform.GetChild(0).FindChild("Tooltip1").GetComponent<UISprite>();
	}

	// Token: 0x0600647F RID: 25727 RVA: 0x001D8A4C File Offset: 0x001D6C4C
	private void RestoreLocalPosition(Transform parent)
	{
		this.tooltip.transform.parent = parent;
		this.tooltip.transform.localPosition = Vector3.zero - Vector3.forward * 200f;
		this.tooltip.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel6"));
	}

	// Token: 0x06006480 RID: 25728 RVA: 0x001D8AB0 File Offset: 0x001D6CB0
	public void OnClickBonus()
	{
		this._tooltipSprite.height = 120;
		this._text.SetKey("TooltipGoldBonus", false);
		string text = "+" + string.Format("{0:##0.0}", this._dragonUserState.GetMaxStatGoldPercentToShow()) + "%";
		this._textMaxStat.SetKey("tid_dragonUpgrade_statGoldMax", false, new string[]
		{
			text
		});
		this.tooltip.SetActive(true);
		this.RestoreLocalPosition(this.containerBonus.transform);
	}

	// Token: 0x06006481 RID: 25729 RVA: 0x001D8B40 File Offset: 0x001D6D40
	public void OnClickAttack()
	{
		this._tooltipSprite.height = 120;
		this._text.SetKey("TooltipAttackBonus", false);
		string text = string.Format("{0:##0}", Mathf.FloorToInt(this._dragonUserState.GetMaxStatAttackNumberValueToShow()));
		this._textMaxStat.SetKey("tid_dragonUpgrade_statAttackMax", false, new string[]
		{
			text
		});
		this.tooltip.SetActive(true);
		this.RestoreLocalPosition(this.containerAttack.transform);
	}

	// Token: 0x06006482 RID: 25730 RVA: 0x001D8BC4 File Offset: 0x001D6DC4
	public void OnClickBooster()
	{
		this._tooltipSprite.height = 120;
		this._text.SetKey("TooltipBoosterBonus", false);
		string text = "+" + string.Format("{0:##0.00}", this._dragonUserState.GetMaxStatBoosterDurationPercentToShow()) + "%";
		this._textMaxStat.SetKey("tid_dragonUpgrade_statBoosterMax", false, new string[]
		{
			text
		});
		this.tooltip.SetActive(true);
		this.RestoreLocalPosition(this.containerBooster.transform);
	}

	// Token: 0x06006483 RID: 25731 RVA: 0x001D8C54 File Offset: 0x001D6E54
	public void OnClickSpeed()
	{
		this._tooltipSprite.height = 120;
		this._text.SetKey("TooltipSpeedBonus", false);
		string text = "+" + string.Format("{0:##0.00}", this._dragonUserState.GetMaxStatSpeedPercentToShow()) + "%";
		this._textMaxStat.SetKey("tid_dragonUpgrade_statSpeedMax", false, new string[]
		{
			text
		});
		this.tooltip.SetActive(true);
		this.RestoreLocalPosition(this.containerSpeed.transform);
	}

	// Token: 0x06006484 RID: 25732 RVA: 0x001D8CE4 File Offset: 0x001D6EE4
	public void OnClickSpecialAttack()
	{
		DragonData dragonById = GameData.Instance.GetDragonById(this._dragonId);
		this._tooltipSprite.height = 86;
		this._text.SetKey(dragonById.SpecialAttackDescription, false);
		this._textMaxStat.SetText(string.Empty, false);
		this.tooltip.SetActive(true);
		this.RestoreLocalPosition(this.containerAttackSpecial.transform);
	}

	// Token: 0x06006485 RID: 25733 RVA: 0x001D8D50 File Offset: 0x001D6F50
	public void OnReleaseTooltip()
	{
		this.tooltip.SetActive(false);
	}

	// Token: 0x0400563B RID: 22075
	public GameObject tooltip;

	// Token: 0x0400563C RID: 22076
	public UIWidget containerBonus;

	// Token: 0x0400563D RID: 22077
	public UIWidget containerAttack;

	// Token: 0x0400563E RID: 22078
	public UIWidget containerBooster;

	// Token: 0x0400563F RID: 22079
	public UIWidget containerSpeed;

	// Token: 0x04005640 RID: 22080
	public UIWidget containerAttackSpecial;

	// Token: 0x04005641 RID: 22081
	private int _dragonId;

	// Token: 0x04005642 RID: 22082
	private UISprite _tooltipSprite;

	// Token: 0x04005643 RID: 22083
	private UILabel _text;

	// Token: 0x04005644 RID: 22084
	private UILabel _textMaxStat;

	// Token: 0x04005645 RID: 22085
	private DragonUserState _dragonUserState;
}
