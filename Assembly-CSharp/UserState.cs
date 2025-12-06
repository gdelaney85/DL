using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SocialPoint.Attributes;
using SocialPoint.Utils;
using UnityEngine;

// Token: 0x02000DB4 RID: 3508
public class UserState
{
	// Token: 0x060069E1 RID: 27105 RVA: 0x001EEB28 File Offset: 0x001ECD28
	private UserState()
	{
		this._versionNumber = 3.2f;
		this._lifeLostTime = TimeEx.GetTimeStampD();
		this._energyLostTime = TimeEx.GetTimeStampD();
		this._itemsOwned = new List<ItemUserState>();
		this._gameModes = new Dictionary<string, GameModeUserState>();
		this._episodes = new Dictionary<string, CampaignPhaseUserState>();
		this._microSeriesWayPoints = new Dictionary<int, bool>();
		this._videoAds = new VideoAdsUserState();
		UserState.PatchCampaigns(this, this._versionNumber);
		this._tutorialCompleted = new List<int>();
		UserState.InitTutorials(ref this._tutorials);
		UserState.InitDragons(ref this._dragons);
		UserState.InitDragonsSkins(ref this._dragonskins);
		UserState.InitDragonsUnlocked(ref this._dragonsUnlocked);
		UserState.InitBosses(ref this._cinematicByEpisode);
	}

	// Token: 0x060069E2 RID: 27106 RVA: 0x001EEC44 File Offset: 0x001ECE44
	private UserState(AttrDic node)
	{
		this._userName = node["_userName"].AsValue.ToString();
		this._firstSession = node["_firstSession"].AsValue.ToBool();
		this._currentLevelId = node["_currentLevelId"].AsValue.ToInt();
		this._maxLevelReached = node["_maxLevelReached"].AsValue.ToInt();
		this._maxLevelCompleted = node["_maxLevelCompleted"].AsValue.ToInt();
		this._scoreCoins = node["_scoreCoins"].AsValue.ToLong();
		this._scoreMP = (long)node["_scoreMP"].AsValue.ToInt();
		this._lives = node["_lives"].AsValue.ToInt();
		this._lifeLostTime = node["_lifeLostTime"].AsValue.ToDouble();
		this._energy = node["_energy"].AsValue.ToInt();
		this._energyLostTime = node["_energyLostTime"].AsValue.ToDouble();
		this._coins = node["_coins"].AsValue.ToInt();
		this._gems = node["_gems"].AsValue.ToInt();
		this._keys = node["_keys"].AsValue.ToInt();
		this._currentDragonId = node["_currentDragonId"].AsValue.ToInt();
		this._attackLearned = node["_attackLearned"].AsValue.ToBool();
		this._dragons = AttrHelper.ParseDragons(node["_dragons"].AsDic);
		this._dragonskins = AttrHelper.ParseDragonsSkins(node["_dragonskins"].AsDic);
		this._dragonsUnlocked = AttrHelper.ParseListInt(node["_dragonsUnlocked"].AsList);
		this._versionNumber = node["_versionNumber"].AsValue.ToFloat();
		this._itemsOwned = AttrHelper.ParseItems(node["_items"].AsList);
		this._tutorials = AttrHelper.ParseListInt(node["_tutorials"].AsList);
		this._tutorialCompleted = AttrHelper.ParseListInt(node["_tutorialCompleted"].AsList);
		this._numberOfFailsInMaxLevel = node["_numberOfFailsInMaxLevel"].AsValue.ToInt();
		this._lastRatedVersion = node["_lastRatedVersion"].AsValue.ToString();
		this._lastUnhappyVersion = node["_lastUnhappyVersion"].AsValue.ToString();
		this._lastRateTime = node["_lastRateTime"].AsValue.ToDouble();
		this._lastUpgradeTime = node["_lastUpgradeTime"].AsValue.ToDouble();
		this._redCrystals = node["_redCrystals"].AsValue.ToInt();
		this._blueCrystals = node["_blueCrystals"].AsValue.ToInt();
		this._freeGatchaGivenTS = node["_softGatchaGivenTS"].AsValue.ToDouble();
		this._viralGatchaGivenTS = node["_viralGatchaGivenTS"].AsValue.ToDouble();
		this._viralGatchaAvailable = node["_viralGatchaAvailable"].AsValue.ToBool();
		this._cinematicByEpisode = AttrHelper.ParserDictionaryStringBool(node["_cinematicsNodeMap"].AsDic);
		this._gameModes = AttrHelper.ParseGameModes(node["GameModes"].AsDic);
		this._episodes = AttrHelper.ParseCampaigns(node["Episodes"].AsDic);
		this._microSeriesMaxCoins = node["MicroserieMaxCoins"].AsValue.ToInt();
		this._microSeriesMaxCoinsPerSession = node["MicroserieMaxCoinsPerSession"].AsValue.ToInt();
		this._microSeriesStartTimeStamp = node["_microseriesStartTimeStamp"].AsValue.ToInt();
		this._microSeriesWayPoints = AttrHelper.ParseDictionaryIntBool(node["MicroseriesWayPoints"].AsDic);
		this._microSeriesPlayed = node["MicroSeriesPlayed"].AsValue.ToBool();
		this._microSeriesReviveShareAvailable = node["MicroSeriesShareRevive"].AsValue.ToBool();
		this._givenFacebookGift = node["_givenFacebookGift"].AsValue.ToBool();
		this._videoAds = AttrHelper.ParseVideoAds(node["VideoAds"].AsDic);
		this.StartOfferTS = node["StartOfferTS"].AsValue.ToInt();
		this.OfferPayedTS = node["OfferPayedTS"].AsValue.ToInt();
		this._microSerieAccumulativeReward = node["RewardAccumulative"].AsValue.ToBool();
	}

	// Token: 0x060069E3 RID: 27107 RVA: 0x001EF1B0 File Offset: 0x001ED3B0
	// Note: this type is marked as 'beforefieldinit'.
	static UserState()
	{
		UserState.LifeLostEvent = delegate()
		{
		};
	}

	// Token: 0x140000B4 RID: 180
	// (add) Token: 0x060069E4 RID: 27108 RVA: 0x001EF1FC File Offset: 0x001ED3FC
	// (remove) Token: 0x060069E5 RID: 27109 RVA: 0x001EF214 File Offset: 0x001ED414
	public static event UserState.LifeLostDelegate LifeLostEvent;

	// Token: 0x17000BF7 RID: 3063
	// (get) Token: 0x060069E6 RID: 27110 RVA: 0x001EF22C File Offset: 0x001ED42C
	public bool OfferPayed
	{
		get
		{
			return this.StartOfferTS != 0 && this.OfferPayedTS != 0 && this.StartOfferTS - this.OfferPayedTS <= GameData.Instance.OfferManager.Offer.OfferCooldown;
		}
	}

	// Token: 0x17000BF8 RID: 3064
	// (get) Token: 0x060069E7 RID: 27111 RVA: 0x001EF278 File Offset: 0x001ED478
	public string LastRatedVersion
	{
		get
		{
			return this._lastRatedVersion;
		}
	}

	// Token: 0x17000BF9 RID: 3065
	// (get) Token: 0x060069E8 RID: 27112 RVA: 0x001EF280 File Offset: 0x001ED480
	public string LastUnhappyVersion
	{
		get
		{
			return this._lastUnhappyVersion;
		}
	}

	// Token: 0x17000BFA RID: 3066
	// (get) Token: 0x060069EA RID: 27114 RVA: 0x001EF294 File Offset: 0x001ED494
	// (set) Token: 0x060069E9 RID: 27113 RVA: 0x001EF288 File Offset: 0x001ED488
	public double LastRateTime
	{
		get
		{
			return this._lastRateTime;
		}
		set
		{
			this._lastRateTime = value;
		}
	}

	// Token: 0x17000BFB RID: 3067
	// (get) Token: 0x060069EC RID: 27116 RVA: 0x001EF2A8 File Offset: 0x001ED4A8
	// (set) Token: 0x060069EB RID: 27115 RVA: 0x001EF29C File Offset: 0x001ED49C
	public int LastTimeRecommendedFacebookConnect
	{
		get
		{
			return this._lastTimeRecommendedFacebookConnect;
		}
		set
		{
			this._lastTimeRecommendedFacebookConnect = value;
		}
	}

	// Token: 0x060069ED RID: 27117 RVA: 0x001EF2B0 File Offset: 0x001ED4B0
	public void DebugResetRatePopup()
	{
		this._lastRatedVersion = string.Empty;
		this._lastUnhappyVersion = string.Empty;
		this._lastRateTime = 0.0;
	}

	// Token: 0x17000BFC RID: 3068
	// (get) Token: 0x060069EF RID: 27119 RVA: 0x001EF2E4 File Offset: 0x001ED4E4
	// (set) Token: 0x060069EE RID: 27118 RVA: 0x001EF2D8 File Offset: 0x001ED4D8
	public double LastUpgradeTime
	{
		get
		{
			return this._lastUpgradeTime;
		}
		set
		{
			this._lastUpgradeTime = value;
		}
	}

	// Token: 0x17000BFD RID: 3069
	// (get) Token: 0x060069F0 RID: 27120 RVA: 0x001EF2EC File Offset: 0x001ED4EC
	public Dictionary<int, DragonUserState> GetDragonsOwned
	{
		get
		{
			return this._dragons;
		}
	}

	// Token: 0x17000BFE RID: 3070
	// (get) Token: 0x060069F1 RID: 27121 RVA: 0x001EF2F4 File Offset: 0x001ED4F4
	public Dictionary<int, DragonSkinsUserState> GetDragonsSkinsOwned
	{
		get
		{
			return this._dragonskins;
		}
	}

	// Token: 0x17000BFF RID: 3071
	// (get) Token: 0x060069F2 RID: 27122 RVA: 0x001EF2FC File Offset: 0x001ED4FC
	public bool FirstSession
	{
		get
		{
			return this._firstSession;
		}
	}

	// Token: 0x17000C00 RID: 3072
	// (get) Token: 0x060069F3 RID: 27123 RVA: 0x001EF304 File Offset: 0x001ED504
	public int SessionPlaysWon
	{
		get
		{
			return this._sessionPlaysWon;
		}
	}

	// Token: 0x17000C01 RID: 3073
	// (get) Token: 0x060069F4 RID: 27124 RVA: 0x001EF30C File Offset: 0x001ED50C
	public int CurrentLevelLegacy
	{
		get
		{
			return this._currentLevelId;
		}
	}

	// Token: 0x17000C02 RID: 3074
	// (get) Token: 0x060069F5 RID: 27125 RVA: 0x001EF314 File Offset: 0x001ED514
	public int FailedInARow
	{
		get
		{
			return this._numberOfFailsInMaxLevel;
		}
	}

	// Token: 0x17000C03 RID: 3075
	// (get) Token: 0x060069F6 RID: 27126 RVA: 0x001EF31C File Offset: 0x001ED51C
	public int CurrentLevel
	{
		get
		{
			GAMEMODE gameMode = GameData.Instance.GameMode;
			if (gameMode == GAMEMODE.EPISODE)
			{
				return UserState.GetCurrentLevel(GameData.Instance.CurrentEpisodeId, this._episodes);
			}
			if (gameMode != GAMEMODE.MICRO_SERIES)
			{
				return -1;
			}
			if (this._microSeriesUserState != null)
			{
				return this._microSeriesUserState.GetCurrentLevelData().Id;
			}
			return -1;
		}
	}

	// Token: 0x060069F7 RID: 27127 RVA: 0x001EF380 File Offset: 0x001ED580
	public bool LevelHasBeenCompleted(int levelId)
	{
		LevelUserState levelUserStateByAnyId = this.GetLevelUserStateByAnyId(levelId, GAMEMODE.EPISODE);
		return levelUserStateByAnyId != null && levelUserStateByAnyId.IsComplete;
	}

	// Token: 0x060069F8 RID: 27128 RVA: 0x001EF3A8 File Offset: 0x001ED5A8
	private static int GetCurrentLevel(string campaignId, Dictionary<string, CampaignPhaseUserState> campaigns)
	{
		if (string.IsNullOrEmpty(campaignId))
		{
			return -1;
		}
		return campaigns[campaignId].CurrentLevel;
	}

	// Token: 0x17000C04 RID: 3076
	// (get) Token: 0x060069F9 RID: 27129 RVA: 0x001EF3C4 File Offset: 0x001ED5C4
	public int MaxLevelReached
	{
		get
		{
			return this._maxLevelReached;
		}
	}

	// Token: 0x17000C05 RID: 3077
	// (get) Token: 0x060069FA RID: 27130 RVA: 0x001EF3CC File Offset: 0x001ED5CC
	public int MaxLevelCompleted
	{
		get
		{
			return this._maxLevelCompleted;
		}
	}

	// Token: 0x060069FB RID: 27131 RVA: 0x001EF3D4 File Offset: 0x001ED5D4
	public void UpdateLevelInfo(int maxLevelReached, int maxLevelCompleted)
	{
		this._maxLevelReached = Mathf.Max(maxLevelReached, this._maxLevelReached);
		this._maxLevelCompleted = Mathf.Max(maxLevelCompleted, this._maxLevelCompleted);
	}

	// Token: 0x17000C06 RID: 3078
	// (get) Token: 0x060069FC RID: 27132 RVA: 0x001EF408 File Offset: 0x001ED608
	public int EpisodeMaxLevelReached
	{
		get
		{
			if (string.IsNullOrEmpty(GameData.Instance.CurrentEpisodeId))
			{
				return -1;
			}
			return this._episodes[GameData.Instance.CurrentEpisodeId].MaxLevelReached;
		}
	}

	// Token: 0x17000C07 RID: 3079
	// (get) Token: 0x060069FD RID: 27133 RVA: 0x001EF448 File Offset: 0x001ED648
	public long ScoreCoins
	{
		get
		{
			return this._scoreCoins;
		}
	}

	// Token: 0x17000C08 RID: 3080
	// (get) Token: 0x060069FE RID: 27134 RVA: 0x001EF450 File Offset: 0x001ED650
	public int CurrentTournamentCategory
	{
		get
		{
			return this._currentTournamentCategory;
		}
	}

	// Token: 0x17000C09 RID: 3081
	// (get) Token: 0x060069FF RID: 27135 RVA: 0x001EF458 File Offset: 0x001ED658
	public MPCategory CurrentTournamentCategoryType
	{
		get
		{
			return (MPCategory)this._currentTournamentCategory;
		}
	}

	// Token: 0x17000C0A RID: 3082
	// (get) Token: 0x06006A00 RID: 27136 RVA: 0x001EF460 File Offset: 0x001ED660
	public int PreviousTournamentCategory
	{
		get
		{
			return this._previousTournamentCategory;
		}
	}

	// Token: 0x17000C0B RID: 3083
	// (get) Token: 0x06006A01 RID: 27137 RVA: 0x001EF468 File Offset: 0x001ED668
	public MPCategory PreviousTournamentCategoryType
	{
		get
		{
			return (MPCategory)this._previousTournamentCategory;
		}
	}

	// Token: 0x17000C0C RID: 3084
	// (get) Token: 0x06006A02 RID: 27138 RVA: 0x001EF470 File Offset: 0x001ED670
	public int MultiplayerWinsInARow
	{
		get
		{
			return this._multiplayerWinsInARow;
		}
	}

	// Token: 0x17000C0D RID: 3085
	// (get) Token: 0x06006A03 RID: 27139 RVA: 0x001EF478 File Offset: 0x001ED678
	public int MaxLevelReachedAnyEpisode
	{
		get
		{
			return this.GetMaxPlayableLevelIdAnyMode(GAMEMODE.EPISODE, this._episodes);
		}
	}

	// Token: 0x17000C0E RID: 3086
	// (get) Token: 0x06006A04 RID: 27140 RVA: 0x001EF488 File Offset: 0x001ED688
	// (set) Token: 0x06006A05 RID: 27141 RVA: 0x001EF490 File Offset: 0x001ED690
	public long ScoreMP
	{
		get
		{
			return this._scoreMP;
		}
		set
		{
			if (value > this._scoreMP)
			{
				this._scoreMP = value;
			}
		}
	}

	// Token: 0x17000C0F RID: 3087
	// (get) Token: 0x06006A06 RID: 27142 RVA: 0x001EF4A8 File Offset: 0x001ED6A8
	// (set) Token: 0x06006A07 RID: 27143 RVA: 0x001EF4B0 File Offset: 0x001ED6B0
	public string UserName
	{
		get
		{
			return this._userName;
		}
		set
		{
			this._userName = value;
			UserState.Save(this, false);
		}
	}

	// Token: 0x17000C10 RID: 3088
	// (get) Token: 0x06006A08 RID: 27144 RVA: 0x001EF4C0 File Offset: 0x001ED6C0
	// (set) Token: 0x06006A09 RID: 27145 RVA: 0x001EF4D8 File Offset: 0x001ED6D8
	public int Lives
	{
		get
		{
			if (GameData.IsValid)
			{
				this.UpdateLifeValue();
			}
			return this._lives;
		}
		private set
		{
			this._lives = value;
			if (GameData.IsValid)
			{
				this.UpdateLifeValue();
			}
		}
	}

	// Token: 0x17000C11 RID: 3089
	// (get) Token: 0x06006A0A RID: 27146 RVA: 0x001EF4F4 File Offset: 0x001ED6F4
	public float LifeLostTS
	{
		get
		{
			if (GameData.IsValid)
			{
				this.UpdateLifeValue();
			}
			return (float)this._lifeLostTime;
		}
	}

	// Token: 0x17000C12 RID: 3090
	// (get) Token: 0x06006A0B RID: 27147 RVA: 0x001EF510 File Offset: 0x001ED710
	public float LifeLostHeart
	{
		get
		{
			return (float)this._lifeLostTime;
		}
	}

	// Token: 0x17000C13 RID: 3091
	// (get) Token: 0x06006A0C RID: 27148 RVA: 0x001EF51C File Offset: 0x001ED71C
	public bool HasNoLives
	{
		get
		{
			return this.Lives == 0;
		}
	}

	// Token: 0x17000C14 RID: 3092
	// (get) Token: 0x06006A0D RID: 27149 RVA: 0x001EF528 File Offset: 0x001ED728
	public int MaxLivesToRegenerate
	{
		get
		{
			return GameData.Instance.MaxLives();
		}
	}

	// Token: 0x17000C15 RID: 3093
	// (get) Token: 0x06006A0E RID: 27150 RVA: 0x001EF534 File Offset: 0x001ED734
	// (set) Token: 0x06006A0F RID: 27151 RVA: 0x001EF53C File Offset: 0x001ED73C
	public int Coins
	{
		get
		{
			return this._coins;
		}
		private set
		{
			this._coins = value;
			if (this._coins < 0)
			{
				this._coins = 0;
			}
		}
	}

	// Token: 0x17000C16 RID: 3094
	// (get) Token: 0x06006A10 RID: 27152 RVA: 0x001EF558 File Offset: 0x001ED758
	// (set) Token: 0x06006A11 RID: 27153 RVA: 0x001EF560 File Offset: 0x001ED760
	public int Gems
	{
		get
		{
			return this._gems;
		}
		private set
		{
			this._gems = value;
			if (this._gems < 0)
			{
				this._gems = 0;
			}
		}
	}

	// Token: 0x17000C17 RID: 3095
	// (get) Token: 0x06006A12 RID: 27154 RVA: 0x001EF57C File Offset: 0x001ED77C
	// (set) Token: 0x06006A13 RID: 27155 RVA: 0x001EF584 File Offset: 0x001ED784
	public int RedCrystals
	{
		get
		{
			return this._redCrystals;
		}
		private set
		{
			this._redCrystals = value;
			if (this._redCrystals < 0)
			{
				this._redCrystals = 0;
			}
		}
	}

	// Token: 0x17000C18 RID: 3096
	// (get) Token: 0x06006A14 RID: 27156 RVA: 0x001EF5A0 File Offset: 0x001ED7A0
	// (set) Token: 0x06006A15 RID: 27157 RVA: 0x001EF5A8 File Offset: 0x001ED7A8
	public int BlueCrystals
	{
		get
		{
			return this._blueCrystals;
		}
		private set
		{
			this._blueCrystals = value;
			if (this._blueCrystals < 0)
			{
				this._blueCrystals = 0;
			}
		}
	}

	// Token: 0x17000C19 RID: 3097
	// (get) Token: 0x06006A16 RID: 27158 RVA: 0x001EF5C4 File Offset: 0x001ED7C4
	public int MicroSeriesMaxCoins
	{
		get
		{
			return this._microSeriesMaxCoins;
		}
	}

	// Token: 0x17000C1A RID: 3098
	// (get) Token: 0x06006A17 RID: 27159 RVA: 0x001EF5CC File Offset: 0x001ED7CC
	public int MicroSeriesMaxCoinsPerSession
	{
		get
		{
			return this._microSeriesMaxCoinsPerSession;
		}
	}

	// Token: 0x17000C1B RID: 3099
	// (get) Token: 0x06006A18 RID: 27160 RVA: 0x001EF5D4 File Offset: 0x001ED7D4
	public bool MicroSeriesPlayed
	{
		get
		{
			return this._microSeriesPlayed;
		}
	}

	// Token: 0x17000C1C RID: 3100
	// (get) Token: 0x06006A19 RID: 27161 RVA: 0x001EF5DC File Offset: 0x001ED7DC
	// (set) Token: 0x06006A1A RID: 27162 RVA: 0x001EF5E4 File Offset: 0x001ED7E4
	public bool MicroSeriesReviveShareAvailable
	{
		get
		{
			return this._microSeriesReviveShareAvailable;
		}
		set
		{
			this._microSeriesReviveShareAvailable = value;
		}
	}

	// Token: 0x06006A1B RID: 27163 RVA: 0x001EF5F0 File Offset: 0x001ED7F0
	public bool CheckDragonFirstDragonCap(int minLevel, int dragonId)
	{
		DragonUserState dragonOwnedById = this.GetDragonOwnedById(dragonId);
		DragonData dragonById = GameData.Instance.GetDragonById(dragonOwnedById.Id);
		return dragonOwnedById != null && dragonById.StartLevel <= minLevel && dragonOwnedById.CapEvolution == 0 && dragonById.IsPremium;
	}

