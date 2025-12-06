using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C33 RID: 3123
public static class NodeMapHelper
{
	// Token: 0x06005DB9 RID: 23993 RVA: 0x001AE2B4 File Offset: 0x001AC4B4
	public static bool IsUnlockedNode(int levelId)
	{
		return !UserState.Instance.GetLevelUserStateById(levelId).IsLocked;
	}

	// Token: 0x06005DBA RID: 23994 RVA: 0x001AE2CC File Offset: 0x001AC4CC
	public static bool AreTouchesBlocked()
	{
		return Camera.main.GetComponent<NodeMapCameraEffects>().IgnoreInput;
	}

	// Token: 0x06005DBB RID: 23995 RVA: 0x001AE2E0 File Offset: 0x001AC4E0
	public static bool CanOpenPopUpPlay(GAMEMODE mode, int levelId, bool gateUnlocked)
	{
		return NodeMapHelper.IsUnlockedNode(levelId) && !NodeMapHelper.AreTouchesBlocked();
	}

	// Token: 0x06005DBC RID: 23996 RVA: 0x001AE2F8 File Offset: 0x001AC4F8
	public static bool IsNormalNode(GAMEMODE mode, int levelId)
	{
		LevelData levelById = GameData.Instance.GetLevelById(mode, levelId);
		return levelById != null && levelById.IsNormalNode;
	}

	// Token: 0x06005DBD RID: 23997 RVA: 0x001AE324 File Offset: 0x001AC524
	public static bool IsBossNode(GAMEMODE mode, int levelId)
	{
		LevelData levelById = GameData.Instance.GetLevelById(mode, levelId);
		return levelById != null && levelById.IsBossNode;
	}

	// Token: 0x06005DBE RID: 23998 RVA: 0x001AE350 File Offset: 0x001AC550
	public static bool LevelIsVisited(int level)
	{
		return UserState.Instance.GetLevelUserStateById(level).IsUnlocked;
	}

	// Token: 0x06005DBF RID: 23999 RVA: 0x001AE364 File Offset: 0x001AC564
	public static bool LevelIsComplete(int level)
	{
		LevelUserState levelUserStateById = UserState.Instance.GetLevelUserStateById(level);
		return levelUserStateById != null && levelUserStateById.IsComplete;
	}

	// Token: 0x06005DC0 RID: 24000 RVA: 0x001AE38C File Offset: 0x001AC58C
	public static bool IsPremiumEpisodeLocked(string episodeId, CampaignPhaseUserState campaignUserState)
	{
		CampaignPhaseData episode = GameData.Instance.GetEpisode(episodeId);
		return episode != null && episode.IsPremiumEpisode && campaignUserState.IsLocked;
	}

	// Token: 0x06005DC1 RID: 24001 RVA: 0x001AE3C0 File Offset: 0x001AC5C0
	public static bool IsPremiumEpisodeUnlocked(string episodeId, CampaignPhaseUserState campaignUserState)
	{
		CampaignPhaseData episode = GameData.Instance.GetEpisode(episodeId);
		return episode != null && episode.IsPremiumEpisode && campaignUserState.IsUnlocked;
	}

	// Token: 0x06005DC2 RID: 24002 RVA: 0x001AE3F4 File Offset: 0x001AC5F4
	public static bool IsPremiumEpisodeReadyToBuy(string episodeId, CampaignPhaseUserState campaignUserState)
	{
		CampaignPhaseData episode = GameData.Instance.GetEpisode(episodeId);
		return episode != null && episode.IsPremiumEpisode && campaignUserState.IsReadyToBuy;
	}

	// Token: 0x06005DC3 RID: 24003 RVA: 0x001AE428 File Offset: 0x001AC628
	public static bool IsPremiumEpisodeLock(string episodeId, CampaignPhaseUserState campaignUserState)
	{
		return NodeMapHelper.IsPremiumEpisodeLocked(episodeId, campaignUserState) || NodeMapHelper.IsPremiumEpisodeReadyToBuy(episodeId, campaignUserState);
	}

