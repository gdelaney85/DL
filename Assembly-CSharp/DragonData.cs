using System;
using System.Collections.Generic;

// Token: 0x02000B0D RID: 2829
public class DragonData
{
	// Token: 0x060053A9 RID: 21417 RVA: 0x0017FD9C File Offset: 0x0017DF9C
	public DragonData(int id, string name, string campaignId, bool available, int shopOrder, string bundle, string prefabName, string prefabMultiplayerName, string prefabGUIName, string imageName, float specialAttackDuration, float specialAttackCooldown, List<int> elements, CostDragon costD, int maxLevel, int startLevel, int skill, string skillMultiplayer, int skinSelected, StatDragon statGold, StatDragon statAttackNumber, StatDragon statBoosterDuration, StatDragon statSpeed, bool comingSoon, string specialAttackName, string specialAttackIcon, string specialAttackDescription, float scale2D, int specialSkillId, PassiveStats baseStats, PassiveStats byLevelStats, PassiveStats byUpgradeStats, int tier, bool isPremium)
	{
		this._id = id;
		this._name = name;
		this._campaignId = campaignId;
		this._shopOrder = shopOrder;
		this._available = available;
		this._bundle = bundle;
		this._prefabName = prefabName;
		this._prefabMultiplayerName = prefabMultiplayerName;
		this._prefabGUIName = prefabGUIName;
		this._imageName = imageName;
		this._specialAttackDuration = specialAttackDuration;
		this._specialAttackCooldown = specialAttackCooldown;
		this._cost = costD;
		this._maxLevel = maxLevel;
		this._startLevel = startLevel;
		if (this._startLevel > this._maxLevel)
		{
			this._startLevel = this._maxLevel;
		}
		this._skill = skill;
		this._skillMultiplayer = skillMultiplayer;
		this._statGold = statGold;
		this._statAttackNumber = statAttackNumber;
		this._statBoosterDuration = statBoosterDuration;
		this._statSpeed = statSpeed;
		this._comingSoon = comingSoon;
		this._skinSelected = skinSelected;
		this._specialAttackName = specialAttackName;
		this._specialAttackIcon = specialAttackIcon;
		this._specialAttackDescription = specialAttackDescription;
		this._scale2D = scale2D;
		this._specialSkillId = specialSkillId;
		this._baseStats = baseStats;
		this._levelStats = byLevelStats;
		this._upgradeStats = byUpgradeStats;
		this._tier = (DragonTier)tier;
		this._isPremium = isPremium;
	}

	// Token: 0x17000970 RID: 2416
	// (get) Token: 0x060053AA RID: 21418 RVA: 0x0017FED4 File Offset: 0x0017E0D4
	public int Id
	{
		get
		{
			return this._id;
		}
	}

	// Token: 0x17000971 RID: 2417
	// (get) Token: 0x060053AB RID: 21419 RVA: 0x0017FEDC File Offset: 0x0017E0DC
	public string Name
	{
		get
		{
			return this._name;
		}
	}

	// Token: 0x17000972 RID: 2418
	// (get) Token: 0x060053AC RID: 21420 RVA: 0x0017FEE4 File Offset: 0x0017E0E4
	public string CampaignId
	{
		get
		{
			return this._campaignId;
		}
	}

	// Token: 0x17000973 RID: 2419
	// (get) Token: 0x060053AD RID: 21421 RVA: 0x0017FEEC File Offset: 0x0017E0EC
	public bool Available
	{
		get
		{
			return this._available;
		}
	}

	// Token: 0x17000974 RID: 2420
	// (get) Token: 0x060053AE RID: 21422 RVA: 0x0017FEF4 File Offset: 0x0017E0F4
	public int ShopOrder
	{
		get
		{
			return this._shopOrder;
		}
	}

	// Token: 0x17000975 RID: 2421
	// (get) Token: 0x060053AF RID: 21423 RVA: 0x0017FEFC File Offset: 0x0017E0FC
	public string Bundle
	{
		get
		{
			return this._bundle;
		}
	}

	// Token: 0x17000976 RID: 2422
	// (get) Token: 0x060053B0 RID: 21424 RVA: 0x0017FF04 File Offset: 0x0017E104
	public string PrefabName
	{
		get
		{
			return this._prefabName;
		}
	}

	// Token: 0x17000977 RID: 2423
	// (get) Token: 0x060053B1 RID: 21425 RVA: 0x0017FF0C File Offset: 0x0017E10C
	public string PrefabMultiplayerName
	{
		get
		{
			return this._prefabMultiplayerName;
		}
	}