	// Token: 0x06006A1C RID: 27164 RVA: 0x001EF63C File Offset: 0x001ED83C
	public bool SkipDragonEvolve(int minLevel)
	{
		bool result = false;
		Dictionary<int, DragonUserState>.Enumerator enumerator = this.GetDragonsOwned.GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<int, DragonUserState> keyValuePair = enumerator.Current;
			DragonUserState value = keyValuePair.Value;
			DragonData dragonById = GameData.Instance.GetDragonById(value.Id);
			int capEvolution = value.CapEvolution;
			int tierIdBylevel = GameData.Instance.GetTierIdBylevel(dragonById.StartLevel);
			if (capEvolution != tierIdBylevel)
			{
				result = true;
				break;
			}
		}
		enumerator.Dispose();
		return result;
	}

	// Token: 0x06006A1D RID: 27165 RVA: 0x001EF6C0 File Offset: 0x001ED8C0
	public bool CheckAnyDragonCanUpgrade()
	{
		bool result = false;
		foreach (KeyValuePair<int, DragonUserState> keyValuePair in this._dragons)
		{
			if (this.CheckDragonCanUpgrade(keyValuePair.Value.Id))
			{
				result = true;
			}
		}
		return result;
	}

	// Token: 0x06006A1E RID: 27166 RVA: 0x001EF73C File Offset: 0x001ED93C
	public bool CheckDragonCanUpgrade(int dragonID)
	{
		bool result = false;
		DragonUserState dragonOwnedById = this.GetDragonOwnedById(dragonID);
		float num = (float)dragonOwnedById.GetNextLevelExperience() / 2f;
		if (!dragonOwnedById.MaxLevel && (float)this.Coins >= num)
		{
			result = true;
		}
		return result;
	}

	// Token: 0x17000C1D RID: 3101
	// (get) Token: 0x06006A1F RID: 27167 RVA: 0x001EF77C File Offset: 0x001ED97C
	public float FreeGachaAvailableTimeLeft
	{
		get
		{
			if (this.FreeGachaAvailable)
			{
				return 0f;
			}
			double asDouble = GameData.Instance.GetGlobalGachaByKey("free_gacha_try_cooldown", "0").AsDouble;
			return (float)(asDouble - (TimeEx.GetTimeStampD() - this._freeGatchaGivenTS));
		}
	}

	// Token: 0x17000C1E RID: 3102
	// (get) Token: 0x06006A20 RID: 27168 RVA: 0x001EF7C4 File Offset: 0x001ED9C4
	public bool FreeGachaAvailable
	{
		get
		{
			double asDouble = GameData.Instance.GetGlobalGachaByKey("free_gacha_try_cooldown", "0").AsDouble;
			return TimeEx.GetTimeStampD() - this._freeGatchaGivenTS > asDouble;
		}
	}

	// Token: 0x17000C1F RID: 3103
	// (get) Token: 0x06006A21 RID: 27169 RVA: 0x001EF7FC File Offset: 0x001ED9FC
	public float ViralGachaAvailableTimeLeft
	{
		get
		{
			double asDouble = GameData.Instance.GetViralityGlobalByKey("social_gift_cooldown", "72000").AsDouble;
			return (float)(asDouble - (TimeEx.GetTimeStampD() - this._viralGatchaGivenTS));
		}
	}

	// Token: 0x17000C20 RID: 3104
	// (get) Token: 0x06006A23 RID: 27171 RVA: 0x001EF840 File Offset: 0x001EDA40
	// (set) Token: 0x06006A22 RID: 27170 RVA: 0x001EF834 File Offset: 0x001EDA34
	public bool ViralGachaAvailable
	{
		get
		{
			return this._viralGatchaAvailable;
		}
		set
		{
			this._viralGatchaAvailable = value;
		}
	}

	// Token: 0x17000C21 RID: 3105
	// (get) Token: 0x06006A24 RID: 27172 RVA: 0x001EF848 File Offset: 0x001EDA48
	public bool FreeGachaIsUnlocked
	{
		get
		{
			return GameData.Instance.GetGlobalGachaByKey("level_to_unlock_free_gacha", "0").AsInt <= this.MaxLevelCompleted;
		}
	}

	// Token: 0x17000C22 RID: 3106
	// (get) Token: 0x06006A25 RID: 27173 RVA: 0x001EF87C File Offset: 0x001EDA7C
	// (set) Token: 0x06006A26 RID: 27174 RVA: 0x001EF884 File Offset: 0x001EDA84
	public int Keys
	{
		get
		{
			return this._keys;
		}
		private set
		{
			this._keys = value;
			if (this._keys < 0)
			{
				this._keys = 0;
			}
		}
	}

	// Token: 0x17000C23 RID: 3107
	// (get) Token: 0x06006A27 RID: 27175 RVA: 0x001EF8A0 File Offset: 0x001EDAA0
	public bool AttackLearned
	{
		get
		{
			return this._attackLearned;
		}
	}

	// Token: 0x17000C24 RID: 3108
	// (get) Token: 0x06006A28 RID: 27176 RVA: 0x001EF8A8 File Offset: 0x001EDAA8
	public int CurrentDragonID
	{
		get
		{
			return this._currentDragonId;
		}
	}

	// Token: 0x17000C25 RID: 3109
	// (get) Token: 0x06006A29 RID: 27177 RVA: 0x001EF8B0 File Offset: 0x001EDAB0
	public GameObject PlayerDragon
	{
		get
		{
			return this._userDragonLock;
		}
	}

	// Token: 0x06006A2A RID: 27178 RVA: 0x001EF8B8 File Offset: 0x001EDAB8
	public List<DragonUserState> GetOwnedDragonsBySpecialSkill(LevelData levelData)
	{
		List<DragonUserState> list = new List<DragonUserState>();
		int skillBasedLevel = (int)levelData.DragonRequirements.SkillBasedLevel;
		Dictionary<int, DragonUserState>.Enumerator enumerator = this._dragons.GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<int, DragonUserState> keyValuePair = enumerator.Current;
			DragonUserState value = keyValuePair.Value;
			if (value.DragonDataRef.SpecialSkillId == skillBasedLevel)
			{
				list.Add(value);
			}
		}
		enumerator.Dispose();
		return list;
	}

	// Token: 0x17000C26 RID: 3110
	// (get) Token: 0x06006A2B RID: 27179 RVA: 0x001EF928 File Offset: 0x001EDB28
	public static UserState Instance
	{
		get
		{
			if (UserState._instance == null)
			{
				Debug.LogError("UserState : Bad access to noninitalized instance.");
			}
			return UserState._instance;
		}
	}

	// Token: 0x17000C27 RID: 3111
	// (get) Token: 0x06006A2C RID: 27180 RVA: 0x001EF944 File Offset: 0x001EDB44
	public static bool IsValid
	{
		get
		{
			return UserState._instance != null;
		}
	}

	// Token: 0x06006A2D RID: 27181 RVA: 0x001EF954 File Offset: 0x001EDB54
	public void AdminSave()
	{
		UserState.Save(this, true);
	}

	// Token: 0x06006A2E RID: 27182 RVA: 0x001EF960 File Offset: 0x001EDB60
	private static void Save(UserState state, bool forceSend)
	{
		if (!UserState.SyncEnabled)
		{
			return;
		}
		Attr args = state.Serialize();
		CommandHelper.AddUserStateCommand(args, forceSend);
	}

	// Token: 0x06006A2F RID: 27183 RVA: 0x001EF988 File Offset: 0x001EDB88
	public Attr Serialize()
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("_userName", this._userName);
		attrDic.SetValue("_firstSession", this._firstSession);
		attrDic.SetValue("_currentLevelId", this._currentLevelId);
		attrDic.SetValue("_maxLevelReached", this._maxLevelReached);
		attrDic.SetValue("_maxLevelCompleted", this._maxLevelCompleted);
		attrDic.SetValue("_scoreCoins", this._scoreCoins);
		attrDic.SetValue("_scoreMP", this._scoreMP);
		attrDic.SetValue("_lives", this._lives);
		attrDic.SetValue("_lifeLostTime", this._lifeLostTime);
		attrDic.SetValue("_energy", this._energy);
		attrDic.SetValue("_energyLostTime", this._energyLostTime);
		attrDic.SetValue("_coins", this._coins);
		attrDic.SetValue("_gems", this._gems);
		attrDic.SetValue("_keys", this._keys);
		attrDic.SetValue("_currentDragonId", this._currentDragonId);
		attrDic.SetValue("_attackLearned", this._attackLearned);
		attrDic.Set("_dragons", AttrHelper.Serialize(this._dragons));
		attrDic.Set("_dragonskins", AttrHelper.Serialize(this._dragonskins));
		attrDic.Set("_dragonsUnlocked", AttrHelper.Serialize(this._dragonsUnlocked));
		attrDic.SetValue("_versionNumber", this._versionNumber);
		attrDic.Set("_items", AttrHelper.Serialize(this._itemsOwned));
		attrDic.Set("_tutorials", AttrHelper.Serialize(this._tutorials));
		attrDic.Set("_tutorialCompleted", AttrHelper.Serialize(this._tutorialCompleted));
		attrDic.Set("_cinematicsNodeMap", AttrHelper.Serialize(this._cinematicByEpisode));
		attrDic.SetValue("_numberOfFailsInMaxLevel", this._numberOfFailsInMaxLevel);
		attrDic.SetValue("_lastRatedVersion", this._lastRatedVersion);
		attrDic.SetValue("_lastUnhappyVersion", this._lastUnhappyVersion);
		attrDic.SetValue("_lastRateTime", this._lastRateTime);
		attrDic.SetValue("_lastTimeRecommendedFacebookConnect", this._lastTimeRecommendedFacebookConnect);
		attrDic.SetValue("_lastUpgradeTime", this._lastUpgradeTime);
		attrDic.SetValue("_redCrystals", this._redCrystals);
		attrDic.SetValue("_blueCrystals", this._blueCrystals);
		attrDic.SetValue("_softGatchaGivenTS", this._freeGatchaGivenTS);
		attrDic.SetValue("_viralGatchaGivenTS", this._viralGatchaGivenTS);
		attrDic.SetValue("_viralGatchaAvailable", this._viralGatchaAvailable);
		attrDic.SetValue("MicroserieMaxCoins", this._microSeriesMaxCoins);
		attrDic.SetValue("MicroserieMaxCoinsPerSession", this._microSeriesMaxCoinsPerSession);
		attrDic.SetValue("_microseriesStartTimeStamp", this._microSeriesStartTimeStamp);
		attrDic.Set("MicroseriesWayPoints", AttrHelper.Serialize(this._microSeriesWayPoints));
		attrDic.SetValue("MicroSeriesPlayed", this._microSeriesPlayed);
		attrDic.SetValue("MicroSeriesShareRevive", this._microSeriesReviveShareAvailable);
		attrDic.Set("GameModes", AttrHelper.Serialize(this._gameModes));
		attrDic.Set("Episodes", AttrHelper.Serialize(this._episodes));
		attrDic.SetValue("_givenFacebookGift", this._givenFacebookGift);
		attrDic.Set("VideoAds", this._videoAds.Serialize());
		attrDic.SetValue("StartOfferTS", this.StartOfferTS);
		attrDic.SetValue("OfferPayedTS", this.OfferPayedTS);
		attrDic.SetValue("RewardAccumulative", this._microSerieAccumulativeReward);
		return attrDic;
	}

	// Token: 0x06006A30 RID: 27184 RVA: 0x001EFD34 File Offset: 0x001EDF34
	public void SaveState(bool forceSend)
	{
		UserState.Save(this, forceSend);
	}

	// Token: 0x06006A31 RID: 27185 RVA: 0x001EFD40 File Offset: 0x001EDF40
	private static UserState CreateEmptyUser()
	{
		return new UserState();
	}

	// Token: 0x06006A32 RID: 27186 RVA: 0x001EFD48 File Offset: 0x001EDF48
	public static void ResetUserState()
	{
		UserState.SetupInstance(UserState.CreateEmptyUser());
		UserState._instance.UpdatePlayerDragonAssetRefLock();
		UserState._instance.InitFakeFriends();
		if (PlayerPrefs.HasKey("SaveUserStateForItems"))
		{
			PlayerPrefs.DeleteKey("SaveUserStateForItems");
		}
	}

	// Token: 0x06006A33 RID: 27187 RVA: 0x001EFD8C File Offset: 0x001EDF8C
	private static void SetupInstance(UserState instance)
	{
		UserState._instance = instance;
		UserState.Patch(UserState._instance);
	}

	// Token: 0x06006A34 RID: 27188 RVA: 0x001EFDA0 File Offset: 0x001EDFA0
	private static UserState LoadFromFile()
	{
		Debug.LogError("User State : Load from file should happen only in editor, in scene play mode");
		if (File.Exists(UserState._pathUserStateJsonFile))
		{
			string data = File.ReadAllText(UserState._pathUserStateJsonFile);
			Attr attr = new JsonAttrParser().ParseString(data);
			return UserState.Deserialize(attr.AsDic);
		}
		return UserState.CreateEmptyUser();
	}

	// Token: 0x06006A35 RID: 27189 RVA: 0x001EFDF0 File Offset: 0x001EDFF0
	public static void Load(AttrDic node)
	{
		UserState.SetupInstance(UserState.Deserialize(node));
		UserState._instance.UpdateLifeValue();
		UserState._instance.InitFakeFriends();
		UserState.SyncEnabled = true;
		TutorialManager.Instance.Reload(UserState._instance);
		if (!GameData.Instance.IsShopOfferActive())
		{
			GameData.Instance.OfferManager.CheckIfActive();
		}
		GameData.Instance.ProgressiveInviteManager.OnUserStateLoaded(UserState._instance);
	}

	// Token: 0x06006A36 RID: 27190 RVA: 0x001EFE64 File Offset: 0x001EE064
	public void LoadDragonReference()
	{
		UserState._instance.UpdatePlayerDragonAssetRefLock();
	}

	// Token: 0x06006A37 RID: 27191 RVA: 0x001EFE70 File Offset: 0x001EE070
	public static void LoadTournamentInfo(string nodeInfo)
	{
		if (UserState._instance == null)
		{
			Debug.LogError("UserState : Bad access to noninitalized instance.");
			return;
		}
		UserState.ParseTournamentInfo(UserState._instance, nodeInfo);
	}

	// Token: 0x06006A38 RID: 27192 RVA: 0x001EFEA0 File Offset: 0x001EE0A0
	public static void LoadSingleTournamentInfo(string nodeInfo)
	{
		if (UserState._instance == null)
		{
			Debug.LogError("UserState : Bad access to noninitalized instance.");
			return;
		}
		UserState.ParseSingleTournamentInfo(UserState._instance, nodeInfo);
	}

	// Token: 0x06006A39 RID: 27193 RVA: 0x001EFED0 File Offset: 0x001EE0D0
	private static void ParseSingleTournamentInfo(UserState userState, string nodeInfo)
	{
		AttrDic asDic = new JsonAttrParser().ParseString(nodeInfo).AsDic;
		AttrDic asDic2 = asDic["tournament_info"].AsDic;
		string value = string.Empty;
		float num = 0f;
		if (asDic2.ContainsKey("tournament_id"))
		{
			value = asDic2["tournament_id"].AsValue.ToString();
		}
		if (asDic2.ContainsKey("remaining_seconds"))
		{
			num = asDic2["remaining_seconds"].AsValue.ToFloat();
		}
		GameData.Instance.SetCurrentTournament(string.Empty, 0f);
		if (!string.IsNullOrEmpty(value) && num > 0f)
		{
			GameData.Instance.SetCurrentTournament(value, num);
		}
	}

	// Token: 0x06006A3A RID: 27194 RVA: 0x001EFF90 File Offset: 0x001EE190
	private static void ParseTournamentInfo(UserState userState, string nodeInfo)
	{
		AttrDic asDic = new JsonAttrParser().ParseString(nodeInfo).AsDic;
		if (asDic.Count > 0)
		{
			string value = string.Empty;
			float num = 0f;
			if (asDic.ContainsKey("current_id"))
			{
				value = asDic["current_id"].AsValue.ToString();
			}
			if (asDic.ContainsKey("remaining_seconds"))
			{
				num = asDic["remaining_seconds"].AsValue.ToFloat();
			}
			GameData.Instance.SetCurrentTournament(string.Empty, 0f);
			if (!string.IsNullOrEmpty(value) && num > 0f)
			{
				GameData.Instance.SetCurrentTournament(value, num);
			}
			if (asDic.ContainsKey("next_id"))
			{
				GameData.Instance.SetNextTournament(asDic["next_id"].AsValue.ToString());
			}
			if (asDic.ContainsKey("previous_id"))
			{
				GameData.Instance.SetPreviousTournament(asDic["previous_id"].AsValue.ToString());
			}
			if (asDic.ContainsKey("category"))
			{
				userState._currentTournamentCategory = (int)UserState.GetCategoryFromString(asDic["category"].AsValue.ToString());
			}
			userState._previousTournamentCategory = 0;
			if (asDic.ContainsKey("previous_category"))
			{
				userState._previousTournamentCategory = (int)UserState.GetCategoryFromString(asDic["previous_category"].AsValue.ToString());
			}
			userState._multiplayerWinsInARow = 0;
			if (asDic.ContainsKey("win_streak"))
			{
				int multiplayerWinsInARow = asDic["win_streak"].AsValue.ToInt();
				userState._multiplayerWinsInARow = multiplayerWinsInARow;
			}
			GameData.Instance.ResetAllGoals();
			if (asDic.ContainsKey("goals"))
			{
				AttrList asList = asDic["goals"].AsList;
				foreach (Attr attr in asList)
				{
					string id = attr.AsDic["id"].AsValue.ToString();
					IEnumerator<Attr> enumerator;
					int progress = enumerator.Current.AsDic["progression"].AsValue.ToInt();
					GameData.Instance.InitializeTournamentGoalProgress(id, progress);
				}
			}
		}
	}

	// Token: 0x06006A3B RID: 27195 RVA: 0x001F01DC File Offset: 0x001EE3DC
	private static MPCategory GetCategoryFromString(string text)
	{
		switch (text)
		{
		case "bronze":
			return MPCategory.BRONZE;
		case "silver":
			return MPCategory.SILVER;
		case "gold":
			return MPCategory.GOLD;
		}
		return MPCategory.BRONZE;
	}

	// Token: 0x06006A3C RID: 27196 RVA: 0x001F025C File Offset: 0x001EE45C
	private void UpdatePlayerDragonAssetRefLock()
	{
		try
		{
			if (this._userDragonLock != null)
			{
				UnityEngine.Object.Destroy(this._userDragonLock);
			}
			this._userDragonLock = (UnityEngine.Object.Instantiate(ResourcesEx.Load(GameData.Instance.GetDragonById(this.CurrentDragonID).PrefabName)) as GameObject);
			this._userDragonLock.name = "UserPrefabAssetReference";
			this._userDragonLock.SetActive(false);
			UnityEngine.Object.DontDestroyOnLoad(this._userDragonLock);
			SkinEffect component = this._userDragonLock.GetComponent<SkinEffect>();
			if (component != null)
			{
				component.LoadDefaultShader = true;
				component.ApplySkin(this.CurrentDragonID, this.GetCurrentSelectedSkin(), 1);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	// Token: 0x06006A3D RID: 27197 RVA: 0x001F0338 File Offset: 0x001EE538
	public bool IsDragonPlayerLoaded()
	{
		if (this._userDragonLock != null)
		{
			PrefabReferenceComponent componentInChildrenRecursive = PrototypeHelper.GetComponentInChildrenRecursive<PrefabReferenceComponent>(this._userDragonLock.transform);
			return !(componentInChildrenRecursive != null) || componentInChildrenRecursive.IsAssetLoaded;
		}
		return false;
	}

	// Token: 0x06006A3E RID: 27198 RVA: 0x001F0380 File Offset: 0x001EE580
	public void UseFreeSofGachaTries()
	{
		this._freeGatchaGivenTS = TimeEx.GetTimeStampD();
	}

	// Token: 0x06006A3F RID: 27199 RVA: 0x001F0390 File Offset: 0x001EE590
	public void UseViralGachaTries()
	{
		this._viralGatchaAvailable = false;
		this._viralGatchaGivenTS = TimeEx.GetTimeStampD();
	}

	// Token: 0x06006A40 RID: 27200 RVA: 0x001F03A4 File Offset: 0x001EE5A4
	public string PlayerDragonError()
	{
		if (this._userDragonLock != null)
		{
			PrefabReferenceComponent componentInChildrenRecursive = PrototypeHelper.GetComponentInChildrenRecursive<PrefabReferenceComponent>(this._userDragonLock.transform);
			if (componentInChildrenRecursive != null)
			{
				return componentInChildrenRecursive.Error;
			}
		}
		return "Player Dragon Game Object Not Found";
	}

	// Token: 0x06006A41 RID: 27201 RVA: 0x001F03EC File Offset: 0x001EE5EC
	private static UserState Deserialize(AttrDic node)
	{
		return new UserState(node);
	}

	// Token: 0x06006A42 RID: 27202 RVA: 0x001F03F4 File Offset: 0x001EE5F4
	private static void Patch(UserState userState)
	{
		UserState.PatchDragons(userState, UserState._instance._versionNumber);
		UserState.PatchEvolutionDragon(userState);
		UserState.PatchSkinsOwnedDragon(userState, UserState._instance._versionNumber);
		UserState.PatchGameModes(userState, UserState._instance._versionNumber);
		UserState.PatchFirstEpisode(userState, UserState._instance._versionNumber);
		UserState.PatchCampaigns(userState, UserState._instance._versionNumber);
		UserState.PatchDragonsUnlocked(userState, UserState._instance._versionNumber);
		UserState.PatchDragonsLevels(userState, UserState._instance._versionNumber);
		UserState.PatchDragonsSkins(userState, UserState._instance._versionNumber);
		UserState.PatchTutorials(userState, UserState._instance._versionNumber);
		UserState.PatchDialogsNodeMap(userState, UserState._instance._versionNumber);
		UserState.PatchBlueCrystals(userState, UserState._instance._versionNumber);
		UserState.PatchXpPotionsCrystals(userState, UserState._instance._versionNumber);
		UserState.PatchBossUnlocked(userState, UserState._instance._versionNumber);
		UserState.PatchFastTRack(userState, UserState._instance._versionNumber);
		userState._versionNumber = 3.2f;
	}

	// Token: 0x06006A43 RID: 27203 RVA: 0x001F04F4 File Offset: 0x001EE6F4
	private static void PatchFirstEpisode(UserState userState, float versionNumber)
	{
		UserState.PatchFirstEpisode(userState);
	}

	// Token: 0x06006A44 RID: 27204 RVA: 0x001F04FC File Offset: 0x001EE6FC
	private static void PatchFirstEpisode(UserState userState)
	{
		if (userState._episodes != null)
		{
			CampaignPhaseUserState campaignPhaseUserState = null;
			GlobalData globalByKey = GameData.Instance.GetGlobalByKey("first_session_tutorial", "0");
			if (globalByKey == null)
			{
				return;
			}
			int num = (int)GameData.Instance.GetGlobalSettingsByKey("level_return_episode_1", 5f);
			int num2 = (int)GameData.Instance.GetGlobalSettingsByKey("min_level_to_return_episode_1", 5f);
			int num3 = (int)GameData.Instance.GetGlobalSettingsByKey("max_level_to_return_episode_1", 7f);
			int num4 = num - 1;
			LevelData levelById = GameData.Instance.GetLevelById(num);
			if (levelById != null)
			{
				num4 = levelById.lvlRequirement;
			}
			userState._episodes.TryGetValue(globalByKey.AsString, out campaignPhaseUserState);
			if (campaignPhaseUserState != null)
			{
				bool forceUnlock = campaignPhaseUserState.MaxLevelReached >= num2 && !campaignPhaseUserState.IsComplete;
				campaignPhaseUserState.ForceLevel(num, num3, num4, forceUnlock);
				if (userState._maxLevelReached <= num3 && userState._maxLevelReached > num2)
				{
					userState._maxLevelReached = num;
					userState._maxLevelCompleted = num4;
				}
			}
		}
	}

	// Token: 0x06006A45 RID: 27205 RVA: 0x001F0600 File Offset: 0x001EE800
	private static void PatchRemoveNodes(UserState userState, float versionNumber)
	{
		UserState.PatchRemoveNodes(userState);
	}

	// Token: 0x06006A46 RID: 27206 RVA: 0x001F0608 File Offset: 0x001EE808
	private static bool NeedForceUnlock(CampaignPhaseUserState campaignPhaseUserState, UpdateNodesNextVersionData nodeToUpdate)
	{
		return !campaignPhaseUserState.IsComplete && campaignPhaseUserState.MaxLevelReached >= nodeToUpdate.LevelNew;
	}

	// Token: 0x06006A47 RID: 27207 RVA: 0x001F0634 File Offset: 0x001EE834
	private static void PatchRemoveNodes(UserState userState)
	{
		List<UpdateNodesNextVersionData> updateNodes = GameData.Instance.GetUpdateNodes();
		List<CampaignPhaseUserState> list = new List<CampaignPhaseUserState>();
		for (int i = 0; i < updateNodes.Count; i++)
		{
			UpdateNodesNextVersionData updateNodesNextVersionData = updateNodes[i];
			if (userState._episodes.ContainsKey(updateNodesNextVersionData.EpisodeId))
			{
				CampaignPhaseUserState campaignPhaseUserState = userState._episodes[updateNodesNextVersionData.EpisodeId];
				if (campaignPhaseUserState.Levels.ContainsKey(updateNodesNextVersionData.LevelToRemove))
				{
					if (!list.Contains(campaignPhaseUserState))
					{
						list.Add(campaignPhaseUserState);
					}
					bool forceUnlock = UserState.NeedForceUnlock(campaignPhaseUserState, updateNodesNextVersionData);
					campaignPhaseUserState.UpdateLevel(updateNodesNextVersionData.LevelToRemove, updateNodesNextVersionData.Action, updateNodesNextVersionData.LevelNew, forceUnlock);
				}
			}
		}
		bool flag = GameData.Instance.GetAnyLevelById(GAMEMODE.EPISODE, userState._maxLevelCompleted) != null;
		bool flag2 = GameData.Instance.GetAnyLevelById(GAMEMODE.EPISODE, userState._currentLevelId) != null;
		bool flag3 = GameData.Instance.GetAnyLevelById(GAMEMODE.EPISODE, userState._maxLevelReached) != null;
		if (!userState.FirstSession)
		{
			if (!flag2)
			{
				userState._currentLevelId = -1;
			}
			if (!flag3)
			{
				userState._maxLevelReached = -1;
			}
			if (!flag)
			{
				userState._maxLevelCompleted = 0;
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			CampaignPhaseUserState campaignPhaseUserState2 = list[j];
			ContainerLevelData containerLevel = GameData.Instance.GetContainerLevel(GAMEMODE.EPISODE);
			if (campaignPhaseUserState2.IsAvailable)
			{
				campaignPhaseUserState2.RecalculateMaxLevelReachedAndCurrentLevel(userState, containerLevel);
			}
		}
	}

	// Token: 0x06006A48 RID: 27208 RVA: 0x001F07B4 File Offset: 0x001EE9B4
	private static void PatchSkinsOwnedDragon(UserState userState, float versionNumber)
	{
		if (versionNumber < 3.2f)
		{
			UserState.MoveDragonOwnedToSkinsUserState(userState._dragons, ref userState._dragonskins);
		}
	}

	// Token: 0x06006A49 RID: 27209 RVA: 0x001F07D4 File Offset: 0x001EE9D4
	private static void PatchDialogsNodeMap(UserState userState, float versionNumber)
	{
		if (versionNumber < 3.2f && (userState._cinematicByEpisode == null || userState._cinematicByEpisode.Count == 0))
		{
			UserState.InitBosses(ref userState._cinematicByEpisode);
		}
	}

	// Token: 0x06006A4A RID: 27210 RVA: 0x001F0808 File Offset: 0x001EEA08
	private static void PatchTutorials(UserState userState, float version)
	{
		if (version < 3.2f && userState._tutorials == null)
		{
			UserState.InitTutorials(ref userState._tutorials);
		}
		if (userState._tutorialCompleted == null)
		{
			userState._tutorialCompleted = new List<int>();
		}
		for (int i = 0; i < GameData.Instance.CountTutorialConfigsData(); i++)
		{
			bool flag = true;
			int idRootTutorial = GameData.Instance.GetTutorialConfigDataById(i).IdRootTutorial;
			for (int j = 0; j < userState._tutorialCompleted.Count; j++)
			{
				if (userState._tutorialCompleted[j] == idRootTutorial)
				{
					flag = false;
					break;
				}
			}
			if (flag && !userState._tutorials.Contains(idRootTutorial))
			{
				userState._tutorials.Add(idRootTutorial);
			}
		}
	}

	// Token: 0x06006A4B RID: 27211 RVA: 0x001F08D4 File Offset: 0x001EEAD4
	private static void PatchDragonsUnlocked(UserState userState, float version)
	{
		if (userState._dragonsUnlocked == null)
		{
			userState._dragonsUnlocked = new List<int>();
		}
	}

	// Token: 0x06006A4C RID: 27212 RVA: 0x001F08EC File Offset: 0x001EEAEC
	private static void PatchDragons(UserState userState, float version)
	{
		if (version.Equals(1.5f) && (userState._dragons == null || userState._dragons.Count.Equals(0)))
		{
			UserState.InitDragons(ref userState._dragons);
		}
	}

	// Token: 0x06006A4D RID: 27213 RVA: 0x001F093C File Offset: 0x001EEB3C
	private static void PatchEvolutionDragon(UserState userState)
	{
		foreach (KeyValuePair<int, DragonUserState> keyValuePair in userState._dragons)
		{
			userState.UpdateDragonEvolution(keyValuePair.Value);
		}
	}

	// Token: 0x06006A4E RID: 27214 RVA: 0x001F09A8 File Offset: 0x001EEBA8
	private void UpdateDragonEvolution(DragonUserState dUS)
	{
		int tierIdBylevel = GameData.Instance.GetTierIdBylevel(dUS.Level);
		if (tierIdBylevel > dUS.CapEvolution)
		{
			dUS.ForceIncreaseDragonEvolution(tierIdBylevel);
		}
	}

	// Token: 0x06006A4F RID: 27215 RVA: 0x001F09DC File Offset: 0x001EEBDC
	private static void PatchDragonsLevels(UserState userState, float version)
	{
		if (version < 3.2f)
		{
			foreach (KeyValuePair<int, DragonUserState> keyValuePair in userState._dragons)
			{
				int maxLevel = keyValuePair.Value.DragonDataRef.MaxLevel;
				int num = Mathf.Min(keyValuePair.Value.LevelLegacy, maxLevel);
				for (int i = 1; i < num; i++)
				{
					keyValuePair.Value.AddExperience(GameData.Instance.DragonLevelExperience.GetExpNeededForLevel(i));
				}
			}
		}
	}

	// Token: 0x06006A50 RID: 27216 RVA: 0x001F0AA0 File Offset: 0x001EECA0
	private static void PatchResourcesGameMode(UserState userState, GAMEMODE gameMode, GameResourcesManager.ResourceType resourceTypeOri, GameResourcesManager.ResourceType resourceTypeDest)
	{
		if (gameMode == GAMEMODE.EPISODE)
		{
			UserState.PatchResourcesGameModeLevel(ref userState._episodes, resourceTypeOri, resourceTypeDest);
		}
	}

	// Token: 0x06006A51 RID: 27217 RVA: 0x001F0AD0 File Offset: 0x001EECD0
	private static void PatchResourcesGameModeLevel(ref Dictionary<string, CampaignPhaseUserState> campaign, GameResourcesManager.ResourceType resourceTypeOri, GameResourcesManager.ResourceType resourceTypeDest)
	{
		foreach (KeyValuePair<string, CampaignPhaseUserState> keyValuePair in campaign)
		{
			if (keyValuePair.Value.IsAvailable)
			{
				foreach (KeyValuePair<int, LevelUserState> keyValuePair2 in keyValuePair.Value.Levels)
				{
					if (keyValuePair2.Value.IsComplete)
					{
						List<int> itemsCollectedByResource = keyValuePair2.Value.GetItemsCollectedByResource(resourceTypeOri);
						if (itemsCollectedByResource != null && itemsCollectedByResource.Count > 0)
						{
							if (resourceTypeDest != GameResourcesManager.ResourceType.NONE)
							{
								foreach (int id in itemsCollectedByResource)
								{
									keyValuePair2.Value.AddItemPickedToCollected(resourceTypeDest, id);
								}
							}
							keyValuePair2.Value.RemoveResource(resourceTypeOri);
						}
					}
				}
			}
		}
	}

	// Token: 0x06006A52 RID: 27218 RVA: 0x001F0C34 File Offset: 0x001EEE34
	private static void PatchBlueCrystals(UserState userState, float versionNumber)
	{
		if (versionNumber < 3.2f)
		{
			userState.RedCrystals += userState.BlueCrystals;
			userState.BlueCrystals = 0;
			UserState.PatchResourcesGameMode(userState, GAMEMODE.EPISODE, GameResourcesManager.ResourceType.BLUE_CRYSTAL, GameResourcesManager.ResourceType.RED_CRYSTAL);
		}
	}

	// Token: 0x06006A53 RID: 27219 RVA: 0x001F0C74 File Offset: 0x001EEE74
	private static void PatchXpPotionsCrystals(UserState userState, float versionNumber)
	{
		if (versionNumber < 3.2f)
		{
			UserState.PatchResourcesGameMode(userState, GAMEMODE.EPISODE, GameResourcesManager.ResourceType.POTION_EXPERIENCE, GameResourcesManager.ResourceType.NONE);
		}
	}

	// Token: 0x06006A54 RID: 27220 RVA: 0x001F0C8C File Offset: 0x001EEE8C
	private static void PatchDragonsSkins(UserState userState, float versionNumber)
	{
		if (userState._dragonskins == null)
		{
			userState._dragonskins = new Dictionary<int, DragonSkinsUserState>();
		}
	}

	// Token: 0x06006A55 RID: 27221 RVA: 0x001F0CA4 File Offset: 0x001EEEA4
	private static void PatchGameModes(UserState userState, float versionNumber)
	{
		for (int i = 0; i < GameData.Instance.GetGameModes().Count; i++)
		{
			GameModeData gameModeData = GameData.Instance.GetGameModes()[i];
			if (gameModeData != null && gameModeData.HasGameState && !userState._gameModes.ContainsKey(gameModeData.Type.ToString()))
			{
				userState._gameModes.Add(gameModeData.Type.ToString(), new GameModeUserState());
			}
		}
		if (userState._gameModes.ContainsKey(GAMEMODE.MP_TOURNAMENT.ToString()) && userState._gameModes[GAMEMODE.MP_TOURNAMENT.ToString()].IsUnlocked && userState._gameModes.ContainsKey(GAMEMODE.MULTIPLAYER.ToString()))
		{
			userState._gameModes[GAMEMODE.MULTIPLAYER.ToString()].Unlock();
			userState._gameModes[GAMEMODE.MULTIPLAYER.ToString()].ProcessStatusChanged();
		}
		string key = GAMEMODE.EPISODE.ToString();
		if (userState._gameModes.ContainsKey(key))
		{
			userState._gameModes[key].Unlock();
			userState._gameModes[key].ProcessStatusChanged();
		}
		foreach (KeyValuePair<string, CampaignPhaseData> keyValuePair in GameData.Instance.Episodes)
		{
			if (userState._episodes != null && userState._episodes.ContainsKey(keyValuePair.Value.Id) && userState._episodes[keyValuePair.Value.Id].IsComplete && keyValuePair.Value.GameModesToUnlock != null && keyValuePair.Value.GameModesToUnlock.Count > 0)
			{
				foreach (string key2 in keyValuePair.Value.GameModesToUnlock)
				{
					if (userState._gameModes[key2].IsLocked)
					{
						userState._gameModes[key2].Unlock();
						userState._gameModes[key2].ProcessStatusChanged();
					}
				}
			}
		}
	}

	// Token: 0x06006A56 RID: 27222 RVA: 0x001F0F5C File Offset: 0x001EF15C
	private static void PatchCampaigns(UserState userState, float versionNumber)
	{
		GameData.Instance.GameMode = GAMEMODE.EPISODE;
		UserState.PatchCampaign(ref userState._episodes, GameData.Instance.Episodes, GameData.Instance.LevelsEpisodes);
		GameData.Instance.GameMode = GAMEMODE.EPISODE;
		UserState.PatchRemoveNodes(userState, versionNumber);
		GameData.Instance.GameMode = GAMEMODE.EPISODE;
		UserState.PatchUnlockCampaign(userState, userState._episodes, GameData.Instance.Episodes, GameData.Instance.LevelsEpisodes);
		GameData.Instance.GameMode = GAMEMODE.EPISODE;
		UserState.PatchPremiumCampaign(versionNumber, "episode_10", userState._episodes, GameData.Instance.Episodes);
		GameData.Instance.GameMode = GAMEMODE.NONE;
	}

	// Token: 0x06006A57 RID: 27223 RVA: 0x001F1004 File Offset: 0x001EF204
	private static void PatchBossUnlocked(UserState userState, float versionNumber)
	{
		if (versionNumber < 3.2f)
		{
			UserState.UnlockBossForOldUsers(userState);
		}
	}

	// Token: 0x06006A58 RID: 27224 RVA: 0x001F1018 File Offset: 0x001EF218
	private static void PatchFastTRack(UserState userState, float versionNumber)
	{
		bool asBool = GameData.Instance.GetGlobalMicroSeriesByKey("need_heart_to_play").AsBool;
		if (asBool != userState._microSerieAccumulativeReward)
		{
			userState._microSerieAccumulativeReward = asBool;
			userState.RefreshMicroSerieData(true);
		}
	}

	// Token: 0x06006A59 RID: 27225 RVA: 0x001F1054 File Offset: 0x001EF254
	private static void UnlockBossForOldUsers(UserState userstate)
	{
		foreach (KeyValuePair<string, CampaignPhaseUserState> keyValuePair in userstate._episodes)
		{
			if (keyValuePair.Value.IsComplete)
			{
				keyValuePair.Value.UnlockBoss();
			}
		}
	}

	// Token: 0x06006A5A RID: 27226 RVA: 0x001F10D0 File Offset: 0x001EF2D0
	private static void PatchCampaign(ref Dictionary<string, CampaignPhaseUserState> campaign, Dictionary<string, CampaignPhaseData> campaignsData, ContainerLevelData containerLevels)
	{
		if (campaign == null)
		{
			campaign = new Dictionary<string, CampaignPhaseUserState>();
		}
		foreach (KeyValuePair<string, CampaignPhaseData> keyValuePair in campaignsData)
		{
			if (campaign.ContainsKey(keyValuePair.Key))
			{
				UserState.PatchCampaign(campaign[keyValuePair.Key], containerLevels.Levels[keyValuePair.Key]);
			}
			else if (containerLevels.Levels.ContainsKey(keyValuePair.Key))
			{
				campaign[keyValuePair.Key] = UserState.CreateCampaingUserState(keyValuePair.Value, containerLevels.Levels[keyValuePair.Key]);
			}
		}
	}

	// Token: 0x06006A5B RID: 27227 RVA: 0x001F11B8 File Offset: 0x001EF3B8
	private static void PatchCampaign(CampaignPhaseUserState campaingUserState, Dictionary<int, LevelData> levels)
	{
		campaingUserState.AddLevels(levels);
	}

	// Token: 0x06006A5C RID: 27228 RVA: 0x001F11C4 File Offset: 0x001EF3C4
	private static void PatchUnlockCampaign(UserState userState, Dictionary<string, CampaignPhaseUserState> campaign, Dictionary<string, CampaignPhaseData> campaignsData, ContainerLevelData containerLevels)
	{
		foreach (KeyValuePair<string, CampaignPhaseData> keyValuePair in campaignsData)
		{
			if (campaign.ContainsKey(keyValuePair.Key))
			{
				UserState.PatchUnlockCampaign(userState, campaign[keyValuePair.Key], containerLevels.Levels[keyValuePair.Key]);
			}
		}
	}

	// Token: 0x06006A5D RID: 27229 RVA: 0x001F1258 File Offset: 0x001EF458
	private static void PatchUnlockCampaign(UserState userState, CampaignPhaseUserState campaingUserState, Dictionary<int, LevelData> levels)
	{
		campaingUserState.UnlockLevels(levels, userState, true);
	}

	// Token: 0x06006A5E RID: 27230 RVA: 0x001F1264 File Offset: 0x001EF464
	private static void PatchPremiumCampaign(float versionNumber, string campaignId, Dictionary<string, CampaignPhaseUserState> campaigns, Dictionary<string, CampaignPhaseData> campaignsData)
	{
		if (versionNumber < 3f)
		{
			CampaignPhaseUserState campaignPhaseUserState;
			campaigns.TryGetValue(campaignId, out campaignPhaseUserState);
			CampaignPhaseData campaignPhaseData;
			campaignsData.TryGetValue(campaignId, out campaignPhaseData);
			if (campaignPhaseUserState != null && campaignPhaseData != null)
			{
				UserState.PatchPremiumCampaign(campaignPhaseUserState, campaignPhaseData);
			}
		}
	}

	// Token: 0x06006A5F RID: 27231 RVA: 0x001F12A4 File Offset: 0x001EF4A4
	private static void PatchPremiumCampaign(CampaignPhaseUserState campaign, CampaignPhaseData campaignData)
	{
		if (campaignData.IsPremiumEpisode)
		{
			campaign.PatchPremium();
		}
	}

	// Token: 0x06006A60 RID: 27232 RVA: 0x001F12B8 File Offset: 0x001EF4B8
	private static CampaignPhaseUserState CreateCampaingUserState(CampaignPhaseData campaignData, Dictionary<int, LevelData> levels)
	{
		return new CampaignPhaseUserState(campaignData, levels);
	}

	// Token: 0x06006A61 RID: 27233 RVA: 0x001F12C4 File Offset: 0x001EF4C4
	private static void Convert(UserState userState, float versionNumber)
	{
		if (versionNumber.Equals(1.5f))
		{
			UserState.ConvertFrom1_5(userState);
		}
		if (versionNumber < 3.2f)
		{
			UserState.ConvertFrom1_6(userState);
		}
		userState._versionNumber = 3.2f;
	}

	// Token: 0x06006A62 RID: 27234 RVA: 0x001F12FC File Offset: 0x001EF4FC
	private static void ConvertFrom1_5(UserState userState)
	{
		if (userState._dragons == null || userState._dragons.Count.Equals(0))
		{
			UserState.InitDragons(ref userState._dragons);
		}
		if (userState._tutorials == null || userState._tutorials.Count.Equals(0))
		{
			UserState.InitTutorials(ref userState._tutorials);
		}
		if (userState._tutorialCompleted == null)
		{
			userState._tutorialCompleted = new List<int>();
		}
	}

	// Token: 0x06006A63 RID: 27235 RVA: 0x001F1380 File Offset: 0x001EF580
	private static void ConvertFrom1_6(UserState userState)
	{
		UserState.MoveDragonOwnedToSkinsUserState(userState._dragons, ref userState._dragonskins);
	}

	// Token: 0x06006A64 RID: 27236 RVA: 0x001F1394 File Offset: 0x001EF594
	private static void InitDragons(ref Dictionary<int, DragonUserState> dragons)
	{
		dragons = new Dictionary<int, DragonUserState>();
		UserState.InitDragon(dragons, 0);
	}

	// Token: 0x06006A65 RID: 27237 RVA: 0x001F13A8 File Offset: 0x001EF5A8
	private static void InitDragonsSkins(ref Dictionary<int, DragonSkinsUserState> dragonsSkins)
	{
		dragonsSkins = new Dictionary<int, DragonSkinsUserState>();
		UserState.InitDragonSkin(dragonsSkins, 0, 0);
	}

	// Token: 0x06006A66 RID: 27238 RVA: 0x001F13BC File Offset: 0x001EF5BC
	private static void MoveDragonOwnedToSkinsUserState(Dictionary<int, DragonUserState> dragons, ref Dictionary<int, DragonSkinsUserState> dragonsSkins)
	{
		if (dragonsSkins == null)
		{
			dragonsSkins = new Dictionary<int, DragonSkinsUserState>();
		}
		if (dragonsSkins.Count.Equals(0))
		{
			foreach (KeyValuePair<int, DragonUserState> keyValuePair in dragons)
			{
				if (keyValuePair.Value.OwnedSkins != null)
				{
					dragonsSkins.Add(keyValuePair.Key, new DragonSkinsUserState(keyValuePair.Value.OwnedSkins));
				}
				else
				{
					List<int> ownedSkins = new List<int>
					{
						0
					};
					dragonsSkins.Add(keyValuePair.Key, new DragonSkinsUserState(ownedSkins));
				}
			}
		}
	}

	// Token: 0x06006A67 RID: 27239 RVA: 0x001F1494 File Offset: 0x001EF694
	private static void InitDragon(Dictionary<int, DragonUserState> dragons, int dragonId)
	{
		dragons.Add(dragonId, new DragonUserState(dragonId));
		DragonUserState dragonUserState = null;
		dragons.TryGetValue(dragonId, out dragonUserState);
		dragonUserState.IncreaseDragonLevel();
	}

	// Token: 0x06006A68 RID: 27240 RVA: 0x001F14C0 File Offset: 0x001EF6C0
	private static void InitDragonSkin(Dictionary<int, DragonSkinsUserState> dragonsSkins, int dragonId, int dragonSkinId)
	{
		dragonsSkins.Add(dragonId, new DragonSkinsUserState(dragonSkinId));
	}

	// Token: 0x06006A69 RID: 27241 RVA: 0x001F14D0 File Offset: 0x001EF6D0
	private static void InitDragonsUnlocked(ref List<int> dragonsUnlocked)
	{
		dragonsUnlocked = new List<int>();
	}

	// Token: 0x06006A6A RID: 27242 RVA: 0x001F14DC File Offset: 0x001EF6DC
	private static void InitTutorials(ref List<int> tutorials)
	{
		tutorials = new List<int>();
		for (int i = 0; i < GameData.Instance.CountTutorialConfigsData(); i++)
		{
			tutorials.Add(GameData.Instance.GetTutorialConfigDataById(i).IdRootTutorial);
		}
	}

	// Token: 0x06006A6B RID: 27243 RVA: 0x001F1524 File Offset: 0x001EF724
	private static void InitBosses(ref Dictionary<string, bool> cinematicByEpisode)
	{
		cinematicByEpisode = new Dictionary<string, bool>();
		foreach (KeyValuePair<string, CampaignPhaseData> keyValuePair in GameData.Instance.Episodes)
		{
			cinematicByEpisode[keyValuePair.Key] = true;
		}
	}

	// Token: 0x06006A6C RID: 27244 RVA: 0x001F15A0 File Offset: 0x001EF7A0
	public string GetMaxPlayableCampaignIdForMode(GAMEMODE mode)
	{
		if (mode != GAMEMODE.EPISODE)
		{
			return string.Empty;
		}
		return this.GetMaxPlayableCampaignIdAnyMode(mode, this._episodes);
	}

	// Token: 0x06006A6D RID: 27245 RVA: 0x001F15D4 File Offset: 0x001EF7D4
	private string GetMaxPlayableCampaignIdAnyMode(GAMEMODE gameMode, Dictionary<string, CampaignPhaseUserState> campaigns)
	{
		int num = -1;
		string result = string.Empty;
		foreach (KeyValuePair<string, CampaignPhaseUserState> keyValuePair in campaigns)
		{
			CampaignPhaseData campaign = GameData.Instance.GetCampaign(gameMode, keyValuePair.Key);
			if (campaign != null)
			{
				if (campaign.IsAvailable && campaign.Order > num && keyValuePair.Value.IsReadyToPlay)
				{
					num = campaign.Order;
					result = keyValuePair.Key;
				}
			}
		}
		return result;
	}

	// Token: 0x06006A6E RID: 27246 RVA: 0x001F1694 File Offset: 0x001EF894
	public string GetMaxAvailableCampaignIdForMode(GAMEMODE mode)
	{
		if (mode != GAMEMODE.EPISODE)
		{
			return string.Empty;
		}
		return this.GetMaxAvailableCampaignIdAnyMode(mode, this._episodes);
	}

	// Token: 0x06006A6F RID: 27247 RVA: 0x001F16C8 File Offset: 0x001EF8C8
	private string GetMaxAvailableCampaignIdAnyMode(GAMEMODE gameMode, Dictionary<string, CampaignPhaseUserState> campaigns)
	{
		int num = -1;
		string result = string.Empty;
		foreach (KeyValuePair<string, CampaignPhaseUserState> keyValuePair in campaigns)
		{
			CampaignPhaseData campaign = GameData.Instance.GetCampaign(gameMode, keyValuePair.Key);
			if (campaign != null)
			{
				if (campaign.IsAvailable && campaign.Order > num && keyValuePair.Value.IsAvailable)
				{
					num = campaign.Order;
					result = keyValuePair.Key;
				}
			}
		}
		return result;
	}

	// Token: 0x06006A70 RID: 27248 RVA: 0x001F1788 File Offset: 0x001EF988
	private CampaignPhaseUserState GetMaxPlayableCampaignAnyMode(GAMEMODE gameMode, Dictionary<string, CampaignPhaseUserState> mode)
	{
		int num = -1;
		CampaignPhaseUserState result = null;
		foreach (KeyValuePair<string, CampaignPhaseUserState> keyValuePair in mode)
		{
			CampaignPhaseData campaign = GameData.Instance.GetCampaign(gameMode, keyValuePair.Key);
			if (campaign != null)
			{
				if (campaign.IsAvailable && campaign.Order > num && keyValuePair.Value.IsReadyToPlay)
				{
					num = campaign.Order;
					result = keyValuePair.Value;
				}
			}
		}
		return result;
	}

	// Token: 0x06006A71 RID: 27249 RVA: 0x001F1844 File Offset: 0x001EFA44
	private int GetMaxPlayableLevelIdAnyMode(GAMEMODE gameMode, Dictionary<string, CampaignPhaseUserState> mode)
	{
		CampaignPhaseUserState maxPlayableCampaignAnyMode = this.GetMaxPlayableCampaignAnyMode(gameMode, mode);
		return (maxPlayableCampaignAnyMode != null) ? maxPlayableCampaignAnyMode.MaxLevelReached : -1;
	}

	// Token: 0x06006A72 RID: 27250 RVA: 0x001F186C File Offset: 0x001EFA6C
	public bool IsAnyEpisodeReadyToBuy()
	{
		bool result = false;
		Dictionary<string, CampaignPhaseUserState>.Enumerator enumerator = this._episodes.GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<string, CampaignPhaseUserState> keyValuePair = enumerator.Current;
			if (keyValuePair.Value.IsReadyToBuy)
			{
				result = true;
				break;
			}
		}
		enumerator.Dispose();
		return result;
	}

	// Token: 0x06006A73 RID: 27251 RVA: 0x001F18C0 File Offset: 0x001EFAC0
	public CampaignPhaseData GetFirstEpisodeReadyToBuy()
	{
		CampaignPhaseData result = null;
		Dictionary<string, CampaignPhaseData>.Enumerator enumerator = GameData.Instance.Episodes.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Dictionary<string, CampaignPhaseUserState> episodes = this._episodes;
			KeyValuePair<string, CampaignPhaseData> keyValuePair = enumerator.Current;
			if (episodes.ContainsKey(keyValuePair.Key))
			{
				Dictionary<string, CampaignPhaseUserState> episodes2 = this._episodes;
				KeyValuePair<string, CampaignPhaseData> keyValuePair2 = enumerator.Current;
				if (episodes2[keyValuePair2.Key].IsReadyToBuy)
				{
					KeyValuePair<string, CampaignPhaseData> keyValuePair3 = enumerator.Current;
					result = keyValuePair3.Value;
				}
			}
		}
		enumerator.Dispose();
		return result;
	}

	// Token: 0x06006A74 RID: 27252 RVA: 0x001F194C File Offset: 0x001EFB4C
	private void InitFakeFriends()
	{
		int count = GameData.Instance.GetCampaigns(GAMEMODE.EPISODE).Count;
		int num = 10;
		int num2 = 20;
		int num3 = 5;
		int num4 = num3 * count;
		List<int> list = new List<int>();
		for (int i = 0; i < num4; i++)
		{
			list.Add(i);
		}
		list.Sort((int a, int b) => 1 - 2 * UnityEngine.Random.Range(0, 1));
		List<int> list2 = new List<int>();
		for (int j = 0; j < count; j++)
		{
			int num5 = num3;
			int num6 = j * num2 + 1;
			int num7 = 0;
			while (num7 < 100 && num5 > 0)
			{
				int item = UnityEngine.Random.Range(num6, num6 + num);
				if (!list2.Contains(item))
				{
					list2.Add(item);
					num5--;
				}
				num7++;
			}
		}
		for (int k = 0; k < list2.Count; k++)
		{
			int _currentNode = list2[k];
			int item2 = list[UnityEngine.Random.Range(0, list.Count)];
			list.Remove(item2);
			int _maxScore = UnityEngine.Random.Range(0, 100);
			this._aFriends.Add(new UserState.SocialFriend(item2.ToString("00"), string.Empty, "FakeFriend", _currentNode, _maxScore, UserState.SocialPlatform.FAKE));
		}
	}

	// Token: 0x06006A75 RID: 27253 RVA: 0x001F1AB0 File Offset: 0x001EFCB0
	public void UpgradeAppTime()
	{
		this._lastUpgradeTime = (double)TimeEx.GetTimeStamp();
		UserState.Save(this, false);
	}

	// Token: 0x06006A76 RID: 27254 RVA: 0x001F1AC8 File Offset: 0x001EFCC8
	public void RateApp(string action, bool update, bool rated)
	{
		if (update)
		{
			this._lastRatedVersion = GlobalAppData.DeviceInfo.AppInfo.ShortVersion;
			UserState.Save(this, false);
		}
		EventTrackerHelper.RateApp(action);
	}

	// Token: 0x06006A77 RID: 27255 RVA: 0x001F1B00 File Offset: 0x001EFD00
	public void OnRatePopupShown()
	{
		this._lastRateTime = (double)TimeEx.GetTimeStamp();
		UserState.Save(this, false);
	}

	// Token: 0x06006A78 RID: 27256 RVA: 0x001F1B18 File Offset: 0x001EFD18
	public void OnPlayerHavingFunAndRated()
	{
		this._lastRatedVersion = GlobalAppData.DeviceInfo.AppInfo.ShortVersion;
		UserState.Save(this, false);
	}

	// Token: 0x06006A79 RID: 27257 RVA: 0x001F1B38 File Offset: 0x001EFD38
	public void OnPlayerNotHavingFun()
	{
		this._lastUnhappyVersion = GlobalAppData.DeviceInfo.AppInfo.ShortVersion;
		UserState.Save(this, false);
	}

	// Token: 0x06006A7A RID: 27258 RVA: 0x001F1B58 File Offset: 0x001EFD58
	private void UpdateLifeValue()
	{
		double num = GameData.Instance.RefillTime();
		bool flag = false;
		int num2 = 0;
		double num3 = TimeEx.GetTimeStampD() - this._lifeLostTime;
		while (this._lives < this.MaxLivesToRegenerate && num3 > num)
		{
			num3 -= num;
			this._lifeLostTime += num;
			this.AddLives(1, false);
			num2++;
			flag = true;
		}
		if (flag)
		{
			EventTrackerHelper.EnergyEarning("Heart", (short)num2);
			UserState.Save(this, true);
		}
	}

	// Token: 0x06006A7B RID: 27259 RVA: 0x001F1BD8 File Offset: 0x001EFDD8
	private void UpdateDragonsEvolutionTime()
	{
		foreach (KeyValuePair<int, DragonUserState> keyValuePair in this._dragons)
		{
			if (keyValuePair.Value.TimeToFinishEvolution > 0)
			{
				keyValuePair.Value.UpdateEvolutionTime();
			}
		}
	}

	// Token: 0x06006A7C RID: 27260 RVA: 0x001F1C58 File Offset: 0x001EFE58
	public float GetNextLifeTimeLeft()
	{
		this.UpdateLifeValue();
		if (this._lives >= this.MaxLivesToRegenerate)
		{
			return 0f;
		}
		double num = TimeEx.GetTimeStampD() - this._lifeLostTime;
		return (float)(GameData.Instance.RefillTime() - num);
	}

	// Token: 0x06006A7D RID: 27261 RVA: 0x001F1C9C File Offset: 0x001EFE9C
	public void UnlockDefeatBosscurrentCampaign()
	{
		CampaignPhaseUserState currentCampaign = UserState.Instance.GetCurrentCampaign();
		if (currentCampaign != null)
		{
			currentCampaign.UnlockBoss();
		}
		UserState.Save(this, true);
	}

	// Token: 0x06006A7E RID: 27262 RVA: 0x001F1CC8 File Offset: 0x001EFEC8
	public bool OnPlayLevel(int levelId)
	{
		if (!this.IsDragonPlayerLoaded())
		{
			if (this.PlayerDragonError() == null)
			{
				UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_DRAGON, true);
			}
			else
			{
				UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_DRAGON_FAILED, true);
			}
			return false;
		}
		if (TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL))
		{
			TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
		}
		return true;
	}

	// Token: 0x06006A7F RID: 27263 RVA: 0x001F1D2C File Offset: 0x001EFF2C
	public void LoadingLevel(int levelId)
	{
		this.LoadLevelTracks(levelId);
		this.LifeLost("Campaign");
	}

	// Token: 0x06006A80 RID: 27264 RVA: 0x001F1D40 File Offset: 0x001EFF40
	private void LoadLevelTracks(int levelId)
	{
		CampaignPhaseUserState currentCampaign = this.GetCurrentCampaign();
		if (currentCampaign == null)
		{
			return;
		}
		currentCampaign.LoadingLevel(GameData.Instance.GetLevelById(levelId), true);
	}

	// Token: 0x06006A81 RID: 27265 RVA: 0x001F1D70 File Offset: 0x001EFF70
	public void LevelStart(LevelData levelData)
	{
		if (levelData != null)
		{
			DragonUserState dragonOwnedById = this.GetDragonOwnedById(this.CurrentDragonID);
			LevelUserState levelUserStateById = this.GetLevelUserStateById(levelData.Id);
			bool isReward = GameData.Instance.IsRewardRoom(levelData.Id);
			bool isKeysRequired = levelData.IsKeysRequired;
			bool isFirstUnlocked = levelUserStateById == null || !levelUserStateById.IsComplete;
			bool isExtra = !levelData.IsNormalNode;
			EventTrackerHelper.StageStarted(levelData.Name, (long)levelData.Id, levelData.NodeId, levelData.lvlworld, GameData.Instance.GameModeString, levelData.CampaignId, isReward, isKeysRequired, isFirstUnlocked, isExtra, (int)dragonOwnedById.MaxHealth(), levelData.DragonRequirements.StatRequirement.ToString(), PrototypeHelper.DoesDragonComplishRequirement(dragonOwnedById, levelData.DragonRequirements), ServiceLocator.Instance.LoadingManager.LastLoadedLevelLoadingTime, this.GetDynamicHandicap(levelData));
		}
	}

	// Token: 0x06006A82 RID: 27266 RVA: 0x001F1E4C File Offset: 0x001F004C
	public void LevelExit()
	{
		CampaignPhaseUserState currentCampaign = this.GetCurrentCampaign();
		if (currentCampaign == null)
		{
			return;
		}
		currentCampaign.ExitLevel();
	}

	// Token: 0x06006A83 RID: 27267 RVA: 0x001F1E70 File Offset: 0x001F0070
	public bool CompleteLevel(LevelData levelData, Dictionary<int, LevelData> levelsData)
	{
		CampaignPhaseUserState currentCampaign = this.GetCurrentCampaign();
		return currentCampaign != null && currentCampaign.CompleteLevel(levelData, levelsData, this, false);
	}

	// Token: 0x06006A84 RID: 27268 RVA: 0x001F1E98 File Offset: 0x001F0098
	public bool CompleteCampaign(int levelCompleted, int levelUnlocked)
	{
		LevelData anyLevelById = GameData.Instance.GetAnyLevelById(levelCompleted);
		if (anyLevelById == null)
		{
			return false;
		}
		LevelData anyLevelById2 = GameData.Instance.GetAnyLevelById(levelUnlocked);
		if (anyLevelById2 == null)
		{
			return false;
		}
		if (anyLevelById.CampaignId != anyLevelById2.CampaignId)
		{
			CampaignPhaseData campaign = GameData.Instance.GetCampaign(anyLevelById.CampaignId);
			if (campaign == null)
			{
				return false;
			}
			CampaignPhaseUserState campaignInCurrentGameMode = this.GetCampaignInCurrentGameMode(campaign.CampaingNext);
			if (campaignInCurrentGameMode != null)
			{
				LevelUserState levelUserStateByAnyId = this.GetLevelUserStateByAnyId(levelUnlocked);
				if (levelUserStateByAnyId != null)
				{
					levelUserStateByAnyId.UnlockLevel();
				}
				this.UnlockRewardDragon(campaign);
				this.UnlockGameModes(campaign.GameModesToUnlock);
				if (campaignInCurrentGameMode.Unlock(campaign.CampaingNext))
				{
					this._campaignComplete = new CampaignPhaseComplete(GameData.Instance.GameMode, anyLevelById.CampaignId);
					this.AddResource(campaign.Reward, "CampaignComplete", anyLevelById.CampaignId, false, false);
					if (campaign.ExtraReward != null)
					{
						this.AddResource(campaign.ExtraReward, "CampaignComplete", anyLevelById.CampaignId, false, false);
					}
					UserState.Save(this, true);
				}
				return true;
			}
		}
		return false;
	}

	// Token: 0x06006A85 RID: 27269 RVA: 0x001F1FB0 File Offset: 0x001F01B0
	private void UnlockGameModes(List<string> gameModesToUnlock)
	{
		for (int i = 0; i < gameModesToUnlock.Count; i++)
		{
			if (!string.IsNullOrEmpty(gameModesToUnlock[i]))
			{
				string key = gameModesToUnlock[i];
				if (this._gameModes.ContainsKey(key))
				{
					this._gameModes[key].Unlock();
				}
			}
		}
	}

	// Token: 0x06006A86 RID: 27270 RVA: 0x001F2010 File Offset: 0x001F0210
	public void ProcessGameModesStatus()
	{
		bool flag = false;
		foreach (KeyValuePair<string, GameModeUserState> keyValuePair in this._gameModes)
		{
			if (keyValuePair.Value.StatusChanged)
			{
				keyValuePair.Value.ProcessStatusChanged();
				flag = true;
			}
		}
		if (flag)
		{
			UserState.Save(this, false);
		}
	}

	// Token: 0x17000C28 RID: 3112
	// (get) Token: 0x06006A87 RID: 27271 RVA: 0x001F20A0 File Offset: 0x001F02A0
	public bool IsCampaignComplete
	{
		get
		{
			return this._campaignComplete != null && this._campaignComplete.IsValid;
		}
	}

	// Token: 0x17000C29 RID: 3113
	// (get) Token: 0x06006A88 RID: 27272 RVA: 0x001F20BC File Offset: 0x001F02BC
	public CampaignPhaseComplete CampaignComplete
	{
		get
		{
			return this._campaignComplete;
		}
	}

	// Token: 0x06006A89 RID: 27273 RVA: 0x001F20C4 File Offset: 0x001F02C4
	public bool IsCurrentCampaignComplete()
	{
		return GameData.Instance.GameMode == GAMEMODE.EPISODE && this.IsCampaignComplete && this.CampaignComplete.CampaignId == GameData.Instance.CurrentEpisodeId;
	}

	// Token: 0x06006A8A RID: 27274 RVA: 0x001F210C File Offset: 0x001F030C
	public bool LevelComplete(int coinsEarned, bool wonLevel, bool exitLevel, bool restartLevel, bool secretLevel, int timeSpent, int dragonsUsed, int skinsUsed, int enemiesKilled, int enemiesDamageAmount, int itemsPicked, int itemsPotionHpPicked, int hpLost, int hitPoints, int lifePicked, Dictionary<GameResourcesManager.ResourceType, List<ItemCollected>> ItemsGenericCatched, int multiplayerRacePosition, bool timeOut)
	{
		bool result = false;
		int currentLevel = this.CurrentLevel;
		LevelData levelById = GameData.Instance.GetLevelById(currentLevel);
		if (levelById == null)
		{
			return false;
		}
		LevelUserState levelUserStateById = this.GetLevelUserStateById(currentLevel);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		bool isReward = GameData.Instance.IsRewardRoom(currentLevel);
		bool isKeysRequired = levelById.IsKeysRequired;
		bool isFirstUnlocked = levelUserStateById != null && !levelUserStateById.IsComplete;
		bool isExtra = !levelById.IsNormalNode;
		NodemapScenesController.pendingEvent = new NodemapScenesController.OnEvent((!wonLevel) ? NodemapScenesController.OnEvent.Type.AfterPlayLose : NodemapScenesController.OnEvent.Type.AfterPlayWin);
		float dynamicHandicap = this.GetDynamicHandicap(levelById);
		if (wonLevel)
		{
			if (this.MaxLevelReachedAnyEpisode == levelById.Id)
			{
				this._numberOfFailsInMaxLevel = 0;
			}
			this._sessionPlaysWon++;
			this._firstSession = false;
			TutorialManager.Instance.LevelComplete();
			result = this.CompleteLevel(levelById, GameData.Instance.GetCurrentLevels());
			this.AddCoins(coinsEarned, false, false, "Stage", EventTrackerHelper.GetStageSessionUID());
			if (levelById.LearnAttack)
			{
				this._attackLearned = true;
			}
			bool flag = true;
			if (PlayerPrefs.HasKey("SaveUserStateForItems"))
			{
				flag = (PlayerPrefs.GetInt("SaveUserStateForItems") == 1);
			}
			if (flag && ItemsGenericCatched != null && ItemsGenericCatched.Count > 0)
			{
				foreach (KeyValuePair<GameResourcesManager.ResourceType, List<ItemCollected>> keyValuePair in ItemsGenericCatched)
				{
					for (int i = 0; i < keyValuePair.Value.Count; i++)
					{
						if (keyValuePair.Value[i].Id != -1)
						{
							GameResourcesManager.ResourceType key = keyValuePair.Key;
							switch (key)
							{
							case GameResourcesManager.ResourceType.RED_CRYSTAL:
								levelUserStateById.AddItemPickedToCollected(keyValuePair.Key, keyValuePair.Value[i].Id);
								num3++;
								break;
							default:
								switch (key)
								{
								case GameResourcesManager.ResourceType.GEMS:
									levelUserStateById.AddItemPickedToCollected(keyValuePair.Key, keyValuePair.Value[i].Id);
									num++;
									break;
								case GameResourcesManager.ResourceType.LIVES:
									levelUserStateById.AddItemPickedToCollected(keyValuePair.Key, keyValuePair.Value[i].Id);
									num2++;
									break;
								}
								break;
							case GameResourcesManager.ResourceType.KEY:
								levelUserStateById.AddItemPickedToCollected(keyValuePair.Key, keyValuePair.Value[i].Id);
								num4++;
								break;
							case GameResourcesManager.ResourceType.MULTIPLE_GOLD:
								levelUserStateById.AddItemPickedToCollected(keyValuePair.Key, keyValuePair.Value[i].Id);
								num5++;
								break;
							}
						}
					}
				}
				if (num > 0)
				{
					this.AddGems(num, false, false, "Stage", EventTrackerHelper.GetStageSessionUID());
				}
				if (num2 > 0)
				{
					this.AddLives(num2, false);
				}
				if (num3 > 0)
				{
					this.AddRedCrystals(num3, false, false, "Stage", EventTrackerHelper.GetStageSessionUID());
				}
				if (num4 > 0)
				{
					this.AddKeys(num4, false, false, "Stage", EventTrackerHelper.GetStageSessionUID());
				}
			}
		}
		else
		{
			this.LevelExit();
			if (GameData.Instance.GameMode == GAMEMODE.EPISODE && !exitLevel && !restartLevel && this.MaxLevelReachedAnyEpisode == levelById.Id && timeSpent >= levelById.MinInDangerTryTime)
			{
				this._numberOfFailsInMaxLevel++;
			}
			coinsEarned = 0;
		}
		EventTrackerHelper.StageEnd(levelById.Name, (long)levelById.Id, levelById.NodeId, levelById.lvlworld, GameData.Instance.GameModeString, levelById.CampaignId, wonLevel, exitLevel, restartLevel, secretLevel, isReward, isKeysRequired, isFirstUnlocked, isExtra, !wonLevel, dragonsUsed, skinsUsed, enemiesKilled, timeSpent, lifePicked, hpLost, hitPoints, enemiesDamageAmount, num, num3, num4, itemsPotionHpPicked, itemsPicked, timeOut, dynamicHandicap);
		this.CampaignScoreCalculator();
		UserState.Save(this, true);
		return result;
	}

	// Token: 0x06006A8B RID: 27275 RVA: 0x001F2538 File Offset: 0x001F0738
	private float GetDynamicHandicap(LevelData levelData)
	{
		CampaignDynamicBalancingData dynamicBalancingData = GameData.Instance.GetDynamicBalancingData();
		if (dynamicBalancingData != null && levelData != null && dynamicBalancingData.Enabled && levelData.Id == this.MaxLevelReachedAnyEpisode)
		{
			return (!GameData.Instance.IsInDanger(levelData.Id)) ? dynamicBalancingData.NormalReplacementValue : dynamicBalancingData.InDangerReplacementValue;
		}
		return 0f;
	}

	// Token: 0x06006A8C RID: 27276 RVA: 0x001F25A4 File Offset: 0x001F07A4
	public bool LevelCompleteRewardRoom(RewardRoomData rrD, int timeSpent, int hitPoints)
	{
		int currentLevel = this.CurrentLevel;
		LevelData levelById = GameData.Instance.GetLevelById(currentLevel);
		LevelUserState levelUserStateById = this.GetLevelUserStateById(currentLevel);
		DragonUserState dragonOwnedById = this.GetDragonOwnedById(this.CurrentDragonID);
		bool result = this.CompleteLevel(levelById, GameData.Instance.GetCurrentLevels());
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		bool isReward = GameData.Instance.IsRewardRoom(levelById.Id);
		bool isKeysRequired = levelById.IsKeysRequired;
		bool isFirstUnlocked = !levelUserStateById.IsComplete;
		bool isExtra = !levelById.IsNormalNode;
		for (int i = 0; i < rrD.LengthResources; i++)
		{
			ResourceData resourceById = rrD.GetResourceById(i);
			this.AddResource(resourceById, "RewardRoom", EventTrackerHelper.GetStageSessionUID(), false, false);
			switch (resourceById.TypeResource)
			{
			case GameResourcesManager.ResourceType.GOLD:
				num += resourceById.Value;
				break;
			case GameResourcesManager.ResourceType.GEMS:
				num2 += resourceById.Value;
				break;
			case GameResourcesManager.ResourceType.LIVES:
				num3 += resourceById.Value;
				break;
			case GameResourcesManager.ResourceType.BOOSTER:
			{
				ItemData itemById = GameData.Instance.GetItemById(resourceById.Type);
				if (itemById.ItemType == PowerUpType.HEART)
				{
					num3 += resourceById.Value;
				}
				else if (itemById.ItemType == PowerUpType.HEALTH)
				{
					num7 += resourceById.Value;
				}
				else
				{
					num6 += resourceById.Value;
				}
				break;
			}
			case GameResourcesManager.ResourceType.RED_CRYSTAL:
				num4 += resourceById.Value;
				break;
			case GameResourcesManager.ResourceType.KEY:
				num5 += resourceById.Value;
				break;
			}
		}
		EventTrackerHelper.StageEnd(levelById.Name, (long)levelById.Id, levelById.NodeId, levelById.lvlworld, GameData.Instance.GameModeString, levelById.CampaignId, true, false, false, false, isReward, isKeysRequired, isFirstUnlocked, isExtra, !GameData.Instance.HeartSpentOnFail, 1, (dragonOwnedById.SelectedSkin != 0) ? 1 : 0, 0, timeSpent, 0, 0, hitPoints, 0, num2, num4, num5, num7, num6, false, 0f);
		this.CampaignScoreCalculator();
		UserState.Save(this, true);
		return result;
	}

	// Token: 0x06006A8D RID: 27277 RVA: 0x001F27F8 File Offset: 0x001F09F8
	public Dictionary<GameResourcesManager.ResourceType, int> GetAllPickedSpawnResourcesByEpisode()
	{
		Dictionary<GameResourcesManager.ResourceType, int> dictionary = new Dictionary<GameResourcesManager.ResourceType, int>();
		dictionary.Add(GameResourcesManager.ResourceType.RED_CRYSTAL, 0);
		dictionary.Add(GameResourcesManager.ResourceType.KEY, 0);
		dictionary.Add(GameResourcesManager.ResourceType.GEMS, 0);
		Dictionary<int, LevelData> currentLevels = GameData.Instance.GetCurrentLevels();
		List<int> list = new List<int>(currentLevels.Keys);
		foreach (int key in list)
		{
			Dictionary<GameResourcesManager.ResourceType, int> dictionary3;
			Dictionary<GameResourcesManager.ResourceType, int> dictionary2 = dictionary3 = dictionary;
			GameResourcesManager.ResourceType key3;
			GameResourcesManager.ResourceType key2 = key3 = GameResourcesManager.ResourceType.RED_CRYSTAL;
			int num = dictionary3[key3];
			dictionary2[key2] = num + this.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.RED_CRYSTAL, currentLevels[key].Id);
			Dictionary<GameResourcesManager.ResourceType, int> dictionary5;
			Dictionary<GameResourcesManager.ResourceType, int> dictionary4 = dictionary5 = dictionary;
			GameResourcesManager.ResourceType key4 = key3 = GameResourcesManager.ResourceType.KEY;
			num = dictionary5[key3];
			dictionary4[key4] = num + this.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.KEY, currentLevels[key].Id);
			Dictionary<GameResourcesManager.ResourceType, int> dictionary7;
			Dictionary<GameResourcesManager.ResourceType, int> dictionary6 = dictionary7 = dictionary;
			GameResourcesManager.ResourceType key5 = key3 = GameResourcesManager.ResourceType.GEMS;
			num = dictionary7[key3];
			dictionary6[key5] = num + this.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.GEMS, currentLevels[key].Id);
		}
		return dictionary;
	}

	// Token: 0x06006A8E RID: 27278 RVA: 0x001F291C File Offset: 0x001F0B1C
	public Dictionary<GameResourcesManager.ResourceType, int> GetAllPickedSpawnResourcesByEpisode(GAMEMODE gameMode, string campaingId)
	{
		Dictionary<GameResourcesManager.ResourceType, int> dictionary = new Dictionary<GameResourcesManager.ResourceType, int>();
		dictionary.Add(GameResourcesManager.ResourceType.RED_CRYSTAL, 0);
		dictionary.Add(GameResourcesManager.ResourceType.KEY, 0);
		dictionary.Add(GameResourcesManager.ResourceType.GEMS, 0);
		Dictionary<int, LevelData> campaignLevels = GameData.Instance.GetCampaignLevels(gameMode, campaingId);
		List<int> list = new List<int>(campaignLevels.Keys);
		foreach (int key in list)
		{
			Dictionary<GameResourcesManager.ResourceType, int> dictionary3;
			Dictionary<GameResourcesManager.ResourceType, int> dictionary2 = dictionary3 = dictionary;
			GameResourcesManager.ResourceType key3;
			GameResourcesManager.ResourceType key2 = key3 = GameResourcesManager.ResourceType.RED_CRYSTAL;
			int num = dictionary3[key3];
			dictionary2[key2] = num + this.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.RED_CRYSTAL, gameMode, campaingId, campaignLevels[key].Id);
			Dictionary<GameResourcesManager.ResourceType, int> dictionary5;
			Dictionary<GameResourcesManager.ResourceType, int> dictionary4 = dictionary5 = dictionary;
			GameResourcesManager.ResourceType key4 = key3 = GameResourcesManager.ResourceType.KEY;
			num = dictionary5[key3];
			dictionary4[key4] = num + this.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.KEY, gameMode, campaingId, campaignLevels[key].Id);
			Dictionary<GameResourcesManager.ResourceType, int> dictionary7;
			Dictionary<GameResourcesManager.ResourceType, int> dictionary6 = dictionary7 = dictionary;
			GameResourcesManager.ResourceType key5 = key3 = GameResourcesManager.ResourceType.GEMS;
			num = dictionary7[key3];
			dictionary6[key5] = num + this.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.GEMS, gameMode, campaingId, campaignLevels[key].Id);
		}
		return dictionary;
	}

	// Token: 0x06006A8F RID: 27279 RVA: 0x001F2A48 File Offset: 0x001F0C48
	public int GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType resourceType, int levelId)
	{
		return this.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(resourceType, this.GetLevelUserStateById(levelId));
	}

	// Token: 0x06006A90 RID: 27280 RVA: 0x001F2A58 File Offset: 0x001F0C58
	public int GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType resourceType, GAMEMODE gameMode, string campaignId, int levelId)
	{
		return this.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(resourceType, this.GetLevelUserStateById(gameMode, campaignId, levelId));
	}

	// Token: 0x06006A91 RID: 27281 RVA: 0x001F2A6C File Offset: 0x001F0C6C
	private int GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType resourceType, LevelUserState lvlUs)
	{
		if (lvlUs == null)
		{
			return 0;
		}
		List<int> itemsCollectedByResource = lvlUs.GetItemsCollectedByResource(resourceType);
		if (itemsCollectedByResource != null)
		{
			return itemsCollectedByResource.Count;
		}
		return 0;
	}

	// Token: 0x06006A92 RID: 27282 RVA: 0x001F2A98 File Offset: 0x001F0C98
	public int GetAllPickedSpawnResourcesInLevelByType(GameResourcesManager.ResourceType resourceType)
	{
		LevelUserState levelUserStateById = this.GetLevelUserStateById(this.GetCurrentCampaign().CurrentLevel);
		List<int> itemsCollectedByResource = levelUserStateById.GetItemsCollectedByResource(resourceType);
		if (itemsCollectedByResource != null)
		{
			return itemsCollectedByResource.Count;
		}
		return 0;
	}

	// Token: 0x06006A93 RID: 27283 RVA: 0x001F2AD0 File Offset: 0x001F0CD0
	public bool MultiplayerIsUnlocked()
	{
		GameModeUserState gameModeUserState = this.GetGameModeUserState(GAMEMODE.MULTIPLAYER);
		return gameModeUserState != null && gameModeUserState.IsUnlocked;
	}

	// Token: 0x06006A94 RID: 27284 RVA: 0x001F2AF4 File Offset: 0x001F0CF4
	public void LevelStartMultiplayer(int botCount)
	{
		CommandHelper.SendStartRaceCommand();
		DragonUserState dragonOwnedById = this.GetDragonOwnedById(this.CurrentDragonID);
		EventTrackerHelper.MultiplayerRaceStarted(false, dragonOwnedById.Id, dragonOwnedById.DragonDataRef.Name, dragonOwnedById.Level, dragonOwnedById.SelectedSkin, string.Empty, string.Empty, string.Empty, botCount, ServiceLocator.Instance.LoadingManager.LastLoadedLevelLoadingTime);
	}

	// Token: 0x06006A95 RID: 27285 RVA: 0x001F2B58 File Offset: 0x001F0D58
	public MultiplayerRewardData SetupTournamentRewardData(int rankingPos)
	{
		MultiplayerRewardData mpreward = GameData.Instance.GetMPReward(rankingPos);
		MPTournamentCategory currentTournamentCategory = GameData.Instance.GetCurrentTournamentCategory(this.CurrentTournamentCategoryType);
		if (currentTournamentCategory == null)
		{
			return mpreward;
		}
		return new MultiplayerRewardData(rankingPos, new ResourceData(GameResourcesManager.ResourceType.GOLD, mpreward.RewardResource.Value * currentTournamentCategory.GoldMultiplier, 0, 0), mpreward.Points, currentTournamentCategory.GemPercentage);
	}

	// Token: 0x06006A96 RID: 27286 RVA: 0x001F2BB8 File Offset: 0x001F0DB8
	public bool LevelCompleteMultiplayer(bool finished, bool exitPause, bool disconnected, int rankingPos, int botCount, int hitCount)
	{
		int points = 0;
		bool flag = false;
		DragonUserState dragonOwnedById = this.GetDragonOwnedById(this.CurrentDragonID);
		if (finished)
		{
			MultiplayerRewardData multiplayerRewardData = this.SetupTournamentRewardData(rankingPos);
			if (rankingPos.Equals(1))
			{
				flag = (UnityEngine.Random.Range(0f, 1f) < multiplayerRewardData.GemsRatio);
			}
			this.AddCoins(multiplayerRewardData.RewardResource.Value, false, false, "MultiPlayer", EventTrackerHelper.GetStageSessionUID());
			this.ScoreMP += (long)multiplayerRewardData.Points;
			points = multiplayerRewardData.Points;
			if (flag)
			{
				this.AddGems(1, false, false, "MultiPlayer", EventTrackerHelper.GetStageSessionUID());
			}
			GameData.Instance.UpdateTournamentGoalProgress("goal_get_points", multiplayerRewardData.Points, NetworkBoosterType.NONE);
			if (rankingPos == 1)
			{
				GameData.Instance.UpdateTournamentGoalProgress("goal_win_races", 1, NetworkBoosterType.NONE);
				GameData.Instance.UpdateTournamentGoalProgress("goal_win_races_row", 1, NetworkBoosterType.NONE);
				this._multiplayerWinsInARow++;
			}
			else
			{
				GameData.Instance.UpdateTournamentGoalProgress("goal_win_races_row", 0, NetworkBoosterType.NONE);
				this._multiplayerWinsInARow = 0;
			}
			GameData.Instance.GetTournamentsGoals().SendTournamentGoalsProgressToBackend();
			CommandHelper.SendEndRaceCommand(rankingPos, dragonOwnedById.Id, dragonOwnedById.SelectedSkin, dragonOwnedById.Level);
		}
		EventTrackerHelper.MultiplayerRaceEnd(false, exitPause, disconnected, dragonOwnedById.Id, dragonOwnedById.DragonDataRef.Name, dragonOwnedById.Level, dragonOwnedById.SelectedSkin, string.Empty, string.Empty, string.Empty, !finished, botCount, hitCount, points, rankingPos);
		UserState.Save(this, true);
		return flag;
	}

	// Token: 0x06006A97 RID: 27287 RVA: 0x001F2D38 File Offset: 0x001F0F38
	public void LifeLost(string source)
	{
		if (!GameData.Instance.IsInfiniteLivesEnabled())
		{
			double num = 0.0;
			if (this._lives < this.MaxLivesToRegenerate)
			{
				num = TimeEx.GetTimeStampD() - this._lifeLostTime;
			}
			this._lifeLostTime = TimeEx.GetTimeStampD() - num;
			this._lives = Mathf.Max(0, this._lives - 1);
			EventTrackerHelper.EnergySpending("Heart", source, 1);
			UserState.Save(this, true);
			try
			{
				if (UserState.LifeLostEvent != null)
				{
					UserState.LifeLostEvent();
				}
			}
			catch
			{
			}
		}
	}

	// Token: 0x06006A98 RID: 27288 RVA: 0x001F2DEC File Offset: 0x001F0FEC
	public void DragonOwned(DragonData dragon)
	{
		if (!this._dragons.ContainsKey(dragon.Id))
		{
			this._dragons.Add(dragon.Id, new DragonUserState(dragon.Id));
			DragonUserState dragonUserState = null;
			this._dragons.TryGetValue(dragon.Id, out dragonUserState);
			this.AddOrCreateOwnedDragonSkin(dragon.Id, 0, true);
			dragonUserState.IncreaseDragonLevel();
			this.UpdateDragonEvolution(dragonUserState);
			AchievementController.Instance.CheckUnlockDragon(dragon.Id);
			AchievementController.Instance.CheckSkillsUnlock();
		}
	}

	// Token: 0x06006A99 RID: 27289 RVA: 0x001F2E78 File Offset: 0x001F1078
	public bool HasSkinOwned(DragonData dragon, int SkinId)
	{
		DragonSkinsUserState dragonSkinsUserState = null;
		return this._dragonskins.TryGetValue(dragon.Id, out dragonSkinsUserState) && dragonSkinsUserState.OwnedSkins.Contains(SkinId);
	}

	// Token: 0x06006A9A RID: 27290 RVA: 0x001F2EB0 File Offset: 0x001F10B0
	public void AddOrCreateOwnedDragonSkin(int dragonId, int skinId, bool selectSkin = false)
	{
		DragonSkinsUserState dragonSkinsUserState = null;
		if (this._dragonskins.TryGetValue(dragonId, out dragonSkinsUserState))
		{
			dragonSkinsUserState.BuySkin(skinId);
		}
		else if (skinId != 0)
		{
			this._dragonskins.Add(dragonId, new DragonSkinsUserState(new List<int>
			{
				0,
				skinId
			}));
		}
		else
		{
			this._dragonskins.Add(dragonId, new DragonSkinsUserState(skinId));
		}
		if (selectSkin)
		{
			DragonUserState dragonUserState = null;
			if (this._dragons.TryGetValue(dragonId, out dragonUserState))
			{
				dragonUserState.SelectSkin(skinId);
			}
		}
	}

	// Token: 0x06006A9B RID: 27291 RVA: 0x001F2F44 File Offset: 0x001F1144
	public bool BuyDragonSkin(int dragonId, int SkinId)
	{
		SkinsDragon dragonSkinByDragonIdAndSkinId = GameData.Instance.GetDragonSkinByDragonIdAndSkinId(dragonId, SkinId);
		if (!this.CheckUserCanPaySkin(dragonSkinByDragonIdAndSkinId))
		{
			return false;
		}
		DragonData dragonById = GameData.Instance.GetDragonById(dragonId);
		string subcategory = string.Format("{0}_{1}", dragonById.Name, SkinId.ToString());
		if (dragonSkinByDragonIdAndSkinId.Cost.CostType == CostDragon.UseToBuy.COINS)
		{
			this.RemoveCoins(dragonSkinByDragonIdAndSkinId.Cost.Quantity, false, "Skin", subcategory);
		}
		else if (dragonSkinByDragonIdAndSkinId.Cost.CostType == CostDragon.UseToBuy.GEMS)
		{
			this.RemoveGems(dragonSkinByDragonIdAndSkinId.Cost.Quantity, false, "Skin", subcategory);
		}
		this.AddOrCreateOwnedDragonSkin(dragonId, SkinId, true);
		AchievementController.Instance.CheckGetSkin();
		DragonUserState dragonUserState = null;
		if (this._dragons.TryGetValue(dragonId, out dragonUserState))
		{
			EventTrackerHelper.EquipSkinDragon(dragonUserState.DragonDataRef.Id, dragonUserState.DragonDataRef.Name, dragonUserState.Level, SkinId, string.Empty, string.Empty, string.Empty);
		}
		this.CampaignScoreCalculator();
		UserState.Save(this, true);
		return true;
	}

	// Token: 0x06006A9C RID: 27292 RVA: 0x001F3050 File Offset: 0x001F1250
	public int GetCurrentSelectedSkin()
	{
		return this.GetSelectedSkin(this.CurrentDragonID);
	}

	// Token: 0x06006A9D RID: 27293 RVA: 0x001F3060 File Offset: 0x001F1260
	public int GetSelectedSkin(int dragonId)
	{
		DragonUserState dragonUserState = null;
		this._dragons.TryGetValue(dragonId, out dragonUserState);
		if (dragonUserState != null)
		{
			return dragonUserState.SelectedSkin;
		}
		return 0;
	}

	// Token: 0x06006A9E RID: 27294 RVA: 0x001F308C File Offset: 0x001F128C
	public void SelectSkin(DragonData dragon, int SkinId, bool save = true)
	{
		DragonUserState dragonUserState = null;
		this._dragons.TryGetValue(dragon.Id, out dragonUserState);
		dragonUserState.SelectSkin(SkinId);
		EventTrackerHelper.EquipSkinDragon(dragon.Id, dragon.Name, dragonUserState.Level, SkinId, string.Empty, string.Empty, string.Empty);
		if (save)
		{
			UserState.Save(this, false);
		}
		this.UpdatePlayerDragonAssetRefLock();
	}

	// Token: 0x06006A9F RID: 27295 RVA: 0x001F30F0 File Offset: 0x001F12F0
	public SkinsDragon GetSkin(int dragonId)
	{
		DragonUserState dragonUserState = null;
		this._dragons.TryGetValue(dragonId, out dragonUserState);
		return GameData.Instance.GetDragonSkinByDragonIdAndSkinId(dragonId, dragonUserState.SelectedSkin);
	}

	// Token: 0x06006AA0 RID: 27296 RVA: 0x001F3120 File Offset: 0x001F1320
	public int GetDragonOwnedCount()
	{
		return this._dragons.Count;
	}

	// Token: 0x06006AA1 RID: 27297 RVA: 0x001F3130 File Offset: 0x001F1330
	public int GetAllSkins()
	{
		int num = 0;
		foreach (KeyValuePair<int, DragonSkinsUserState> keyValuePair in this._dragonskins)
		{
			if (keyValuePair.Value.OwnedSkins != null)
			{
				num += keyValuePair.Value.OwnedSkins.Count;
			}
		}
		return num;
	}

	// Token: 0x06006AA2 RID: 27298 RVA: 0x001F31B8 File Offset: 0x001F13B8
	public bool HasExtraSkins(int idDragon)
	{
		DragonSkinsUserState dragonSkinsUserState = null;
		return this._dragonskins.TryGetValue(idDragon, out dragonSkinsUserState) && dragonSkinsUserState.OwnedSkins.Count > 1;
	}

	// Token: 0x06006AA3 RID: 27299 RVA: 0x001F31F0 File Offset: 0x001F13F0
	public int GetDragonOwnedIdByKey(int key)
	{
		return this._dragons[key].Id;
	}

	// Token: 0x06006AA4 RID: 27300 RVA: 0x001F3204 File Offset: 0x001F1404
	public DragonUserState GetDragonOwnedById(int dragonId)
	{
		DragonUserState result = null;
		this._dragons.TryGetValue(dragonId, out result);
		return result;
	}

	// Token: 0x06006AA5 RID: 27301 RVA: 0x001F3224 File Offset: 0x001F1424
	public bool IsDragonOwned(int dragonId)
	{
		return this._dragons.ContainsKey(dragonId);
	}

	// Token: 0x06006AA6 RID: 27302 RVA: 0x001F3234 File Offset: 0x001F1434
	public void ChangeDragon(int dragonId, bool save = true)
	{
		if (this._currentDragonId.Equals(dragonId))
		{
			return;
		}
		this._currentDragonId = dragonId;
		if (save)
		{
			UserState.Save(this, false);
		}
		this.UpdatePlayerDragonAssetRefLock();
	}

	// Token: 0x06006AA7 RID: 27303 RVA: 0x001F3270 File Offset: 0x001F1470
	public bool IsMaxLevel(int dragonId)
	{
		DragonUserState dragonUserState = null;
		this._dragons.TryGetValue(dragonId, out dragonUserState);
		return dragonUserState.Level == GameData.Instance.GetDragonMaxLevel(dragonId);
	}

	// Token: 0x06006AA8 RID: 27304 RVA: 0x001F32A4 File Offset: 0x001F14A4
	public int GetDragonWithMaxLevel()
	{
		int result = -1;
		int num = -10;
		foreach (KeyValuePair<int, DragonUserState> keyValuePair in this._dragons)
		{
			if (keyValuePair.Value.Level > num && !this.IsMaxLevel(keyValuePair.Key))
			{
				num = keyValuePair.Value.Level;
				result = keyValuePair.Key;
			}
		}
		return result;
	}

	// Token: 0x06006AA9 RID: 27305 RVA: 0x001F3344 File Offset: 0x001F1544
	public bool SomeDragonToEvolve()
	{
		foreach (KeyValuePair<int, DragonUserState> keyValuePair in this._dragons)
		{
			int key = keyValuePair.Key;
			if (!this.IsMaxLevel(key) && GameData.Instance.MaxTierDragonEvolution(key))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06006AAA RID: 27306 RVA: 0x001F33D4 File Offset: 0x001F15D4
	private void IncreaseDragonLevelById(int dragonId)
	{
		DragonUserState dragonUserState = null;
		this._dragons.TryGetValue(dragonId, out dragonUserState);
		dragonUserState.IncreaseDragonLevel();
	}

	// Token: 0x06006AAB RID: 27307 RVA: 0x001F33F8 File Offset: 0x001F15F8
	public int GetDragonLevel(int dragonId)
	{
		DragonUserState dragonUserState = null;
		if (this._dragons.TryGetValue(dragonId, out dragonUserState))
		{
			return dragonUserState.Level;
		}
		return 1;
	}

	// Token: 0x06006AAC RID: 27308 RVA: 0x001F3424 File Offset: 0x001F1624
	public void UnlockRewardDragon(CampaignPhaseData campaignData)
	{
		int dragonUnlocked = campaignData.DragonUnlocked;
		if (dragonUnlocked == -1)
		{
			return;
		}
		if (!this._dragonsUnlocked.Contains(dragonUnlocked))
		{
			this._dragonsUnlocked.Add(dragonUnlocked);
		}
		this.ClaimRewardDragon(campaignData);
	}

	// Token: 0x06006AAD RID: 27309 RVA: 0x001F3464 File Offset: 0x001F1664
	public void AminUnlockDragon(int idDragon)
	{
		if (idDragon == -1)
		{
			return;
		}
		if (!this._dragonsUnlocked.Contains(idDragon))
		{
			this._dragonsUnlocked.Add(idDragon);
		}
	}

	// Token: 0x06006AAE RID: 27310 RVA: 0x001F348C File Offset: 0x001F168C
	public bool IsDragonUnlocked(int idDragon)
	{
		return this._dragonsUnlocked.Contains(idDragon);
	}

	// Token: 0x06006AAF RID: 27311 RVA: 0x001F349C File Offset: 0x001F169C
	public bool UserHasItem(int itemId)
	{
		return this._itemsOwned.Find((ItemUserState i) => i.ItemId == itemId) != null;
	}

	// Token: 0x06006AB0 RID: 27312 RVA: 0x001F34D8 File Offset: 0x001F16D8
	public ItemUserState GetItemUserStateById(int itemId)
	{
		return this._itemsOwned.Find((ItemUserState i) => i.ItemId == itemId);
	}

	// Token: 0x06006AB1 RID: 27313 RVA: 0x001F350C File Offset: 0x001F170C
	public int GetAmountItem(int itemId)
	{
		ItemUserState itemUserStateById = this.GetItemUserStateById(itemId);
		if (itemUserStateById != null)
		{
			return itemUserStateById.Count;
		}
		return 0;
	}

	// Token: 0x06006AB2 RID: 27314 RVA: 0x001F3530 File Offset: 0x001F1730
	public GameModeUserState GetGameModeUserState(GAMEMODE gameMode)
	{
		string key = gameMode.ToString();
		if (this._gameModes.ContainsKey(key))
		{
			return this._gameModes[key];
		}
		return null;
	}

	// Token: 0x06006AB3 RID: 27315 RVA: 0x001F3568 File Offset: 0x001F1768
	public LevelUserState GetLevelUserStateById(int id)
	{
		return this.GetLevelUserStateById(GameData.Instance.GameMode, id);
	}

	// Token: 0x06006AB4 RID: 27316 RVA: 0x001F357C File Offset: 0x001F177C
	public LevelUserState GetLevelUserStateById(GAMEMODE gameMode, int id)
	{
		if (gameMode != GAMEMODE.EPISODE)
		{
			return null;
		}
		return this.GetEpisodeLevelUserStateById(id);
	}

	// Token: 0x06006AB5 RID: 27317 RVA: 0x001F35A0 File Offset: 0x001F17A0
	public LevelUserState GetLevelUserStateById(GAMEMODE gameMode, string campaignId, int id)
	{
		if (gameMode != GAMEMODE.EPISODE)
		{
			return null;
		}
		return this.GetEpisodeLevelUserStateById(campaignId, id);
	}

	// Token: 0x06006AB6 RID: 27318 RVA: 0x001F35C8 File Offset: 0x001F17C8
	public LevelUserState GetEpisodeLevelUserStateById(int levelId)
	{
		return this.GetEpisodeLevelUserStateById(GameData.Instance.CurrentEpisodeId, levelId);
	}

	// Token: 0x06006AB7 RID: 27319 RVA: 0x001F35DC File Offset: 0x001F17DC
	private LevelUserState GetEpisodeLevelUserStateById(string campaignId, int levelId)
	{
		return this.GetLevelUserStateById(campaignId, levelId, this._episodes);
	}

	// Token: 0x06006AB8 RID: 27320 RVA: 0x001F35EC File Offset: 0x001F17EC
	private LevelUserState GetLevelUserStateById(string episodeId, int levelId, Dictionary<string, CampaignPhaseUserState> campaigns)
	{
		CampaignPhaseUserState campaign = this.GetCampaign(episodeId, campaigns);
		if (campaign != null)
		{
			LevelUserState result = null;
			campaign.Levels.TryGetValue(levelId, out result);
			return result;
		}
		return null;
	}

	// Token: 0x06006AB9 RID: 27321 RVA: 0x001F361C File Offset: 0x001F181C
	public LevelUserState GetLevelUserStateByAnyId(int levelId, GAMEMODE mode)
	{
		if (mode != GAMEMODE.EPISODE)
		{
			return null;
		}
		return this.GetEpisodeLevelUserStateByAnyId(levelId);
	}

	// Token: 0x06006ABA RID: 27322 RVA: 0x001F3640 File Offset: 0x001F1840
	public LevelUserState GetLevelUserStateByAnyId(int levelId)
	{
		return this.GetLevelUserStateByAnyId(levelId, GameData.Instance.GameMode);
	}

	// Token: 0x06006ABB RID: 27323 RVA: 0x001F3654 File Offset: 0x001F1854
	public LevelUserState GetEpisodeLevelUserStateByAnyId(int levelId)
	{
		return this.GetLevelUserStateByAnyId(levelId, this._episodes);
	}

	// Token: 0x06006ABC RID: 27324 RVA: 0x001F3664 File Offset: 0x001F1864
	private LevelUserState GetLevelUserStateByAnyId(int levelId, Dictionary<string, CampaignPhaseUserState> campaigns)
	{
		foreach (KeyValuePair<string, CampaignPhaseUserState> keyValuePair in campaigns)
		{
			if (keyValuePair.Value.Levels.ContainsKey(levelId))
			{
				return keyValuePair.Value.Levels[levelId];
			}
		}
		return null;
	}

	// Token: 0x06006ABD RID: 27325 RVA: 0x001F36F0 File Offset: 0x001F18F0
	public void UnlockLevelWithKeys(int levelId)
	{
		LevelUserState levelUserStateById = this.GetLevelUserStateById(levelId);
		if (levelUserStateById != null)
		{
			levelUserStateById.UnlockLevelWithKeys();
		}
		LevelData levelById = GameData.Instance.GetLevelById(levelId);
		if (levelById != null)
		{
			this.RemoveKeys(levelById.KeysRequired, true, GameData.Instance.GameModeString, levelId.ToString());
		}
	}

	// Token: 0x06006ABE RID: 27326 RVA: 0x001F3744 File Offset: 0x001F1944
	public CampaignPhaseUserState GetCurrentCampaign()
	{
		GAMEMODE gameMode = GameData.Instance.GameMode;
		if (gameMode != GAMEMODE.EPISODE)
		{
			return null;
		}
		return this.GetEpisodeCurrentCampaign();
	}

	// Token: 0x06006ABF RID: 27327 RVA: 0x001F3770 File Offset: 0x001F1970
	public bool SomeCampaignNeedsUnlock()
	{
		foreach (KeyValuePair<string, CampaignPhaseUserState> keyValuePair in this._episodes)
		{
			CampaignPhaseUserState value = keyValuePair.Value;
			if (!value.IsLocked && !value.IsReadyToPlay)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06006AC0 RID: 27328 RVA: 0x001F37F8 File Offset: 0x001F19F8
	public CampaignPhaseUserState GetCampaignInCurrentGameMode(string campaignId)
	{
		GAMEMODE gameMode = GameData.Instance.GameMode;
		if (gameMode != GAMEMODE.EPISODE)
		{
			return null;
		}
		return this.GetCampaign(campaignId, this._episodes);
	}

	// Token: 0x06006AC1 RID: 27329 RVA: 0x001F382C File Offset: 0x001F1A2C
	public int GetMaxLevelForCampaign(GAMEMODE mode, string campaignID)
	{
		if (mode != GAMEMODE.EPISODE)
		{
			return -1;
		}
		return this._episodes[campaignID].MaxLevelReached;
	}

	// Token: 0x06006AC2 RID: 27330 RVA: 0x001F385C File Offset: 0x001F1A5C
	public CampaignPhaseUserState GetCampaign(GAMEMODE mode, string campaignId)
	{
		if (mode != GAMEMODE.EPISODE)
		{
			return null;
		}
		return this.GetCampaign(campaignId, this._episodes);
	}

	// Token: 0x06006AC3 RID: 27331 RVA: 0x001F3888 File Offset: 0x001F1A88
	public CampaignPhaseUserState GetEpisodeCurrentCampaign()
	{
		return this.GetCampaign(GameData.Instance.CurrentEpisodeId, this._episodes);
	}

	// Token: 0x06006AC4 RID: 27332 RVA: 0x001F38A0 File Offset: 0x001F1AA0
	private CampaignPhaseUserState GetCampaign(string campaignId, Dictionary<string, CampaignPhaseUserState> campaigns)
	{
		CampaignPhaseUserState result = null;
		if (campaigns.TryGetValue(campaignId, out result))
		{
			return result;
		}
		return null;
	}

	// Token: 0x06006AC5 RID: 27333 RVA: 0x001F38C0 File Offset: 0x001F1AC0
	public void UnlockEpisode(string campaignId, bool save)
	{
		this.UnlockCampaign(campaignId, this._episodes, save);
	}

	// Token: 0x06006AC6 RID: 27334 RVA: 0x001F38D0 File Offset: 0x001F1AD0
	public void CampaignBought(int gems, int gold, string campaignId, string category)
	{
		if (gems > 0)
		{
			this.RemoveGems(gems, false, category, campaignId);
		}
		if (gold > 0)
		{
			this.RemoveCoins(gold, false, category, campaignId);
		}
		if (this._episodes.ContainsKey(campaignId))
		{
			this._episodes[campaignId].Buy();
		}
		UserState.Save(this, true);
	}

	// Token: 0x06006AC7 RID: 27335 RVA: 0x001F392C File Offset: 0x001F1B2C
	public void UnlockCampaign(string campaignId, Dictionary<string, CampaignPhaseUserState> campaings, bool save)
	{
		if (string.IsNullOrEmpty(campaignId))
		{
			return;
		}
		if (campaings.ContainsKey(campaignId))
		{
			campaings[campaignId].Unlock(campaignId);
		}
		if (save)
		{
			UserState.Save(this, true);
		}
	}

	// Token: 0x06006AC8 RID: 27336 RVA: 0x001F396C File Offset: 0x001F1B6C
	public void ProcessCampaignsStatus()
	{
		GAMEMODE gameMode = GameData.Instance.GameMode;
		if (gameMode == GAMEMODE.EPISODE)
		{
			this.ProcessCampaignsStatus(this._episodes);
		}
	}

	// Token: 0x06006AC9 RID: 27337 RVA: 0x001F39A8 File Offset: 0x001F1BA8
	private void ProcessCampaignsStatus(Dictionary<string, CampaignPhaseUserState> campaigns)
	{
		bool flag = false;
		foreach (KeyValuePair<string, CampaignPhaseUserState> keyValuePair in campaigns)
		{
			if (keyValuePair.Value.StatusChanged)
			{
				keyValuePair.Value.ProcessStatusChanged();
				flag = true;
			}
		}
		if (flag)
		{
			UserState.Save(this, false);
		}
	}

	// Token: 0x06006ACA RID: 27338 RVA: 0x001F3A30 File Offset: 0x001F1C30
	public void AdminUnlockGameModes()
	{
		foreach (KeyValuePair<string, GameModeUserState> keyValuePair in this._gameModes)
		{
			keyValuePair.Value.Unlock();
		}
		this.AdminSave();
	}

	// Token: 0x06006ACB RID: 27339 RVA: 0x001F3AA4 File Offset: 0x001F1CA4
	public void AminUnlockEpisodes()
	{
		this.AdminUnlockCampaigns(this._episodes);
	}

	// Token: 0x06006ACC RID: 27340 RVA: 0x001F3AB4 File Offset: 0x001F1CB4
	private void AdminUnlockCampaigns(Dictionary<string, CampaignPhaseUserState> campaings)
	{
		foreach (KeyValuePair<string, CampaignPhaseUserState> keyValuePair in campaings)
		{
			keyValuePair.Value.AdminUnlock();
		}
		this.AdminSave();
	}

	// Token: 0x06006ACD RID: 27341 RVA: 0x001F3B20 File Offset: 0x001F1D20
	public bool IsCompletedLevelAnimationRequired(int levelId)
	{
		CampaignPhaseUserState currentCampaign = this.GetCurrentCampaign();
		return currentCampaign != null && currentCampaign.CompletedLevelAnimation && currentCampaign.CompletedLevel == levelId;
	}

	// Token: 0x06006ACE RID: 27342 RVA: 0x001F3B54 File Offset: 0x001F1D54
	public void ProcessNextLevelUnlocked()
	{
		CampaignPhaseUserState currentCampaign = this.GetCurrentCampaign();
		if (currentCampaign == null)
		{
			return;
		}
		currentCampaign.ProcessCompletelLevelAnimation();
	}

	// Token: 0x06006ACF RID: 27343 RVA: 0x001F3B78 File Offset: 0x001F1D78
	public ItemUserState GetOrCreateUserStateById(int itemId)
	{
		ItemUserState itemUserState = this._itemsOwned.Find((ItemUserState i) => i.ItemId == itemId);
		if (itemUserState == null)
		{
			itemUserState = new ItemUserState(itemId);
			this._itemsOwned.Add(itemUserState);
		}
		return itemUserState;
	}

	// Token: 0x06006AD0 RID: 27344 RVA: 0x001F3BCC File Offset: 0x001F1DCC
	public void IAPComplete(IAPData iap)
	{
		string category = "PlayStore";
		if (iap.Coins > 0)
		{
			this.AddCoins(iap.Coins, true, true, category, iap.IapId);
		}
		if (iap.Gems > 0)
		{
			this.AddGems(iap.Gems, true, true, category, iap.IapId);
		}
	}

	// Token: 0x06006AD1 RID: 27345 RVA: 0x001F3C24 File Offset: 0x001F1E24
	public bool CanBuyItem(int itemId)
	{
		return this.CheckUserCanPayItem(this.GetItemDataById(itemId));
	}

	// Token: 0x06006AD2 RID: 27346 RVA: 0x001F3C34 File Offset: 0x001F1E34
	public bool AssignStorageItem(int itemId, bool save, bool forceSend, string category, string subcategory)
	{
		ItemUserState orCreateUserStateById = this.GetOrCreateUserStateById(itemId);
		orCreateUserStateById.Count++;
		EventTrackerHelper.BoosterEarned(string.Empty, -1L, -1, -1, string.Empty, string.Empty, orCreateUserStateById.ItemDataRef.Name, orCreateUserStateById.ItemDataRef.Id, true, category, subcategory);
		if (save)
		{
			UserState.Save(this, forceSend);
		}
		return true;
	}

	// Token: 0x06006AD3 RID: 27347 RVA: 0x001F3C98 File Offset: 0x001F1E98
	public bool CanBuyNotPaidIAP(IAPData iap, string category, string subcategory)
	{
		if (!this.Pay(iap.CostResource, category, subcategory))
		{
			return false;
		}
		if (iap.Coins != 0)
		{
			this.AddCoins(iap.Coins, true, true, category, subcategory);
		}
		if (iap.Gems != 0)
		{
			this.AddGems(iap.Gems, true, true, category, subcategory);
		}
		return true;
	}

	// Token: 0x06006AD4 RID: 27348 RVA: 0x001F3CF4 File Offset: 0x001F1EF4
	public bool BuyStorageItem(int itemId, string category, string subcategory, bool sendTracker = true)
	{
		ItemData itemDataById = this.GetItemDataById(itemId);
		if (!this.CheckUserCanPayItem(itemDataById))
		{
			return false;
		}
		ItemUserState orCreateUserStateById = this.GetOrCreateUserStateById(itemId);
		int amount = itemDataById.Price();
		if (itemDataById.BuyUsing == PayMethod.COINS)
		{
			this.RemoveCoins(amount, false, "Booster", itemId.ToString());
		}
		else
		{
			this.RemoveGems(amount, false, "Booster", itemId.ToString());
		}
		orCreateUserStateById.Count++;
		if (sendTracker)
		{
			EventTrackerHelper.BoosterEarned(string.Empty, -1L, -1, -1, string.Empty, string.Empty, orCreateUserStateById.ItemDataRef.Name, orCreateUserStateById.ItemDataRef.Id, true, category, subcategory);
		}
		UserState.Save(this, false);
		return true;
	}

	// Token: 0x06006AD5 RID: 27349 RVA: 0x001F3DAC File Offset: 0x001F1FAC
	public void BuyCrystal(ShopItemData itemData)
	{
		if (itemData.BuyUsing == PayMethod.COINS)
		{
			this.RemoveCoins(itemData.Coins, false, ResourceData.GetStringResource(itemData.Type), itemData.Id.ToString());
		}
		else if (itemData.BuyUsing == PayMethod.GEMS)
		{
			this.RemoveGems(itemData.Gems, false, ResourceData.GetStringResource(itemData.Type), itemData.Id.ToString());
		}
		ResourceData resource = new ResourceData(itemData.Type, itemData.Amount, 0, 0);
		this.AddResource(resource, "Store", string.Empty, true, false);
	}

	// Token: 0x06006AD6 RID: 27350 RVA: 0x001F3E48 File Offset: 0x001F2048
	public void ClaimRewardDragon(CampaignPhaseData campaignData)
	{
		int dragonUnlocked = campaignData.DragonUnlocked;
		int dragonUnlockedLevel = campaignData.DragonUnlockedLevel;
		DragonData dragonById = GameData.Instance.GetDragonById(dragonUnlocked);
		if (!this.OwnsDragon(dragonById))
		{
			this.DragonOwned(dragonById);
			DragonUserState dragonUserState = null;
			this._dragons.TryGetValue(dragonById.Id, out dragonUserState);
			if (dragonUserState != null)
			{
				dragonUserState.AddExperienceForLevel(dragonUserState, dragonUnlockedLevel);
				this.UpdateDragonEvolution(dragonUserState);
			}
			EventTrackerHelper.BuyDragon(dragonById.Id, dragonById.Name, dragonUserState.Level, dragonUserState.SelectedSkin, string.Empty, string.Empty, string.Empty, 0, 0, true);
		}
	}

	// Token: 0x06006AD7 RID: 27351 RVA: 0x001F3EDC File Offset: 0x001F20DC
	public bool BuyDragon(int idDragon)
	{
		DragonData dragonById = GameData.Instance.GetDragonById(idDragon);
		if (!this.CheckUserCanPayDragon(dragonById))
		{
			return false;
		}
		int soft_currency = 0;
		int hard_currency = 0;
		if (dragonById.Cost.CostType == CostDragon.UseToBuy.COINS)
		{
			soft_currency = dragonById.Cost.Quantity;
			this.RemoveCoins(dragonById.Cost.Quantity, false, "Dragon", dragonById.Name);
		}
		else if (dragonById.Cost.CostType == CostDragon.UseToBuy.GEMS)
		{
			hard_currency = dragonById.Cost.Quantity;
			this.RemoveGems(dragonById.Cost.Quantity, false, "Dragon", dragonById.Name);
		}
		this.DragonOwned(dragonById);
		DragonUserState dragonUserState = null;
		this._dragons.TryGetValue(dragonById.Id, out dragonUserState);
		EventTrackerHelper.BuyDragon(dragonById.Id, dragonById.Name, dragonUserState.Level, dragonUserState.SelectedSkin, string.Empty, string.Empty, string.Empty, soft_currency, hard_currency, false);
		if (dragonUserState != null)
		{
			dragonUserState.AddExperienceForLevel(dragonUserState, dragonById.StartLevel);
			this.UpdateDragonEvolution(dragonUserState);
		}
		this.CampaignScoreCalculator();
		UserState.Save(this, true);
		return true;
	}

	// Token: 0x06006AD8 RID: 27352 RVA: 0x001F3FF4 File Offset: 0x001F21F4
	public bool BuyLifeItem(int itemId, string category, string subcategory)
	{
		if (this.BuyStorageItem(itemId, category, subcategory, false))
		{
			this.AddLives(1, true);
			return true;
		}
		return false;
	}

	// Token: 0x06006AD9 RID: 27353 RVA: 0x001F4010 File Offset: 0x001F2210
	public bool UseItem(int itemId)
	{
		return this.UseItem(this.GetItemUserStateById(itemId));
	}

	// Token: 0x06006ADA RID: 27354 RVA: 0x001F4020 File Offset: 0x001F2220
	private bool UseItem(ItemUserState item)
	{
		if (item != null)
		{
			item.Count--;
			UserState.Save(this, false);
			return true;
		}
		return false;
	}

	// Token: 0x06006ADB RID: 27355 RVA: 0x001F4040 File Offset: 0x001F2240
	public bool OwnsDragon(DragonData dragon)
	{
		return this._dragons.ContainsKey(dragon.Id);
	}

	// Token: 0x06006ADC RID: 27356 RVA: 0x001F4054 File Offset: 0x001F2254
	private ItemData GetItemDataById(int itemId)
	{
		return GameData.Instance.GetItemById(itemId);
	}

	// Token: 0x06006ADD RID: 27357 RVA: 0x001F4064 File Offset: 0x001F2264
	private bool CheckUserCanPayItem(ItemData itemData)
	{
		if (itemData != null)
		{
			if (itemData.BuyUsing == PayMethod.COINS)
			{
				if (this.Coins >= itemData.Price())
				{
					return true;
				}
			}
			else if (this.Gems >= itemData.Price())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06006ADE RID: 27358 RVA: 0x001F40B0 File Offset: 0x001F22B0
	private bool CheckUserCanPaySkin(SkinsDragon skinData)
	{
		if (skinData != null)
		{
			if (skinData.Cost.CostType == CostDragon.UseToBuy.COINS)
			{
				if (this.Coins >= skinData.Cost.Quantity)
				{
					return true;
				}
			}
			else if (this.Gems >= skinData.Cost.Quantity)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06006ADF RID: 27359 RVA: 0x001F410C File Offset: 0x001F230C
	private bool CheckUserCanPayDragon(DragonData dragonData)
	{
		if (dragonData != null)
		{
			if (dragonData.Cost.CostType == CostDragon.UseToBuy.COINS)
			{
				if (this.Coins >= dragonData.Cost.Quantity)
				{
					return true;
				}
			}
			else if (this.Gems >= dragonData.Cost.Quantity)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06006AE0 RID: 27360 RVA: 0x001F4168 File Offset: 0x001F2368
	public bool CheckUserCanPay(ResourceData rd)
	{
		return (rd.TypeResource == GameResourcesManager.ResourceType.GOLD && rd.Value <= this.Coins) || (rd.TypeResource == GameResourcesManager.ResourceType.GEMS && rd.Value <= this.Gems);
	}

	// Token: 0x06006AE1 RID: 27361 RVA: 0x001F41B4 File Offset: 0x001F23B4
	private bool Pay(ResourceData rd, string category, string subcategory)
	{
		if (!this.CheckUserCanPay(rd))
		{
			return false;
		}
		if (rd.TypeResource == GameResourcesManager.ResourceType.GOLD)
		{
			this.RemoveCoins(rd.Value, true, category, subcategory);
			return true;
		}
		if (rd.TypeResource == GameResourcesManager.ResourceType.GEMS)
		{
			this.RemoveGems(rd.Value, true, category, subcategory);
			return true;
		}
		return false;
	}

	// Token: 0x06006AE2 RID: 27362 RVA: 0x001F420C File Offset: 0x001F240C
	public void EndTutorial(int rootTutorial)
	{
		if (this._tutorials.Contains(rootTutorial))
		{
			this._tutorials.Remove(rootTutorial);
			this._tutorialCompleted.Add(rootTutorial);
			UserState.Save(this, true);
		}
	}

	// Token: 0x06006AE3 RID: 27363 RVA: 0x001F424C File Offset: 0x001F244C
	public void SkipTutorials()
	{
		this._tutorials.Clear();
		this.AdminSave();
	}

	// Token: 0x06006AE4 RID: 27364 RVA: 0x001F4260 File Offset: 0x001F2460
	public bool ExistTutorial(int rootTutorial)
	{
		return this._tutorials.Contains(rootTutorial);
	}

	// Token: 0x06006AE5 RID: 27365 RVA: 0x001F4270 File Offset: 0x001F2470
	public int GetIdTutorial(int id)
	{
		int result = -1;
		if (id < this._tutorials.Count)
		{
			result = this._tutorials[id];
		}
		return result;
	}

	// Token: 0x06006AE6 RID: 27366 RVA: 0x001F42A0 File Offset: 0x001F24A0
	public int NumTutorials()
	{
		if (this._tutorials == null)
		{
			return 0;
		}
		return this._tutorials.Count;
	}

	// Token: 0x06006AE7 RID: 27367 RVA: 0x001F42BC File Offset: 0x001F24BC
	public void Revive(int checkpoint, int gemsRevive)
	{
		LevelData levelById = GameData.Instance.GetLevelById(this.CurrentLevel);
		if (levelById == null)
		{
			return;
		}
		EventTrackerHelper.StageRevive(levelById.Name, (long)levelById.Id, levelById.NodeId, levelById.lvlworld, GameData.Instance.GameModeString, levelById.CampaignId, gemsRevive);
		this.RemoveGems(gemsRevive, true, "revive", EventTrackerHelper.GetStageSessionUID());
	}

	// Token: 0x06006AE8 RID: 27368 RVA: 0x001F4324 File Offset: 0x001F2524
	public bool IsCinematicActive(string episode_ID)
	{
		bool flag = this._episodes.ContainsKey(episode_ID) && this._episodes[episode_ID].MaxLevelReached == GameData.Instance.GetFirstLevelInCampaign(GAMEMODE.EPISODE, episode_ID).Id;
		bool flag2 = GameData.Instance.GameMode == GAMEMODE.EPISODE && GameData.Instance.GetGlobalSettingsByKeyBool("show_introduction", false) && GameData.Instance.GetEpisode(episode_ID).ShowCinematicNodemap;
		bool flag3 = this._cinematicByEpisode != null && this._cinematicByEpisode.ContainsKey(episode_ID) && this._cinematicByEpisode[episode_ID];
		return flag2 && flag3 && flag;
	}

	// Token: 0x06006AE9 RID: 27369 RVA: 0x001F43E0 File Offset: 0x001F25E0
	public void DisableCinematic(string episode_ID)
	{
		if (episode_ID == null || this._cinematicByEpisode == null || !this._cinematicByEpisode.ContainsKey(episode_ID) || !this._cinematicByEpisode[episode_ID])
		{
			return;
		}
		this._cinematicByEpisode[episode_ID] = false;
		if (this != null)
		{
			UserState.Save(this, false);
		}
	}

	// Token: 0x06006AEA RID: 27370 RVA: 0x001F443C File Offset: 0x001F263C
	public int GetDragonEvolveTS(int idDragon)
	{
		DragonUserState dragonOwnedById = this.GetDragonOwnedById(idDragon);
		return (dragonOwnedById != null) ? dragonOwnedById.TimeToFinishEvolution : DragonCapData.DefaultEvolutionTime;
	}

	// Token: 0x06006AEB RID: 27371 RVA: 0x001F4468 File Offset: 0x001F2668
	public bool IsDragonEvolving(int idDragon)
	{
		DragonUserState dragonOwnedById = this.GetDragonOwnedById(idDragon);
		return dragonOwnedById != null && dragonOwnedById.Evolving;
	}

	// Token: 0x06006AEC RID: 27372 RVA: 0x001F448C File Offset: 0x001F268C
	public bool SetStartEvolutionDragon(int time, int idDragon)
	{
		DragonUserState dragonOwnedById = this.GetDragonOwnedById(idDragon);
		if (dragonOwnedById == null)
		{
			return false;
		}
		dragonOwnedById.TimeToFinishEvolution = (int)TimeUtils.GetTimestampDouble(TimeUtils.Now) + time;
		dragonOwnedById.Evolving = true;
		UserState.Save(this, true);
		return true;
	}

	// Token: 0x06006AED RID: 27373 RVA: 0x001F44CC File Offset: 0x001F26CC
	public bool EvolveDragon(int idDragon, int gemsCost)
	{
		DragonUserState dragonOwnedById = this.GetDragonOwnedById(idDragon);
		if (dragonOwnedById == null)
		{
			return false;
		}
		dragonOwnedById.IncreaseDragonEvolution();
		if (gemsCost > 0)
		{
			this.RemoveGems(gemsCost, false, "evolve_speed_up", idDragon.ToString());
		}
		UserState.Save(this, true);
		return true;
	}

	// Token: 0x06006AEE RID: 27374 RVA: 0x001F4514 File Offset: 0x001F2714
	public ResourceData GetResourceCostForStat(int currentStatLevel)
	{
		return GameData.Instance.DragonBoostCost.GetBoostInfo(currentStatLevel).Cost;
	}

	// Token: 0x06006AEF RID: 27375 RVA: 0x001F452C File Offset: 0x001F272C
	public bool BuyDragonUpgrade(int dragonID)
	{
		DragonData dragonById = GameData.Instance.GetDragonById(dragonID);
		if (dragonById == null)
		{
			return false;
		}
		if (!this.OwnsDragon(dragonById))
		{
			return false;
		}
		DragonUserState dragonOwnedById = this.GetDragonOwnedById(dragonID);
		if (dragonOwnedById == null)
		{
			return false;
		}
		int boostLevel = dragonOwnedById.BoostLevel;
		ResourceData resourceCostForStat = this.GetResourceCostForStat(boostLevel);
		if (this.Pay(resourceCostForStat, "Dragon_Upgrade", dragonById.Name))
		{
			dragonOwnedById.IncreaseStat();
			EventTrackerHelper.DragonBoostPurchased(dragonID, dragonOwnedById.Level, resourceCostForStat.Value, dragonOwnedById.BoostLevel);
			UserState.Save(this, false);
			return true;
		}
		return false;
	}

	// Token: 0x06006AF0 RID: 27376 RVA: 0x001F45BC File Offset: 0x001F27BC
	public bool CanStatBeImproved(int dragonID, STATS_DRAGON dragonStat)
	{
		if (!this.OwnsDragon(GameData.Instance.GetDragonById(dragonID)))
		{
			return false;
		}
		DragonUserState dragonOwnedById = this.GetDragonOwnedById(dragonID);
		return !GameData.Instance.DragonBoostCost.IsAtMax(dragonOwnedById.BoostLevel);
	}

	// Token: 0x06006AF1 RID: 27377 RVA: 0x001F4604 File Offset: 0x001F2804
	private void CheckPreviousLevel(int level, int nextLevel, int currentDragon)
	{
	}

	// Token: 0x06006AF2 RID: 27378 RVA: 0x001F4608 File Offset: 0x001F2808
	public bool AddExperienceToDragon(int dragonID, bool save, bool track, int exp, string category, string subcategory, int amount = 1)
	{
		DragonData dragonById = GameData.Instance.GetDragonById(dragonID);
		DragonUserState dragonOwnedById = this.GetDragonOwnedById(dragonID);
		int level = dragonOwnedById.Level;
		int expForMaxLevel = GameData.Instance.DragonLevelExperience.GetExpForMaxLevel(dragonOwnedById.DragonDataRef.MaxLevel);
		int num = expForMaxLevel - dragonOwnedById.Experience;
		float stat = dragonOwnedById.GetStat(STATS_DRAGON.HEALTH);
		float stat2 = dragonOwnedById.GetStat(STATS_DRAGON.ATTACK_DMG);
		if (!dragonOwnedById.MaxLevel && num >= exp)
		{
			dragonOwnedById.AddExperience(exp);
		}
		else if (!dragonOwnedById.MaxLevel)
		{
			dragonOwnedById.AddExperience(num);
		}
		int level2 = dragonOwnedById.Level;
		if (track)
		{
			EventTrackerHelper.ExperienceUpDragon(dragonById.Id, dragonById.Name, level, level2, dragonOwnedById.SelectedSkin, string.Empty, string.Empty, string.Empty, exp, category, subcategory);
		}
		if (level < level2)
		{
			EventTrackerHelper.LevelUpDragon(dragonById.Id, dragonById.Name, level, level2, dragonOwnedById.SelectedSkin, string.Empty, string.Empty, string.Empty, exp, category, subcategory);
			float stat3 = dragonOwnedById.GetStat(STATS_DRAGON.HEALTH);
			float stat4 = dragonOwnedById.GetStat(STATS_DRAGON.ATTACK_DMG);
			this.CampaignScoreCalculator();
			if (track)
			{
				EventTrackerHelper.LevelUpDragonStat(dragonById.Id, dragonById.Name, level, level2, dragonOwnedById.SelectedSkin, string.Empty, string.Empty, string.Empty, level2, "level_up", string.Empty, STATS_DRAGON.HEALTH.ToString(), stat, stat3, 0f, 0f, false);
				EventTrackerHelper.LevelUpDragonStat(dragonById.Id, dragonById.Name, level, level2, dragonOwnedById.SelectedSkin, string.Empty, string.Empty, string.Empty, level2, "level_up", string.Empty, STATS_DRAGON.ATTACK_DMG.ToString(), stat2, stat4, 0f, 0f, false);
			}
		}
		if (save)
		{
			UserState.Save(this, false);
		}
		return true;
	}

	// Token: 0x06006AF3 RID: 27379 RVA: 0x001F47DC File Offset: 0x001F29DC
	public void AddGems(int amount, bool save, bool forceSend, string category, string subcategory)
	{
		this.Gems += amount;
		EventTrackerHelper.GemsEarning((long)amount, category, subcategory);
		if (save)
		{
			UserState.Save(this, forceSend);
		}
	}

	// Token: 0x06006AF4 RID: 27380 RVA: 0x001F4810 File Offset: 0x001F2A10
	private void RemoveGems(int amount, bool save, string category, string subcategory)
	{
		this.Gems -= amount;
		this.Gems = Mathf.Max(0, this.Gems);
		EventTrackerHelper.GemsSpending((long)amount, category, subcategory);
		if (save)
		{
			UserState.Save(this, false);
		}
	}

	// Token: 0x06006AF5 RID: 27381 RVA: 0x001F4854 File Offset: 0x001F2A54
	public void AddRedCrystals(int amount, bool save, bool forceSend, string category, string subcategory)
	{
		this.RedCrystals += amount;
		EventTrackerHelper.CrystalEarning((long)amount, category, subcategory, "rc");
		if (save)
		{
			UserState.Save(this, forceSend);
		}
	}

	// Token: 0x06006AF6 RID: 27382 RVA: 0x001F488C File Offset: 0x001F2A8C
	public void RemoveRedCrystals(int amount, bool save, string category, string subcategory)
	{
		this.RedCrystals -= amount;
		this.RedCrystals = Mathf.Max(0, this.RedCrystals);
		EventTrackerHelper.CrystalSpending((long)amount, category, subcategory, "rc");
		if (save)
		{
			UserState.Save(this, false);
		}
	}

	// Token: 0x06006AF7 RID: 27383 RVA: 0x001F48D8 File Offset: 0x001F2AD8
	public void AddKeys(int amount, bool save, bool forceSend, string category, string subcategory)
	{
		this.Keys += amount;
		EventTrackerHelper.KeysEarning((long)amount, category, subcategory);
		if (save)
		{
			UserState.Save(this, forceSend);
		}
	}

	// Token: 0x06006AF8 RID: 27384 RVA: 0x001F490C File Offset: 0x001F2B0C
	public void RemoveKeys(int amount, bool save, string category, string subcategory)
	{
		this.Keys -= amount;
		this.Keys = Mathf.Max(0, this.Keys);
		EventTrackerHelper.KeysSpending((long)amount, category, subcategory);
		if (save)
		{
			UserState.Save(this, false);
		}
	}

	// Token: 0x06006AF9 RID: 27385 RVA: 0x001F4950 File Offset: 0x001F2B50
	public void RewardDragon(int uniqueId, bool save, bool forceSend = false)
	{
		DragonData dragonData = null;
		SkinsDragon dragonSkinsByUniqueSkinId = GameData.Instance.GetDragonSkinsByUniqueSkinId(uniqueId);
		if (dragonSkinsByUniqueSkinId != null && !this._dragons.ContainsKey(dragonSkinsByUniqueSkinId.DragonID))
		{
			dragonData = GameData.Instance.GetDragonById(dragonSkinsByUniqueSkinId.DragonID);
			this.DragonOwned(dragonData);
		}
		if (dragonData != null)
		{
			EventTrackerHelper.BuyDragon(dragonData.Id, dragonData.Name, 1, 0, string.Empty, string.Empty, string.Empty, 0, 0, true);
			this.CampaignScoreCalculator();
		}
		if (save)
		{
			UserState.Save(this, forceSend);
		}
	}

	// Token: 0x06006AFA RID: 27386 RVA: 0x001F49E0 File Offset: 0x001F2BE0
	public void RewardSkin(int uniqueId, bool save, bool forceSend = false)
	{
		SkinsDragon dragonSkinsByUniqueSkinId = GameData.Instance.GetDragonSkinsByUniqueSkinId(uniqueId);
		if (dragonSkinsByUniqueSkinId != null)
		{
			this.AddOrCreateOwnedDragonSkin(dragonSkinsByUniqueSkinId.DragonID, dragonSkinsByUniqueSkinId.SkinID, false);
			this.CampaignScoreCalculator();
		}
		if (save)
		{
			UserState.Save(this, forceSend);
		}
	}

	// Token: 0x06006AFB RID: 27387 RVA: 0x001F4A28 File Offset: 0x001F2C28
	public void AddResource(ResourceData resource, string category, string subcategory, bool save = true, bool forceSend = false)
	{
		switch (resource.TypeResource)
		{
		case GameResourcesManager.ResourceType.GOLD:
			this.AddCoins(resource.Value, save, forceSend, category, subcategory);
			break;
		case GameResourcesManager.ResourceType.GEMS:
			this.AddGems(resource.Value, save, forceSend, category, subcategory);
			break;
		case GameResourcesManager.ResourceType.BRICKS:
			break;
		case GameResourcesManager.ResourceType.LIVES:
			this.AddLives(resource.Value, save);
			break;
		case GameResourcesManager.ResourceType.POTION:
			break;
		case GameResourcesManager.ResourceType.ENERGY:
			break;
		case GameResourcesManager.ResourceType.BOOSTER:
		{
			ItemData itemById = GameData.Instance.GetItemById(resource.Type);
			if (itemById.ItemType == PowerUpType.HEART)
			{
				this.AddLives(resource.Value, save);
			}
			else
			{
				for (int i = 0; i < resource.Value; i++)
				{
					this.AssignStorageItem(resource.Type, save, forceSend, category, subcategory);
				}
			}
			break;
		}
		case GameResourcesManager.ResourceType.DRAGON:
			if (resource.HasValidDragonOrSkin())
			{
				this.RewardDragon(resource.Type, save, forceSend);
			}
			else if (resource.CanGetDragonRewardByTier())
			{
				resource.GetDragonResourceRewardByTier();
				if (resource.Type != -1)
				{
					this.RewardDragon(resource.Type, save, forceSend);
				}
			}
			break;
		case GameResourcesManager.ResourceType.SKIN:
			if (resource.HasValidDragonOrSkin())
			{
				this.RewardSkin(resource.Type, save, forceSend);
			}
			else if (resource.CanGetDragonSkinRewardByTier())
			{
				resource.GetSkinResourceRewardByTier();
				if (resource.Type != -1)
				{
					this.RewardSkin(resource.Type, save, forceSend);
				}
			}
			break;
		case GameResourcesManager.ResourceType.RED_CRYSTAL:
			this.AddRedCrystals(resource.Value, save, forceSend, category, subcategory);
			break;
		case GameResourcesManager.ResourceType.BLUE_CRYSTAL:
			break;
		case GameResourcesManager.ResourceType.KEY:
			this.AddKeys(resource.Value, save, forceSend, category, subcategory);
			break;
		case GameResourcesManager.ResourceType.POTION_EXPERIENCE:
			break;
		default:
			Debug.LogError("UserState AddResource : Unexisting resource type");
			break;
		}
	}

	// Token: 0x06006AFC RID: 27388 RVA: 0x001F4C18 File Offset: 0x001F2E18
	public void AddCoins(int amount, bool save, bool forceSend, string category, string subcategory)
	{
		this.Coins += amount;
		this._scoreCoins += (long)amount;
		EventTrackerHelper.GoldEarning((long)amount, category, subcategory);
		if (save)
		{
			UserState.Save(this, forceSend);
		}
	}

	// Token: 0x06006AFD RID: 27389 RVA: 0x001F4C50 File Offset: 0x001F2E50
	public void RemoveCoins(int amount, bool save, string category, string subcategory)
	{
		this.Coins -= amount;
		this.Coins = Mathf.Max(0, this.Coins);
		EventTrackerHelper.GoldSpending((long)amount, category, subcategory);
		if (save)
		{
			UserState.Save(this, false);
		}
	}

	// Token: 0x06006AFE RID: 27390 RVA: 0x001F4C94 File Offset: 0x001F2E94
	public void ResetTutorials()
	{
		this._tutorials.Clear();
		this._tutorialCompleted.Clear();
		UserState.InitTutorials(ref this._tutorials);
		this.AdminSave();
	}

	// Token: 0x06006AFF RID: 27391 RVA: 0x001F4CC0 File Offset: 0x001F2EC0
	public void AdminBuyAllDragons()
	{
		List<DragonData> availableDragons = GameData.Instance.GetAvailableDragons();
		foreach (DragonData dragonData in availableDragons)
		{
			if (!this._dragons.ContainsKey(dragonData.Id))
			{
				this.ForceAddDragon(dragonData.Id);
			}
		}
		this.AdminSave();
	}

	// Token: 0x06006B00 RID: 27392 RVA: 0x001F4D50 File Offset: 0x001F2F50
	public void ForceAddDragon(int idDragon)
	{
		this._dragons.Add(idDragon, new DragonUserState(idDragon));
		this.AddOrCreateOwnedDragonSkin(idDragon, 0, false);
		this.IncreaseDragonLevelById(idDragon);
	}

	// Token: 0x06006B01 RID: 27393 RVA: 0x001F4D80 File Offset: 0x001F2F80
	public void AdminUnlockAllDragons()
	{
		List<DragonData> availableDragons = GameData.Instance.GetAvailableDragons();
		foreach (DragonData dragonData in availableDragons)
		{
			if (!this._dragons.ContainsKey(dragonData.Id) && !this._dragonsUnlocked.Contains(dragonData.Id))
			{
				this.AminUnlockDragon(dragonData.Id);
			}
		}
		this.AdminSave();
	}

	// Token: 0x06006B02 RID: 27394 RVA: 0x001F4E24 File Offset: 0x001F3024
	public void AdminLevelDownAllDragons()
	{
		foreach (KeyValuePair<int, DragonUserState> keyValuePair in this._dragons)
		{
			keyValuePair.Value.SetLevel(1);
		}
		this.AdminSave();
	}

	// Token: 0x06006B03 RID: 27395 RVA: 0x001F4E98 File Offset: 0x001F3098
	public void AdminLevelUpAllDragons()
	{
		foreach (KeyValuePair<int, DragonUserState> keyValuePair in this._dragons)
		{
			int dragonMaxLevel = GameData.Instance.GetDragonMaxLevel(keyValuePair.Key);
			keyValuePair.Value.SetLevel(dragonMaxLevel);
		}
		this.AdminSave();
	}

	// Token: 0x06006B04 RID: 27396 RVA: 0x001F4F1C File Offset: 0x001F311C
	public void FastForwardTime()
	{
		this._lifeLostTime = TimeEx.GetTimeStampD() - GameData.Instance.RefillTime() + 60.0;
		this._freeGatchaGivenTS -= 86400.0;
		this.AdminSave();
	}

	// Token: 0x06006B05 RID: 27397 RVA: 0x001F4F68 File Offset: 0x001F3168
	public void AdminGiveLives(int lives)
	{
		this._lives = lives;
		this._lifeLostTime = TimeEx.GetTimeStampD();
		this.UpdateLifeValue();
		this.AdminSave();
	}

	// Token: 0x06006B06 RID: 27398 RVA: 0x001F4F88 File Offset: 0x001F3188
	public void AdminRemoveLives()
	{
		this._lives = 0;
		this._lifeLostTime = TimeEx.GetTimeStampD();
		this.UpdateLifeValue();
		this.AdminSave();
	}

	// Token: 0x06006B07 RID: 27399 RVA: 0x001F4FA8 File Offset: 0x001F31A8
	public void GetFullLives(int gems, string category, string subcategory)
	{
		this.RemoveGems(gems, false, category, subcategory);
		this._lives = this.MaxLivesToRegenerate;
		this.UpdateLifeValue();
		UserState.Save(this, true);
	}

	// Token: 0x06006B08 RID: 27400 RVA: 0x001F4FD8 File Offset: 0x001F31D8
	public void AddLives(int amount, bool save)
	{
		this._lives += amount;
		this.UpdateLifeValue();
		EventTrackerHelper.EnergyEarning("Heart", (short)amount);
		if (save)
		{
			UserState.Save(this, true);
		}
	}

	// Token: 0x06006B09 RID: 27401 RVA: 0x001F5008 File Offset: 0x001F3208
	public void AdminGiveCoins()
	{
		this.AddCoins(500000, true, false, "AdminPanel", string.Empty);
		this.AdminSave();
	}

	// Token: 0x06006B0A RID: 27402 RVA: 0x001F5028 File Offset: 0x001F3228
	public void AdminGiveCrystalsForEpisode(string episode)
	{
		CampaignPhaseUserState campaign = this.GetCampaign(GAMEMODE.EPISODE, episode);
		if (campaign != null)
		{
			Dictionary<int, LevelUserState> levels = campaign.Levels;
			foreach (KeyValuePair<int, LevelUserState> keyValuePair in levels)
			{
				List<SpawnResourceData> allSpawnResourceData = GameData.Instance.GetAllSpawnResourceData(GAMEMODE.EPISODE, keyValuePair.Key);
				foreach (SpawnResourceData spawnResourceData in allSpawnResourceData)
				{
					if (spawnResourceData.ResourceToSpawn.TypeResource == GameResourcesManager.ResourceType.RED_CRYSTAL)
					{
						keyValuePair.Value.AddItemPickedToCollected(spawnResourceData.ResourceToSpawn.TypeResource, spawnResourceData.ResourceId);
					}
				}
			}
			this.AdminSave();
		}
	}

	// Token: 0x06006B0B RID: 27403 RVA: 0x001F5134 File Offset: 0x001F3334
	public void AdminGiveGems()
	{
		this.AddGems(50000, true, false, "AdminPanel", string.Empty);
		this.AdminSave();
	}

	// Token: 0x06006B0C RID: 27404 RVA: 0x001F5154 File Offset: 0x001F3354
	public void AdminGiveKeys()
	{
		this.AddKeys(10, true, false, "AdminPanel", string.Empty);
		this.AdminSave();
	}

	// Token: 0x06006B0D RID: 27405 RVA: 0x001F5170 File Offset: 0x001F3370
	public void AdminForceMaxLevelLegacy(int level)
	{
		this._maxLevelReached = level;
		this.AdminSave();
	}

	// Token: 0x06006B0E RID: 27406 RVA: 0x001F5180 File Offset: 0x001F3380
	public void AdminForceUserStateVersionLegacy()
	{
		this._versionNumber = 1.6f;
		this.AdminSave();
	}

	// Token: 0x06006B0F RID: 27407 RVA: 0x001F5194 File Offset: 0x001F3394
	public void AdminForceUserStateNewVersion()
	{
		this._versionNumber = 3.2f;
		this.AdminSave();
	}

	// Token: 0x06006B10 RID: 27408 RVA: 0x001F51A8 File Offset: 0x001F33A8
	public void AminRemoveKeys()
	{
		this._keys = 0;
		this.AdminSave();
	}

	// Token: 0x06006B11 RID: 27409 RVA: 0x001F51B8 File Offset: 0x001F33B8
	private bool AdminBuyStorageItemInCheat(int itemId, int numberCheats)
	{
		ItemUserState orCreateUserStateById = this.GetOrCreateUserStateById(itemId);
		orCreateUserStateById.Count += numberCheats;
		this.AdminSave();
		return true;
	}

	// Token: 0x06006B12 RID: 27410 RVA: 0x001F51E4 File Offset: 0x001F33E4
	public void AdminAddBoosters()
	{
		for (int i = 0; i < GameData.Instance.GetItemsCount(); i++)
		{
			ItemData itemById = GameData.Instance.GetItemById(i);
			if (itemById != null)
			{
				this.AdminBuyStorageItemInCheat(itemById.Id, 100);
			}
		}
		this.AdminSave();
	}

	// Token: 0x06006B13 RID: 27411 RVA: 0x001F5234 File Offset: 0x001F3434
	public void AdminClearFriends()
	{
		this._aFriends.Clear();
		this.AdminSave();
	}

	// Token: 0x06006B14 RID: 27412 RVA: 0x001F5248 File Offset: 0x001F3448
	public void ClearResources()
	{
		this.Gems = 0;
		this.Coins = 0;
		this.RedCrystals = 0;
		this.Keys = 0;
		this._itemsOwned.Clear();
		this.AdminSave();
	}

	// Token: 0x06006B15 RID: 27413 RVA: 0x001F5284 File Offset: 0x001F3484
	public void ClearDragons()
	{
		this._dragons.Clear();
		this.DragonOwned(GameData.Instance.GetDragonById(0));
		this.AdminSave();
	}

	// Token: 0x06006B16 RID: 27414 RVA: 0x001F52B4 File Offset: 0x001F34B4
	public void ClearDragonsSkins()
	{
		this._dragonskins.Clear();
		foreach (KeyValuePair<int, DragonUserState> keyValuePair in this._dragons)
		{
			this.AddOrCreateOwnedDragonSkin(keyValuePair.Key, 0, false);
		}
		this.AdminSave();
	}

	// Token: 0x06006B17 RID: 27415 RVA: 0x001F5334 File Offset: 0x001F3534
	public void ForceCompleteLevel(GAMEMODE mode, string campaignId, int levelId, bool save)
	{
		GAMEMODE gameMode = GameData.Instance.GameMode;
		try
		{
			GameData.Instance.GameMode = mode;
			ContainerLevelData containerLevel = GameData.Instance.GetContainerLevel(mode);
			if (containerLevel == null)
			{
				return;
			}
			this._firstSession = false;
			List<int> requiredLevels = containerLevel.GetRequiredLevels(levelId);
			for (int i = 0; i < requiredLevels.Count; i++)
			{
				int levelId2 = requiredLevels[i];
				LevelData levelById = containerLevel.GetLevelById(levelId2);
				if (levelById == null)
				{
					break;
				}
				CampaignPhaseUserState campaign = this.GetCampaign(mode, levelById.CampaignId);
				if (campaign == null)
				{
					return;
				}
				campaign.LoadingLevel(levelById, true);
				campaign.CompleteLevel(levelById, containerLevel.GetLevels(levelById.CampaignId), this, false);
			}
			this.CampaignScoreCalculator();
			if (save)
			{
				UserState.Save(this, true);
			}
		}
		catch
		{
		}
		GameData.Instance.GameMode = gameMode;
	}

	// Token: 0x06006B18 RID: 27416 RVA: 0x001F5438 File Offset: 0x001F3638
	public List<UserState.SocialFriend> getFriends(bool allowFakes = true)
	{
		if (allowFakes)
		{
			return this._aFriends;
		}
		List<UserState.SocialFriend> list = new List<UserState.SocialFriend>();
		foreach (UserState.SocialFriend socialFriend in this._aFriends)
		{
			if (!socialFriend.isFake())
			{
				list.Add(socialFriend);
			}
		}
		return list;
	}

	// Token: 0x06006B19 RID: 27417 RVA: 0x001F54C0 File Offset: 0x001F36C0
	public List<UserState.SocialFriend> GetFakeFriends()
	{
		List<UserState.SocialFriend> list = new List<UserState.SocialFriend>();
		foreach (UserState.SocialFriend socialFriend in this._aFriends)
		{
			if (socialFriend.isFake())
			{
				list.Add(socialFriend);
			}
		}
		return list;
	}

	// Token: 0x06006B1A RID: 27418 RVA: 0x001F5538 File Offset: 0x001F3738
	public UserState.SocialFriend GetSocialFriend(string backendID)
	{
		for (int i = 0; i < this._aFriends.Count; i++)
		{
			if (this._aFriends[i].backendId == backendID)
			{
				return this._aFriends[i];
			}
		}
		return null;
	}

	// Token: 0x06006B1B RID: 27419 RVA: 0x001F558C File Offset: 0x001F378C
	public bool IsUserSocialFriend(string backendID)
	{
		for (int i = 0; i < this._aFriends.Count; i++)
		{
			if (this._aFriends[i].backendId == backendID)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06006B1C RID: 27420 RVA: 0x001F55D4 File Offset: 0x001F37D4
	public string getFriendBackendID(string socialId)
	{
		for (int i = 0; i < this._aFriends.Count; i++)
		{
			if (this._aFriends[i].socialId == socialId)
			{
				return this._aFriends[i].backendId;
			}
		}
		return null;
	}

	// Token: 0x06006B1D RID: 27421 RVA: 0x001F562C File Offset: 0x001F382C
	public string getFriendSocialId(string backendId)
	{
		for (int i = 0; i < this._aFriends.Count; i++)
		{
			if (this._aFriends[i].backendId == backendId)
			{
				return this._aFriends[i].socialId;
			}
		}
		return null;
	}

	// Token: 0x06006B1E RID: 27422 RVA: 0x001F5684 File Offset: 0x001F3884
	public string getFriendAlias(string backendId)
	{
		for (int i = 0; i < this._aFriends.Count; i++)
		{
			if (this._aFriends[i].backendId == backendId)
			{
				return this._aFriends[i].name;
			}
		}
		return string.Empty;
	}

	// Token: 0x06006B1F RID: 27423 RVA: 0x001F56E0 File Offset: 0x001F38E0
	public List<string> getAllFriendBackendID()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < this._aFriends.Count; i++)
		{
			list.Add(this._aFriends[i].backendId);
		}
		return list;
	}

	// Token: 0x06006B20 RID: 27424 RVA: 0x001F5728 File Offset: 0x001F3928
	public void ClearFriendsByPlatform(UserState.SocialPlatform platform)
	{
		this._aFriends.RemoveAll((UserState.SocialFriend friend) => friend.Platform == platform);
	}

	// Token: 0x06006B21 RID: 27425 RVA: 0x001F575C File Offset: 0x001F395C
	public void AddSocialFriend(string socialID, string backendId, string name, int currentNode, int maxScore, UserState.SocialPlatform platform)
	{
		this._aFriends.Add(new UserState.SocialFriend(socialID, backendId, name, currentNode, maxScore, platform));
	}

	// Token: 0x06006B22 RID: 27426 RVA: 0x001F5778 File Offset: 0x001F3978
	public bool CanPlayLevelMultiplayerByCategory(LevelMpData levelData)
	{
		return levelData != null && levelData.Categories != null && Array.Exists<MPCategory>(levelData.Categories, (MPCategory element) => element == this.CurrentTournamentCategoryType);
	}

	// Token: 0x06006B23 RID: 27427 RVA: 0x001F57B0 File Offset: 0x001F39B0
	public void ResetMicroSerieTimerIfNeeded()
	{
		if (this.GetTimeToResetMicroSerie() <= 0)
		{
			this._microSeriesStartTimeStamp = (int)TimeUtils.Timestamp;
			this.SaveState(true);
		}
	}

	// Token: 0x06006B24 RID: 27428 RVA: 0x001F57D4 File Offset: 0x001F39D4
	public void ResetCoinsIfNeeded()
	{
		if (!GameData.Instance.GetGlobalMicroSeriesByKey("need_heart_to_play").AsBool)
		{
			this._microSeriesMaxCoinsPerSession = 0;
		}
	}

	// Token: 0x06006B25 RID: 27429 RVA: 0x001F5804 File Offset: 0x001F3A04
	public void RefreshMicroSerieData(bool forceRefresh = false)
	{
		if (this.GetTimeToResetMicroSerie() <= 0 || forceRefresh)
		{
			this._microSeriesMaxCoinsPerSession = 0;
			this._microSeriesReviveShareAvailable = true;
			this._microSeriesWayPoints = new Dictionary<int, bool>();
			this.CalculateFastTrackWaypoints();
		}
	}

	// Token: 0x06006B26 RID: 27430 RVA: 0x001F5838 File Offset: 0x001F3A38
	private void CalculateFastTrackWaypoints()
	{
		List<MicroRewardData> microWayPoints = GameData.Instance.GetMicroWayPoints();
		for (int i = 0; i < microWayPoints.Count; i++)
		{
			this._microSeriesWayPoints.Add(microWayPoints[i].WayPoint, false);
		}
	}

	// Token: 0x06006B27 RID: 27431 RVA: 0x001F5880 File Offset: 0x001F3A80
	public int GetTimeToResetMicroSerie()
	{
		int num = (int)TimeUtils.Timestamp - this._microSeriesStartTimeStamp;
		int asInt = GameData.Instance.GetGlobalMicroSeriesByKey("reset_time_seconds").AsInt;
		return (int)Mathf.Max(0f, (float)(asInt - num));
	}

	// Token: 0x06006B28 RID: 27432 RVA: 0x001F58C0 File Offset: 0x001F3AC0
	public int GetCoinsToNextWaypoint()
	{
		MicroRewardData nextWayPointData = this.GetNextWayPointData();
		return (nextWayPointData == null) ? 0 : nextWayPointData.WayPoint;
	}

	// Token: 0x06006B29 RID: 27433 RVA: 0x001F58E8 File Offset: 0x001F3AE8
	public int GetCoinsToNextWaypointInGame()
	{
		MicroRewardData nextWayPointData = this.GetNextWayPointData();
		return (nextWayPointData == null) ? 0 : nextWayPointData.WayPoint;
	}

	// Token: 0x06006B2A RID: 27434 RVA: 0x001F5910 File Offset: 0x001F3B10
	public bool IsWaypointCleared(int waypoint)
	{
		return this._microSeriesWayPoints.Keys.Contains(waypoint) && this._microSeriesWayPoints[waypoint];
	}

	// Token: 0x06006B2B RID: 27435 RVA: 0x001F5938 File Offset: 0x001F3B38
	public void WaypointCleared(int waypoint)
	{
		MicroRewardData microWayPointByWayPoint = GameData.Instance.GetMicroWayPointByWayPoint(waypoint);
		if (microWayPointByWayPoint != null)
		{
			this._microSeriesWayPoints[waypoint] = true;
			microWayPointByWayPoint.UpdateRewardValue(GameData.Instance.GetMicroWayPointsGoldRewardsByNode(UserState.Instance.MaxLevelReachedAnyEpisode));
			this.AddResource(microWayPointByWayPoint.Reward, "FastTrack", "waypoint_" + waypoint, true, true);
		}
	}

	// Token: 0x06006B2C RID: 27436 RVA: 0x001F59A4 File Offset: 0x001F3BA4
	private MicroRewardData GetNextWayPointData()
	{
		int num = -1;
		foreach (KeyValuePair<int, bool> keyValuePair in this._microSeriesWayPoints)
		{
			if (!keyValuePair.Value)
			{
				num = keyValuePair.Key;
				break;
			}
		}
		return (num == -1) ? null : GameData.Instance.GetMicroWayPointByWayPoint(num);
	}

	// Token: 0x06006B2D RID: 27437 RVA: 0x001F5A38 File Offset: 0x001F3C38
	public string GetNextWayPointSprite()
	{
		MicroRewardData nextWayPointData = this.GetNextWayPointData();
		return (nextWayPointData == null) ? string.Empty : nextWayPointData.GetRewardIcon();
	}

	// Token: 0x06006B2E RID: 27438 RVA: 0x001F5A64 File Offset: 0x001F3C64
	public List<int> GetMicroLevelWaypoints()
	{
		return this._microSeriesWayPoints.Keys.ToList<int>();
	}

	// Token: 0x06006B2F RID: 27439 RVA: 0x001F5A78 File Offset: 0x001F3C78
	public List<int> GetMicroLevelWaypointsNotCleared()
	{
		List<int> list = new List<int>();
		foreach (int num in this._microSeriesWayPoints.Keys)
		{
			if (!this._microSeriesWayPoints[num])
			{
				list.Add(num);
			}
		}
		return list;
	}

	// Token: 0x06006B30 RID: 27440 RVA: 0x001F5AFC File Offset: 0x001F3CFC
	public bool AllMicroLevelWaypointsAreCleared()
	{
		return this.GetMicroLevelWaypointsNotCleared().Count == 0;
	}

	// Token: 0x06006B31 RID: 27441 RVA: 0x001F5B0C File Offset: 0x001F3D0C
	public MicroSeriesUserState GetCurrentMicroSerie()
	{
		if (!this.IsMicroSerieActive())
		{
			this.RefreshMicroSerieData(false);
			this.NewMicroSerie();
			if (this.MicroSeriesPlayed)
			{
				int maxLevelReachedAnyEpisode = this.MaxLevelReachedAnyEpisode;
				LevelData anyLevelById = GameData.Instance.GetAnyLevelById(GAMEMODE.EPISODE, maxLevelReachedAnyEpisode);
				EventTrackerHelper.StageStarted(anyLevelById.Name, (long)anyLevelById.Id, anyLevelById.NodeId, anyLevelById.lvlworld, "FastTrack", string.Empty, false, false, false, false, 0, string.Empty, false, ServiceLocator.Instance.LoadingManager.LastLoadedLevelLoadingTime, 0f);
			}
			else
			{
				EventTrackerHelper.StageStarted("-1", 0L, 0, 0, "FastTrack", string.Empty, false, false, false, false, 0, string.Empty, false, 0, 0f);
			}
		}
		return this._microSeriesUserState;
	}

	// Token: 0x06006B32 RID: 27442 RVA: 0x001F5BCC File Offset: 0x001F3DCC
	public bool IsMicroSerieActive()
	{
		return this._microSeriesUserState != null;
	}

	// Token: 0x06006B33 RID: 27443 RVA: 0x001F5BDC File Offset: 0x001F3DDC
	public MicroSeriesUserState NewMicroSerie()
	{
		this._microSeriesUserState = new MicroSeriesUserState();
		this._microSeriesUserState.Init();
		return this._microSeriesUserState;
	}

	// Token: 0x17000C2A RID: 3114
	// (get) Token: 0x06006B34 RID: 27444 RVA: 0x001F5BFC File Offset: 0x001F3DFC
	public bool IsMaxScore
	{
		get
		{
			return this._microSeriesMaxCoinsPerSession > this._microSeriesMaxCoins;
		}
	}

	// Token: 0x06006B35 RID: 27445 RVA: 0x001F5C0C File Offset: 0x001F3E0C
	public void MicroSerieFinished()
	{
		this._sessionPlaysWon += this._microSeriesUserState.LevelsCompleted;
		this._microSeriesMaxCoinsPerSession += this._microSeriesUserState.CoinsCollected;
		EventTrackerHelper.StageEnd(this._microSeriesUserState.GetCurrentLevelData().SceneName, (long)this._microSeriesUserState.GetCurrentLevelData().Id, 0, 0, "FastTrack", this._microSeriesUserState.GetCurrentLevelData().Dificulty.ToString(), false, false, false, false, false, false, false, false, GameData.Instance.GetGlobalMicroSeriesByKey("need_heart_to_play").AsBool, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, false, 0f);
		EventTrackerHelper.FastTrackFinish(this._microSeriesUserState.CoinsCollected, this.IsMaxScore, this._microSeriesUserState.LevelsCompleted, this._microSeriesUserState.GetCurrentLevelData().Id, this._microSeriesUserState.WaypointsCleared, this._microSeriesUserState.GetCurrentLevelData().Dificulty.ToString(), this._microSeriesUserState.DeathSource);
		if (this.IsMaxScore)
		{
			this._microSeriesMaxCoins = this._microSeriesMaxCoinsPerSession;
			CommandHelper.UpdateFastTrackLeaderboard(this._microSeriesMaxCoins);
		}
		AchievementController.Instance.CheckFastrack(this._microSeriesUserState.LevelsCompleted);
		this._microSeriesPlayed = true;
		UserState.Save(this, true);
	}

	// Token: 0x06006B36 RID: 27446 RVA: 0x001F5D68 File Offset: 0x001F3F68
	public void ConsumeMicroSerie()
	{
		if (this._microSeriesUserState != null)
		{
			this._microSeriesUserState.Cleanup();
		}
		this._microSeriesUserState = null;
	}

	// Token: 0x06006B37 RID: 27447 RVA: 0x001F5D88 File Offset: 0x001F3F88
	public void AdminRemoveAndResetMicroSeries(bool fullReset = true)
	{
		this._microSeriesUserState = null;
		this._microSeriesStartTimeStamp = 0;
		if (fullReset)
		{
			this._microSeriesMaxCoins = 0;
		}
		this._microSeriesMaxCoinsPerSession = 0;
		this.RefreshMicroSerieData(false);
		this.AdminSave();
	}

	// Token: 0x06006B38 RID: 27448 RVA: 0x001F5DBC File Offset: 0x001F3FBC
	public void AdminEnableFacebookGift()
	{
		this._givenFacebookGift = false;
		this.AdminSave();
	}

	// Token: 0x06006B39 RID: 27449 RVA: 0x001F5DCC File Offset: 0x001F3FCC
	public PopupFacebookGiftController ShowFacebookGift(PopupFacebookGiftController.Mode mode)
	{
		FacebookGift facebookGift = GameData.Instance.GetFacebookGift();
		if (!facebookGift.isValid())
		{
			return null;
		}
		if (mode == PopupFacebookGiftController.Mode.Thanks)
		{
			this.AddOrCreateOwnedDragonSkin(facebookGift.dragonId, facebookGift.skinId, true);
			if (facebookGift.r1 != null)
			{
				this.AddResource(facebookGift.r1, "facebookGift", string.Empty, false, false);
			}
			if (facebookGift.r2 != null)
			{
				this.AddResource(facebookGift.r2, "facebookGift", string.Empty, false, false);
			}
		}
		if (UIController.Instance.IsTopViewController(POPUP_TYPE.NO_LIVES))
		{
			UIController.Instance.Pop(false);
		}
		PopupFacebookGiftController popupFacebookGiftController = UIController.Instance.Push(POPUP_TYPE.FACEBOOK_GIFT, true) as PopupFacebookGiftController;
		popupFacebookGiftController.SetRewards(facebookGift);
		popupFacebookGiftController.SetMode(mode);
		this.LastTimeRecommendedFacebookConnect = TimeEx.GetTimeStamp();
		return popupFacebookGiftController;
	}

	// Token: 0x06006B3A RID: 27450 RVA: 0x001F5E9C File Offset: 0x001F409C
	public void GiveFacebookGift()
	{
		GlobalData globalByKey = GameData.Instance.GetGlobalByKey("show_facebook_gift", "0");
		if ((globalByKey != null || globalByKey.AsBool) && !this._givenFacebookGift)
		{
			this._givenFacebookGift = true;
			if (this.ShowFacebookGift(PopupFacebookGiftController.Mode.Thanks) != null)
			{
				this.CampaignScoreCalculator();
			}
			this.SaveState(true);
		}
	}

	// Token: 0x17000C2B RID: 3115
	// (get) Token: 0x06006B3B RID: 27451 RVA: 0x001F5F00 File Offset: 0x001F4100
	// (set) Token: 0x06006B3C RID: 27452 RVA: 0x001F5F08 File Offset: 0x001F4108
	public bool GivenFacebookGift
	{
		get
		{
			return this._givenFacebookGift;
		}
		set
		{
			this._givenFacebookGift = value;
		}
	}

	// Token: 0x06006B3D RID: 27453 RVA: 0x001F5F14 File Offset: 0x001F4114
	public void CampaignScoreCalculator()
	{
		int num = 0;
		Dictionary<string, GlobalData> globalSocialScore = GameData.Instance.GetGlobalSocialScore();
		if (globalSocialScore != null && globalSocialScore.Count > 0)
		{
			int asInt = globalSocialScore["level_completed"].AsInt;
			int asInt2 = globalSocialScore["dragon_level"].AsInt;
			int asInt3 = globalSocialScore["item_collected"].AsInt;
			foreach (KeyValuePair<string, CampaignPhaseUserState> keyValuePair in this._episodes)
			{
				if (keyValuePair.Value.IsAvailable)
				{
					foreach (KeyValuePair<int, LevelUserState> keyValuePair2 in keyValuePair.Value.Levels)
					{
						if (keyValuePair2.Value.IsComplete)
						{
							num += asInt;
							foreach (KeyValuePair<GameResourcesManager.ResourceType, List<int>> keyValuePair3 in keyValuePair2.Value.ItemsPickedColletedInLevel)
							{
								num += keyValuePair3.Value.Count * asInt3;
							}
						}
					}
				}
			}
			foreach (KeyValuePair<int, DragonUserState> keyValuePair4 in this._dragons)
			{
				num += asInt2 * keyValuePair4.Value.Level;
			}
		}
		CommandHelper.UpdateCampaignLeaderboard(this.MaxLevelCompleted, num);
	}

	// Token: 0x06006B3E RID: 27454 RVA: 0x001F6120 File Offset: 0x001F4320
	public VideoAdsUserState GetVideoAdsUserState()
	{
		return this._videoAds;
	}

	// Token: 0x04005A03 RID: 23043
	public const int MaxLives = 5;

	// Token: 0x04005A04 RID: 23044
	public const int MaxEnergy = 3;

	// Token: 0x04005A05 RID: 23045
	public const int InitCoins = 0;

	// Token: 0x04005A06 RID: 23046
	public const int InitGems = 0;

	// Token: 0x04005A07 RID: 23047
	public const int InitKeys = 0;

	// Token: 0x04005A08 RID: 23048
	public const int InitRedCrystals = 0;

	// Token: 0x04005A09 RID: 23049
	public const int InitBlueCrystals = 0;

	// Token: 0x04005A0A RID: 23050
	private const float kVersionNumber = 3.2f;

	// Token: 0x04005A0B RID: 23051
	private const float kVersionNumberPremiumEpisodes = 3f;

	// Token: 0x04005A0C RID: 23052
	private const float kVersionOldNumber = 1.5f;

	// Token: 0x04005A0D RID: 23053
	private const string currentTournamentId = "current_id";

	// Token: 0x04005A0E RID: 23054
	private const string tournamentId = "tournament_id";

	// Token: 0x04005A0F RID: 23055
	private const string tournamentNextTournamentKey = "next_id";

	// Token: 0x04005A10 RID: 23056
	private const string tournamentPreviousTournamentKey = "previous_id";

	// Token: 0x04005A11 RID: 23057
	private const string tournamentPreviousIdKey = "idPrevious";

	// Token: 0x04005A12 RID: 23058
	private const string tournamentNextIdKey = "idNext";

	// Token: 0x04005A13 RID: 23059
	private const string tournamentCategoryKey = "category";

	// Token: 0x04005A14 RID: 23060
	private const string tournamentPreviousCategoryKey = "previous_category";

	// Token: 0x04005A15 RID: 23061
	private const string tournamentTimeRemainingKey = "remaining_seconds";

	// Token: 0x04005A16 RID: 23062
	private const string tournamentGoalsKey = "goals";

	// Token: 0x04005A17 RID: 23063
	private const string tournamentGoalsIdKey = "id";

	// Token: 0x04005A18 RID: 23064
	private const string tournamentGoalsAmountKey = "progression";

	// Token: 0x04005A19 RID: 23065
	private const string tournamentWinsInARowKey = "win_streak";

	// Token: 0x04005A1A RID: 23066
	private const string tournamentInfoKey = "tournament_info";

	// Token: 0x04005A1B RID: 23067
	private const string UserNameAttrKey = "_userName";

	// Token: 0x04005A1C RID: 23068
	private const string FirstSessionAttrKey = "_firstSession";

	// Token: 0x04005A1D RID: 23069
	private const string CurrentLevelAttrKey = "_currentLevelId";

	// Token: 0x04005A1E RID: 23070
	private const string MaxLevelReachedAttrKey = "_maxLevelReached";

	// Token: 0x04005A1F RID: 23071
	private const string MaxLevelCompletedAttrKey = "_maxLevelCompleted";

	// Token: 0x04005A20 RID: 23072
	private const string ScoreCoinsAttrKey = "_scoreCoins";

	// Token: 0x04005A21 RID: 23073
	private const string ScoreMPAttrKey = "_scoreMP";

	// Token: 0x04005A22 RID: 23074
	private const string LiveAttrKey = "_lives";

	// Token: 0x04005A23 RID: 23075
	private const string LiveTimeAttrKey = "_lifeLostTime";

	// Token: 0x04005A24 RID: 23076
	private const string EnergyAttrKey = "_energy";

	// Token: 0x04005A25 RID: 23077
	private const string EnergyTimeAttrKey = "_energyLostTime";

	// Token: 0x04005A26 RID: 23078
	private const string GoldAttrKey = "_coins";

	// Token: 0x04005A27 RID: 23079
	private const string GemsAttrKey = "_gems";

	// Token: 0x04005A28 RID: 23080
	private const string KeysAttrKey = "_keys";

	// Token: 0x04005A29 RID: 23081
	private const string CurrentDragonAttrKey = "_currentDragonId";

	// Token: 0x04005A2A RID: 23082
	private const string AttackLearnedAttrKey = "_attackLearned";

	// Token: 0x04005A2B RID: 23083
	private const string DragonsAttrKey = "_dragons";

	// Token: 0x04005A2C RID: 23084
	private const string DragonsSkinsAttrKey = "_dragonskins";

	// Token: 0x04005A2D RID: 23085
	private const string DragonsUnlockedAttrKey = "_dragonsUnlocked";

	// Token: 0x04005A2E RID: 23086
	private const string VersionNumberAttrKey = "_versionNumber";

	// Token: 0x04005A2F RID: 23087
	private const string ItemsAttrKey = "_items";

	// Token: 0x04005A30 RID: 23088
	private const string TutorialsAttrKey = "_tutorials";

	// Token: 0x04005A31 RID: 23089
	private const string TutorialsCompletedAttrKey = "_tutorialCompleted";

	// Token: 0x04005A32 RID: 23090
	private const string NumberOfFailsInMaxLevelAttrKey = "_numberOfFailsInMaxLevel";

	// Token: 0x04005A33 RID: 23091
	private const string LastRatedVersionAttrKey = "_lastRatedVersion";

	// Token: 0x04005A34 RID: 23092
	private const string LastUnhappyVersionAttrKey = "_lastUnhappyVersion";

	// Token: 0x04005A35 RID: 23093
	private const string LastRateTimeAttrKey = "_lastRateTime";

	// Token: 0x04005A36 RID: 23094
	private const string LastTimeRecommendedFacebookConnectAttrKey = "_lastTimeRecommendedFacebookConnect";

	// Token: 0x04005A37 RID: 23095
	private const string LastUpgrateTimeAttrKey = "_lastUpgradeTime";

	// Token: 0x04005A38 RID: 23096
	private const string GameModeAttrKey = "GameModes";

	// Token: 0x04005A39 RID: 23097
	private const string EpisodesAttrKey = "Episodes";

	// Token: 0x04005A3A RID: 23098
	private const string RedCrystalsAttrKey = "_redCrystals";

	// Token: 0x04005A3B RID: 23099
	private const string BlueCrystalsAttrKey = "_blueCrystals";

	// Token: 0x04005A3C RID: 23100
	private const string SoftGachaTimeAttrKey = "_softGatchaGivenTS";

	// Token: 0x04005A3D RID: 23101
	private const string ViralGachaTimeAttrKey = "_viralGatchaGivenTS";

	// Token: 0x04005A3E RID: 23102
	private const string ViralGachaAvailableAttrKey = "_viralGatchaAvailable";

	// Token: 0x04005A3F RID: 23103
	private const string CinematicsInNodeMapsKey = "_cinematicsNodeMap";

	// Token: 0x04005A40 RID: 23104
	private const string MicroSeriesMaxCoinsKey = "MicroserieMaxCoins";

	// Token: 0x04005A41 RID: 23105
	private const string MicroSeriesMaxCoinsPerSessionKey = "MicroserieMaxCoinsPerSession";

	// Token: 0x04005A42 RID: 23106
	private const string MicroSeriesWayPointsKey = "MicroseriesWayPoints";

	// Token: 0x04005A43 RID: 23107
	private const string MicroSeriesPlayedKey = "MicroSeriesPlayed";

	// Token: 0x04005A44 RID: 23108
	private const string MicroSeriesShareReviveKey = "MicroSeriesShareRevive";

	// Token: 0x04005A45 RID: 23109
	private const string MicroSeriesStartTimeStampKey = "_microseriesStartTimeStamp";

	// Token: 0x04005A46 RID: 23110
	private const string GivenFacebookGiftKey = "_givenFacebookGift";

	// Token: 0x04005A47 RID: 23111
	private const string VideoAdsKey = "VideoAds";

	// Token: 0x04005A48 RID: 23112
	private const string StartOfferTSKey = "StartOfferTS";

	// Token: 0x04005A49 RID: 23113
	private const string OfferPayedKey = "OfferPayedTS";

	// Token: 0x04005A4A RID: 23114
	private const string RewardAccumulativeKey = "RewardAccumulative";

	// Token: 0x04005A4B RID: 23115
	private static readonly string _pathUserStateJsonFile = Path.Combine(Application.persistentDataPath, "UserState.json");

	// Token: 0x04005A4C RID: 23116
	public static bool SyncEnabled = true;

	// Token: 0x04005A4D RID: 23117
	private float _versionNumber = -1f;

	// Token: 0x04005A4E RID: 23118
	private string _userName = string.Empty;

	// Token: 0x04005A4F RID: 23119
	private bool _firstSession = true;

	// Token: 0x04005A50 RID: 23120
	private int _currentLevelId = 1;

	// Token: 0x04005A51 RID: 23121
	private int _maxLevelReached = 1;

	// Token: 0x04005A52 RID: 23122
	private int _maxLevelCompleted;

	// Token: 0x04005A53 RID: 23123
	private long _scoreCoins;

	// Token: 0x04005A54 RID: 23124
	private long _scoreMP;

	// Token: 0x04005A55 RID: 23125
	private int _lives = 5;

	// Token: 0x04005A56 RID: 23126
	private double _lifeLostTime;

	// Token: 0x04005A57 RID: 23127
	private int _energy = 3;

	// Token: 0x04005A58 RID: 23128
	private double _energyLostTime;

	// Token: 0x04005A59 RID: 23129
	private int _coins;

	// Token: 0x04005A5A RID: 23130
	private int _gems;

	// Token: 0x04005A5B RID: 23131
	private int _keys;

	// Token: 0x04005A5C RID: 23132
	private int _currentDragonId;

	// Token: 0x04005A5D RID: 23133
	private bool _attackLearned;

	// Token: 0x04005A5E RID: 23134
	private int _redCrystals;

	// Token: 0x04005A5F RID: 23135
	private int _blueCrystals;

	// Token: 0x04005A60 RID: 23136
	private Dictionary<string, bool> _cinematicByEpisode;

	// Token: 0x04005A61 RID: 23137
	private List<ItemUserState> _itemsOwned;

	// Token: 0x04005A62 RID: 23138
	private Dictionary<int, DragonUserState> _dragons;

	// Token: 0x04005A63 RID: 23139
	private Dictionary<int, DragonSkinsUserState> _dragonskins;

	// Token: 0x04005A64 RID: 23140
	private List<int> _dragonsUnlocked;

	// Token: 0x04005A65 RID: 23141
	private List<int> _tutorials;

	// Token: 0x04005A66 RID: 23142
	private List<int> _tutorialCompleted;

	// Token: 0x04005A67 RID: 23143
	private string _lastRatedVersion = string.Empty;

	// Token: 0x04005A68 RID: 23144
	private string _lastUnhappyVersion = string.Empty;

	// Token: 0x04005A69 RID: 23145
	private double _lastRateTime;

	// Token: 0x04005A6A RID: 23146
	private double _lastUpgradeTime;

	// Token: 0x04005A6B RID: 23147
	private int _currentTournamentCategory;

	// Token: 0x04005A6C RID: 23148
	private int _previousTournamentCategory;

	// Token: 0x04005A6D RID: 23149
	private int _multiplayerWinsInARow;

	// Token: 0x04005A6E RID: 23150
	private double _freeGatchaGivenTS;

	// Token: 0x04005A6F RID: 23151
	private Dictionary<string, GameModeUserState> _gameModes;

	// Token: 0x04005A70 RID: 23152
	private Dictionary<string, CampaignPhaseUserState> _episodes;

	// Token: 0x04005A71 RID: 23153
	private CampaignPhaseComplete _campaignComplete;

	// Token: 0x04005A72 RID: 23154
	private double _viralGatchaGivenTS;

	// Token: 0x04005A73 RID: 23155
	private bool _viralGatchaAvailable;

	// Token: 0x04005A74 RID: 23156
	private int _lastTimeRecommendedFacebookConnect;

	// Token: 0x04005A75 RID: 23157
	private MicroSeriesUserState _microSeriesUserState;

	// Token: 0x04005A76 RID: 23158
	private int _microSeriesMaxCoins;

	// Token: 0x04005A77 RID: 23159
	private int _microSeriesMaxCoinsPerSession;

	// Token: 0x04005A78 RID: 23160
	private int _microSeriesStartTimeStamp;

	// Token: 0x04005A79 RID: 23161
	private Dictionary<int, bool> _microSeriesWayPoints;

	// Token: 0x04005A7A RID: 23162
	private bool _microSeriesPlayed;

	// Token: 0x04005A7B RID: 23163
	private bool _microSeriesReviveShareAvailable;

	// Token: 0x04005A7C RID: 23164
	private bool _microSerieAccumulativeReward = true;

	// Token: 0x04005A7D RID: 23165
	private int _sessionPlaysWon;

	// Token: 0x04005A7E RID: 23166
	private bool _givenFacebookGift;

	// Token: 0x04005A7F RID: 23167
	private VideoAdsUserState _videoAds;

	// Token: 0x04005A80 RID: 23168
	public int StartOfferTS;

	// Token: 0x04005A81 RID: 23169
	public int OfferPayedTS;

	// Token: 0x04005A82 RID: 23170
	private int _numberOfFailsInMaxLevel;

	// Token: 0x04005A83 RID: 23171
	public string temporalUserName;

	// Token: 0x04005A84 RID: 23172
	private List<UserState.SocialFriend> _aFriends = new List<UserState.SocialFriend>();

	// Token: 0x04005A85 RID: 23173
	private GameObject _userDragonLock;

	// Token: 0x04005A86 RID: 23174
	private static UserState _instance;

	// Token: 0x02000DB5 RID: 3509
	public enum SocialPlatform
	{
		// Token: 0x04005A8C RID: 23180
		FACEBOOK,
		// Token: 0x04005A8D RID: 23181
		GAME_CENTER,
		// Token: 0x04005A8E RID: 23182
		GOOGLE_PLAY,
		// Token: 0x04005A8F RID: 23183
		FAKE
	}

	// Token: 0x02000DB6 RID: 3510
	public class SocialFriend
	{
		// Token: 0x06006B42 RID: 27458 RVA: 0x001F6148 File Offset: 0x001F4348
		public SocialFriend(string __socialId, string __backendId, string __name, int __currentNode, int __maxScore, UserState.SocialPlatform __platform)
		{
			this.socialId = __socialId;
			this.backendId = __backendId;
			this.name = __name;
			this.currentNode = __currentNode;
			this.maxScore = __maxScore;
			this.Platform = __platform;
		}

		// Token: 0x06006B43 RID: 27459 RVA: 0x001F6180 File Offset: 0x001F4380
		public bool isFake()
		{
			return this.Platform == UserState.SocialPlatform.FAKE;
		}

		// Token: 0x04005A90 RID: 23184
		public string socialId;

		// Token: 0x04005A91 RID: 23185
		public string backendId;

		// Token: 0x04005A92 RID: 23186
		public string name;

		// Token: 0x04005A93 RID: 23187
		public int currentNode;

		// Token: 0x04005A94 RID: 23188
		public int maxScore;

		// Token: 0x04005A95 RID: 23189
		public UserState.SocialPlatform Platform;
	}

	// Token: 0x02000EAA RID: 3754
	// (Invoke) Token: 0x06007066 RID: 28774
	public delegate void LifeLostDelegate();
}