	// Token: 0x06005DC4 RID: 24004 RVA: 0x001AE440 File Offset: 0x001AC640
	public static bool IsPremiumEpisodeReadyForTheUser(string episodeId, CampaignPhaseUserState campaignUserState)
	{
		return NodeMapHelper.IsPremiumEpisodeUnlocked(episodeId, campaignUserState) || NodeMapHelper.IsPremiumEpisodeReadyToBuy(episodeId, campaignUserState);
	}

	// Token: 0x06005DC5 RID: 24005 RVA: 0x001AE458 File Offset: 0x001AC658
	public static string SetupPremiumEpisodeCardName(string name)
	{
		return name + "_unlock";
	}

	// Token: 0x06005DC6 RID: 24006 RVA: 0x001AE468 File Offset: 0x001AC668
	public static bool IsRequiredToSpendKeys(int idLevel)
	{
		LevelUserState levelUserStateById = UserState.Instance.GetLevelUserStateById(idLevel);
		if (levelUserStateById == null)
		{
			return false;
		}
		if (levelUserStateById.IsComplete || levelUserStateById.KeysSpend)
		{
			return false;
		}
		LevelData levelById = GameData.Instance.GetLevelById(idLevel);
		return levelById != null && levelById.KeysRequired > 0;
	}

	// Token: 0x06005DC7 RID: 24007 RVA: 0x001AE4C0 File Offset: 0x001AC6C0
	public static bool IsRewardRoom(int level)
	{
		return GameData.Instance.GetRewardRoomByLevel(level) != null;
	}

	// Token: 0x06005DC8 RID: 24008 RVA: 0x001AE4D4 File Offset: 0x001AC6D4
	public static int GetStartLevel()
	{
		return NodeMapHelper.GetMaxNormalLevel();
	}

	// Token: 0x06005DC9 RID: 24009 RVA: 0x001AE4DC File Offset: 0x001AC6DC
	public static int GetMaxNormalLevel()
	{
		return UserState.Instance.EpisodeMaxLevelReached;
	}

	// Token: 0x06005DCA RID: 24010 RVA: 0x001AE4E8 File Offset: 0x001AC6E8
	public static int GetCurrentLevel()
	{
		return UserState.Instance.CurrentLevel;
	}

	// Token: 0x06005DCB RID: 24011 RVA: 0x001AE4F4 File Offset: 0x001AC6F4
	public static bool IsCorrectNode(int idLevel)
	{
		return idLevel > 0 && idLevel < GameData.Instance.GetLevelCount();
	}

	// Token: 0x06005DCC RID: 24012 RVA: 0x001AE510 File Offset: 0x001AC710
	public static bool IsFirstSessionEpisodes()
	{
		string asString = GameData.Instance.GetGlobalByKey("first_session_tutorial", "0").AsString;
		List<int> asIntList = GameData.Instance.GetGlobalByKey("force_nodemap_level_count", "0").AsIntList;
		return asIntList.Contains(UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, asString)) && !TutorialManager.SkipAllTutorials;
	}

	// Token: 0x17000B23 RID: 2851
	// (get) Token: 0x06005DCD RID: 24013 RVA: 0x001AE574 File Offset: 0x001AC774
	// (set) Token: 0x06005DCE RID: 24014 RVA: 0x001AE57C File Offset: 0x001AC77C
	public static bool ContinuingCampaign { get; set; }

	// Token: 0x04004E58 RID: 20056
	private const string firstEpisodeIdKey = "first_session_tutorial";

	// Token: 0x04004E59 RID: 20057
	private const string episodeForceKey = "force_nodemap_episode_id";

	// Token: 0x04004E5A RID: 20058
	private const string levelForceKey = "force_nodemap_level_count";

	// Token: 0x04004E5B RID: 20059
	public static int OverrideCurrentLevel = -1;
}
