using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using SocialPoint.Utils;

// Token: 0x02000DAE RID: 3502
public class DragonUserState
{
	// Token: 0x0600695B RID: 26971 RVA: 0x001ED214 File Offset: 0x001EB414
	public DragonUserState(int id) : this(id, 0, 0, new List<int>
	{
		0
	}, 0)
	{
	}

	// Token: 0x0600695C RID: 26972 RVA: 0x001ED23C File Offset: 0x001EB43C
	public DragonUserState(int id, int experience, int selectedSkin, List<int> ownedSkins, int boostLevel)
	{
		this.Id = id;
		this.Experience = experience;
		this.SelectedSkin = selectedSkin;
		this.OwnedSkins = ownedSkins;
		this.BoostLevel = boostLevel;
		this.TimeToFinishEvolution = DragonCapData.DefaultEvolutionTime;
		this.Evolving = false;
	}

	// Token: 0x0600695D RID: 26973 RVA: 0x001ED288 File Offset: 0x001EB488
	public DragonUserState(AttrDic node)
	{
		this.Id = node["Id"].AsValue.ToInt();
		this.SelectedSkin = node["SelectedSkin"].AsValue.ToInt();
		this.OwnedSkins = AttrHelper.ParseListInt(node["OwnedSkins"].AsList);
		this.Experience = node["Experience"].AsValue.ToInt();
		this.BoostLevel = 0;
		if (node["Boost"] != null)
		{
			this.BoostLevel = node["Boost"].AsValue.ToInt();
		}
		this.LevelLegacy = node["Level"].AsValue.ToInt();
		this.CapEvolution = node["DragonEvolutionTier"].AsValue.ToInt();
		this.TimeToFinishEvolution = node["TimeToFinishEvolution"].AsValue.ToInt();
		this.Evolving = node["Evolving"].AsValue.ToBool();
	}

