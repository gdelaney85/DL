using System;

// Token: 0x02000B0C RID: 2828
public class StatDragon
{
	// Token: 0x060053A1 RID: 21409 RVA: 0x0017FCDC File Offset: 0x0017DEDC
	public StatDragon(DragonBonusEffects typeStat) : this(typeStat, 0f, 0f, 0f)
	{
	}

	// Token: 0x060053A2 RID: 21410 RVA: 0x0017FCF4 File Offset: 0x0017DEF4
	public StatDragon(DragonBonusEffects typeStat, float baseStat, float bonusStat, float everyStat)
	{
		this._mpFactor = 1f;
		base..ctor();
		this._type = typeStat;
		this._base = baseStat;
		this._bonus = bonusStat;
		this._every = everyStat;
	}

	// Token: 0x060053A3 RID: 21411 RVA: 0x0017FD30 File Offset: 0x0017DF30
	public StatDragon(DragonBonusEffects typeStat, float baseStat, float bonusStat, float everyStat, float mpFactor)
	{
		this._mpFactor = 1f;
		base..ctor();
		this._type = typeStat;
		this._base = baseStat;
		this._bonus = bonusStat;
		this._every = everyStat;
		this._mpFactor = mpFactor;
	}

	// Token: 0x1700096B RID: 2411
	// (get) Token: 0x060053A4 RID: 21412 RVA: 0x0017FD74 File Offset: 0x0017DF74
	public DragonBonusEffects StatType
	{
		get
		{
			return this._type;
		}
	}

	// Token: 0x1700096C RID: 2412
	// (get) Token: 0x060053A5 RID: 21413 RVA: 0x0017FD7C File Offset: 0x0017DF7C
	public float BaseBonus
	{
		get
		{
			return this._base;
		}
	}

	// Token: 0x1700096D RID: 2413
	// (get) Token: 0x060053A6 RID: 21414 RVA: 0x0017FD84 File Offset: 0x0017DF84
	public float BonusToApply
	{
		get
		{
			return this._bonus;
		}
	}

	// Token: 0x1700096E RID: 2414
	// (get) Token: 0x060053A7 RID: 21415 RVA: 0x0017FD8C File Offset: 0x0017DF8C
	public float EveryLevels
	{
		get
		{
			return this._every;
		}
	}

	// Token: 0x1700096F RID: 2415
	// (get) Token: 0x060053A8 RID: 21416 RVA: 0x0017FD94 File Offset: 0x0017DF94
	public float MPFactor
	{
		get
		{
			return this._mpFactor;
		}
	}

	// Token: 0x04004404 RID: 17412
	private DragonBonusEffects _type;

	// Token: 0x04004405 RID: 17413
	private float _base;

	// Token: 0x04004406 RID: 17414
	private float _bonus;

	// Token: 0x04004407 RID: 17415
	private float _every;

	// Token: 0x04004408 RID: 17416
	private float _mpFactor;
}
