using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000AE2 RID: 2786
public class UpgradeDragonProgressBar : MonoBehaviour
{
	// Token: 0x0600526D RID: 21101 RVA: 0x0017BF04 File Offset: 0x0017A104
	public void SetValues(int dragonLevel, bool paintBar = true, bool paintLevelBar = true)
	{
		if (this._useBase)
		{
			this._iterations = (int)(this._bonusToApply * (float)((int)((float)dragonLevel / this._incrementEveryLevel)) / this._barAmount);
			this._amountToFill = (this._baseBonus + this._bonusToApply * (float)((int)((float)dragonLevel / this._incrementEveryLevel))) % this._barAmount / this._barAmount;
		}
		else
		{
			this._iterations = (int)(this._bonusToApply * (float)dragonLevel / this._barAmount);
			this._amountToFill = Mathf.Round(this._bonusToApply * (float)dragonLevel * 100f) / 100f % this._barAmount / this._barAmount;
		}
		if (paintBar)
		{
			this.ForeGroundBase.width = this.returnFillAmount(this._amountToFill);
		}
		if (paintLevelBar)
		{
			this.ForeGroundLevelUp.width = this.returnFillAmount(this._amountToFill);
		}
	}

	// Token: 0x0600526E RID: 21102 RVA: 0x0017BFF0 File Offset: 0x0017A1F0
	public void InitProgressBar(float barAmount, float baseBonus, float bonusToApply, int dragonLevel, float _incrementEvery, bool usePercent, bool useBase)
	{
		this._barwidth = this.ForeGroundBase.width;
		this._valuePercent = ((!usePercent) ? 1f : 100f);
		this._bonusToApply = bonusToApply * this._valuePercent;
		this._barAmount = barAmount;
		this._baseBonus = baseBonus;
		this._incrementEveryLevel = _incrementEvery;
		this._useBase = useBase;
		this.SetValues(dragonLevel, true, true);
	}

	// Token: 0x0600526F RID: 21103 RVA: 0x0017C060 File Offset: 0x0017A260
	private int returnFillAmount(float value)
	{
		return (int)Mathf.Clamp(value * (float)this._barwidth, 0f, (float)this._barwidth);
	}

	// Token: 0x06005270 RID: 21104 RVA: 0x0017C080 File Offset: 0x0017A280
	public void IncrementLevelValue(int actualLevel)
	{
		int num;
		if (this._useBase)
		{
			num = (int)(this._bonusToApply * (float)((int)((float)actualLevel / this._incrementEveryLevel)) / this._barAmount);
		}
		else
		{
			num = (int)(this._bonusToApply * (float)actualLevel / this._barAmount);
		}
		if (this._iterations - num == 0)
		{
			this.SetValues(actualLevel, false, true);
		}
		else
		{
			this.ForeGroundLevelUp.width = this._barwidth;
			this.CleanBar = true;
		}
	}

	// Token: 0x06005271 RID: 21105 RVA: 0x0017C100 File Offset: 0x0017A300
	public IEnumerator UpgradeLevelProgressBar(int actualLevel)
	{
		float t = 0f;
		int initialFill = this.ForeGroundBase.width;
		int finalFill = this.ForeGroundLevelUp.width;
		while (t < this._timeToUpdateStatsProgress)
		{
			int fill = (int)Mathf.Lerp((float)initialFill, (float)finalFill, t / this._timeToUpdateStatsProgress);
			this.ForeGroundBase.width = fill;
			t += Time.deltaTime;
			yield return null;
		}
		this.ForeGroundBase.width = finalFill;
		if (this.CleanBar)
		{
			this.SetValues(actualLevel, true, true);
			this.CleanBar = false;
		}
		yield break;
	}

	// Token: 0x040042F0 RID: 17136
	public UISprite ForeGroundBase;

	// Token: 0x040042F1 RID: 17137
	public UISprite ForeGroundLevelUp;

	// Token: 0x040042F2 RID: 17138
	private float _incrementEveryLevel = 1f;

	// Token: 0x040042F3 RID: 17139
	private float _baseBonus = 1f;

	// Token: 0x040042F4 RID: 17140
	private float _barAmount;

	// Token: 0x040042F5 RID: 17141
	private float _bonusToApply;

	// Token: 0x040042F6 RID: 17142
	private float _valuePercent;

	// Token: 0x040042F7 RID: 17143
	private float _amountToFill;

	// Token: 0x040042F8 RID: 17144
	private bool _useBase;

	// Token: 0x040042F9 RID: 17145
	private int _iterations;

	// Token: 0x040042FA RID: 17146
	private FullScreenDragonUpgrade _parentScreen;

	// Token: 0x040042FB RID: 17147
	private int _barwidth;

	// Token: 0x040042FC RID: 17148
	[HideInInspector]
	public int LevelToShowStats;

	// Token: 0x040042FD RID: 17149
	[HideInInspector]
	public bool CleanBar;

	// Token: 0x040042FE RID: 17150
	private float _timeToUpdateStatsProgress = 0.2f;
}