	// Token: 0x0600695E RID: 26974 RVA: 0x001ED3AC File Offset: 0x001EB5AC
	public Attr Serialize()
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("Id", this.Id);
		attrDic.SetValue("SelectedSkin", this.SelectedSkin);
		attrDic.Set("OwnedSkins", AttrHelper.Serialize(this.OwnedSkins));
		attrDic.SetValue("Experience", this.Experience);
		attrDic.SetValue("Boost", this.BoostLevel);
		attrDic.SetValue("DragonEvolutionTier", this.CapEvolution);
		attrDic.SetValue("TimeToFinishEvolution", this.TimeToFinishEvolution);
		attrDic.SetValue("Evolving", this.Evolving);
		return attrDic;
	}

	// Token: 0x17000BD1 RID: 3025
	// (get) Token: 0x0600695F RID: 26975 RVA: 0x001ED458 File Offset: 0x001EB658
	// (set) Token: 0x06006960 RID: 26976 RVA: 0x001ED460 File Offset: 0x001EB660
	public int Id { get; private set; }

	// Token: 0x17000BD2 RID: 3026
	// (get) Token: 0x06006961 RID: 26977 RVA: 0x001ED46C File Offset: 0x001EB66C
	// (set) Token: 0x06006962 RID: 26978 RVA: 0x001ED474 File Offset: 0x001EB674
	public int Experience { get; private set; }

	// Token: 0x17000BD3 RID: 3027
	// (get) Token: 0x06006963 RID: 26979 RVA: 0x001ED480 File Offset: 0x001EB680
	// (set) Token: 0x06006964 RID: 26980 RVA: 0x001ED488 File Offset: 0x001EB688
	public int BoostLevel { get; private set; }

	// Token: 0x17000BD4 RID: 3028
	// (get) Token: 0x06006965 RID: 26981 RVA: 0x001ED494 File Offset: 0x001EB694
	// (set) Token: 0x06006966 RID: 26982 RVA: 0x001ED49C File Offset: 0x001EB69C
	public int SelectedSkin { get; private set; }

	// Token: 0x17000BD5 RID: 3029
	// (get) Token: 0x06006967 RID: 26983 RVA: 0x001ED4A8 File Offset: 0x001EB6A8
	// (set) Token: 0x06006968 RID: 26984 RVA: 0x001ED4B0 File Offset: 0x001EB6B0
	public List<int> OwnedSkins { get; private set; }

	// Token: 0x17000BD6 RID: 3030
	// (get) Token: 0x06006969 RID: 26985 RVA: 0x001ED4BC File Offset: 0x001EB6BC
	// (set) Token: 0x0600696A RID: 26986 RVA: 0x001ED4C4 File Offset: 0x001EB6C4
	public int LevelLegacy { get; private set; }

	// Token: 0x17000BD7 RID: 3031
	// (get) Token: 0x0600696B RID: 26987 RVA: 0x001ED4D0 File Offset: 0x001EB6D0
	// (set) Token: 0x0600696C RID: 26988 RVA: 0x001ED4D8 File Offset: 0x001EB6D8
	public int CapEvolution { get; private set; }

	// Token: 0x17000BD8 RID: 3032
	// (get) Token: 0x0600696D RID: 26989 RVA: 0x001ED4E4 File Offset: 0x001EB6E4
	// (set) Token: 0x0600696E RID: 26990 RVA: 0x001ED4EC File Offset: 0x001EB6EC
	public bool Evolving { get; set; }

	// Token: 0x17000BD9 RID: 3033
	// (get) Token: 0x0600696F RID: 26991 RVA: 0x001ED4F8 File Offset: 0x001EB6F8
	// (set) Token: 0x06006970 RID: 26992 RVA: 0x001ED500 File Offset: 0x001EB700
	public int TimeToFinishEvolution { get; set; }

	// Token: 0x17000BDA RID: 3034
	// (get) Token: 0x06006971 RID: 26993 RVA: 0x001ED50C File Offset: 0x001EB70C
	public int Level
	{
		get
		{
			return GameData.Instance.DragonLevelExperience.GetDragonLevel(this.Id, this.Experience);
		}
	}

	// Token: 0x17000BDB RID: 3035
	// (get) Token: 0x06006972 RID: 26994 RVA: 0x001ED538 File Offset: 0x001EB738
	public DragonData DragonDataRef
	{
		get
		{
			if (this._dragonDataRef == null)
			{
				this._dragonDataRef = GameData.Instance.GetDragonById(this.Id);
			}
			return this._dragonDataRef;
		}
	}

	// Token: 0x06006973 RID: 26995 RVA: 0x001ED564 File Offset: 0x001EB764
	public void UpdateEvolutionTime()
	{
		if (this.TimeToFinishEvolution > 0)
		{
			this.TimeToFinishEvolution -= (int)TimeUtils.GetTimestampDouble(TimeUtils.Now);
		}
	}

	// Token: 0x06006974 RID: 26996 RVA: 0x001ED598 File Offset: 0x001EB798
	public void SetLevel(int level)
	{
	}

	// Token: 0x06006975 RID: 26997 RVA: 0x001ED59C File Offset: 0x001EB79C
	public void IncreaseDragonLevel()
	{
	}

	// Token: 0x06006976 RID: 26998 RVA: 0x001ED5A0 File Offset: 0x001EB7A0
	public void IncreaseDragonEvolution()
	{
		this.CapEvolution++;
		this.Evolving = false;
		this.TimeToFinishEvolution = DragonCapData.DefaultEvolutionTime;
	}

	// Token: 0x06006977 RID: 26999 RVA: 0x001ED5D0 File Offset: 0x001EB7D0
	public void ForceIncreaseDragonEvolution(int tier)
	{
		this.CapEvolution = tier;
	}

	// Token: 0x06006978 RID: 27000 RVA: 0x001ED5DC File Offset: 0x001EB7DC
	public void SelectSkin(int skinId)
	{
		this.SelectedSkin = skinId;
	}

	// Token: 0x06006979 RID: 27001 RVA: 0x001ED5E8 File Offset: 0x001EB7E8
	public void AddExperience(int exp)
	{
		this.Experience += exp;
	}

	// Token: 0x0600697A RID: 27002 RVA: 0x001ED5F8 File Offset: 0x001EB7F8
	public void AddExperienceForLevel(DragonUserState dragon, int level)
	{
		int expNeededForLevel = GameData.Instance.DragonLevelExperience.GetExpNeededForLevel(dragon, level);
		this.Experience += expNeededForLevel;
	}

	// Token: 0x0600697B RID: 27003 RVA: 0x001ED628 File Offset: 0x001EB828
	public void IncreaseStat()
	{
		this.BoostLevel++;
	}

	// Token: 0x17000BDC RID: 3036
	// (get) Token: 0x0600697C RID: 27004 RVA: 0x001ED638 File Offset: 0x001EB838
	public bool MaxLevel
	{
		get
		{
			return this.Level == this.DragonDataRef.MaxLevel || GameData.Instance.MaxTierDragonEvolution(this.DragonDataRef.Id);
		}
	}

	// Token: 0x17000BDD RID: 3037
	// (get) Token: 0x0600697D RID: 27005 RVA: 0x001ED674 File Offset: 0x001EB874
	public bool MaxLevelDragon
	{
		get
		{
			return this.Level == this.DragonDataRef.MaxLevel;
		}
	}

	// Token: 0x0600697E RID: 27006 RVA: 0x001ED694 File Offset: 0x001EB894
	public int GetNextLevelExperience()
	{
		return GameData.Instance.DragonLevelExperience.GetExpNeededForLevel(this.Level);
	}

	// Token: 0x0600697F RID: 27007 RVA: 0x001ED6AC File Offset: 0x001EB8AC
	public int GetCurrentLevelExperience()
	{
		return GameData.Instance.DragonLevelExperience.GetActualLevelExperience(this.DragonDataRef.Id);
	}

	// Token: 0x06006980 RID: 27008 RVA: 0x001ED6D4 File Offset: 0x001EB8D4
	public float GetStat(STATS_DRAGON dragonStat)
	{
		return this.DragonDataRef.GetBaseLevelStat(dragonStat, this.Level);
	}

	// Token: 0x06006981 RID: 27009 RVA: 0x001ED6E8 File Offset: 0x001EB8E8
	public float GetMaxStat(STATS_DRAGON dragonStat)
	{
		return this.GetStat(dragonStat, this.BoostLevel);
	}

	// Token: 0x06006982 RID: 27010 RVA: 0x001ED6F8 File Offset: 0x001EB8F8
	public float GetStat(STATS_DRAGON dragonStat, int extraLevel)
	{
		return this.DragonDataRef.GetBaseLevelStat(dragonStat, this.Level) + this._dragonDataRef.GetUpgradeStat(dragonStat, extraLevel, this.Level);
	}

	// Token: 0x06006983 RID: 27011 RVA: 0x001ED72C File Offset: 0x001EB92C
	public float MaxHealth()
	{
		return this.GetMaxStat(STATS_DRAGON.HEALTH);
	}

	// Token: 0x06006984 RID: 27012 RVA: 0x001ED738 File Offset: 0x001EB938
	public float AttackDamage()
	{
		return this.GetMaxStat(STATS_DRAGON.ATTACK_DMG);
	}

	// Token: 0x06006985 RID: 27013 RVA: 0x001ED744 File Offset: 0x001EB944
	public float StatGold()
	{
		float baseBonus = this.DragonDataRef.StatGold.BaseBonus;
		float bonusToApply = this.DragonDataRef.StatGold.BonusToApply;
		float num = (float)this.Level / this.DragonDataRef.StatGold.EveryLevels;
		float num2 = bonusToApply * num;
		return baseBonus + num2;
	}

	// Token: 0x06006986 RID: 27014 RVA: 0x001ED798 File Offset: 0x001EB998
	public float StatAttackNumber()
	{
		float baseBonus = this.DragonDataRef.StatAttackNumber.BaseBonus;
		float bonusToApply = this.DragonDataRef.StatAttackNumber.BonusToApply;
		float num = (float)this.Level / this.DragonDataRef.StatAttackNumber.EveryLevels;
		float num2 = bonusToApply * num;
		return baseBonus + num2;
	}

	// Token: 0x06006987 RID: 27015 RVA: 0x001ED7EC File Offset: 0x001EB9EC
	public float StatBoosterDuration()
	{
		float baseBonus = this.DragonDataRef.StatBoosterDuration.BaseBonus;
		float bonusToApply = this.DragonDataRef.StatBoosterDuration.BonusToApply;
		float num = (float)this.Level / this.DragonDataRef.StatBoosterDuration.EveryLevels;
		float num2 = bonusToApply * num;
		if (MultiplayerGameController.instance != null)
		{
			num2 *= this.DragonDataRef.StatBoosterDuration.MPFactor;
		}
		return baseBonus + num2;
	}

	// Token: 0x06006988 RID: 27016 RVA: 0x001ED864 File Offset: 0x001EBA64
	public float StatSpeed()
	{
		return this.DragonDataRef.CalcSpeedForDragon(this.Level);
	}

	// Token: 0x06006989 RID: 27017 RVA: 0x001ED878 File Offset: 0x001EBA78
	public float GetStatGoldPercentPerLevelToShow()
	{
		return this.DragonDataRef.StatGold.BonusToApply * 100f;
	}

	// Token: 0x0600698A RID: 27018 RVA: 0x001ED89C File Offset: 0x001EBA9C
	public float GetStatAttackNumberValuePerLevelToShow()
	{
		return this.DragonDataRef.StatAttackNumber.BonusToApply;
	}

	// Token: 0x0600698B RID: 27019 RVA: 0x001ED8B0 File Offset: 0x001EBAB0
	public float GetStatBoosterDurationPercentPerLevelToShow()
	{
		return this.DragonDataRef.StatBoosterDuration.BonusToApply * 100f;
	}

	// Token: 0x0600698C RID: 27020 RVA: 0x001ED8D4 File Offset: 0x001EBAD4
	public float GetStatSpeedPercentPerLevelToShow()
	{
		return this.DragonDataRef.StatSpeed.BonusToApply * 100f;
	}

	// Token: 0x0600698D RID: 27021 RVA: 0x001ED8F8 File Offset: 0x001EBAF8
	public float GetStatGoldPercentToShow()
	{
		return this.DragonDataRef.StatGold.BaseBonus * 100f + this.DragonDataRef.StatGold.BonusToApply * ((float)this.Level / this.DragonDataRef.StatGold.EveryLevels) * 100f;
	}

	// Token: 0x0600698E RID: 27022 RVA: 0x001ED94C File Offset: 0x001EBB4C
	public float GetStatAttackNumberValueToShow()
	{
		return this.DragonDataRef.StatAttackNumber.BaseBonus + this.DragonDataRef.StatAttackNumber.BonusToApply * ((float)this.Level / this.DragonDataRef.StatAttackNumber.EveryLevels);
	}

	// Token: 0x0600698F RID: 27023 RVA: 0x001ED994 File Offset: 0x001EBB94
	public float GetStatBoosterDurationPercentToShow()
	{
		return this.DragonDataRef.StatBoosterDuration.BonusToApply * ((float)this.Level / this.DragonDataRef.StatBoosterDuration.EveryLevels) * 100f;
	}

	// Token: 0x06006990 RID: 27024 RVA: 0x001ED9D0 File Offset: 0x001EBBD0
	public float GetStatSpeedPercentToShow()
	{
		return this.DragonDataRef.StatSpeed.BonusToApply * ((float)this.Level / this.DragonDataRef.StatSpeed.EveryLevels) * 100f;
	}

	// Token: 0x06006991 RID: 27025 RVA: 0x001EDA0C File Offset: 0x001EBC0C
	public float GetMaxStatGoldPercentToShow()
	{
		return this.DragonDataRef.StatGold.BaseBonus * 100f + this.DragonDataRef.StatGold.BonusToApply * ((float)this.DragonDataRef.MaxLevel / this.DragonDataRef.StatGold.EveryLevels) * 100f;
	}

	// Token: 0x06006992 RID: 27026 RVA: 0x001EDA64 File Offset: 0x001EBC64
	public float GetMaxStatAttackNumberValueToShow()
	{
		return this.DragonDataRef.StatAttackNumber.BaseBonus + this.DragonDataRef.StatAttackNumber.BonusToApply * ((float)this.DragonDataRef.MaxLevel / this.DragonDataRef.StatAttackNumber.EveryLevels);
	}

	// Token: 0x06006993 RID: 27027 RVA: 0x001EDAB0 File Offset: 0x001EBCB0
	public float GetMaxStatBoosterDurationPercentToShow()
	{
		return this.DragonDataRef.StatBoosterDuration.BonusToApply * ((float)this.DragonDataRef.MaxLevel / this.DragonDataRef.StatBoosterDuration.EveryLevels) * 100f;
	}

	// Token: 0x06006994 RID: 27028 RVA: 0x001EDAF4 File Offset: 0x001EBCF4
	public float GetMaxStatSpeedPercentToShow()
	{
		return this.DragonDataRef.StatSpeed.BonusToApply * ((float)this.DragonDataRef.MaxLevel / this.DragonDataRef.StatSpeed.EveryLevels) * 100f;
	}

	// Token: 0x040059C5 RID: 22981
	public const int kMaxTierStars = 8;

	// Token: 0x040059C6 RID: 22982
	private const string DragonsIdAttrKey = "Id";

	// Token: 0x040059C7 RID: 22983
	private const string DragonsLevelAttrKey = "Level";

	// Token: 0x040059C8 RID: 22984
	private const string DragonsBoostLevelAttrKey = "Boost";

	// Token: 0x040059C9 RID: 22985
	private const string DragonsSelectedSkinAttrKey = "SelectedSkin";

	// Token: 0x040059CA RID: 22986
	private const string DragonsOwnedSkinAttrKey = "OwnedSkins";

	// Token: 0x040059CB RID: 22987
	private const string DragonsUpgradeTimeAttrKey = "TimeToFinishEvolution";

	// Token: 0x040059CC RID: 22988
	private const string DragonsEvolvingAttrKey = "Evolving";

	// Token: 0x040059CD RID: 22989
	private const string DragonsExperienceAttrKey = "Experience";

	// Token: 0x040059CE RID: 22990
	private const string DragonEvolutionTierKey = "DragonEvolutionTier";

	// Token: 0x040059CF RID: 22991
	private DragonData _dragonDataRef;
}
