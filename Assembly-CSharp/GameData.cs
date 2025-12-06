using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using SocialPoint.Attributes;
using SocialPoint.Login;
using SocialPoint.Utils;
using UnityEngine;

// Token: 0x02000B1D RID: 2845
public class GameData
{
	// Token: 0x06005434 RID: 21556 RVA: 0x00181474 File Offset: 0x0017F674
	private GameData(AttrDic node, bool fromPackage, LoginGenericData loginData)
	{
		this._loadedFromPackage = fromPackage;
		this._resourcesData = ParserGameData.ParseResourcesContainer(node["game_resources"].AsList);
		this._episodes = ParserGameData.ParseCampaigns(node["episodes"].AsDic);
		this._levelsEpisodes = new ContainerLevelData(ParserGameData.ParseLevelContainer(node["episodes_levels"].AsDic));
		this._levelsMp = ParserGameData.ParseLevelsMp(node["levels_mp"].AsList);
		this._levelsMicro = ParserGameData.ParseLevelsMicro(node["micro_levels"].AsDic);
		this._rewardsMicroAccumulative = ParserGameData.ParseRewardsMicro(node["rewards_microseries"].AsDic.Get("rewards_microseries").AsList, "rewards_accumulative");
		this._rewardsMicroNonAccumulative = ParserGameData.ParseRewardsMicro(node["rewards_microseries"].AsDic.Get("rewards_microseries").AsList, "rewards_non_accumulative");
		this._rewardsGoldMicro = ParserGameData.ParseRewardsGoldMicro(node["rewards_microseries"].AsDic.Get("base_gold_amount_per_node").AsList);
		this._dragonsSkins = ParserGameData.ParseDragonsSkins(node["dragon_skins"].AsList);
		this._dragons = ParserGameData.ParseDragons(node["dragons"].AsList);
		this._dragonsUpgrade = ParserGameData.ParseDragonsUpgradeCost(node["dragon_upgrade_cost"].AsList);
		this._renderSettings = ParserGameData.ParseRenderSettings(node["render_settings"].AsList);
		this._globalSettings = ParserGameData.ParseGlobalSettings(node["global_settings"].AsList);
		this._globalBackend = ParserGameData.ParseGlobalSettings(node["global_backend"].AsList);
		this._globalSocialScore = ParserGameData.ParseGlobalSettings(node["global_social_score"].AsList);
		this._globalMicroSeries = ParserGameData.ParseGlobalSettings(node["globals_microseries"].AsList);
		this._globalsEnemy = ParserGameData.ParseGlobalSettings(node["globals_enemy"].AsList);
		this._globalsNodeMap = ParserGameData.ParseGlobalSettings(node["globals_nodemap"].AsList);
		this._globalMultiplayer = ParserGameData.ParseGlobalSettings(node["multiplayer_settings"].AsList);
		this._globalVirality = ParserGameData.ParseGlobalSettings(node["global_virality"].AsList);
		this._tutorialStepData = ParserGameData.ParseTutorial(node["tutorials"].AsList);
		this._items = ParserGameData.ParseItems(node["items"].AsList);
		this._iaps = ParserGameData.ParseIAP(node["iap"].AsList);
		this._goals = ParserGameData.ParseGoals(node["goals"].AsList);
		this._assetBundles = ParserGameData.ParseAssetBundles(node["asset_bundles"].AsList);
		this._assetBundleConfig = ParserGameData.ParseAssetBundlesConfig(node["asset_bundles_config"].AsList);
		this._notifications = ParserGameData.ParseNotificationData(node["notifications"].AsList);
		this._mpRewards = ParserGameData.ParseMPRewardData(node["multiplayer_ranking"].AsList);
		this._multiplayerBoosterChances = ParserGameData.ParseMultiplayerBoosterChances(node["multiplayer_booster_chances"].AsList);
		this._tutorialsConfig = ParserGameData.ParseTutorialsConfig(node["tutorials_config"].AsList);
		this._priorityPopupData = new PopupInitialPriorityData(ParserGameData.ParsePopupPriority(node["popup_priority"].AsList));
		this._mpTournaments = new MPTournaments(node["tournament_categ"].AsList, node["tournament_config"].AsList, node["tournament_goals"].AsList);
		this._botData = ParserGameData.ParseBotData(node["multiplayer_bots_difficulty"].AsDic);
		this._specialSkills = ParserGameData.ParseSpecialSkillData(node["dragon_special_skills"].AsDic);
		this._dragonLevelExperience = ParserGameData.ParseExperienceDragon(node["dragon_experience"].AsList);
		this._dragonBoostCost = ParserGameData.ParseStatUpgrades(node["dragon_stat_boost"].AsList);
		this._globalsGacha = ParserGameData.ParseGlobalSettings(node["gacha_global_config"].AsList);
		this._gameplayExperienceData = ParserGameData.ParseGameplayExpData(node["gameplay_experience"].AsList);
		this._gachaRewards = new GachaRewardsData(ParserGameData.ParseGachaData(node["gacha_free_rewards"].AsDic), ParserGameData.ParseGachaFirstTryReward(node["gacha_first_try_rewards"].AsDic));
		this._gachaRewardsList = new GachaRewardsListData(ParserGameData.ParseGachaRewardListData(node["gacha_list_of_rewards"].AsDic["gacha_free_rewards"].AsList));
		this._gameplayElementValues = ParserGameData.ParseGameplayElementValues(node["gameplay_base_values"].AsDic, node["campaign_balancing"].AsDic);
		this._campaignSpawnedResources = ParserGameData.ParseLevelsSpawnedElements(node["levels_spawned_resources"].AsDic);
		this._rewardRoomsEpisodesData = ParserGameData.ParseRewardRoomData(node["reward_rooms"].AsDic.Get("episodes").AsList);
		this._inGameTipsData = ParserGameData.ParseInGameTipsData(node["ingame_tips"].AsList);
		this._gameModesData = ParserGameData.ParseGameModes(node["game_modes"].AsList);
		this._dialogsLevelEpisodeBossesData = ParserGameData.ParseDialogsLevelBossesData(node["dialogs_levels_bosses"].AsDic.Get("episodes").AsList);
		this._cinematicsData = ParserGameData.ParseCinematics(node["cinematic_scenes"].AsList);
		this._overrideDragonsByLevels = ParserGameData.ParseOverrideDragons(node["override_dragons_in_levels"].AsList);
		this._updatedNodes = ParserGameData.ParserUpdateNodes(node["update_nodes_next_version"].AsList);
		this._dragonsCapData = ParserGameData.ParseCapDragons(node["dragons_evolution_config"].AsList);
		this._achivementsData = ParserGameData.ParseAchievement(node["achievements"].AsList);
		this._campaignDynamicBalancing = ParserGameData.ParseCampaignDynamicBalancing(node["campaign_dynamic_balancing"].AsList);
		this._videoAds = ParserGameData.ParseVideoAds(node["video_ads_globals"].AsList);
		this._offerWall = ParserGameData.ParseOfferWall(node["wall_offer_globals"].AsList);
		this._videoAdsLevelReward = ParserGameData.ParseVideoAdsLevelRewards(node["video_ads_gold_rewards"].AsList);
		this.ItemManager = new ItemManager(this._items.Values);
		this._rankingData = new RankingData();
		this._friendsData = new DLFriends();
		this._inboxMessageData = new InboxMessageData();
		this.ShopIAPManager = new ShopIAPManager(this._iaps);
		this.OfferManager = new OfferManager(ParserGameData.GetOfferData(node["offer_data"].AsList));
		this.ProgressiveInviteManager = new ProgressiveInviteManager(node["progressive_invite"].AsDic, loginData.ClaimedFriends);
		this._gamePads = null;
		this._navigationUIData = null;
		this._testLevels = null;
		this.RenderData = RenderData.GetCurrentRenderData(this._renderSettings);
	}

	// Token: 0x170009B7 RID: 2487
	// (get) Token: 0x06005436 RID: 21558 RVA: 0x00181BDC File Offset: 0x0017FDDC
	// (set) Token: 0x06005435 RID: 21557 RVA: 0x00181BD0 File Offset: 0x0017FDD0
	public OfferManager OfferManager { get; private set; }

	// Token: 0x170009B8 RID: 2488
	// (get) Token: 0x06005438 RID: 21560 RVA: 0x00181BF0 File Offset: 0x0017FDF0
	// (set) Token: 0x06005437 RID: 21559 RVA: 0x00181BE4 File Offset: 0x0017FDE4
	public ProgressiveInviteManager ProgressiveInviteManager { get; private set; }

	// Token: 0x170009B9 RID: 2489
	// (get) Token: 0x0600543A RID: 21562 RVA: 0x00181C04 File Offset: 0x0017FE04
	// (set) Token: 0x06005439 RID: 21561 RVA: 0x00181BF8 File Offset: 0x0017FDF8
	public ShopIAPManager ShopIAPManager { get; private set; }

	// Token: 0x170009BA RID: 2490
	// (get) Token: 0x0600543B RID: 21563 RVA: 0x00181C0C File Offset: 0x0017FE0C
	// (set) Token: 0x0600543C RID: 21564 RVA: 0x00181C14 File Offset: 0x0017FE14
	public ItemManager ItemManager { get; private set; }

	// Token: 0x170009BB RID: 2491
	// (get) Token: 0x0600543D RID: 21565 RVA: 0x00181C20 File Offset: 0x0017FE20
	public GameplayElementsValues GameplayElementsValues
	{
		get
		{
			return this._gameplayElementValues;
		}
	}

	// Token: 0x170009BC RID: 2492
	// (get) Token: 0x0600543E RID: 21566 RVA: 0x00181C28 File Offset: 0x0017FE28
	// (set) Token: 0x0600543F RID: 21567 RVA: 0x00181C30 File Offset: 0x0017FE30
	public GAMEMODE GameMode
	{
		get
		{
			return this._gameMode;
		}
		set
		{
			this._gameMode = value;
		}
	}

	// Token: 0x170009BD RID: 2493
	// (get) Token: 0x06005440 RID: 21568 RVA: 0x00181C3C File Offset: 0x0017FE3C
	// (set) Token: 0x06005441 RID: 21569 RVA: 0x00181C44 File Offset: 0x0017FE44
	public RenderData RenderData { get; private set; }

	// Token: 0x170009BE RID: 2494
	// (get) Token: 0x06005442 RID: 21570 RVA: 0x00181C50 File Offset: 0x0017FE50
	public string GameModeString
	{
		get
		{
			GAMEMODE gameMode = this.GameMode;
			if (gameMode == GAMEMODE.EPISODE)
			{
				return "Campaign";
			}
			if (gameMode != GAMEMODE.MICRO_SERIES)
			{
				return string.Empty;
			}
			return "FastTrack";
		}
	}

	// Token: 0x06005443 RID: 21571 RVA: 0x00181C8C File Offset: 0x0017FE8C
	public FacebookGift GetFacebookGift()
	{
		if (this._facebookGift == null)
		{
			this._facebookGift = new FacebookGift();
		}
		return this._facebookGift;
	}

	// Token: 0x170009BF RID: 2495
	// (get) Token: 0x06005444 RID: 21572 RVA: 0x00181CAC File Offset: 0x0017FEAC
	public bool HeartSpentOnFail
	{
		get
		{
			if (this._heartSpent == HeartSpentType.NONE)
			{
				this._heartSpent = ((!this.GetGlobalByKey("heart_spent_when_fails", "0").AsBool) ? HeartSpentType.AT_START : HeartSpentType.ON_FAIL);
			}
			return this._heartSpent == HeartSpentType.ON_FAIL;
		}
	}

	// Token: 0x170009C0 RID: 2496
	// (get) Token: 0x06005445 RID: 21573 RVA: 0x00181CEC File Offset: 0x0017FEEC
	public Dictionary<LevelData.Difficulty, List<int>> MicroLevelsPlayed
	{
		get
		{
			if (this._microLevelsPlayed == null)
			{
				this._microLevelsPlayed = new Dictionary<LevelData.Difficulty, List<int>>();
				this._microLevelsPlayed[LevelData.Difficulty.EASY] = new List<int>();
				this._microLevelsPlayed[LevelData.Difficulty.MEDIUM] = new List<int>();
				this._microLevelsPlayed[LevelData.Difficulty.HARD] = new List<int>();
				this._microLevelsPlayed[LevelData.Difficulty.EXPERT] = new List<int>();
			}
			return this._microLevelsPlayed;
		}
	}

	// Token: 0x170009C1 RID: 2497
	// (get) Token: 0x06005446 RID: 21574 RVA: 0x00181D5C File Offset: 0x0017FF5C
	// (set) Token: 0x06005447 RID: 21575 RVA: 0x00181D64 File Offset: 0x0017FF64
	public string CurrentEpisodeId { get; set; }

	// Token: 0x170009C2 RID: 2498
	// (get) Token: 0x06005448 RID: 21576 RVA: 0x00181D70 File Offset: 0x0017FF70
	public DragonLevelExperience DragonLevelExperience
	{
		get
		{
			return this._dragonLevelExperience;
		}
	}

	// Token: 0x170009C3 RID: 2499
	// (get) Token: 0x06005449 RID: 21577 RVA: 0x00181D78 File Offset: 0x0017FF78
	public DragonBoostCost DragonBoostCost
	{
		get
		{
			return this._dragonBoostCost;
		}
	}

	// Token: 0x170009C4 RID: 2500
	// (get) Token: 0x0600544A RID: 21578 RVA: 0x00181D80 File Offset: 0x0017FF80
	public GamePlayExperienceData GamePlayExperienceData
	{
		get
		{
			return this._gameplayExperienceData;
		}
	}

	// Token: 0x170009C5 RID: 2501
	// (get) Token: 0x0600544B RID: 21579 RVA: 0x00181D88 File Offset: 0x0017FF88
	public static GameData Instance
	{
		get
		{
			if (GameData._instance == null)
			{
			}
			return GameData._instance;
		}
	}

	// Token: 0x170009C6 RID: 2502
	// (get) Token: 0x0600544C RID: 21580 RVA: 0x00181D9C File Offset: 0x0017FF9C
	public static bool IsValid
	{
		get
		{
			return GameData._instance != null;
		}
	}

	// Token: 0x0600544D RID: 21581 RVA: 0x00181DAC File Offset: 0x0017FFAC
	public void Reload()
	{
		GameData._instance = new GameData(ParserGameData.GetGameDataFromFile(), true, null);
	}

	// Token: 0x0600544E RID: 21582 RVA: 0x00181DC0 File Offset: 0x0017FFC0
	public void ForceLoad()
	{
		this.Reload();
		GameData.InitDependentSystems();
	}

	// Token: 0x0600544F RID: 21583 RVA: 0x00181DD0 File Offset: 0x0017FFD0
	public static void Load(Attr node, bool fromPackage = false, LoginGenericData loginData = null)
	{
		GameData._instance = new GameData(node.AsDic, fromPackage, loginData);
		GameData.InitDependentSystems();
	}

	// Token: 0x06005450 RID: 21584 RVA: 0x00181DEC File Offset: 0x0017FFEC
	private static void InitDependentSystems()
	{
		if (Application.isPlaying)
		{
			DownloadManager.Instance.SetConfig(GameData._instance.GetAssetBundleConfig(), GameData._instance.GetAssetBundles());
		}
	}

	// Token: 0x170009C7 RID: 2503
	// (get) Token: 0x06005451 RID: 21585 RVA: 0x00181E24 File Offset: 0x00180024
	public bool LoadedFromPackage
	{
		get
		{
			return this._loadedFromPackage;
		}
	}

	// Token: 0x06005452 RID: 21586 RVA: 0x00181E2C File Offset: 0x0018002C
	public static bool IsCampaignMode(GAMEMODE gameMode)
	{
		return GAMEMODE.EPISODE == gameMode;
	}

	// Token: 0x170009C8 RID: 2504
	// (get) Token: 0x06005453 RID: 21587 RVA: 0x00181E34 File Offset: 0x00180034
	public string CurrentCampaignId
	{
		get
		{
			GAMEMODE gameMode = this.GameMode;
			if (gameMode != GAMEMODE.EPISODE)
			{
				return null;
			}
			return this.CurrentEpisodeId;
		}
	}

	// Token: 0x06005454 RID: 21588 RVA: 0x00181E5C File Offset: 0x0018005C
	private static CampaignPhaseData GetCampaign(string campaignId, Dictionary<string, CampaignPhaseData> campaigns)
	{
		if (campaigns.ContainsKey(campaignId))
		{
			return campaigns[campaignId];
		}
		return null;
	}