	// Token: 0x17000978 RID: 2424
	// (get) Token: 0x060053B2 RID: 21426 RVA: 0x0017FF14 File Offset: 0x0017E114
	public string PrefabGUIName
	{
		get
		{
			return this._prefabGUIName;
		}
	}

	// Token: 0x17000979 RID: 2425
	// (get) Token: 0x060053B3 RID: 21427 RVA: 0x0017FF1C File Offset: 0x0017E11C
	public string ImageName
	{
		get
		{
			return this._imageName;
		}
	}

	// Token: 0x1700097A RID: 2426
	// (get) Token: 0x060053B4 RID: 21428 RVA: 0x0017FF24 File Offset: 0x0017E124
	public float SpecialAttackDuration
	{
		get
		{
			return this._specialAttackDuration;
		}
	}

	// Token: 0x1700097B RID: 2427
	// (get) Token: 0x060053B5 RID: 21429 RVA: 0x0017FF2C File Offset: 0x0017E12C
	public float SpecialAttackCooldown
	{
		get
		{
			return this._specialAttackCooldown;
		}
	}

	// Token: 0x1700097C RID: 2428
	// (get) Token: 0x060053B6 RID: 21430 RVA: 0x0017FF34 File Offset: 0x0017E134
	public CostDragon Cost
	{
		get
		{
			return this._cost;
		}
	}

	// Token: 0x1700097D RID: 2429
	// (get) Token: 0x060053B7 RID: 21431 RVA: 0x0017FF3C File Offset: 0x0017E13C
	public int MaxLevel
	{
		get
		{
			return this._maxLevel;
		}
	}

	// Token: 0x1700097E RID: 2430
	// (get) Token: 0x060053B8 RID: 21432 RVA: 0x0017FF44 File Offset: 0x0017E144
	public int StartLevel
	{
		get
		{
			return this._startLevel;
		}
	}

	// Token: 0x1700097F RID: 2431
	// (get) Token: 0x060053B9 RID: 21433 RVA: 0x0017FF4C File Offset: 0x0017E14C
	public int Skill
	{
		get
		{
			return this._skill;
		}
	}

	// Token: 0x17000980 RID: 2432
	// (get) Token: 0x060053BA RID: 21434 RVA: 0x0017FF54 File Offset: 0x0017E154
	public int SkinSelected
	{
		get
		{
			return this._skinSelected;
		}
	}

	// Token: 0x17000981 RID: 2433
	// (get) Token: 0x060053BB RID: 21435 RVA: 0x0017FF5C File Offset: 0x0017E15C
	public PassiveStats BaseStats
	{
		get
		{
			return this._baseStats;
		}
	}

	// Token: 0x17000982 RID: 2434
	// (get) Token: 0x060053BC RID: 21436 RVA: 0x0017FF64 File Offset: 0x0017E164
	public PassiveStats LevelStats
	{
		get
		{
			return this._levelStats;
		}
	}

	// Token: 0x17000983 RID: 2435
	// (get) Token: 0x060053BD RID: 21437 RVA: 0x0017FF6C File Offset: 0x0017E16C
	public PassiveStats UpgradeStats
	{
		get
		{
			return this._upgradeStats;
		}
	}

	// Token: 0x17000984 RID: 2436
	// (get) Token: 0x060053BE RID: 21438 RVA: 0x0017FF74 File Offset: 0x0017E174
	public StatDragon StatGold
	{
		get
		{
			return this._statGold;
		}
	}

	// Token: 0x17000985 RID: 2437
	// (get) Token: 0x060053BF RID: 21439 RVA: 0x0017FF7C File Offset: 0x0017E17C
	public StatDragon StatAttackNumber
	{
		get
		{
			return this._statAttackNumber;
		}
	}

	// Token: 0x17000986 RID: 2438
	// (get) Token: 0x060053C0 RID: 21440 RVA: 0x0017FF84 File Offset: 0x0017E184
	public StatDragon StatBoosterDuration
	{
		get
		{
			return this._statBoosterDuration;
		}
	}

	// Token: 0x17000987 RID: 2439
	// (get) Token: 0x060053C1 RID: 21441 RVA: 0x0017FF8C File Offset: 0x0017E18C
	public StatDragon StatSpeed
	{
		get
		{
			return this._statSpeed;
		}
	}

	// Token: 0x17000988 RID: 2440
	// (get) Token: 0x060053C2 RID: 21442 RVA: 0x0017FF94 File Offset: 0x0017E194
	public bool ComingSoonDragon
	{
		get
		{
			return this._comingSoon;
		}
	}

	// Token: 0x17000989 RID: 2441
	// (get) Token: 0x060053C3 RID: 21443 RVA: 0x0017FF9C File Offset: 0x0017E19C
	public string SpecialAttackName
	{
		get
		{
			return this._specialAttackName;
		}
	}