	// Token: 0x170009C9 RID: 2505
	// (get) Token: 0x06005455 RID: 21589 RVA: 0x00181E74 File Offset: 0x00180074
	public Dictionary<string, CampaignPhaseData> Episodes
	{
		get
		{
			return this._episodes;
		}
	}

	// Token: 0x06005456 RID: 21590 RVA: 0x00181E7C File Offset: 0x0018007C
	public CampaignPhaseData GetEpisode(string episodeId)
	{
		return GameData.GetCampaign(episodeId, this._episodes);
	}

	// Token: 0x06005457 RID: 21591 RVA: 0x00181E8C File Offset: 0x0018008C
	public CampaignPhaseData GetRequiredEpisode(GAMEMODE gamemode)
	{
		string item = gamemode.ToString();
		foreach (KeyValuePair<string, CampaignPhaseData> keyValuePair in this._episodes)
		{
			if (keyValuePair.Value.GameModesToUnlock.Contains(item))
			{
				return keyValuePair.Value;
			}
		}
		return null;
	}

	// Token: 0x06005458 RID: 21592 RVA: 0x00181F20 File Offset: 0x00180120
	public CampaignDynamicBalancingData GetDynamicBalancingData()
	{
		return this._campaignDynamicBalancing;
	}

	// Token: 0x06005459 RID: 21593 RVA: 0x00181F28 File Offset: 0x00180128
	public bool IsInDanger(int levelId)
	{
		LevelData anyLevelById = this.GetAnyLevelById(levelId);
		return anyLevelById != null && UserState.Instance.FailedInARow >= anyLevelById.MinFailedLevelInARow;
	}

	// Token: 0x0600545A RID: 21594 RVA: 0x00181F5C File Offset: 0x0018015C
	public bool NeedToSpawnRandomBalancedItems()
	{
		CampaignDynamicBalancingData dynamicBalancingData = this.GetDynamicBalancingData();
		if (this.GameMode == GAMEMODE.EPISODE && dynamicBalancingData != null && dynamicBalancingData.Enabled && UserState.Instance.CurrentLevel >= dynamicBalancingData.MinNodeToEnableFeature && UserState.Instance.CurrentLevel == UserState.Instance.MaxLevelReachedAnyEpisode)
		{
			float num = (!this.IsInDanger(UserState.Instance.CurrentLevel)) ? dynamicBalancingData.NormalReplacementValue : dynamicBalancingData.InDangerReplacementValue;
			float value = UnityEngine.Random.value;
			return value <= num;
		}
		return false;
	}

	// Token: 0x0600545B RID: 21595 RVA: 0x00181FF4 File Offset: 0x001801F4
	public bool IsInfiniteLivesEnabled()
	{
		GlobalData globalByKey = this.GetGlobalByKey("infinite_lives_mode_enabled", "0");
		return globalByKey != null && globalByKey.AsBool;
	}

	// Token: 0x0600545C RID: 21596 RVA: 0x00182020 File Offset: 0x00180220
	public int MaxLives()
	{
		GlobalData globalByKey = this.GetGlobalByKey("max_lives_recharge", "0");
		if (globalByKey != null)
		{
			return globalByKey.AsInt;
		}
		return 5;
	}

	// Token: 0x0600545D RID: 21597 RVA: 0x0018204C File Offset: 0x0018024C
	public bool UseDefeatBossFeature()
	{
		GlobalData globalByKey = this.GetGlobalByKey("use_defeat_boss_feature", "0");
		return globalByKey != null && globalByKey.AsBool;
	}

	// Token: 0x0600545E RID: 21598 RVA: 0x00182078 File Offset: 0x00180278
	public Dictionary<string, CampaignPhaseData> GetCampaigns(GAMEMODE mode)
	{
		if (mode != GAMEMODE.EPISODE)
		{
			return null;
		}
		return this.Episodes;
	}

	// Token: 0x0600545F RID: 21599 RVA: 0x0018209C File Offset: 0x0018029C
	public CampaignPhaseData GetPreviousCampaing(GAMEMODE mode, string campaignId)
	{
		if (mode != GAMEMODE.EPISODE)
		{
			return null;
		}
		return this.GetPreviousCampaing(this._episodes, campaignId);
	}

	// Token: 0x06005460 RID: 21600 RVA: 0x001820C8 File Offset: 0x001802C8
	public CampaignPhaseData GetPreviousCampaing(Dictionary<string, CampaignPhaseData> campaigns, string campaignId)
	{
		foreach (KeyValuePair<string, CampaignPhaseData> keyValuePair in campaigns)
		{
			if (keyValuePair.Value.CampaingNext == campaignId)
			{
				return keyValuePair.Value;
			}
		}
		return null;
	}

	// Token: 0x06005461 RID: 21601 RVA: 0x0018214C File Offset: 0x0018034C
	public void SelectLevelContainerForCurrentGameMode(string levelContainerId)
	{
		GAMEMODE gameMode = this.GameMode;
		if (gameMode == GAMEMODE.EPISODE)
		{
			this.CurrentEpisodeId = levelContainerId;
		}
	}

	// Token: 0x06005462 RID: 21602 RVA: 0x00182178 File Offset: 0x00180378
	public CampaignPhaseData GetCurrentCampaign()
	{
		GAMEMODE gameMode = this.GameMode;
		if (gameMode != GAMEMODE.EPISODE)
		{
			return null;
		}
		return GameData.GetCampaign(this.Episodes, this.CurrentEpisodeId);
	}

	// Token: 0x06005463 RID: 21603 RVA: 0x001821AC File Offset: 0x001803AC
	public CampaignPhaseData GetCampaign(string campaignId)
	{
		return this.GetCampaign(this.GameMode, campaignId);
	}

	// Token: 0x06005464 RID: 21604 RVA: 0x001821BC File Offset: 0x001803BC
	public CampaignPhaseData GetCampaign(GAMEMODE gameMode, string campaignId)
	{
		if (string.IsNullOrEmpty(campaignId))
		{
			return null;
		}
		if (gameMode != GAMEMODE.EPISODE)
		{
			return null;
		}
		return GameData.GetCampaign(this.Episodes, campaignId);
	}

	// Token: 0x06005465 RID: 21605 RVA: 0x001821F4 File Offset: 0x001803F4
	private static CampaignPhaseData GetCampaign(Dictionary<string, CampaignPhaseData> campaigns, string campaignId)
	{
		if (campaignId != null && campaigns.ContainsKey(campaignId))
		{
			return campaigns[campaignId];
		}
		return null;
	}

	// Token: 0x06005466 RID: 21606 RVA: 0x00182214 File Offset: 0x00180414
	public LevelData FindLevelAndSetGameMode(string name)
	{
		return this.FindLevelAndSetGameMode(GAMEMODE.EPISODE, this._levelsEpisodes, name);
	}

	// Token: 0x06005467 RID: 21607 RVA: 0x00182234 File Offset: 0x00180434
	private LevelData FindLevelAndSetGameMode(GAMEMODE mode, ContainerLevelData container, string name)
	{
		string campaign = null;
		LevelData levelBySceneName = container.GetLevelBySceneName(name, out campaign);
		if (levelBySceneName != null)
		{
			this.SetGameModeAndCampaign(mode, campaign);
			return levelBySceneName;
		}
		return null;
	}

	// Token: 0x06005468 RID: 21608 RVA: 0x00182260 File Offset: 0x00180460
	public void SetGameModeAndCampaign(GAMEMODE mode, string campaign)
	{
		if (mode == GAMEMODE.EPISODE)
		{
			this.CurrentEpisodeId = campaign;
		}
		this.GameMode = mode;
	}

	// Token: 0x06005469 RID: 21609 RVA: 0x00182290 File Offset: 0x00180490
	public LevelData GetLevelById(int id)
	{
		return this.GetLevelById(this.GameMode, id);
	}

	// Token: 0x170009CA RID: 2506
	// (get) Token: 0x0600546A RID: 21610 RVA: 0x001822A0 File Offset: 0x001804A0
	public ContainerLevelData LevelsEpisodes
	{
		get
		{
			return this._levelsEpisodes;
		}
	}

	// Token: 0x170009CB RID: 2507
	// (get) Token: 0x0600546B RID: 21611 RVA: 0x001822A8 File Offset: 0x001804A8
	public ContainerLevelData LevelsMicro
	{
		get
		{
			return this._levelsMicro;
		}
	}

	// Token: 0x0600546C RID: 21612 RVA: 0x001822B0 File Offset: 0x001804B0
	public LevelData GetLevelById(GAMEMODE mode, int id)
	{
		if (mode == GAMEMODE.EPISODE)
		{
			return GameData.GetLevelById(this._levelsEpisodes, this.CurrentEpisodeId, id);
		}
		if (mode != GAMEMODE.MICRO_SERIES)
		{
			return null;
		}
		return GameData.GetAnyLevelById(this._levelsMicro, id);
	}

	// Token: 0x0600546D RID: 21613 RVA: 0x001822F4 File Offset: 0x001804F4
	public LevelData GetLevelById(GAMEMODE mode, string campaignId, int id)
	{
		if (mode == GAMEMODE.EPISODE)
		{
			return GameData.GetLevelById(this._levelsEpisodes, campaignId, id);
		}
		if (mode != GAMEMODE.MICRO_SERIES)
		{
			return null;
		}
		return GameData.GetAnyLevelById(this._levelsMicro, id);
	}

	// Token: 0x0600546E RID: 21614 RVA: 0x00182334 File Offset: 0x00180534
	private static LevelData GetLevelById(ContainerLevelData container, string campaignId, int levelId)
	{
		if (string.IsNullOrEmpty(campaignId))
		{
			return null;
		}
		return container.GetLevelById(campaignId, levelId);
	}

	// Token: 0x0600546F RID: 21615 RVA: 0x0018234C File Offset: 0x0018054C
	public LevelData GetAnyLevelById(int levelId)
	{
		return this.GetAnyLevelById(this.GameMode, levelId);
	}

	// Token: 0x06005470 RID: 21616 RVA: 0x0018235C File Offset: 0x0018055C
	public LevelData GetAnyLevelById(GAMEMODE mode, int levelId)
	{
		if (mode == GAMEMODE.EPISODE)
		{
			return GameData.GetAnyLevelById(this._levelsEpisodes, levelId);
		}
		if (mode != GAMEMODE.MICRO_SERIES)
		{
			return null;
		}
		return GameData.GetAnyLevelById(this._levelsMicro, levelId);
	}

	// Token: 0x06005471 RID: 21617 RVA: 0x0018239C File Offset: 0x0018059C
	private static LevelData GetAnyLevelById(ContainerLevelData container, int levelId)
	{
		return container.GetLevelById(levelId);
	}

	// Token: 0x06005472 RID: 21618 RVA: 0x001823A8 File Offset: 0x001805A8
	public LevelData GetAnyLevelByName(string name)
	{
		string text;
		return this._levelsEpisodes.GetLevelBySceneName(name, out text);
	}

	// Token: 0x06005473 RID: 21619 RVA: 0x001823C4 File Offset: 0x001805C4
	public LevelData GetLevelByDownloadPriority(GAMEMODE gameMode, string campaignId, int priority)
	{
		if (gameMode != GAMEMODE.EPISODE)
		{
			return null;
		}
		return GameData.GetLevelByDownloadPriority(this._levelsEpisodes, campaignId, priority);
	}

	// Token: 0x06005474 RID: 21620 RVA: 0x001823F0 File Offset: 0x001805F0
	private static LevelData GetLevelByDownloadPriority(ContainerLevelData containerLevel, string campaignId, int levelId)
	{
		return containerLevel.GetLevelByDownloadPriority(campaignId, levelId);
	}

	// Token: 0x06005475 RID: 21621 RVA: 0x001823FC File Offset: 0x001805FC
	public LevelData GetFirstLevelInCampaign(GAMEMODE gameMode, string campaignId)
	{
		if (gameMode != GAMEMODE.EPISODE)
		{
			return null;
		}
		return GameData.GetFirstLevelInCampaign(this._levelsEpisodes, campaignId);
	}

	// Token: 0x06005476 RID: 21622 RVA: 0x00182428 File Offset: 0x00180628
	private static LevelData GetFirstLevelInCampaign(ContainerLevelData containerLevel, string campaignId)
	{
		return containerLevel.GetFirstLevelInCampaign(campaignId);
	}

	// Token: 0x06005477 RID: 21623 RVA: 0x00182434 File Offset: 0x00180634
	public int GetLevelCount()
	{
		GAMEMODE gameMode = this.GameMode;
		if (gameMode != GAMEMODE.EPISODE)
		{
			return 1;
		}
		return GameData.GetLevelCount(this._levelsEpisodes, this.CurrentEpisodeId);
	}

	// Token: 0x06005478 RID: 21624 RVA: 0x00182468 File Offset: 0x00180668
	private static int GetLevelCount(ContainerLevelData container, string campaignId)
	{
		if (string.IsNullOrEmpty(campaignId))
		{
			return 1;
		}
		return container.GetLevelCount(campaignId);
	}

	// Token: 0x06005479 RID: 21625 RVA: 0x00182480 File Offset: 0x00180680
	public Dictionary<int, LevelData> GetCurrentLevels()
	{
		GAMEMODE gameMode = this.GameMode;
		if (gameMode != GAMEMODE.EPISODE)
		{
			return null;
		}
		return GameData.GetCampaignLevels(this._levelsEpisodes, this.CurrentEpisodeId);
	}

	// Token: 0x0600547A RID: 21626 RVA: 0x001824B4 File Offset: 0x001806B4
	public Dictionary<int, LevelData> GetCampaignLevels(GAMEMODE gameMode, string campaignId)
	{
		if (gameMode != GAMEMODE.EPISODE)
		{
			return null;
		}
		return GameData.GetCampaignLevels(this._levelsEpisodes, campaignId);
	}

	// Token: 0x0600547B RID: 21627 RVA: 0x001824E0 File Offset: 0x001806E0
	private static Dictionary<int, LevelData> GetCampaignLevels(ContainerLevelData container, string campaingId)
	{
		if (string.IsNullOrEmpty(campaingId))
		{
			return null;
		}
		return container.GetLevels(campaingId);
	}

	// Token: 0x0600547C RID: 21628 RVA: 0x001824F8 File Offset: 0x001806F8
	public int GetLevelNodeIDByCampaignIDAndLevelID(GAMEMODE gameMode, string campaignId, int id)
	{
		if (gameMode != GAMEMODE.EPISODE)
		{
			return -1;
		}
		return this.GetLevelNodeIDByCampaignIDAndLevelID(this._levelsEpisodes, campaignId, id);
	}

	// Token: 0x0600547D RID: 21629 RVA: 0x00182524 File Offset: 0x00180724
	public int GetLevelNodeIDByCampaignIDAndLevelID(ContainerLevelData container, string campaignId, int id)
	{
		if (string.IsNullOrEmpty(campaignId))
		{
			return 0;
		}
		return container.GetLevelNodeId(campaignId, id);
	}

	// Token: 0x0600547E RID: 21630 RVA: 0x0018253C File Offset: 0x0018073C
	public List<UpdateNodesNextVersionData> GetUpdateNodes()
	{
		return this._updatedNodes;
	}

	// Token: 0x0600547F RID: 21631 RVA: 0x00182544 File Offset: 0x00180744
	public ContainerLevelData GetContainerLevel(GAMEMODE mode)
	{
		if (mode != GAMEMODE.EPISODE)
		{
			return null;
		}
		return this.LevelsEpisodes;
	}

	// Token: 0x06005480 RID: 21632 RVA: 0x00182568 File Offset: 0x00180768
	public bool IsLevelMicroChallenge(string levelName)
	{
		List<LevelData> allLevels = this.LevelsMicro.GetAllLevels();
		foreach (LevelData levelData in allLevels)
		{
			if (levelData.SceneName == levelName)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005481 RID: 21633 RVA: 0x001825EC File Offset: 0x001807EC
	public int GetHeartsByLevelId(int levelId)
	{
		return 0;
	}

	// Token: 0x06005482 RID: 21634 RVA: 0x001825F0 File Offset: 0x001807F0
	public string GetLevelAudioResourceName(int _id)
	{
		return this.GetLevelAudioResourceName(this.GetLevelById(_id));
	}

	// Token: 0x06005483 RID: 21635 RVA: 0x00182600 File Offset: 0x00180800
	public string GetLevelAudioResourceName(LevelData lD)
	{
		if (lD != null && MasterAudio.Instance != null && !string.IsNullOrEmpty(lD.MusicTrack))
		{
			MasterAudio.Playlist playlist = MasterAudio.GrabPlaylist(lD.MusicTrack, true);
			if (playlist != null && playlist.MusicSettings != null && playlist.MusicSettings.Count > 0)
			{
				MusicSetting musicSetting = playlist.MusicSettings[0];
				if (musicSetting != null && musicSetting.download)
				{
					return musicSetting.resourceFileName;
				}
			}
		}
		return null;
	}

	// Token: 0x06005484 RID: 21636 RVA: 0x00182688 File Offset: 0x00180888
	public List<MicroRewardData> GetMicroWayPoints()
	{
		return (!GameData.Instance.GetGlobalMicroSeriesByKey("need_heart_to_play").AsBool) ? this._rewardsMicroNonAccumulative : this._rewardsMicroAccumulative;
	}

	// Token: 0x06005485 RID: 21637 RVA: 0x001826C0 File Offset: 0x001808C0
	public MicroRewardData GetMicroWayPointByWayPoint(int waypoint)
	{
		return (!GameData.Instance.GetGlobalMicroSeriesByKey("need_heart_to_play").AsBool) ? this._rewardsMicroNonAccumulative.Find((MicroRewardData x) => x.WayPoint == waypoint) : this._rewardsMicroAccumulative.Find((MicroRewardData x) => x.WayPoint == waypoint);
	}

	// Token: 0x06005486 RID: 21638 RVA: 0x00182728 File Offset: 0x00180928
	public string GetWayPointSprite(int waypoint)
	{
		MicroRewardData microWayPointByWayPoint = this.GetMicroWayPointByWayPoint(waypoint);
		return (microWayPointByWayPoint == null) ? string.Empty : microWayPointByWayPoint.GetRewardIcon();
	}

	// Token: 0x06005487 RID: 21639 RVA: 0x00182754 File Offset: 0x00180954
	public int GetWayPointReward(int waypoint)
	{
		MicroRewardData microWayPointByWayPoint = this.GetMicroWayPointByWayPoint(waypoint);
		return (microWayPointByWayPoint == null) ? 0 : microWayPointByWayPoint.Reward.Value;
	}

	// Token: 0x06005488 RID: 21640 RVA: 0x00182780 File Offset: 0x00180980
	public int GetGoldRewardFastTrack(int waypoint)
	{
		MicroRewardData microWayPointByWayPoint = this.GetMicroWayPointByWayPoint(waypoint);
		return (microWayPointByWayPoint == null) ? 0 : microWayPointByWayPoint.GetGoldValue();
	}

	// Token: 0x06005489 RID: 21641 RVA: 0x001827A8 File Offset: 0x001809A8
	public int GetMicroWayPointsGoldRewardsByNode(int node)
	{
		MicroRewardGoldValuesData microRewardGoldValuesData = this._rewardsGoldMicro.Find((MicroRewardGoldValuesData x) => x.NodeId == node);
		return (microRewardGoldValuesData == null) ? 0 : microRewardGoldValuesData.Value;
	}

	// Token: 0x0600548A RID: 21642 RVA: 0x001827EC File Offset: 0x001809EC
	public List<int> GetLevelsIdsMicroByDifficulty(LevelData.Difficulty difficulty)
	{
		Dictionary<int, LevelData> campaignLevels = GameData.GetCampaignLevels(this._levelsMicro, difficulty.ToString());
		return (campaignLevels == null) ? new List<int>() : new List<int>(campaignLevels.Keys);
	}

	// Token: 0x0600548B RID: 21643 RVA: 0x0018282C File Offset: 0x00180A2C
	public LevelMpData GetLevelMpById(int id)
	{
		if (this._levelsMp.ContainsKey(id))
		{
			return this._levelsMp[id];
		}
		return null;
	}

	// Token: 0x0600548C RID: 21644 RVA: 0x00182850 File Offset: 0x00180A50
	public List<LevelMpData> GetLevelsMultiplayer()
	{
		List<LevelMpData> list = new List<LevelMpData>();
		foreach (LevelMpData item in this._levelsMp.Values)
		{
			list.Add(item);
		}
		return list;
	}

	// Token: 0x0600548D RID: 21645 RVA: 0x001828C4 File Offset: 0x00180AC4
	public int GetLevelMpCount()
	{
		return this._levelsMp.Count;
	}

	// Token: 0x0600548E RID: 21646 RVA: 0x001828D4 File Offset: 0x00180AD4
	public LevelMpData GetLevelMultiplayerRegLevel(int progression)
	{
		List<int> list = new List<int>();
		foreach (int num in this._levelsMp.Keys)
		{
			LevelMpData levelMpData = this._levelsMp[num];
			if (progression >= levelMpData.MinLevelRequirement && progression <= levelMpData.MaxLevelRequirement)
			{
				list.Add(num);
			}
		}
		if (list.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, list.Count);
			return this._levelsMp[list[index]];
		}
		return this._levelsMp[0];
	}

	// Token: 0x0600548F RID: 21647 RVA: 0x001829A4 File Offset: 0x00180BA4
	public int GetLevelMultiplayerId(int category)
	{
		List<int> list = new List<int>();
		foreach (LevelMpData levelMpData in this._levelsMp.Values)
		{
			if (levelMpData.Available)
			{
				if (Array.Exists<MPCategory>(levelMpData.Categories, (MPCategory element) => element == (MPCategory)category))
				{
					list.Add(levelMpData.Id);
				}
			}
		}
		if (list.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, list.Count);
			return list[index];
		}
		return 0;
	}

	// Token: 0x06005490 RID: 21648 RVA: 0x00182A78 File Offset: 0x00180C78
	public LevelMpData GetLevelMpByDownloadPriority(int priority)
	{
		foreach (KeyValuePair<int, LevelMpData> keyValuePair in this._levelsMp)
		{
			if (keyValuePair.Value.DownloadPriority == priority)
			{
				return keyValuePair.Value;
			}
		}
		return null;
	}

	// Token: 0x06005491 RID: 21649 RVA: 0x00182AFC File Offset: 0x00180CFC
	public LevelMpData GetFirstLevelMpDownloadPriority()
	{
		return this.GetLevelMpByDownloadPriority(1);
	}

	// Token: 0x06005492 RID: 21650 RVA: 0x00182B08 File Offset: 0x00180D08
	public Dictionary<GameResourcesManager.ResourceType, GameResourcesData> GetResources()
	{
		return this._resourcesData;
	}

	// Token: 0x06005493 RID: 21651 RVA: 0x00182B10 File Offset: 0x00180D10
	public GameResourcesData GetResourceFromType(GameResourcesManager.ResourceType resourceType)
	{
		GameResourcesData result = null;
		this._resourcesData.TryGetValue(resourceType, out result);
		return result;
	}

	// Token: 0x06005494 RID: 21652 RVA: 0x00182B30 File Offset: 0x00180D30
	public List<GoalsData> GetGoalsForLevel(int levelId)
	{
		List<GoalsData> list = new List<GoalsData>();
		LevelData anyLevelById = this.GetAnyLevelById(levelId);
		if (anyLevelById != null)
		{
			list.Add(this.GetGoalForId(anyLevelById.Goal1));
			list.Add(this.GetGoalForId(anyLevelById.Goal2));
			list.Add(this.GetGoalForId(anyLevelById.Goal3));
		}
		return list;
	}

	// Token: 0x06005495 RID: 21653 RVA: 0x00182B88 File Offset: 0x00180D88
	public GoalsData GetGoalForId(int goalID)
	{
		if (this._goals.ContainsKey(goalID))
		{
			return this._goals[goalID];
		}
		return null;
	}

	// Token: 0x06005496 RID: 21654 RVA: 0x00182BAC File Offset: 0x00180DAC
	public DragonData GetDragonById(int id)
	{
		if (this._dragons.ContainsKey(id))
		{
			return this._dragons[id];
		}
		return null;
	}

	// Token: 0x06005497 RID: 21655 RVA: 0x00182BD0 File Offset: 0x00180DD0
	public List<SkinsDragon> GetDragonsByTier(DragonTier tier)
	{
		List<SkinsDragon> list = new List<SkinsDragon>();
		foreach (KeyValuePair<int, DragonData> keyValuePair in this._dragons)
		{
			DragonData value = keyValuePair.Value;
			if (value.Tier == tier)
			{
				SkinsDragon dragonSkinByDragonIdAndSkinId = this.GetDragonSkinByDragonIdAndSkinId(value.Id, 0);
				list.Add(dragonSkinByDragonIdAndSkinId);
			}
		}
		return list;
	}

	// Token: 0x06005498 RID: 21656 RVA: 0x00182C64 File Offset: 0x00180E64
	public List<DragonData> GetDragonsBySpecialSkill(LevelData levelData, int maxNumber = 2147483647)
	{
		List<DragonData> list = new List<DragonData>();
		int skillBasedLevel = (int)levelData.DragonRequirements.SkillBasedLevel;
		int num = 0;
		Dictionary<int, DragonData>.Enumerator enumerator = this._dragons.GetEnumerator();
		while (enumerator.MoveNext() && num < maxNumber)
		{
			KeyValuePair<int, DragonData> keyValuePair = enumerator.Current;
			DragonData value = keyValuePair.Value;
			if (value.SpecialSkillId == skillBasedLevel)
			{
				list.Add(value);
				num++;
			}
		}
		enumerator.Dispose();
		return list;
	}

	// Token: 0x06005499 RID: 21657 RVA: 0x00182CDC File Offset: 0x00180EDC
	public List<SkinsDragon> GetAllSkins()
	{
		List<SkinsDragon> list = new List<SkinsDragon>();
		foreach (List<SkinsDragon> list2 in this._dragonsSkins.Values)
		{
			foreach (SkinsDragon item in list2)
			{
				list.Add(item);
			}
		}
		return list;
	}

	// Token: 0x0600549A RID: 21658 RVA: 0x00182D9C File Offset: 0x00180F9C
	public List<SkinsDragon> GetDragonSkinsByTier(DragonTier tier)
	{
		List<SkinsDragon> list = new List<SkinsDragon>();
		foreach (KeyValuePair<int, List<SkinsDragon>> keyValuePair in this._dragonsSkins)
		{
			List<SkinsDragon> value = keyValuePair.Value;
			for (int i = 0; i < value.Count; i++)
			{
				if (value[i].Tier == tier && value[i].DragonID > 0)
				{
					list.Add(value[i]);
				}
			}
		}
		return list;
	}

	// Token: 0x0600549B RID: 21659 RVA: 0x00182E5C File Offset: 0x0018105C
	public int GetDragonCount()
	{
		return this._dragons.Count;
	}

	// Token: 0x0600549C RID: 21660 RVA: 0x00182E6C File Offset: 0x0018106C
	public int GetIdDragonByShopOrder(int order)
	{
		foreach (KeyValuePair<int, DragonData> keyValuePair in this._dragons)
		{
			if (keyValuePair.Value.ShopOrder == order)
			{
				return keyValuePair.Value.Id;
			}
		}
		return 0;
	}

	// Token: 0x0600549D RID: 21661 RVA: 0x00182EF4 File Offset: 0x001810F4
	public int GetShopOrder(int dragonId)
	{
		foreach (KeyValuePair<int, DragonData> keyValuePair in this._dragons)
		{
			if (keyValuePair.Value.Id == dragonId)
			{
				return keyValuePair.Value.ShopOrder;
			}
		}
		return 0;
	}

	// Token: 0x0600549E RID: 21662 RVA: 0x00182F7C File Offset: 0x0018117C
	public int GetDragonLevel(int dragonId)
	{
		if (UserState.Instance.IsDragonOwned(dragonId))
		{
			return UserState.Instance.GetDragonLevel(dragonId);
		}
		return 1;
	}

	// Token: 0x0600549F RID: 21663 RVA: 0x00182F9C File Offset: 0x0018119C
	public int GetDragonMaxLevel(int dragonId)
	{
		DragonData dragonById = this.GetDragonById(dragonId);
		return dragonById.MaxLevel;
	}

	// Token: 0x060054A0 RID: 21664 RVA: 0x00182FB8 File Offset: 0x001811B8
	public DragonUpgradeCostData GetDragonUpgradeCostData(int dragonId)
	{
		DragonUpgradeCostData result = null;
		DragonData dragonById = this.GetDragonById(dragonId);
		int num = UserState.Instance.GetDragonLevel(dragonId) + 1;
		if (num <= dragonById.MaxLevel)
		{
			this._dragonsUpgrade.TryGetValue(num, out result);
		}
		return result;
	}

	// Token: 0x060054A1 RID: 21665 RVA: 0x00182FFC File Offset: 0x001811FC
	public int GetDragonUpgradeCostQuantity(int dragonId)
	{
		DragonUpgradeCostData dragonUpgradeCostData = null;
		DragonData dragonById = this.GetDragonById(dragonId);
		int num = UserState.Instance.GetDragonLevel(dragonId) + 1;
		if (num <= dragonById.MaxLevel)
		{
			this._dragonsUpgrade.TryGetValue(num, out dragonUpgradeCostData);
		}
		return dragonUpgradeCostData.UpgradeCost.Cost;
	}

	// Token: 0x060054A2 RID: 21666 RVA: 0x00183048 File Offset: 0x00181248
	public int GetDragonSkinCount()
	{
		return this._dragonsSkins.Count;
	}

	// Token: 0x060054A3 RID: 21667 RVA: 0x00183058 File Offset: 0x00181258
	public List<SkinsDragon> GetDragonSkinsByDragonId(int dragonId)
	{
		List<SkinsDragon> result;
		this._dragonsSkins.TryGetValue(dragonId, out result);
		return result;
	}

	// Token: 0x060054A4 RID: 21668 RVA: 0x00183078 File Offset: 0x00181278
	public List<SkinsDragon> GetDragonSkinsByDragonIdInStoreAndOwned(int dragonId)
	{
		List<SkinsDragon> list = new List<SkinsDragon>();
		List<SkinsDragon> list2;
		this._dragonsSkins.TryGetValue(dragonId, out list2);
		DragonData dragonById = GameData.Instance.GetDragonById(dragonId);
		if (dragonById != null)
		{
			for (int i = 0; i < list2.Count; i++)
			{
				if (list2[i].InStore || UserState.Instance.HasSkinOwned(dragonById, list2[i].SkinID))
				{
					list.Add(list2[i]);
				}
			}
		}
		return list;
	}