	// Token: 0x1700098A RID: 2442
	// (get) Token: 0x060053C4 RID: 21444 RVA: 0x0017FFA4 File Offset: 0x0017E1A4
	public string SpecialAttackIcon
	{
		get
		{
			return this._specialAttackIcon;
		}
	}

	// Token: 0x1700098B RID: 2443
	// (get) Token: 0x060053C5 RID: 21445 RVA: 0x0017FFAC File Offset: 0x0017E1AC
	public string SpecialAttackDescription
	{
		get
		{
			return this._specialAttackDescription;
		}
	}

	// Token: 0x1700098C RID: 2444
	// (get) Token: 0x060053C6 RID: 21446 RVA: 0x0017FFB4 File Offset: 0x0017E1B4
	public float Scale2D
	{
		get
		{
			return this._scale2D;
		}
	}

	// Token: 0x1700098D RID: 2445
	// (get) Token: 0x060053C7 RID: 21447 RVA: 0x0017FFBC File Offset: 0x0017E1BC
	public int SpecialSkillId
	{
		get
		{
			return this._specialSkillId;
		}
	}

	// Token: 0x1700098E RID: 2446
	// (get) Token: 0x060053C8 RID: 21448 RVA: 0x0017FFC4 File Offset: 0x0017E1C4
	public DragonTier Tier
	{
		get
		{
			return this._tier;
		}
	}

	// Token: 0x1700098F RID: 2447
	// (get) Token: 0x060053C9 RID: 21449 RVA: 0x0017FFCC File Offset: 0x0017E1CC
	public bool IsPremium
	{
		get
		{
			return this._isPremium;
		}
	}

	// Token: 0x060053CA RID: 21450 RVA: 0x0017FFD4 File Offset: 0x0017E1D4
	public bool HasSkill()
	{
		return this.Skill > 0;
	}

	// Token: 0x060053CB RID: 21451 RVA: 0x0017FFE0 File Offset: 0x0017E1E0
	public bool HasNetworkBooster()
	{
		return this._skillMultiplayer != string.Empty && NetworkPowerUp.GetBoosterByString(this._skillMultiplayer) != NetworkBoosterType.NONE;
	}

	// Token: 0x060053CC RID: 21452 RVA: 0x0018000C File Offset: 0x0017E20C
	public NetworkBoosterType GetNetworkBooster()
	{
		return NetworkPowerUp.GetBoosterByString(this._skillMultiplayer);
	}

	// Token: 0x060053CD RID: 21453 RVA: 0x0018001C File Offset: 0x0017E21C
	public string GetStatIcon(int stat)
	{
		switch (stat)
		{
		case 0:
			return "gem";
		case 1:
			return "stat_attack_number";
		case 2:
			return "stat_booster_time";
		case 3:
			return "stat_speed";
		default:
			return string.Empty;
		}
	}

	// Token: 0x060053CE RID: 21454 RVA: 0x00180064 File Offset: 0x0017E264
	public float CalcSpeedForDragon(int level)
	{
		float baseBonus = this.StatSpeed.BaseBonus;
		float bonusToApply = this.StatSpeed.BonusToApply;
		float num = (float)level / this.StatSpeed.EveryLevels;
		float num2 = bonusToApply * num;
		if (MultiplayerGameController.instance != null)
		{
			num2 *= this.StatSpeed.MPFactor;
		}
		return baseBonus + baseBonus * num2;
	}

	// Token: 0x060053CF RID: 21455 RVA: 0x001800C4 File Offset: 0x0017E2C4
	public float CalcExtraBoosterTime(int level)
	{
		float baseBonus = this.StatBoosterDuration.BaseBonus;
		float bonusToApply = this.StatBoosterDuration.BonusToApply;
		float num = (float)level / this.StatSpeed.EveryLevels;
		float num2 = bonusToApply * num;
		if (MultiplayerGameController.instance != null)
		{
			num2 *= this.StatSpeed.MPFactor;
		}
		return baseBonus + baseBonus * num2;
	}

	// Token: 0x060053D0 RID: 21456 RVA: 0x00180124 File Offset: 0x0017E324
	public bool HasNotReachMaxLevel(int actualLevel)
	{
		return actualLevel < this.MaxLevel;
	}

	// Token: 0x060053D1 RID: 21457 RVA: 0x00180130 File Offset: 0x0017E330
	public float GetStatGoldPercentToShow()
	{
		return this.StatGold.BonusToApply * (1f / this.StatGold.EveryLevels) * 100f;
	}

	// Token: 0x060053D2 RID: 21458 RVA: 0x00180160 File Offset: 0x0017E360
	public float GetStatAttackNumberValueToShow()
	{
		return this.StatAttackNumber.BaseBonus + this.StatAttackNumber.BonusToApply * (1f / this.StatAttackNumber.EveryLevels);
	}