	// Token: 0x060054A5 RID: 21669 RVA: 0x00183100 File Offset: 0x00181300
	public SkinsDragon GetDragonSkinsByUniqueSkinId(int uniqueSkinId)
	{
		foreach (List<SkinsDragon> list in this._dragonsSkins.Values)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].SkinUniqueID == uniqueSkinId)
				{
					return list[i];
				}
			}
		}
		return null;
	}

	// Token: 0x060054A6 RID: 21670 RVA: 0x001831A0 File Offset: 0x001813A0
	public bool GetDragonOverrideInLevel(int level, ref int idDragon)
	{
		for (int i = 0; i < this._overrideDragonsByLevels.Count; i++)
		{
			if (level == this._overrideDragonsByLevels[i].LevelId)
			{
				idDragon = this._overrideDragonsByLevels[i].DragonIdOverride;
				return true;
			}
		}
		return false;
	}

	// Token: 0x060054A7 RID: 21671 RVA: 0x001831F8 File Offset: 0x001813F8
	public SkinsDragon GetDragonSkinByDragonIdAndSkinId(int dragonId, int SkinId)
	{
		if (this._dragonsSkins == null)
		{
			return null;
		}
		List<SkinsDragon> list;
		this._dragonsSkins.TryGetValue(dragonId, out list);
		if (list != null && SkinId < list.Count)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (SkinId == list[i].SkinID)
				{
					return list[i];
				}
			}
		}
		return null;
	}

	// Token: 0x060054A8 RID: 21672 RVA: 0x00183268 File Offset: 0x00181468
	public string GetSkinTexture(int dragonId, int selectedSkin)
	{
		return this.GetDragonSkinByDragonIdAndSkinId(dragonId, selectedSkin).Texture;
	}

	// Token: 0x060054A9 RID: 21673 RVA: 0x00183278 File Offset: 0x00181478
	public int GetAvailableDragonCount()
	{
		int num = 0;
		foreach (DragonData dragonData in this._dragons.Values)
		{
			if (dragonData.Available)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x060054AA RID: 21674 RVA: 0x001832F0 File Offset: 0x001814F0
	public List<DragonData> GetAvailableDragons()
	{
		List<DragonData> list = new List<DragonData>();
		foreach (DragonData dragonData in this._dragons.Values)
		{
			if (dragonData.Available)
			{
				list.Add(dragonData);
			}
		}
		return list;
	}

	// Token: 0x060054AB RID: 21675 RVA: 0x00183370 File Offset: 0x00181570
	private DragonCapData GetDragonCapDataByIdDragon(int id)
	{
		int capEvolution = UserState.Instance.GetDragonOwnedById(id).CapEvolution;
		if (capEvolution >= this._dragonsCapData.Count)
		{
			return null;
		}
		return this._dragonsCapData[capEvolution];
	}

	// Token: 0x060054AC RID: 21676 RVA: 0x001833B0 File Offset: 0x001815B0
	private DragonCapData GetDragonCapDataById(int idTier)
	{
		if (idTier >= this._dragonsCapData.Count)
		{
			return null;
		}
		return this._dragonsCapData[idTier];
	}

	// Token: 0x060054AD RID: 21677 RVA: 0x001833D4 File Offset: 0x001815D4
	public bool MaxTierDragonEvolution(int currentDragon)
	{
		int dragonLevel = this.GetDragonLevel(currentDragon);
		DragonCapData dragonCapDataByIdDragon = this.GetDragonCapDataByIdDragon(currentDragon);
		return dragonCapDataByIdDragon != null && (dragonCapDataByIdDragon.MaxLevel == dragonLevel && dragonCapDataByIdDragon.UpgradeTime != DragonCapData.DefaultEvolutionTime) && this.GetGlobalSettingsByKeyBool("actived_dragons_cap", true);
	}

	// Token: 0x060054AE RID: 21678 RVA: 0x00183424 File Offset: 0x00181624
	public int GetCostByDragon(int idDragon)
	{
		DragonCapData dragonCapDataByIdDragon = this.GetDragonCapDataByIdDragon(idDragon);
		return dragonCapDataByIdDragon.UpgradeCost;
	}

	// Token: 0x060054AF RID: 21679 RVA: 0x00183440 File Offset: 0x00181640
	public int GetMaxLevel(int id)
	{
		DragonCapData dragonCapDataByIdDragon = this.GetDragonCapDataByIdDragon(id);
		return (dragonCapDataByIdDragon != null) ? dragonCapDataByIdDragon.MaxLevel : 0;
	}

	// Token: 0x060054B0 RID: 21680 RVA: 0x00183468 File Offset: 0x00181668
	public int GetTierIdBylevel(int level)
	{
		if (this._dragonsCapData.Count == 0)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < this._dragonsCapData.Count; i++)
		{
			int maxLevel = this._dragonsCapData[i].MaxLevel;
			if (level <= maxLevel)
			{
				return num;
			}
			num++;
		}
		return num;
	}

	// Token: 0x060054B1 RID: 21681 RVA: 0x001834C8 File Offset: 0x001816C8
	public int NextMaxLevelDragonEvolution(int id)
	{
		DragonCapData dragonCapDataByIdDragon = this.GetDragonCapDataByIdDragon(id);
		if (dragonCapDataByIdDragon == null)
		{
			return 0;
		}
		return (dragonCapDataByIdDragon.UpgradeTime == DragonCapData.DefaultEvolutionTime) ? dragonCapDataByIdDragon.MaxLevel : this.GetDragonCapDataById(dragonCapDataByIdDragon.TierCap).MaxLevel;
	}

	// Token: 0x060054B2 RID: 21682 RVA: 0x00183514 File Offset: 0x00181714
	public int NextMaxLevelDragonEvolutionTime(int id)
	{
		DragonCapData dragonCapDataByIdDragon = this.GetDragonCapDataByIdDragon(id);
		if (dragonCapDataByIdDragon == null)
		{
			return 0;
		}
		return dragonCapDataByIdDragon.UpgradeTime;
	}

	// Token: 0x060054B3 RID: 21683 RVA: 0x00183538 File Offset: 0x00181738
	public int GetUpgradeTimeEvolutionDragon(int id)
	{
		DragonCapData dragonCapDataByIdDragon = this.GetDragonCapDataByIdDragon(id);
		return (dragonCapDataByIdDragon != null) ? dragonCapDataByIdDragon.UpgradeTime : 0;
	}

	// Token: 0x060054B4 RID: 21684 RVA: 0x00183560 File Offset: 0x00181760
	public int GetGemsCostForSpeedUp(int id)
	{
		int num = UserState.Instance.GetDragonEvolveTS(id) - (int)TimeUtils.GetTimestampDouble(TimeUtils.Now);
		int globalSettingsByKeyInt = this.GetGlobalSettingsByKeyInt("evolve_speed_up_time_to_gems_ratio", 1);
		int b = Mathf.CeilToInt((float)num / (float)globalSettingsByKeyInt);
		return Mathf.Max(0, b);
	}

	// Token: 0x060054B5 RID: 21685 RVA: 0x001835A4 File Offset: 0x001817A4
	public ItemData GetPowerUpInShopByType(PowerUpType type, PowerUpCategory category)
	{
		foreach (KeyValuePair<int, ItemData> keyValuePair in this._items)
		{
			ItemData value = keyValuePair.Value;
			if (value.ItemType == type && value.ItemCategory == category)
			{
				return value;
			}
		}
		return null;
	}

	// Token: 0x060054B6 RID: 21686 RVA: 0x00183630 File Offset: 0x00181830
	public IEnumerable<ItemData> GetItems()
	{
		return this._items.Values;
	}

	// Token: 0x060054B7 RID: 21687 RVA: 0x00183640 File Offset: 0x00181840
	public ItemData GetItemById(int id)
	{
		ItemData result = null;
		this._items.TryGetValue(id, out result);
		return result;
	}

	// Token: 0x060054B8 RID: 21688 RVA: 0x00183660 File Offset: 0x00181860
	public ItemData GetItemByType(PowerUpType type)
	{
		Dictionary<int, ItemData>.Enumerator enumerator = this._items.GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<int, ItemData> keyValuePair = enumerator.Current;
			ItemData value = keyValuePair.Value;
			if (value.ItemType == type)
			{
				return value;
			}
		}
		enumerator.Dispose();
		return null;
	}

	// Token: 0x060054B9 RID: 21689 RVA: 0x001836B0 File Offset: 0x001818B0
	public List<ItemData> GetItemByIds(List<ItemUserState> _itemsOwned)
	{
		List<ItemData> list = new List<ItemData>();
		foreach (ItemUserState itemUserState in _itemsOwned)
		{
			ItemData itemById = this.GetItemById(itemUserState.ItemId);
			if (itemById != null)
			{
				list.Add(itemById);
			}
		}
		return list;
	}

	// Token: 0x060054BA RID: 21690 RVA: 0x0018372C File Offset: 0x0018192C
	public int GetItemsCount()
	{
		return this._items.Count;
	}

	// Token: 0x060054BB RID: 21691 RVA: 0x0018373C File Offset: 0x0018193C
	public ItemData GetReviveitem()
	{
		return this.GetItemById(100);
	}

	// Token: 0x060054BC RID: 21692 RVA: 0x00183748 File Offset: 0x00181948
	public CollectableItemData GetCollectableItemById(int id)
	{
		return null;
	}

	// Token: 0x060054BD RID: 21693 RVA: 0x0018374C File Offset: 0x0018194C
	public CollectableItemsLevelData GetCollectableItemPerSpawnPoint(int lvlId, int spawnPoint)
	{
		return null;
	}

	// Token: 0x060054BE RID: 21694 RVA: 0x00183750 File Offset: 0x00181950
	public IEnumerable<IAPData> GetIAPs()
	{
		return this._iaps.Values;
	}

	// Token: 0x060054BF RID: 21695 RVA: 0x00183760 File Offset: 0x00181960
	public List<IAPData> GetIAPGems()
	{
		return (!this.IsGemsIAPOfferActive()) ? this.ShopIAPManager.normalGemIAPList : this.ShopIAPManager.offerIAPList;
	}

	// Token: 0x060054C0 RID: 21696 RVA: 0x00183794 File Offset: 0x00181994
	public List<IAPData> GetIAPGold()
	{
		return (!this.IsGoldIAPOfferActive()) ? this.ShopIAPManager.normalGoldIAPList : this.ShopIAPManager.offerIAPList;
	}

	// Token: 0x060054C1 RID: 21697 RVA: 0x001837C8 File Offset: 0x001819C8
	public string[] GetIAPIds()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<int, IAPData> keyValuePair in this._iaps)
		{
			list.Add(keyValuePair.Value.IapId);
		}
		return list.ToArray();
	}

	// Token: 0x060054C2 RID: 21698 RVA: 0x00183848 File Offset: 0x00181A48
	public IAPData GetIAPDataByInternalId(int iapId)
	{
		if (!this._iaps.ContainsKey(iapId))
		{
			return null;
		}
		return this._iaps[iapId];
	}

	// Token: 0x060054C3 RID: 21699 RVA: 0x0018386C File Offset: 0x00181A6C
	public IAPData GetIAPDataById(string iapId)
	{
		foreach (KeyValuePair<int, IAPData> keyValuePair in this._iaps)
		{
			if (keyValuePair.Value.IapId == iapId)
			{
				return keyValuePair.Value;
			}
		}
		return null;
	}

	// Token: 0x060054C4 RID: 21700 RVA: 0x001838F4 File Offset: 0x00181AF4
	public bool IsFlashOfferActive()
	{
		return this.OfferManager.IsActive && this.OfferManager.CanBeBought;
	}

	// Token: 0x060054C5 RID: 21701 RVA: 0x00183920 File Offset: 0x00181B20
	public bool IsShopOfferActive()
	{
		return this.ShopIAPManager.IsActive;
	}

	// Token: 0x060054C6 RID: 21702 RVA: 0x00183930 File Offset: 0x00181B30
	public bool IsGemsIAPOfferActive()
	{
		return this.ShopIAPManager.IsActive && this.ShopIAPManager.OfferType == ShopOfferType.cash_offer;
	}

	// Token: 0x060054C7 RID: 21703 RVA: 0x00183960 File Offset: 0x00181B60
	public bool IsGoldIAPOfferActive()
	{
		return this.ShopIAPManager.IsActive && this.ShopIAPManager.OfferType == ShopOfferType.gold_offer;
	}

	// Token: 0x060054C8 RID: 21704 RVA: 0x00183990 File Offset: 0x00181B90
	public Dictionary<string, RenderData> GetRenderSettings()
	{
		return this._renderSettings;
	}

	// Token: 0x060054C9 RID: 21705 RVA: 0x00183998 File Offset: 0x00181B98
	public Dictionary<string, GlobalData> GetGlobalSettings()
	{
		return this._globalSettings;
	}

	// Token: 0x060054CA RID: 21706 RVA: 0x001839A0 File Offset: 0x00181BA0
	public Dictionary<string, GlobalData> GetGlobalSocialScore()
	{
		return this._globalSocialScore;
	}

	// Token: 0x060054CB RID: 21707 RVA: 0x001839A8 File Offset: 0x00181BA8
	public Dictionary<string, GlobalData> GetGlobalNodeMap()
	{
		return this._globalsNodeMap;
	}

	// Token: 0x060054CC RID: 21708 RVA: 0x001839B0 File Offset: 0x00181BB0
	public Dictionary<string, GlobalData> GetGlobalsGacha()
	{
		return this._globalsGacha;
	}

	// Token: 0x060054CD RID: 21709 RVA: 0x001839B8 File Offset: 0x00181BB8
	public Dictionary<string, GlobalData> GetGlobalsEnemy()
	{
		return this._globalsEnemy;
	}

	// Token: 0x060054CE RID: 21710 RVA: 0x001839C0 File Offset: 0x00181BC0
	public GlobalData GetGlobalByKey(string key, string defaultValue = "0")
	{
		return GameData.GetGlobalByKey(this._globalSettings, key, defaultValue);
	}

	// Token: 0x060054CF RID: 21711 RVA: 0x001839D0 File Offset: 0x00181BD0
	public GlobalData GetMultiplayerGlobalByKey(string key)
	{
		return GameData.GetGlobalByKey(this._globalMultiplayer, key, "0");
	}

	// Token: 0x060054D0 RID: 21712 RVA: 0x001839E4 File Offset: 0x00181BE4
	public GlobalData GetViralityGlobalByKey(string key, string defaultValue)
	{
		return GameData.GetGlobalByKey(this._globalVirality, key, defaultValue);
	}

	// Token: 0x060054D1 RID: 21713 RVA: 0x001839F4 File Offset: 0x00181BF4
	public GlobalData GetGlobalMicroSeriesByKey(string key)
	{
		return GameData.GetGlobalByKey(this._globalMicroSeries, key, "0");
	}

	// Token: 0x060054D2 RID: 21714 RVA: 0x00183A08 File Offset: 0x00181C08
	public GlobalData GetGlobalNodeMapByKey(string key)
	{
		return GameData.GetGlobalByKey(this._globalsNodeMap, key, "0");
	}

	// Token: 0x060054D3 RID: 21715 RVA: 0x00183A1C File Offset: 0x00181C1C
	public GlobalData GetGlobalGachaByKey(string key, string defaultValue = "0")
	{
		return GameData.GetGlobalByKey(this._globalsGacha, key, defaultValue);
	}

	// Token: 0x060054D4 RID: 21716 RVA: 0x00183A2C File Offset: 0x00181C2C
	public GlobalData GetGlobalBackendByKey(string key, string defaultValue = "0")
	{
		return GameData.GetGlobalByKey(this._globalBackend, key, defaultValue);
	}

	// Token: 0x060054D5 RID: 21717 RVA: 0x00183A3C File Offset: 0x00181C3C
	private static GlobalData GetGlobalByKey(Dictionary<string, GlobalData> globals, string key, string defaultValue = "0")
	{
		GlobalData globalData = null;
		if (globals.TryGetValue(key, out globalData))
		{
			return globalData;
		}
		if (globalData == null)
		{
			globalData = new GlobalData(key, defaultValue);
		}
		return globalData;
	}

	// Token: 0x060054D6 RID: 21718 RVA: 0x00183A6C File Offset: 0x00181C6C
	public bool IsGlobalEnabled(string key, bool defaultValue)
	{
		GlobalData globalByKey = this.GetGlobalByKey(key, "0");
		if (globalByKey != null)
		{
			return globalByKey.AsBool;
		}
		return defaultValue;
	}

	// Token: 0x060054D7 RID: 21719 RVA: 0x00183A94 File Offset: 0x00181C94
	public float GetGlobalSettingsByKey(string key, float defaultValue = 1f)
	{
		return GameData.GetNumericGlobalByKey(this._globalSettings, key, defaultValue);
	}

	// Token: 0x060054D8 RID: 21720 RVA: 0x00183AA4 File Offset: 0x00181CA4
	public int GetGlobalSettingsByKeyInt(string key, int defaultValue = 1)
	{
		return GameData.GetNumericGlobalByKeyAsInt(this._globalSettings, key, defaultValue);
	}

	// Token: 0x060054D9 RID: 21721 RVA: 0x00183AB4 File Offset: 0x00181CB4
	public float GetGlobalNodeMapByKey(string key, float defaultValue = 1f)
	{
		return GameData.GetNumericGlobalByKey(this._globalsNodeMap, key, defaultValue);
	}

	// Token: 0x060054DA RID: 21722 RVA: 0x00183AC4 File Offset: 0x00181CC4
	public float GetGlobalsEnemyByKey(string key, float defaultValue = 1f)
	{
		return GameData.GetNumericGlobalByKey(this._globalsEnemy, key, defaultValue);
	}

	// Token: 0x060054DB RID: 21723 RVA: 0x00183AD4 File Offset: 0x00181CD4
	private static float GetNumericGlobalByKey(Dictionary<string, GlobalData> globals, string key, float defaultValue = 1f)
	{
		GlobalData globalData = null;
		if (globals.TryGetValue(key, out globalData))
		{
			return globalData.AsFloat;
		}
		return defaultValue;
	}

	// Token: 0x060054DC RID: 21724 RVA: 0x00183AFC File Offset: 0x00181CFC
	private static int GetNumericGlobalByKeyAsInt(Dictionary<string, GlobalData> globals, string key, int defaultValue = 1)
	{
		GlobalData globalData = null;
		if (globals.TryGetValue(key, out globalData))
		{
			return globalData.AsInt;
		}
		return defaultValue;
	}

	// Token: 0x060054DD RID: 21725 RVA: 0x00183B24 File Offset: 0x00181D24
	public bool GetGlobalSettingsByKeyBool(string key, bool defaultValue = true)
	{
		GlobalData globalData = null;
		if (this._globalSettings.TryGetValue(key, out globalData))
		{
			return globalData.AsBool;
		}
		return defaultValue;
	}

	// Token: 0x060054DE RID: 21726 RVA: 0x00183B50 File Offset: 0x00181D50
	public float GetGlobalSettingsByKeyFloat(string key, float defaultValue = 1f)
	{
		GlobalData globalData = null;
		if (this._globalSettings.TryGetValue(key, out globalData))
		{
			return globalData.AsFloat;
		}
		return defaultValue;
	}

	// Token: 0x060054DF RID: 21727 RVA: 0x00183B7C File Offset: 0x00181D7C
	public double RefillTime()
	{
		return (double)this.GetGlobalSettingsByKey("time_refill_per_life", 1800f);
	}

	// Token: 0x060054E0 RID: 21728 RVA: 0x00183B90 File Offset: 0x00181D90
	public double EnergyRefillTime()
	{
		return (double)this.GetGlobalSettingsByKey("time_refill_per_energy", 1800f);
	}

	// Token: 0x060054E1 RID: 21729 RVA: 0x00183BA4 File Offset: 0x00181DA4
	public double BonusPlayTime()
	{
		return (double)this.GetGlobalSettingsByKey("time_play_bonus", 1800f);
	}

	// Token: 0x060054E2 RID: 21730 RVA: 0x00183BB8 File Offset: 0x00181DB8
	public AssetBundleData GetSceneBundle(string key)
	{
		AssetBundleData result = null;
		this._assetBundles.TryGetValue(key, out result);
		return result;
	}

	// Token: 0x060054E3 RID: 21731 RVA: 0x00183BD8 File Offset: 0x00181DD8
	public Dictionary<string, AssetBundleData> GetAssetBundles()
	{
		return this._assetBundles;
	}

	// Token: 0x060054E4 RID: 21732 RVA: 0x00183BE0 File Offset: 0x00181DE0
	public AssetBundleConfigData GetAssetBundleConfig()
	{
		return this._assetBundleConfig;
	}

	// Token: 0x060054E5 RID: 21733 RVA: 0x00183BE8 File Offset: 0x00181DE8
	public Dictionary<string, NotificationData> GetNotifications()
	{
		return this._notifications;
	}

	// Token: 0x060054E6 RID: 21734 RVA: 0x00183BF0 File Offset: 0x00181DF0
	public MultiplayerRewardData GetMPReward(int rankingPos)
	{
		if (this._mpRewards.ContainsKey(rankingPos))
		{
			return this._mpRewards[rankingPos];
		}
		return null;
	}

	// Token: 0x060054E7 RID: 21735 RVA: 0x00183C14 File Offset: 0x00181E14
	public TutorialStepData GetStepData(int stepID)
	{
		if (this._tutorialStepData == null || !this._tutorialStepData.ContainsKey(stepID))
		{
			return null;
		}
		return this._tutorialStepData[stepID];
	}

	// Token: 0x060054E8 RID: 21736 RVA: 0x00183C4C File Offset: 0x00181E4C
	public TutorialConfigData GetTutorialConfigData(TutorialManager.Tutorials tutorial)
	{
		if (this._tutorialsConfig == null)
		{
			return null;
		}
		for (int i = 0; i < this._tutorialsConfig.Count; i++)
		{
			if (this._tutorialsConfig[i].TypeTutorial == tutorial)
			{
				return this._tutorialsConfig[i];
			}
		}
		return null;
	}

	// Token: 0x060054E9 RID: 21737 RVA: 0x00183CA8 File Offset: 0x00181EA8
	public TutorialConfigData GetTutorialConfigDataById(int idTutorialConfig)
	{
		if (this._tutorialsConfig == null || !this._tutorialsConfig.ContainsKey(idTutorialConfig))
		{
			return null;
		}
		return this._tutorialsConfig[idTutorialConfig];
	}

	// Token: 0x060054EA RID: 21738 RVA: 0x00183CE0 File Offset: 0x00181EE0
	public int CountTutorialConfigsData()
	{
		if (this._tutorialsConfig == null)
		{
			return 0;
		}
		return this._tutorialsConfig.Count;
	}

	// Token: 0x060054EB RID: 21739 RVA: 0x00183CFC File Offset: 0x00181EFC
	public NetworkBoosterType GetMultiplayerBoosterForPosition(int position)
	{
		return this._multiplayerBoosterChances.GetBoosterForPosition(position - 1);
	}

	// Token: 0x060054EC RID: 21740 RVA: 0x00183D0C File Offset: 0x00181F0C
	public InboxMessageData GetMessageData()
	{
		return this._inboxMessageData;
	}

	// Token: 0x060054ED RID: 21741 RVA: 0x00183D14 File Offset: 0x00181F14
	public SpawnResourceData GetSpawnResourceData(GAMEMODE mode, int levelID, int resourceId)
	{
		List<SpawnResourceData> list = null;
		if (this._campaignSpawnedResources.TryGetValue(mode, out list))
		{
			return list.Find((SpawnResourceData x) => x.LevelID == levelID && x.ResourceId == resourceId);
		}
		return null;
	}

	// Token: 0x060054EE RID: 21742 RVA: 0x00183D60 File Offset: 0x00181F60
	public List<SpawnResourceData> GetAllSpawnResourceData(GAMEMODE mode, int levelID)
	{
		List<SpawnResourceData> list = null;
		if (this._campaignSpawnedResources.TryGetValue(mode, out list))
		{
			return list.FindAll((SpawnResourceData x) => x.LevelID == levelID);
		}
		return null;
	}

	// Token: 0x060054EF RID: 21743 RVA: 0x00183DA8 File Offset: 0x00181FA8
	public SpawnResourceData GetSpawnResourceDataForCurrentLevel(int resourceId)
	{
		return this.GetSpawnResourceData(this.GameMode, UserState.Instance.CurrentLevel, resourceId);
	}

	// Token: 0x060054F0 RID: 21744 RVA: 0x00183DCC File Offset: 0x00181FCC
	public SpawnResourceData GetSpawnResourceDataForCurrentLevelEditor(LevelData level, int resourceId)
	{
		if (level != null)
		{
			return this.GetSpawnResourceData(this.GameMode, level.Id, resourceId);
		}
		return null;
	}

	// Token: 0x060054F1 RID: 21745 RVA: 0x00183DF4 File Offset: 0x00181FF4
	public List<SpawnResourceData> GetSpawnResourceDataForCurrentLevelEditor(LevelData level)
	{
		if (level != null)
		{
			return this.GetAllSpawnResourceData(this.GameMode, level.Id);
		}
		return null;
	}

	// Token: 0x060054F2 RID: 21746 RVA: 0x00183E10 File Offset: 0x00182010
	public Dictionary<GameResourcesManager.ResourceType, int> GetAllSpawnResourcesByEpisode()
	{
		Dictionary<GameResourcesManager.ResourceType, int> dictionary = new Dictionary<GameResourcesManager.ResourceType, int>();
		dictionary.Add(GameResourcesManager.ResourceType.RED_CRYSTAL, 0);
		dictionary.Add(GameResourcesManager.ResourceType.KEY, 0);
		dictionary.Add(GameResourcesManager.ResourceType.GEMS, 0);
		Dictionary<int, LevelData> currentLevels = this.GetCurrentLevels();
		foreach (KeyValuePair<int, LevelData> keyValuePair in currentLevels)
		{
			Dictionary<GameResourcesManager.ResourceType, int> dictionary3;
			Dictionary<GameResourcesManager.ResourceType, int> dictionary2 = dictionary3 = dictionary;
			GameResourcesManager.ResourceType key2;
			GameResourcesManager.ResourceType key = key2 = GameResourcesManager.ResourceType.RED_CRYSTAL;
			int num = dictionary3[key2];
			dictionary2[key] = num + this.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.RED_CRYSTAL, keyValuePair.Value.Id);
			Dictionary<GameResourcesManager.ResourceType, int> dictionary5;
			Dictionary<GameResourcesManager.ResourceType, int> dictionary4 = dictionary5 = dictionary;
			GameResourcesManager.ResourceType key3 = key2 = GameResourcesManager.ResourceType.KEY;
			num = dictionary5[key2];
			dictionary4[key3] = num + this.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.KEY, keyValuePair.Value.Id);
			Dictionary<GameResourcesManager.ResourceType, int> dictionary7;
			Dictionary<GameResourcesManager.ResourceType, int> dictionary6 = dictionary7 = dictionary;
			GameResourcesManager.ResourceType key4 = key2 = GameResourcesManager.ResourceType.GEMS;
			num = dictionary7[key2];
			dictionary6[key4] = num + this.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.GEMS, keyValuePair.Value.Id);
		}
		return dictionary;
	}

	// Token: 0x060054F3 RID: 21747 RVA: 0x00183F20 File Offset: 0x00182120
	public Dictionary<GameResourcesManager.ResourceType, int> GetAllSpawnResourcesByEpisode(GAMEMODE gameMode, string campaingId)
	{
		Dictionary<GameResourcesManager.ResourceType, int> dictionary = new Dictionary<GameResourcesManager.ResourceType, int>();
		dictionary.Add(GameResourcesManager.ResourceType.RED_CRYSTAL, 0);
		dictionary.Add(GameResourcesManager.ResourceType.KEY, 0);
		dictionary.Add(GameResourcesManager.ResourceType.GEMS, 0);
		Dictionary<int, LevelData> campaignLevels = this.GetCampaignLevels(gameMode, campaingId);
		foreach (KeyValuePair<int, LevelData> keyValuePair in campaignLevels)
		{
			Dictionary<GameResourcesManager.ResourceType, int> dictionary3;
			Dictionary<GameResourcesManager.ResourceType, int> dictionary2 = dictionary3 = dictionary;
			GameResourcesManager.ResourceType key2;
			GameResourcesManager.ResourceType key = key2 = GameResourcesManager.ResourceType.RED_CRYSTAL;
			int num = dictionary3[key2];
			dictionary2[key] = num + this.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.RED_CRYSTAL, gameMode, keyValuePair.Value.Id);
			Dictionary<GameResourcesManager.ResourceType, int> dictionary5;
			Dictionary<GameResourcesManager.ResourceType, int> dictionary4 = dictionary5 = dictionary;
			GameResourcesManager.ResourceType key3 = key2 = GameResourcesManager.ResourceType.KEY;
			num = dictionary5[key2];
			dictionary4[key3] = num + this.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.KEY, gameMode, keyValuePair.Value.Id);
			Dictionary<GameResourcesManager.ResourceType, int> dictionary7;
			Dictionary<GameResourcesManager.ResourceType, int> dictionary6 = dictionary7 = dictionary;
			GameResourcesManager.ResourceType key4 = key2 = GameResourcesManager.ResourceType.GEMS;
			num = dictionary7[key2];
			dictionary6[key4] = num + this.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.GEMS, gameMode, keyValuePair.Value.Id);
		}
		return dictionary;
	}

	// Token: 0x060054F4 RID: 21748 RVA: 0x00184038 File Offset: 0x00182238
	public Dictionary<int, GameResourcesManager.ResourceType> GetMostValuableNotPickedItemPerEpisode(GameResourcesManager.ResourceType type = GameResourcesManager.ResourceType.NONE)
	{
		Dictionary<int, GameResourcesManager.ResourceType> dictionary = new Dictionary<int, GameResourcesManager.ResourceType>();
		Dictionary<int, LevelData> currentLevels = this.GetCurrentLevels();
		foreach (KeyValuePair<int, LevelData> keyValuePair in currentLevels)
		{
			if (type == GameResourcesManager.ResourceType.NONE)
			{
				if (UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.RED_CRYSTAL, keyValuePair.Key) < this.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.RED_CRYSTAL, keyValuePair.Key))
				{
					dictionary.Add(keyValuePair.Key, GameResourcesManager.ResourceType.RED_CRYSTAL);
				}
				else if (UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.KEY, keyValuePair.Key) < this.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.KEY, keyValuePair.Key))
				{
					dictionary.Add(keyValuePair.Key, GameResourcesManager.ResourceType.KEY);
				}
				else if (UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.GEMS, keyValuePair.Key) < this.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.GEMS, keyValuePair.Key))
				{
					dictionary.Add(keyValuePair.Key, GameResourcesManager.ResourceType.GEMS);
				}
			}
			else if (UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(type, keyValuePair.Key) < this.GetAllSpawnResourcesInLevelByTypeAndLevelId(type, keyValuePair.Key))
			{
				dictionary.Add(keyValuePair.Key, type);
			}
		}
		return dictionary;
	}

	// Token: 0x060054F5 RID: 21749 RVA: 0x00184188 File Offset: 0x00182388
	public int GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType resourceType, int levelId)
	{
		return this.GetAllSpawnResourcesInLevelByTypeAndLevelId(resourceType, this.GameMode, levelId);
	}

	// Token: 0x060054F6 RID: 21750 RVA: 0x00184198 File Offset: 0x00182398
	public int GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType resourceType, GAMEMODE gameMode, int levelId)
	{
		List<SpawnResourceData> list;
		if (gameMode != GAMEMODE.NONE && this._campaignSpawnedResources.TryGetValue(gameMode, out list))
		{
			List<SpawnResourceData> list2 = list.FindAll((SpawnResourceData x) => x.LevelID == levelId && x.ResourceToSpawn.TypeResource == resourceType);
			return list2.Count;
		}
		return 0;
	}

	// Token: 0x060054F7 RID: 21751 RVA: 0x001841F0 File Offset: 0x001823F0
	public int GetAllSpawnResourcesInLevelByType(GameResourcesManager.ResourceType resourceType)
	{
		return this.GetAllSpawnResourcesInLevelByType(resourceType, this.GameMode);
	}

	// Token: 0x060054F8 RID: 21752 RVA: 0x00184200 File Offset: 0x00182400
	public int GetAllSpawnResourcesInLevelByType(GameResourcesManager.ResourceType resourceType, GAMEMODE gameMode)
	{
		List<SpawnResourceData> list;
		if (this._campaignSpawnedResources.TryGetValue(gameMode, out list))
		{
			List<SpawnResourceData> list2 = list.FindAll((SpawnResourceData x) => x.LevelID == UserState.Instance.GetCurrentCampaign().CurrentLevel && x.ResourceToSpawn.TypeResource == resourceType);
			return list2.Count;
		}
		return 0;
	}

	// Token: 0x060054F9 RID: 21753 RVA: 0x00184248 File Offset: 0x00182448
	public RankingData GetRankingData()
	{
		return this._rankingData;
	}

	// Token: 0x060054FA RID: 21754 RVA: 0x00184250 File Offset: 0x00182450
	public PopupInitialPriorityData GetPriorityPopupData()
	{
		return this._priorityPopupData;
	}

	// Token: 0x060054FB RID: 21755 RVA: 0x00184258 File Offset: 0x00182458
	public MPTournaments GetTournaments()
	{
		return this._mpTournaments;
	}

	// Token: 0x060054FC RID: 21756 RVA: 0x00184260 File Offset: 0x00182460
	public MPTournamentData GetCurrentTournament()
	{
		return this._mpTournaments.GetCurrentTournament();
	}

	// Token: 0x060054FD RID: 21757 RVA: 0x00184270 File Offset: 0x00182470
	public MPTournamentData GetPreviousTournament()
	{
		return this._mpTournaments.GetPreviousTournament();
	}

	// Token: 0x060054FE RID: 21758 RVA: 0x00184280 File Offset: 0x00182480
	public bool IsAnyTournamentActive()
	{
		return this._mpTournaments.IsAnyTournamentActive();
	}

	// Token: 0x060054FF RID: 21759 RVA: 0x00184290 File Offset: 0x00182490
	public float GetCurrentTournamentTimeRemainingSinceLogin()
	{
		return this._mpTournaments.GetCurrentTournamentTimeRemainingFromLogin();
	}

	// Token: 0x06005500 RID: 21760 RVA: 0x001842A0 File Offset: 0x001824A0
	public float GetNextTournamentTimeRemaining()
	{
		return this._mpTournaments.GetNextTournamentTime();
	}

	// Token: 0x06005501 RID: 21761 RVA: 0x001842B0 File Offset: 0x001824B0
	public float UpdateCurrentTournamentTimeRemainingSinceLogin()
	{
		return this._mpTournaments.UpdateTournamentTimeRemainingFromLogin();
	}

	// Token: 0x06005502 RID: 21762 RVA: 0x001842C0 File Offset: 0x001824C0
	public void UpdateCurrentTournamentTimeRemainingSinceLoginWithTime(float time)
	{
		this._mpTournaments.UpdateTournamentTimeRemainingFromLoginWithTime(time);
	}

	// Token: 0x06005503 RID: 21763 RVA: 0x001842D0 File Offset: 0x001824D0
	public void SetCurrentTournament(string tournamentId, float timeRemaining)
	{
		this._mpTournaments.SetCurrentTournament(tournamentId, timeRemaining);
	}

	// Token: 0x06005504 RID: 21764 RVA: 0x001842E0 File Offset: 0x001824E0
	public void SetPreviousTournament(string tournamentId)
	{
		this._mpTournaments.SetPreviousTournament(tournamentId);
	}

	// Token: 0x06005505 RID: 21765 RVA: 0x001842F0 File Offset: 0x001824F0
	public void SetNextTournament(string tournamentId)
	{
		this._mpTournaments.SetNextTournament(tournamentId);
	}

	// Token: 0x06005506 RID: 21766 RVA: 0x00184300 File Offset: 0x00182500
	public MPTournamentCategory GetCurrentTournamentCategory(MPCategory category)
	{
		MPTournamentData currentTournament = this.GetCurrentTournament();
		if (currentTournament == null)
		{
			return null;
		}
		MPTournamentCategory result = null;
		currentTournament.Categories.TryGetValue(category, out result);
		return result;
	}

	// Token: 0x06005507 RID: 21767 RVA: 0x00184330 File Offset: 0x00182530
	public MPTournamentGoals GetTournamentsGoals()
	{
		MPTournaments tournaments = this.GetTournaments();
		return tournaments.Goals;
	}

	// Token: 0x06005508 RID: 21768 RVA: 0x0018434C File Offset: 0x0018254C
	public MPTournamentGoalData GetTournamentsGoalsById(string id)
	{
		MPTournaments tournaments = this.GetTournaments();
		return tournaments.Goals.GetGoalData(id);
	}

	// Token: 0x06005509 RID: 21769 RVA: 0x0018436C File Offset: 0x0018256C
	public void UpdateTournamentGoalProgress(string id, int addProgress = 0, NetworkBoosterType boosterType = NetworkBoosterType.NONE)
	{
		MPTournamentGoalData goalData = this.GetTournamentsGoals().GetGoalData(id);
		if (goalData != null && goalData.IsActive)
		{
			if (addProgress == 0)
			{
				goalData.GoalProgress = 0;
			}
			else if (!goalData.Achieved(UserState.Instance.CurrentTournamentCategoryType))
			{
				goalData.AddProgress(UserState.Instance.CurrentTournamentCategoryType, addProgress, boosterType);
			}
		}
	}

	// Token: 0x0600550A RID: 21770 RVA: 0x001843D0 File Offset: 0x001825D0
	public void ResetAllGoals()
	{
		MPTournaments tournaments = this.GetTournaments();
		tournaments.Goals.ResetAllGoals();
	}

	// Token: 0x0600550B RID: 21771 RVA: 0x001843F0 File Offset: 0x001825F0
	public void InitializeTournamentGoalProgress(string id, int Progress = 0)
	{
		MPTournaments tournaments = this.GetTournaments();
		tournaments.Goals.InitializeTournamentGoalByBackend(id, Progress);
	}

	// Token: 0x0600550C RID: 21772 RVA: 0x00184414 File Offset: 0x00182614
	public DLFriends GetDLFriendsData()
	{
		return this._friendsData;
	}

	// Token: 0x0600550D RID: 21773 RVA: 0x0018441C File Offset: 0x0018261C
	public BotData GetRandomBotData(MPCategory category)
	{
		List<BotData> list = null;
		if (category == MPCategory.NONE)
		{
			list = this._botData["default"];
		}
		else
		{
			string key = category.ToString().ToLower();
			if (this._botData.ContainsKey(key))
			{
				list = this._botData[key];
			}
			else
			{
				list = this._botData["default"];
			}
		}
		int num = 0;
		foreach (BotData botData in list)
		{
			num += botData.Chance;
		}
		int num2 = UnityEngine.Random.Range(0, num);
		foreach (BotData botData2 in list)
		{
			if (num2 < botData2.Chance)
			{
				return botData2;
			}
			num2 -= botData2.Chance;
		}
		return null;
	}

	// Token: 0x0600550E RID: 21774 RVA: 0x00184564 File Offset: 0x00182764
	public BotData GetRandomBotSinglePlayerData()
	{
		int maxLevel = UserState.Instance.MaxLevelReachedAnyEpisode;
		List<BotData> list = this._botData["default"].FindAll((BotData x) => x.Chance <= maxLevel);
		if (list.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, list.Count - 1);
			return list[index];
		}
		return null;
	}

	// Token: 0x0600550F RID: 21775 RVA: 0x001845D0 File Offset: 0x001827D0
	public SpecialSkillData GetSpecialSkillByDragonId(int dragonId)
	{
		return this.GetSpecialSkillById(this.GetDragonById(dragonId).SpecialSkillId);
	}

	// Token: 0x06005510 RID: 21776 RVA: 0x001845E4 File Offset: 0x001827E4
	public SpecialSkillData GetSpecialSkillById(int id)
	{
		if (this._specialSkills.ContainsKey(id))
		{
			return this._specialSkills[id];
		}
		return null;
	}

	// Token: 0x06005511 RID: 21777 RVA: 0x00184608 File Offset: 0x00182808
	public SpecialSkillData GetSpecialSkillByName(string name)
	{
		foreach (SpecialSkillData specialSkillData in this._specialSkills.Values)
		{
			if (specialSkillData.Name == name)
			{
				return specialSkillData;
			}
		}
		return null;
	}

	// Token: 0x06005512 RID: 21778 RVA: 0x00184688 File Offset: 0x00182888
	public List<DragonData> GetDragonsWithSkill(SpecialSkillData skd)
	{
		List<DragonData> list = new List<DragonData>();
		foreach (DragonData dragonData in this._dragons.Values)
		{
			if (dragonData.SpecialSkillId == skd.Id)
			{
				list.Add(dragonData);
			}
		}
		return list;
	}

	// Token: 0x06005513 RID: 21779 RVA: 0x0018470C File Offset: 0x0018290C
	public List<GachaRewardListData> GetGachaRewardList()
	{
		return this._gachaRewardsList.GetFreeGachaRewards();
	}

	// Token: 0x06005514 RID: 21780 RVA: 0x0018471C File Offset: 0x0018291C
	public List<GachaRewardData> GetGachaReward()
	{
		return this._gachaRewards.GetFreeGachaRewards();
	}

	// Token: 0x06005515 RID: 21781 RVA: 0x0018472C File Offset: 0x0018292C
	public DialogsLevelBossesData GetDialogIntro(int id)
	{
		if (this._dialogsLevelEpisodeBossesData == null || !this._dialogsLevelEpisodeBossesData.ContainsKey(id))
		{
			return null;
		}
		return this._dialogsLevelEpisodeBossesData[id];
	}

	// Token: 0x06005516 RID: 21782 RVA: 0x00184764 File Offset: 0x00182964
	public DialogsLevelBossesData GetDialogBossByLevel(int id)
	{
		GAMEMODE gameMode = this.GameMode;
		if (gameMode != GAMEMODE.EPISODE)
		{
			return null;
		}
		if (this._dialogsLevelEpisodeBossesData == null || !this._dialogsLevelEpisodeBossesData.ContainsKey(id))
		{
			return null;
		}
		return this._dialogsLevelEpisodeBossesData[id];
	}

	// Token: 0x06005517 RID: 21783 RVA: 0x001847B0 File Offset: 0x001829B0
	public string GetRandomIngameTip()
	{
		return this._inGameTipsData[UnityEngine.Random.Range(0, this._inGameTipsData.Count - 1)].Tip;
	}

	// Token: 0x06005518 RID: 21784 RVA: 0x001847D8 File Offset: 0x001829D8
	public List<GameModeData> GetGameModes()
	{
		return this._gameModesData;
	}

	// Token: 0x06005519 RID: 21785 RVA: 0x001847E0 File Offset: 0x001829E0
	public GameModeData GetGameMode(GAMEMODE mode)
	{
		return this._gameModesData.Find((GameModeData x) => x.Type == mode);
	}

	// Token: 0x0600551A RID: 21786 RVA: 0x00184814 File Offset: 0x00182A14
	private Dictionary<int, RewardRoomData> GetRewardRoom()
	{
		GAMEMODE gameMode = this.GameMode;
		if (gameMode != GAMEMODE.EPISODE)
		{
			return null;
		}
		return this._rewardRoomsEpisodesData;
	}

	// Token: 0x0600551B RID: 21787 RVA: 0x0018483C File Offset: 0x00182A3C
	public RewardRoomData GetEpisodeRewardRoomByLevelId(int levelId)
	{
		if (this._rewardRoomsEpisodesData.ContainsKey(levelId))
		{
			return this._rewardRoomsEpisodesData[levelId];
		}
		return null;
	}

	// Token: 0x0600551C RID: 21788 RVA: 0x00184860 File Offset: 0x00182A60
	public RewardRoomData GetRewardRoomByLevelId(GAMEMODE gameMode, int levelId)
	{
		if (gameMode == GAMEMODE.EPISODE && this._rewardRoomsEpisodesData.ContainsKey(levelId))
		{
			return this._rewardRoomsEpisodesData[levelId];
		}
		return null;
	}

	// Token: 0x0600551D RID: 21789 RVA: 0x00184894 File Offset: 0x00182A94
	public string GetAchivementId(Achievement typeAchivement)
	{
		foreach (KeyValuePair<string, AchievementData> keyValuePair in this._achivementsData)
		{
			if (typeAchivement == keyValuePair.Value.AchievementType)
			{
				return keyValuePair.Value.IdAchievementAndroid;
			}
		}
		return string.Empty;
	}

	// Token: 0x0600551E RID: 21790 RVA: 0x00184920 File Offset: 0x00182B20
	public KeyValuePair<int, int> GetEpisodeLevelFromID(int idLevel)
	{
		LevelData anyLevelById = this.GetAnyLevelById(GAMEMODE.EPISODE, idLevel);
		while (anyLevelById == null && idLevel > 1)
		{
			idLevel--;
			anyLevelById = this.GetAnyLevelById(GAMEMODE.EPISODE, idLevel);
		}
		if (anyLevelById == null)
		{
			return new KeyValuePair<int, int>(1, 1);
		}
		int lvlworld = anyLevelById.lvlworld;
		int nodeId = anyLevelById.NodeId;
		KeyValuePair<int, int> result = new KeyValuePair<int, int>(lvlworld, nodeId);
		return result;
	}

	// Token: 0x0600551F RID: 21791 RVA: 0x0018497C File Offset: 0x00182B7C
	public bool ExistAnyRewardRoomActived()
	{
		Dictionary<int, RewardRoomData> rewardRoom = this.GetRewardRoom();
		if (rewardRoom == null)
		{
			return false;
		}
		foreach (KeyValuePair<int, RewardRoomData> keyValuePair in rewardRoom)
		{
			if (!UserState.Instance.GetEpisodeLevelUserStateByAnyId(keyValuePair.Key).IsComplete)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005520 RID: 21792 RVA: 0x00184A0C File Offset: 0x00182C0C
	public RewardRoomData GetRewardRoomByLevel(int level)
	{
		Dictionary<int, RewardRoomData> rewardRoom = this.GetRewardRoom();
		if (rewardRoom == null || !rewardRoom.ContainsKey(level))
		{
			return null;
		}
		return rewardRoom[level];
	}

	// Token: 0x06005521 RID: 21793 RVA: 0x00184A3C File Offset: 0x00182C3C
	public RewardRoomData GetRewardRoomByIdRoom(int idRoom)
	{
		Dictionary<int, RewardRoomData> rewardRoom = this.GetRewardRoom();
		if (rewardRoom == null)
		{
			return null;
		}
		for (int i = 0; i < rewardRoom.Count; i++)
		{
			if (rewardRoom[i].IdRoom == idRoom)
			{
				return rewardRoom[i];
			}
		}
		return null;
	}

	// Token: 0x06005522 RID: 21794 RVA: 0x00184A8C File Offset: 0x00182C8C
	public bool IsRewardRoom(int level)
	{
		return this.GameMode == GAMEMODE.EPISODE && this.GetRewardRoomByLevel(level) != null;
	}

	// Token: 0x06005523 RID: 21795 RVA: 0x00184AAC File Offset: 0x00182CAC
	public GameplayElementsValues.EnemyValues GetEnemyValues(GAMEMODE gameMode, int level, string enemyIdentifier, string enemyName)
	{
		return this._gameplayElementValues.GetEnemyValues(gameMode, level, enemyIdentifier, enemyName);
	}

	// Token: 0x06005524 RID: 21796 RVA: 0x00184AC0 File Offset: 0x00182CC0
	public GameplayElementsValues.TrapValues GetTrapValues(GAMEMODE gameMode, int level, string trapIdentifier, string trapName)
	{
		return this._gameplayElementValues.GetTrapValues(gameMode, level, trapIdentifier, trapName);
	}

	// Token: 0x06005525 RID: 21797 RVA: 0x00184AD4 File Offset: 0x00182CD4
	public string GetEpisodeThatUnlocksDragon(int idDragon)
	{
		foreach (KeyValuePair<string, CampaignPhaseData> keyValuePair in this._episodes)
		{
			if (keyValuePair.Value.DragonUnlocked == idDragon)
			{
				return keyValuePair.Value.Name;
			}
		}
		return "X";
	}

	// Token: 0x06005526 RID: 21798 RVA: 0x00184B60 File Offset: 0x00182D60
	public bool GetDragonToUnlockInGameMode(GAMEMODE gamemode, int dragonId, bool anyDragon = false)
	{
		Dictionary<string, CampaignPhaseData> campaigns = this.GetCampaigns(gamemode);
		foreach (KeyValuePair<string, CampaignPhaseData> keyValuePair in campaigns)
		{
			if (dragonId == keyValuePair.Value.DragonUnlocked && !anyDragon)
			{
				return true;
			}
			if (anyDragon && keyValuePair.Value.DragonUnlocked > 0)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005527 RID: 21799 RVA: 0x00184C04 File Offset: 0x00182E04
	public DragonData GetDragonToUnlockInCampaign(CampaignPhaseData campaigData)
	{
		DragonData result = null;
		if (campaigData != null && campaigData.DragonUnlocked != -1)
		{
			result = this.GetDragonById(campaigData.DragonUnlocked);
		}
		return result;
	}

	// Token: 0x06005528 RID: 21800 RVA: 0x00184C34 File Offset: 0x00182E34
	public bool HasDragonToUnlockInCampaign(CampaignPhaseData campaigData)
	{
		bool result = false;
		if (campaigData != null)
		{
			result = (campaigData.DragonUnlocked != -1);
		}
		return result;
	}

	// Token: 0x06005529 RID: 21801 RVA: 0x00184C58 File Offset: 0x00182E58
	public List<string> GetTestLevels()
	{
		return this._testLevels;
	}

	// Token: 0x0600552A RID: 21802 RVA: 0x00184C60 File Offset: 0x00182E60
	public NavigationUIData GetNavigationUIData(string typeUI, string row, bool canContains = false)
	{
		foreach (KeyValuePair<string, List<NavigationUIData>> keyValuePair in this._navigationUIData)
		{
			if (typeUI.Equals(keyValuePair.Key))
			{
				for (int i = 0; i < keyValuePair.Value.Count; i++)
				{
					if (keyValuePair.Value[i].NameButton.Equals(row) || (canContains && row.Contains(keyValuePair.Value[i].NameButton)))
					{
						return keyValuePair.Value[i];
					}
				}
			}
		}
		return null;
	}

	// Token: 0x0600552B RID: 21803 RVA: 0x00184D44 File Offset: 0x00182F44
	public ContainerGamePadData GetContainerGamePadData()
	{
		return this._gamePads;
	}

	// Token: 0x0600552C RID: 21804 RVA: 0x00184D4C File Offset: 0x00182F4C
	public VideoAdsData GetVideoAdsData()
	{
		return this._videoAds;
	}

	// Token: 0x0600552D RID: 21805 RVA: 0x00184D54 File Offset: 0x00182F54
	public Dictionary<int, ResourceData> GetVideoAdsLevelRewards()
	{
		return this._videoAdsLevelReward;
	}

	// Token: 0x0600552E RID: 21806 RVA: 0x00184D5C File Offset: 0x00182F5C
	public bool MultiplayerDeactivated()
	{
		GlobalData globalByKey = GameData.Instance.GetGlobalByKey("deactivate_multiplayer", "0");
		return globalByKey != null && globalByKey.Value.ToBool();
	}

	// Token: 0x0600552F RID: 21807 RVA: 0x00184D94 File Offset: 0x00182F94
	public bool RankingDeactivated()
	{
		GlobalData globalByKey = GameData.Instance.GetGlobalByKey("deactivate_ranking", "0");
		return globalByKey != null && globalByKey.Value.ToBool();
	}

	// Token: 0x06005530 RID: 21808 RVA: 0x00184DCC File Offset: 0x00182FCC
	public OfferWallData GetOfferWallData()
	{
		return this._offerWall;
	}

	// Token: 0x06005531 RID: 21809 RVA: 0x00184DD4 File Offset: 0x00182FD4
	public bool IsOfferWallEnabled()
	{
		OfferWallData offerWallData = this.GetOfferWallData();
		return offerWallData != null && offerWallData.Enable;
	}

	// Token: 0x06005532 RID: 21810 RVA: 0x00184DF8 File Offset: 0x00182FF8
	public bool ShowCinematicScene(string episode, int levelId, ref string sceneName)
	{
		for (int i = 0; i < this._cinematicsData.Count; i++)
		{
			if (this._cinematicsData[i].EpisodeId == episode && this._cinematicsData[i].IdLevel == levelId && !NodeMapHelper.LevelIsComplete(levelId))
			{
				sceneName = this._cinematicsData[i].SceneName;
				return true;
			}
		}
		return false;
	}

	// Token: 0x0400449C RID: 17564
	private const string DragonsSkinsKey = "dragon_skins";

	// Token: 0x0400449D RID: 17565
	private const string DragonsKey = "dragons";

	// Token: 0x0400449E RID: 17566
	private const string DragonsUpgradeKey = "dragon_upgrade_cost";

	// Token: 0x0400449F RID: 17567
	private const string GlobalBackendKey = "global_backend";

	// Token: 0x040044A0 RID: 17568
	private const string GlobalSettingsKey = "global_settings";

	// Token: 0x040044A1 RID: 17569
	private const string GlobalSocialKey = "global_social_score";

	// Token: 0x040044A2 RID: 17570
	private const string GlobalEnemyKey = "globals_enemy";

	// Token: 0x040044A3 RID: 17571
	private const string GlobalNodeMapKey = "globals_nodemap";

	// Token: 0x040044A4 RID: 17572
	private const string GlobalsMicroSeriesKey = "globals_microseries";

	// Token: 0x040044A5 RID: 17573
	private const string GlobalsMultiplayerKey = "multiplayer_settings";

	// Token: 0x040044A6 RID: 17574
	private const string GlobalViralityKey = "global_virality";

	// Token: 0x040044A7 RID: 17575
	private const string IAPKey = "iap";

	// Token: 0x040044A8 RID: 17576
	private const string ItemsKey = "items";

	// Token: 0x040044A9 RID: 17577
	private const string LevelsKey = "levels";

	// Token: 0x040044AA RID: 17578
	private const string EpisodesKey = "episodes";

	// Token: 0x040044AB RID: 17579
	private const string LevelsEpisodesKey = "episodes_levels";

	// Token: 0x040044AC RID: 17580
	private const string PlaysetKey = "playsets";

	// Token: 0x040044AD RID: 17581
	private const string LevelsPlaySetKey = "playsets_levels";

	// Token: 0x040044AE RID: 17582
	private const string LegendaryKey = "legendary";

	// Token: 0x040044AF RID: 17583
	private const string LevelsLegendaryKey = "legendary_levels";

	// Token: 0x040044B0 RID: 17584
	private const string LevelsMpKey = "levels_mp";

	// Token: 0x040044B1 RID: 17585
	private const string LevelsMicroKey = "micro_levels";

	// Token: 0x040044B2 RID: 17586
	private const string RewardsMicroKey = "rewards_microseries";

	// Token: 0x040044B3 RID: 17587
	private const string RewardsMicroAccumulativeKey = "rewards_accumulative";

	// Token: 0x040044B4 RID: 17588
	private const string RewardsMicroNonAccumulativeKey = "rewards_non_accumulative";

	// Token: 0x040044B5 RID: 17589
	private const string RewardsGoldMicroKey = "base_gold_amount_per_node";

	// Token: 0x040044B6 RID: 17590
	private const string RenderSettingsKey = "render_settings";

	// Token: 0x040044B7 RID: 17591
	private const string GoalsKey = "goals";

	// Token: 0x040044B8 RID: 17592
	private const string AssetBundlesKey = "asset_bundles";

	// Token: 0x040044B9 RID: 17593
	private const string AssetBundlesConfigKey = "asset_bundles_config";

	// Token: 0x040044BA RID: 17594
	private const string NotificationKey = "notifications";

	// Token: 0x040044BB RID: 17595
	private const string MPRewardKey = "multiplayer_ranking";

	// Token: 0x040044BC RID: 17596
	private const string TutorialsKey = "tutorials";

	// Token: 0x040044BD RID: 17597
	private const string MultiplaberBoosterChancesKey = "multiplayer_booster_chances";

	// Token: 0x040044BE RID: 17598
	private const string TutorialsConfigKey = "tutorials_config";

	// Token: 0x040044BF RID: 17599
	private const string BotDataKey = "multiplayer_bots_difficulty";

	// Token: 0x040044C0 RID: 17600
	private const string PriorityPopupDataKey = "popup_priority";

	// Token: 0x040044C1 RID: 17601
	private const string TournamentConfigKey = "tournament_config";

	// Token: 0x040044C2 RID: 17602
	private const string TournamentCategKey = "tournament_categ";

	// Token: 0x040044C3 RID: 17603
	private const string TournamentGoalsKey = "tournament_goals";

	// Token: 0x040044C4 RID: 17604
	private const string SpecialSkillDataKey = "dragon_special_skills";

	// Token: 0x040044C5 RID: 17605
	private const string GachaFreeResourcesKey = "gacha_free_rewards";

	// Token: 0x040044C6 RID: 17606
	private const string GachaFirstTryTimeKey = "gacha_first_try_rewards";

	// Token: 0x040044C7 RID: 17607
	private const string GachaRewardsListKey = "gacha_list_of_rewards";

	// Token: 0x040044C8 RID: 17608
	private const string GachaGlobalConfigKey = "gacha_global_config";

	// Token: 0x040044C9 RID: 17609
	private const string DragonExperienceKey = "dragon_experience";

	// Token: 0x040044CA RID: 17610
	private const string DragonStatBoostConfigKey = "dragon_stat_boost";

	// Token: 0x040044CB RID: 17611
	private const string GamePlayExperienceKey = "gameplay_experience";

	// Token: 0x040044CC RID: 17612
	private const string ResourcesKey = "game_resources";

	// Token: 0x040044CD RID: 17613
	private const string GameplayBaseValuesKey = "gameplay_base_values";

	// Token: 0x040044CE RID: 17614
	private const string CampaignBalancing = "campaign_balancing";

	// Token: 0x040044CF RID: 17615
	private const string LevelsSpawnedResourcesKey = "levels_spawned_resources";

	// Token: 0x040044D0 RID: 17616
	private const string RewardRoomsKey = "reward_rooms";

	// Token: 0x040044D1 RID: 17617
	private const string EpisodeTapKey = "episodes";

	// Token: 0x040044D2 RID: 17618
	private const string LegendaryTapKey = "legendaries";

	// Token: 0x040044D3 RID: 17619
	private const string InGameTipsKey = "ingame_tips";

	// Token: 0x040044D4 RID: 17620
	private const string GameModesKey = "game_modes";

	// Token: 0x040044D5 RID: 17621
	private const string DialogsLevelsBossesKey = "dialogs_levels_bosses";

	// Token: 0x040044D6 RID: 17622
	private const string TestLevelsKey = "test_levels";

	// Token: 0x040044D7 RID: 17623
	private const string AchivementsKey = "achievements";

	// Token: 0x040044D8 RID: 17624
	private const string VideoAdsKey = "video_ads_globals";

	// Token: 0x040044D9 RID: 17625
	private const string WallOfferKey = "wall_offer_globals";

	// Token: 0x040044DA RID: 17626
	private const string VideoAdsLevelRewardsKey = "video_ads_gold_rewards";

	// Token: 0x040044DB RID: 17627
	private const string NavigationUIKey = "navigation_map_ui";

	// Token: 0x040044DC RID: 17628
	private const string GamePadsKey = "gamepads";

	// Token: 0x040044DD RID: 17629
	private const string OfferDataKey = "offer_data";

	// Token: 0x040044DE RID: 17630
	private const string UpdateNodesKey = "update_nodes_next_version";

	// Token: 0x040044DF RID: 17631
	private const string OverrideDragonLevelKey = "override_dragons_in_levels";

	// Token: 0x040044E0 RID: 17632
	private const string CinematicScenesKey = "cinematic_scenes";

	// Token: 0x040044E1 RID: 17633
	private const string CampaignDynamicBalancingKey = "campaign_dynamic_balancing";

	// Token: 0x040044E2 RID: 17634
	private const string ProgressiveInviteDataKey = "progressive_invite";

	// Token: 0x040044E3 RID: 17635
	public const string Gold = "Gold";

	// Token: 0x040044E4 RID: 17636
	public const string Gems = "Gems";

	// Token: 0x040044E5 RID: 17637
	public const string EnergyHeart = "Heart";

	// Token: 0x040044E6 RID: 17638
	public const string EnergyBolt = "Bolt";

	// Token: 0x040044E7 RID: 17639
	public const string SinglePlayer = "SinglePlayer";

	// Token: 0x040044E8 RID: 17640
	public const string MultiPlayer = "MultiPlayer";

	// Token: 0x040044E9 RID: 17641
	public const string FastTrack = "FastTrack";

	// Token: 0x040044EA RID: 17642
	public const string Tutorial = "Tutorial";

	// Token: 0x040044EB RID: 17643
	public const string Gacha = "Gacha";

	// Token: 0x040044EC RID: 17644
	public const string FGachaDouble = "FGachaDouble";

	// Token: 0x040044ED RID: 17645
	public const string RewardRoom = "RewardRoom";

	// Token: 0x040044EE RID: 17646
	public const string Shop = "Store";

	// Token: 0x040044EF RID: 17647
	public const string ShopGold = "StoreGold";

	// Token: 0x040044F0 RID: 17648
	public const string ShopGems = "StoreGems";

	// Token: 0x040044F1 RID: 17649
	public const string ClaimAndWatchLive = "ClaimAndWatchLive";

	// Token: 0x040044F2 RID: 17650
	public const string ClaimAndWatchResources = "ClaimAndWatchResources";

	// Token: 0x040044F3 RID: 17651
	public const string Lobby = "LobbyCard";

	// Token: 0x040044F4 RID: 17652
	public const string NodemapIcon = "NodemapIcon";

	// Token: 0x040044F5 RID: 17653
	public const string FunnelGame = "GameEvent";

	// Token: 0x040044F6 RID: 17654
	public const string FunnelMap = "MapPosition";

	// Token: 0x040044F7 RID: 17655
	public const string PopupOpen = "PopupOpen";

	// Token: 0x040044F8 RID: 17656
	public const string PopupClose = "PopupClose";

	// Token: 0x040044F9 RID: 17657
	public const string OpenStore = "OpenPlatformStore";

	// Token: 0x040044FA RID: 17658
	public const string IconTap = "icon_tap";

	// Token: 0x040044FB RID: 17659
	public const string Stage = "Stage";

	// Token: 0x040044FC RID: 17660
	public const string DragonCap = "dragon_cap_unlock";

	// Token: 0x040044FD RID: 17661
	public const string Revive = "revive";

	// Token: 0x040044FE RID: 17662
	public const string Gate = "Gate";

	// Token: 0x040044FF RID: 17663
	public const string Booster = "Booster";

	// Token: 0x04004500 RID: 17664
	public const string Missile = "Missile";

	// Token: 0x04004501 RID: 17665
	public const string Storm = "Storm";

	// Token: 0x04004502 RID: 17666
	public const string Dragon = "Dragon";

	// Token: 0x04004503 RID: 17667
	public const string Skin = "Skin";

	// Token: 0x04004504 RID: 17668
	public const string DragonUpgrade = "Dragon_Upgrade";

	// Token: 0x04004505 RID: 17669
	public const string DragonLevelUp = "level_up";

	// Token: 0x04004506 RID: 17670
	public const string DragonConfigKey = "dragons_evolution_config";

	// Token: 0x04004507 RID: 17671
	public const string MultiplayerTimeKey = "multiplayer_time";

	// Token: 0x04004508 RID: 17672
	public const string ShopButton = "ShopButton";

	// Token: 0x04004509 RID: 17673
	public const string LivesPlus = "LivesPlus";

	// Token: 0x0400450A RID: 17674
	public const string NotEnoughLifes = "NotEnoughLifes";

	// Token: 0x0400450B RID: 17675
	public const string NotEnoughEnergy = "NotEnoughEnergy";

	// Token: 0x0400450C RID: 17676
	public const string FaceBookFriend = "FaceBookFriend";

	// Token: 0x0400450D RID: 17677
	public const string AppUpgrade = "AppUpgrade";

	// Token: 0x0400450E RID: 17678
	public const string CustomerSupportReward = "CustomerSupportReward";

	// Token: 0x0400450F RID: 17679
	public const string Tournament = "Tournament";

	// Token: 0x04004510 RID: 17680
	public const string IOSStore = "iTunes";

	// Token: 0x04004511 RID: 17681
	public const string AndroidStore = "PlayStore";

	// Token: 0x04004512 RID: 17682
	public const string VideoAds = "VideoAds";

	// Token: 0x04004513 RID: 17683
	public const string FreeGems = "FreeGems";

	// Token: 0x04004514 RID: 17684
	public const string CampaignString = "Campaign";

	// Token: 0x04004515 RID: 17685
	public const string CampaignComplete = "CampaignComplete";

	// Token: 0x04004516 RID: 17686
	public const string PremiumEpisodes = "PremiumEpisodes";

	// Token: 0x04004517 RID: 17687
	public const string QuickPlay = "QuickPlay";

	// Token: 0x04004518 RID: 17688
	public const string ClosePopup = "Close_popup";

	// Token: 0x04004519 RID: 17689
	public const string WellcomeBackPack = "Welcome_back";

	// Token: 0x0400451A RID: 17690
	public const string OfferWall = "OfferWall";

	// Token: 0x0400451B RID: 17691
	public const string SidePanel = "SidePanel";

	// Token: 0x0400451C RID: 17692
	public const string SocialInvite = "SocialInvite";

	// Token: 0x0400451D RID: 17693
	public const string ShareReward = "ShareReward";

	// Token: 0x0400451E RID: 17694
	public const string SGacha = "SGacha";

	// Token: 0x0400451F RID: 17695
	public const string EpisodeShare = "EpisodeShare";

	// Token: 0x04004520 RID: 17696
	public const string DailyBonus = "DailyBonus";

	// Token: 0x04004521 RID: 17697
	public const string Yes = "Yes";

	// Token: 0x04004522 RID: 17698
	public const string No = "No";

	// Token: 0x04004523 RID: 17699
	public const string Unknown = "Unknown";

	// Token: 0x04004524 RID: 17700
	public const string Rate = "Rate";

	// Token: 0x04004525 RID: 17701
	public const string Support = "Support";

	// Token: 0x04004526 RID: 17702
	public const string PopupPlayClosePlay = "Play";

	// Token: 0x04004527 RID: 17703
	public const string PopupPlayClose = "Close";

	// Token: 0x04004528 RID: 17704
	public const string ProgressiveInvite = "ProgressiveInvite";

	// Token: 0x04004529 RID: 17705
	public const string TournamentGoalGetXPoints = "goal_get_points";

	// Token: 0x0400452A RID: 17706
	public const string TournamentGoalWinXRaces = "goal_win_races";

	// Token: 0x0400452B RID: 17707
	public const string TournamentGoalWinXRacesInARow = "goal_win_races_row";

	// Token: 0x0400452C RID: 17708
	public const string FreeGachaRewardNumber = "free_gacha_reward_number";

	// Token: 0x0400452D RID: 17709
	public const string LifeToGainByPotion = "life_to_gain_by_potion";

	// Token: 0x0400452E RID: 17710
	public const string UseContinues = "use_continues";

	// Token: 0x0400452F RID: 17711
	public const string ReviveInGems = "revive_in_gems";

	// Token: 0x04004530 RID: 17712
	public const string MaxTimeToRevive = "max_time_revive";

	// Token: 0x04004531 RID: 17713
	public const string MultiplyReviveGems = "multiply_revive_gems";

	// Token: 0x04004532 RID: 17714
	public const string TimeAppearPopUpPrevive = "time_appear_popup_revive";

	// Token: 0x04004533 RID: 17715
	public const string CompletedLevelsAppearReviveFastTrack = "need_levels_completed_to_appear_revive_fast_track";

	// Token: 0x04004534 RID: 17716
	public const string ShowCloseButtonRevivePopup = "show_close_button_revive_popup";

	// Token: 0x04004535 RID: 17717
	public const string GlobalEnergyRefill = "energy_refill_in_gems";

	// Token: 0x04004536 RID: 17718
	public const string GlobalInfiniteLives = "infinite_lives_mode_enabled";

	// Token: 0x04004537 RID: 17719
	public const string GlobalMaxLivesRecharge = "max_lives_recharge";

	// Token: 0x04004538 RID: 17720
	public const string VariabilityGoldPriceFree = "variability_gold_prize_free_gift";

	// Token: 0x04004539 RID: 17721
	public const string CanDoublePrizeInGacha = "can_double_prize";

	// Token: 0x0400453A RID: 17722
	public const string LevelToUnlockGacha = "level_to_unlock_free_gacha";

	// Token: 0x0400453B RID: 17723
	public const string RoundGoldPrice = "round_gold_prize";

	// Token: 0x0400453C RID: 17724
	public const string SaveUserStateForItems = "SaveUserStateForItems";

	// Token: 0x0400453D RID: 17725
	public const string GlobalNeedHeartToPlayFastTrack = "need_heart_to_play";

	// Token: 0x0400453E RID: 17726
	public const string GlobalMultipleGoldReward = "multiple_gold_resource_reward";

	// Token: 0x0400453F RID: 17727
	public const string GlobalUseShareFeature = "use_share_feature";

	// Token: 0x04004540 RID: 17728
	public const string GlobalUseDefeatBossFeature = "use_defeat_boss_feature";

	// Token: 0x04004541 RID: 17729
	public const string GlobalPremiumEpisodes = "premium_episodes";

	// Token: 0x04004542 RID: 17730
	public const string GlobalUseTimedLevels = "campaign_timed_nodes_enable";

	// Token: 0x04004543 RID: 17731
	public const string GlobalLastSecondsTimer = "campaign_timed_nodes_last_seconds_timer";

	// Token: 0x04004544 RID: 17732
	public const string GlobalTimePerGems = "evolve_speed_up_time_to_gems_ratio";

	// Token: 0x04004545 RID: 17733
	public const string ExternalConnectionFacebook = "facebook";

	// Token: 0x04004546 RID: 17734
	public const string ExternalConnectionGameCenter = "game_center";

	// Token: 0x04004547 RID: 17735
	public const string ExternalConnectionGooglePlay = "google_play";

	// Token: 0x04004548 RID: 17736
	public const string ExternalConnectionCardLobby = "lobby_screen";

	// Token: 0x04004549 RID: 17737
	public const string ExternalConnectionSettings = "settings_popup";

	// Token: 0x0400454A RID: 17738
	public const string ExternalConnectionSidepanel = "side_panel";

	// Token: 0x0400454B RID: 17739
	public const string ExternalConnectionRanking = "ranking_screen";

	// Token: 0x0400454C RID: 17740
	public const string ExternalConnectionNotEnough = "not_enough_lives_popup";

	// Token: 0x0400454D RID: 17741
	public const string ExternalConnectionMoreLives = "more_lives_popup";

	// Token: 0x0400454E RID: 17742
	public const string ExternalConnectionFbConnectPopup = "fb_connect_popup";

	// Token: 0x0400454F RID: 17743
	public const string OfferActionClose = "close_popup";

	// Token: 0x04004550 RID: 17744
	public const string OfferActionBuy = "buy";

	// Token: 0x04004551 RID: 17745
	public const string OfferActionEnd = "end_offer";

	// Token: 0x04004552 RID: 17746
	public const string GachaAuto = "auto";

	// Token: 0x04004553 RID: 17747
	public const string GachaLobby = "lobby";

	// Token: 0x04004554 RID: 17748
	public const string GachaFree = "FREE";

	// Token: 0x04004555 RID: 17749
	public const string NotEnoughGems = "not_enough_gems_popup";

	// Token: 0x04004556 RID: 17750
	public const string NotEnoughGold = "not_enough_gold_popup";

	// Token: 0x04004557 RID: 17751
	public const string EvolveSpeedUp = "evolve_speed_up";

	// Token: 0x04004558 RID: 17752
	public const string MessageIcon = "icon";

	// Token: 0x04004559 RID: 17753
	public const string MessageSubject = "subject";

	// Token: 0x0400455A RID: 17754
	public const string MessageSubjectExt = "subject_ext";

	// Token: 0x0400455B RID: 17755
	public const string MessageBody = "body";

	// Token: 0x0400455C RID: 17756
	public const string MessageBodyExt = "body_ext";

	// Token: 0x0400455D RID: 17757
	public const string MessageButtonText = "button_text";

	// Token: 0x0400455E RID: 17758
	public const string MessageType = "type";

	// Token: 0x0400455F RID: 17759
	public const string MessageSender = "sender";

	// Token: 0x04004560 RID: 17760
	public const string MessageReceiver = "receiver";

	// Token: 0x04004561 RID: 17761
	public const string MessageId = "id";

	// Token: 0x04004562 RID: 17762
	public const string MessageName = "name";

	// Token: 0x04004563 RID: 17763
	public const string MessageParameters = "parameters";

	// Token: 0x04004564 RID: 17764
	public const string MessageReward = "reward";

	// Token: 0x04004565 RID: 17765
	public const string MessageInfo = "info";

	// Token: 0x04004566 RID: 17766
	public const string MessageTournamentGoalId = "goal_id";

	// Token: 0x04004567 RID: 17767
	public const string MessageTournamentPosition = "position";

	// Token: 0x04004568 RID: 17768
	public const string MessageTournamentPoints = "points";

	// Token: 0x04004569 RID: 17769
	public const string MessageTournamentCategory = "category";

	// Token: 0x0400456A RID: 17770
	public const string MessageError = "error";

	// Token: 0x0400456B RID: 17771
	public const string MessageNewVersion = "new_client_version";

	// Token: 0x0400456C RID: 17772
	public const string MessageVersion = "version";

	// Token: 0x0400456D RID: 17773
	public const string MessageResponse = "response";

	// Token: 0x0400456E RID: 17774
	public const string ShowRatePopupCooldown = "show_rate_pop_up_cooldown";

	// Token: 0x0400456F RID: 17775
	public const string UnlockRatePopupLevel = "unlock_rate_pop_up_level";

	// Token: 0x04004570 RID: 17776
	public const string PlaysToShowRate = "plays_to_show_rate";

	// Token: 0x04004571 RID: 17777
	public const string ShowRateIfEvolvePending = "show_rate_if_evolve_pending";

	// Token: 0x04004572 RID: 17778
	public const string ShowRateIfBuyEpisodePending = "show_rate_if_buy_episode_pending";

	// Token: 0x04004573 RID: 17779
	public const string NumberOfFriendToInviteToGift = "number_of_friend_to_invite_to_gift";

	// Token: 0x04004574 RID: 17780
	public const string MinumumNodeCrossPromo = "minimum_node_cross_promo";

	// Token: 0x04004575 RID: 17781
	public const string FacebookGiftDragonId = "facebook_gift_dragon_id";

	// Token: 0x04004576 RID: 17782
	public const string FacebookGiftDragonSkin = "facebook_gift_dragon_skin";

	// Token: 0x04004577 RID: 17783
	public const string FacebookGiftResourceType1 = "facebook_gift_resource_type_1";

	// Token: 0x04004578 RID: 17784
	public const string FacebookGiftResourceAmount1 = "facebook_gift_resource_amount_1";

	// Token: 0x04004579 RID: 17785
	public const string FacebookGiftResourceType2 = "facebook_gift_resource_type_2";

	// Token: 0x0400457A RID: 17786
	public const string FacebookGiftResourceAmount2 = "facebook_gift_resource_amount_2";

	// Token: 0x0400457B RID: 17787
	public const string UseSpeedUp = "use_speed_up";

	// Token: 0x0400457C RID: 17788
	public const string RepulsiveForce = "repulsive_force";

	// Token: 0x0400457D RID: 17789
	private bool _loadedFromPackage;

	// Token: 0x0400457E RID: 17790
	private Dictionary<string, CampaignPhaseData> _episodes;

	// Token: 0x0400457F RID: 17791
	private ContainerLevelData _levelsEpisodes;

	// Token: 0x04004580 RID: 17792
	private Dictionary<int, LevelMpData> _levelsMp;

	// Token: 0x04004581 RID: 17793
	private ContainerLevelData _levelsMicro;

	// Token: 0x04004582 RID: 17794
	private List<MicroRewardData> _rewardsMicroAccumulative;

	// Token: 0x04004583 RID: 17795
	private List<MicroRewardData> _rewardsMicroNonAccumulative;

	// Token: 0x04004584 RID: 17796
	private List<MicroRewardGoldValuesData> _rewardsGoldMicro;

	// Token: 0x04004585 RID: 17797
	private Dictionary<int, List<SkinsDragon>> _dragonsSkins;

	// Token: 0x04004586 RID: 17798
	private Dictionary<int, DragonData> _dragons;

	// Token: 0x04004587 RID: 17799
	private Dictionary<int, DragonUpgradeCostData> _dragonsUpgrade;

	// Token: 0x04004588 RID: 17800
	private Dictionary<int, ItemData> _items;

	// Token: 0x04004589 RID: 17801
	private Dictionary<int, IAPData> _iaps;

	// Token: 0x0400458A RID: 17802
	private Dictionary<string, RenderData> _renderSettings;

	// Token: 0x0400458B RID: 17803
	private Dictionary<string, GlobalData> _globalSettings;

	// Token: 0x0400458C RID: 17804
	private Dictionary<string, GlobalData> _globalBackend;

	// Token: 0x0400458D RID: 17805
	private Dictionary<string, GlobalData> _globalSocialScore;

	// Token: 0x0400458E RID: 17806
	private Dictionary<string, GlobalData> _globalMicroSeries;

	// Token: 0x0400458F RID: 17807
	private Dictionary<string, GlobalData> _globalsEnemy;

	// Token: 0x04004590 RID: 17808
	private Dictionary<string, GlobalData> _globalsNodeMap;

	// Token: 0x04004591 RID: 17809
	private Dictionary<string, GlobalData> _globalMultiplayer;

	// Token: 0x04004592 RID: 17810
	private Dictionary<string, GlobalData> _globalVirality;

	// Token: 0x04004593 RID: 17811
	private Dictionary<int, GoalsData> _goals;

	// Token: 0x04004594 RID: 17812
	private Dictionary<string, AssetBundleData> _assetBundles;

	// Token: 0x04004595 RID: 17813
	private Dictionary<string, NotificationData> _notifications;

	// Token: 0x04004596 RID: 17814
	private Dictionary<int, MultiplayerRewardData> _mpRewards;

	// Token: 0x04004597 RID: 17815
	private AssetBundleConfigData _assetBundleConfig;

	// Token: 0x04004598 RID: 17816
	private Dictionary<int, TutorialStepData> _tutorialStepData;

	// Token: 0x04004599 RID: 17817
	private Dictionary<int, TutorialConfigData> _tutorialsConfig;

	// Token: 0x0400459A RID: 17818
	private MultiplayerBoosterChances _multiplayerBoosterChances;

	// Token: 0x0400459B RID: 17819
	private Dictionary<string, List<BotData>> _botData;

	// Token: 0x0400459C RID: 17820
	private RankingData _rankingData;

	// Token: 0x0400459D RID: 17821
	private DLFriends _friendsData;

	// Token: 0x0400459E RID: 17822
	private InboxMessageData _inboxMessageData;

	// Token: 0x0400459F RID: 17823
	private PopupInitialPriorityData _priorityPopupData;

	// Token: 0x040045A0 RID: 17824
	private MPTournaments _mpTournaments;

	// Token: 0x040045A1 RID: 17825
	private Dictionary<int, SpecialSkillData> _specialSkills;

	// Token: 0x040045A2 RID: 17826
	private GachaRewardsData _gachaRewards;

	// Token: 0x040045A3 RID: 17827
	private GachaRewardsListData _gachaRewardsList;

	// Token: 0x040045A4 RID: 17828
	private Dictionary<string, GlobalData> _globalsGacha;

	// Token: 0x040045A5 RID: 17829
	private DragonLevelExperience _dragonLevelExperience;

	// Token: 0x040045A6 RID: 17830
	private DragonBoostCost _dragonBoostCost;

	// Token: 0x040045A7 RID: 17831
	private GamePlayExperienceData _gameplayExperienceData;

	// Token: 0x040045A8 RID: 17832
	private Dictionary<GameResourcesManager.ResourceType, GameResourcesData> _resourcesData;

	// Token: 0x040045A9 RID: 17833
	private GameplayElementsValues _gameplayElementValues;

	// Token: 0x040045AA RID: 17834
	private Dictionary<GAMEMODE, List<SpawnResourceData>> _campaignSpawnedResources;

	// Token: 0x040045AB RID: 17835
	private Dictionary<int, RewardRoomData> _rewardRoomsEpisodesData;

	// Token: 0x040045AC RID: 17836
	private List<InGameTipsData> _inGameTipsData;

	// Token: 0x040045AD RID: 17837
	private List<GameModeData> _gameModesData;

	// Token: 0x040045AE RID: 17838
	private List<UpdateNodesNextVersionData> _updatedNodes;

	// Token: 0x040045AF RID: 17839
	private Dictionary<int, DialogsLevelBossesData> _dialogsLevelEpisodeBossesData;

	// Token: 0x040045B0 RID: 17840
	private List<CinematicScenesData> _cinematicsData;

	// Token: 0x040045B1 RID: 17841
	private List<DragonCapData> _dragonsCapData;

	// Token: 0x040045B2 RID: 17842
	private List<OverrideDragonsLevelsData> _overrideDragonsByLevels;

	// Token: 0x040045B3 RID: 17843
	private Dictionary<string, AchievementData> _achivementsData;

	// Token: 0x040045B4 RID: 17844
	private Dictionary<LevelData.Difficulty, List<int>> _microLevelsPlayed;

	// Token: 0x040045B5 RID: 17845
	private CampaignDynamicBalancingData _campaignDynamicBalancing;

	// Token: 0x040045B6 RID: 17846
	private ContainerGamePadData _gamePads;

	// Token: 0x040045B7 RID: 17847
	private Dictionary<string, List<NavigationUIData>> _navigationUIData;

	// Token: 0x040045B8 RID: 17848
	private VideoAdsData _videoAds;

	// Token: 0x040045B9 RID: 17849
	private Dictionary<int, ResourceData> _videoAdsLevelReward;

	// Token: 0x040045BA RID: 17850
	private OfferWallData _offerWall;

	// Token: 0x040045BB RID: 17851
	private List<string> _testLevels;

	// Token: 0x040045BC RID: 17852
	private HeartSpentType _heartSpent;

	// Token: 0x040045BD RID: 17853
	public int AmountInvitesDone;

	// Token: 0x040045BE RID: 17854
	private GAMEMODE _gameMode = GAMEMODE.NONE;

	// Token: 0x040045BF RID: 17855
	private FacebookGift _facebookGift;

	// Token: 0x040045C0 RID: 17856
	private static GameData _instance;
}