	// Token: 0x060053D3 RID: 21459 RVA: 0x00180198 File Offset: 0x0017E398
	public float GetStatBoosterDurationPercentToShow()
	{
		return this.StatBoosterDuration.BonusToApply * (1f / this.StatBoosterDuration.EveryLevels) * 100f;
	}

	// Token: 0x060053D4 RID: 21460 RVA: 0x001801C8 File Offset: 0x0017E3C8
	public float GetStatSpeedPercentToShow()
	{
		return this.StatSpeed.BonusToApply * (1f / this.StatSpeed.EveryLevels) * 100f;
	}

	// Token: 0x060053D5 RID: 21461 RVA: 0x001801F8 File Offset: 0x0017E3F8
	public float GetBaseLevelStat(STATS_DRAGON dragonStat, int level)
	{
		if (dragonStat == STATS_DRAGON.HEALTH)
		{
			return this.BaseStats.Health + (float)(level - 1) * this.LevelStats.Health;
		}
		return this.BaseStats.AttackDMG + (float)(level - 1) * this.LevelStats.AttackDMG;
	}

	// Token: 0x060053D6 RID: 21462 RVA: 0x00180244 File Offset: 0x0017E444
	public float GetUpgradeStat(STATS_DRAGON dragonStat, int extraLevel, int level)
	{
		float percent = GameData.Instance.DragonBoostCost.GetBoostInfo(extraLevel - 1).Percent;
		float result;
		if (dragonStat == STATS_DRAGON.HEALTH)
		{
			result = percent * this.GetBaseLevelStat(STATS_DRAGON.HEALTH, level);
		}
		else
		{
			result = percent * this.GetBaseLevelStat(STATS_DRAGON.ATTACK_DMG, level);
		}
		return result;
	}

	// Token: 0x04004409 RID: 17417
	public const int InvalidId = -1;

	// Token: 0x0400440A RID: 17418
	public const int DefaultDragonId = 0;

	// Token: 0x0400440B RID: 17419
	private int _id;

	// Token: 0x0400440C RID: 17420
	private string _name;

	// Token: 0x0400440D RID: 17421
	private string _campaignId;

	// Token: 0x0400440E RID: 17422
	private bool _available;

	// Token: 0x0400440F RID: 17423
	private int _shopOrder;

	// Token: 0x04004410 RID: 17424
	private string _bundle;

	// Token: 0x04004411 RID: 17425
	private string _prefabName;

	// Token: 0x04004412 RID: 17426
	private string _prefabMultiplayerName;

	// Token: 0x04004413 RID: 17427
	private string _prefabGUIName;

	// Token: 0x04004414 RID: 17428
	private string _imageName;

	// Token: 0x04004415 RID: 17429
	private float _specialAttackDuration;

	// Token: 0x04004416 RID: 17430
	private float _specialAttackCooldown;

	// Token: 0x04004417 RID: 17431
	private CostDragon _cost;

	// Token: 0x04004418 RID: 17432
	private int _maxLevel;

	// Token: 0x04004419 RID: 17433
	private int _skill;

	// Token: 0x0400441A RID: 17434
	private int _startLevel;

	// Token: 0x0400441B RID: 17435
	private string _skillMultiplayer;

	// Token: 0x0400441C RID: 17436
	private int _skinSelected;

	// Token: 0x0400441D RID: 17437
	private PassiveStats _baseStats;

	// Token: 0x0400441E RID: 17438
	private PassiveStats _levelStats;

	// Token: 0x0400441F RID: 17439
	private PassiveStats _upgradeStats;

	// Token: 0x04004420 RID: 17440
	private StatDragon _statGold;

	// Token: 0x04004421 RID: 17441
	private StatDragon _statAttackNumber;

	// Token: 0x04004422 RID: 17442
	private StatDragon _statBoosterDuration;

	// Token: 0x04004423 RID: 17443
	private StatDragon _statSpeed;

	// Token: 0x04004424 RID: 17444
	private bool _comingSoon;

	// Token: 0x04004425 RID: 17445
	private string _specialAttackName;

	// Token: 0x04004426 RID: 17446
	private string _specialAttackIcon;

	// Token: 0x04004427 RID: 17447
	private string _specialAttackDescription;

	// Token: 0x04004428 RID: 17448
	private float _scale2D;

	// Token: 0x04004429 RID: 17449
	private int _specialSkillId;

	// Token: 0x0400442A RID: 17450
	private DragonTier _tier;

	// Token: 0x0400442B RID: 17451
	private bool _isPremium;
}
