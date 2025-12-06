using System;
using System.Collections.Generic;
using System.Linq;
using SocialPoint.Attributes;
using UnityEngine;

// Token: 0x02000B54 RID: 2900
public class ParserGameData
{
	// Token: 0x0600574E RID: 22350 RVA: 0x0018A960 File Offset: 0x00188B60
	public static AttrDic GetGameDataFromFile()
	{
		return ParserGameData.GetJsonFromFile("gamedata").AsDic;
	}

	// Token: 0x0600574F RID: 22351 RVA: 0x0018A974 File Offset: 0x00188B74
	public static List<MicroRewardData> ParseRewardsMicro(AttrList node, string key)
	{
		List<MicroRewardData> list = new List<MicroRewardData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Attr attr = enumerator.Current;
			AttrDic asDic = attr.AsDic;
			MicroRewardData microRewards = ParserGameData.GetMicroRewards(asDic.AsDic[key].AsDic);
			list.Add(microRewards);
		}
		enumerator.Dispose();
		return list;
	}

	// Token: 0x06005750 RID: 22352 RVA: 0x0018A9D0 File Offset: 0x00188BD0
	public static List<MicroRewardGoldValuesData> ParseRewardsGoldMicro(AttrList node)
	{
		List<MicroRewardGoldValuesData> list = new List<MicroRewardGoldValuesData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Attr attr = enumerator.Current;
			MicroRewardGoldValuesData microGoldRewards = ParserGameData.GetMicroGoldRewards(attr.AsDic);
			list.Add(microGoldRewards);
		}
		enumerator.Dispose();
		return list;
	}

	// Token: 0x06005751 RID: 22353 RVA: 0x0018AA1C File Offset: 0x00188C1C
	private static MicroRewardData GetMicroRewards(AttrDic node)
	{
		int checkpoint = node[ParserGameData.ValueRewardMicro].AsValue.ToInt();
		ResourceData reward = new ResourceData(node[ParserGameData.RewardMicro].AsDic);
		return new MicroRewardData(checkpoint, reward);
	}

	// Token: 0x06005752 RID: 22354 RVA: 0x0018AA5C File Offset: 0x00188C5C
	private static MicroRewardGoldValuesData GetMicroGoldRewards(AttrDic node)
	{
		int nodeId = node[ParserGameData.RewardNodeMicro].AsValue.ToInt();
		int value = node[ParserGameData.GoldAmountMicro].AsValue.ToInt();
		return new MicroRewardGoldValuesData(nodeId, value);
	}

	// Token: 0x06005753 RID: 22355 RVA: 0x0018AA9C File Offset: 0x00188C9C
	public static Dictionary<string, CampaignPhaseData> ParseCampaigns(AttrDic node)
	{
		Dictionary<string, CampaignPhaseData> dictionary = new Dictionary<string, CampaignPhaseData>();
		foreach (KeyValuePair<string, Attr> keyValuePair in node)
		{
			AttrList asList = keyValuePair.Value.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				CampaignPhaseData campaignData = ParserGameData.GetCampaignData(asList[i].AsDic);
				dictionary[campaignData.Id] = campaignData;
			}
		}
		return dictionary;
	}

	// Token: 0x06005754 RID: 22356 RVA: 0x0018AB18 File Offset: 0x00188D18
	public static Dictionary<string, Dictionary<int, LevelData>> ParseLevelContainer(AttrDic node)
	{
		Dictionary<string, Dictionary<int, LevelData>> dictionary = new Dictionary<string, Dictionary<int, LevelData>>();
		IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Dictionary<string, Dictionary<int, LevelData>> dictionary2 = dictionary;
			KeyValuePair<string, Attr> keyValuePair = enumerator.Current;
			string key = keyValuePair.Key;
			KeyValuePair<string, Attr> keyValuePair2 = enumerator.Current;
			dictionary2.Add(key, ParserGameData.ParseLevelList(keyValuePair2.Value.AsList));
		}
		return dictionary;
	}

	// Token: 0x06005755 RID: 22357 RVA: 0x0018AB70 File Offset: 0x00188D70
	public static ContainerLevelData ParseLevelsMicro(AttrDic node)
	{
		Dictionary<string, Dictionary<int, LevelData>> dictionary = new Dictionary<string, Dictionary<int, LevelData>>();
		IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Dictionary<string, Dictionary<int, LevelData>> levelContainer = dictionary;
			KeyValuePair<string, Attr> keyValuePair = enumerator.Current;
			ParserGameData.ParseLevelListMicro(levelContainer, keyValuePair.Value.AsList);
		}
		return new ContainerLevelData(dictionary);
	}

	// Token: 0x06005756 RID: 22358 RVA: 0x0018ABBC File Offset: 0x00188DBC
	public static Dictionary<int, LevelData> ParseLevelList(AttrList node)
	{
		Dictionary<int, LevelData> dictionary = new Dictionary<int, LevelData>();
		for (int i = 0; i < node.Count; i++)
		{
			LevelData levelData = ParserGameData.GetLevelData(node[i].AsDic);
			dictionary.Add(levelData.Id, levelData);
		}
		return dictionary;
	}

	// Token: 0x06005757 RID: 22359 RVA: 0x0018AC08 File Offset: 0x00188E08
	public static List<UpdateNodesNextVersionData> ParserUpdateNodes(AttrList node)
	{
		List<UpdateNodesNextVersionData> list = new List<UpdateNodesNextVersionData>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				UpdateNodesNextVersionData updatedNode = ParserGameData.GetUpdatedNode(asList[i].AsDic);
				list.Add(updatedNode);
			}
		}
		return list;
	}

	// Token: 0x06005758 RID: 22360 RVA: 0x0018AC74 File Offset: 0x00188E74
	public static void ParseLevelListMicro(Dictionary<string, Dictionary<int, LevelData>> levelContainer, AttrList node)
	{
		Dictionary<int, LevelData> dictionary = new Dictionary<int, LevelData>();
		Dictionary<int, LevelData> dictionary2 = new Dictionary<int, LevelData>();
		Dictionary<int, LevelData> dictionary3 = new Dictionary<int, LevelData>();
		Dictionary<int, LevelData> dictionary4 = new Dictionary<int, LevelData>();
		for (int i = 0; i < node.Count; i++)
		{
			AttrDic asDic = node[i].AsDic;
			int id = asDic[ParserGameData.levelIdKey].AsValue.ToInt();
			string sceneName = asDic[ParserGameData.levelSceneNameKey].AsValue.ToString();
			string musicTrack = asDic[ParserGameData.levelMusicTrackKey].AsValue.ToString();
			LevelData.Difficulty difficulty = LevelData.Difficulty.NONE;
			try
			{
				difficulty = (LevelData.Difficulty)((int)Enum.Parse(typeof(LevelData.Difficulty), asDic[ParserGameData.levelDifficultyKey].AsValue.ToString()));
			}
			catch
			{
			}
			List<LevelData.PlayableSkill> list = new List<LevelData.PlayableSkill>();
			if (asDic[ParserGameData.skillGlide].AsValue.ToBool())
			{
				list.Add(LevelData.PlayableSkill.GLIDE);
			}
			if (asDic[ParserGameData.skillClimb].AsValue.ToBool())
			{
				list.Add(LevelData.PlayableSkill.WALL_CLIMB);
			}
			if (asDic[ParserGameData.skillDash].AsValue.ToBool())
			{
				list.Add(LevelData.PlayableSkill.DASH);
			}
			if (asDic[ParserGameData.skillStomp].AsValue.ToBool())
			{
				list.Add(LevelData.PlayableSkill.STOMP);
			}
			if (asDic[ParserGameData.skillFlap].AsValue.ToBool())
			{
				list.Add(LevelData.PlayableSkill.FLAP_WINGS);
			}
			List<DragonOverrideData> list2 = null;
			AttrList asList = asDic[ParserGameData.levelDragonOverrideKey].AsList;
			if (asList != null && asList.Count > 0)
			{
				list2 = new List<DragonOverrideData>();
				for (int j = 0; j < asList.Count; j++)
				{
					list2.Add(new DragonOverrideData(asList[j].AsDic));
				}
			}
			LevelData levelData = new LevelData(id, sceneName, difficulty, LevelData.GameType.MICRO, musicTrack, list, list2);
			switch (difficulty)
			{
			case LevelData.Difficulty.EASY:
				dictionary.Add(levelData.Id, levelData);
				break;
			case LevelData.Difficulty.MEDIUM:
				dictionary2.Add(levelData.Id, levelData);
				break;
			case LevelData.Difficulty.HARD:
				dictionary3.Add(levelData.Id, levelData);
				break;
			case LevelData.Difficulty.EXPERT:
				dictionary4.Add(levelData.Id, levelData);
				break;
			}
		}
		levelContainer.Add(LevelData.Difficulty.EASY.ToString(), dictionary);
		levelContainer.Add(LevelData.Difficulty.MEDIUM.ToString(), dictionary2);
		levelContainer.Add(LevelData.Difficulty.HARD.ToString(), dictionary3);
		levelContainer.Add(LevelData.Difficulty.EXPERT.ToString(), dictionary4);
	}

	// Token: 0x06005759 RID: 22361 RVA: 0x0018AF58 File Offset: 0x00189158
	public static Dictionary<int, LevelData> ParseLevels(AttrList node)
	{
		Dictionary<int, LevelData> dictionary = new Dictionary<int, LevelData>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				LevelData levelData = ParserGameData.GetLevelData(asList[i].AsDic);
				dictionary[levelData.Id] = levelData;
			}
		}
		return dictionary;
	}

	// Token: 0x0600575A RID: 22362 RVA: 0x0018AFC8 File Offset: 0x001891C8
	public static Dictionary<int, LevelMpData> ParseLevelsMp(AttrList node)
	{
		Dictionary<int, LevelMpData> dictionary = new Dictionary<int, LevelMpData>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				LevelMpData levelMpData = ParserGameData.GetLevelMpData(asList[i].AsDic);
				dictionary[levelMpData.Id] = levelMpData;
			}
		}
		return dictionary;
	}

	// Token: 0x0600575B RID: 22363 RVA: 0x0018B038 File Offset: 0x00189238
	public static Dictionary<GameResourcesManager.ResourceType, GameResourcesData> ParseResourcesContainer(AttrList node)
	{
		Dictionary<GameResourcesManager.ResourceType, GameResourcesData> dictionary = new Dictionary<GameResourcesManager.ResourceType, GameResourcesData>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				GameResourcesData resourcesData = ParserGameData.GetResourcesData(asList[i].AsDic);
				if (resourcesData != null)
				{
					dictionary[resourcesData.ResourceType] = resourcesData;
				}
			}
		}
		return dictionary;
	}

	// Token: 0x0600575C RID: 22364 RVA: 0x0018B0B0 File Offset: 0x001892B0
	public static List<CollectableItemsLevelData> ParseCollectableItemsPerLevel(AttrList node)
	{
		List<CollectableItemsLevelData> list = new List<CollectableItemsLevelData>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				CollectableItemsLevelData collectableItemsPerLevelData = ParserGameData.GetCollectableItemsPerLevelData(asList[i].AsDic);
				list.Add(collectableItemsPerLevelData);
			}
		}
		return list;
	}

	// Token: 0x0600575D RID: 22365 RVA: 0x0018B11C File Offset: 0x0018931C
	public static Dictionary<GAMEMODE, List<SpawnResourceData>> ParseLevelsSpawnedElements(AttrDic node)
	{
		Dictionary<GAMEMODE, List<SpawnResourceData>> dictionary = new Dictionary<GAMEMODE, List<SpawnResourceData>>();
		IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			List<SpawnResourceData> list = new List<SpawnResourceData>();
			KeyValuePair<string, Attr> keyValuePair = enumerator.Current;
			AttrList asList = keyValuePair.Value.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				SpawnResourceData spawnedElements = ParserGameData.GetSpawnedElements(asList[i].AsDic);
				list.Add(spawnedElements);
			}
			GAMEMODE gamemode = GAMEMODE.NONE;
			KeyValuePair<string, Attr> keyValuePair2 = enumerator.Current;
			if (keyValuePair2.Key.Equals(ParserGameData.spawnedResouresEpisodes))
			{
				gamemode = GAMEMODE.EPISODE;
			}
			else
			{
				string str = "Error parsing spawned objects per level. The key ";
				KeyValuePair<string, Attr> keyValuePair3 = enumerator.Current;
				Debug.LogWarning(str + keyValuePair3.Key + " doesn't exists");
			}
			if (gamemode != GAMEMODE.NONE)
			{
				dictionary.Add(GAMEMODE.EPISODE, list);
			}
		}
		return dictionary;
	}

	// Token: 0x0600575E RID: 22366 RVA: 0x0018B1F8 File Offset: 0x001893F8
	public static Dictionary<int, CollectableItemData> ParseCollectableItems(AttrList node)
	{
		Dictionary<int, CollectableItemData> dictionary = new Dictionary<int, CollectableItemData>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				CollectableItemData collectableItemsData = ParserGameData.GetCollectableItemsData(asList[i].AsDic);
				dictionary[collectableItemsData.Id] = collectableItemsData;
			}
		}
		return dictionary;
	}

	// Token: 0x0600575F RID: 22367 RVA: 0x0018B268 File Offset: 0x00189468
	public static Dictionary<int, DragonData> ParseDragons(AttrList node)
	{
		Dictionary<int, DragonData> dictionary = new Dictionary<int, DragonData>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				DragonData dragonData = ParserGameData.GetDragonData(asList[i].AsDic);
				dictionary[dragonData.Id] = dragonData;
			}
		}
		return dictionary;
	}

	// Token: 0x06005760 RID: 22368 RVA: 0x0018B2D8 File Offset: 0x001894D8
	public static List<OverrideDragonsLevelsData> ParseOverrideDragons(AttrList node)
	{
		List<OverrideDragonsLevelsData> list = new List<OverrideDragonsLevelsData>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				OverrideDragonsLevelsData dragonOverride = ParserGameData.GetDragonOverride(asList[i].AsDic);
				list.Add(dragonOverride);
			}
		}
		return list;
	}

	// Token: 0x06005761 RID: 22369 RVA: 0x0018B344 File Offset: 0x00189544
	public static Dictionary<int, List<SkinsDragon>> ParseDragonsSkins(AttrList node)
	{
		Dictionary<int, List<SkinsDragon>> dictionary = new Dictionary<int, List<SkinsDragon>>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				SkinsDragon dragonSkinsData = ParserGameData.GetDragonSkinsData(asList[i].AsDic);
				if (dictionary.ContainsKey(dragonSkinsData.DragonID))
				{
					dictionary[dragonSkinsData.DragonID].Add(dragonSkinsData);
				}
				else
				{
					dictionary[dragonSkinsData.DragonID] = new List<SkinsDragon>
					{
						dragonSkinsData
					};
				}
			}
		}
		return dictionary;
	}

	// Token: 0x06005762 RID: 22370 RVA: 0x0018B3F0 File Offset: 0x001895F0
	public static Dictionary<int, DragonUpgradeCostData> ParseDragonsUpgradeCost(AttrList node)
	{
		Dictionary<int, DragonUpgradeCostData> dictionary = new Dictionary<int, DragonUpgradeCostData>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				DragonUpgradeCostData dragonUpgradeCostData = ParserGameData.GetDragonUpgradeCostData(asList[i].AsDic);
				dictionary[dragonUpgradeCostData.Level] = dragonUpgradeCostData;
			}
		}
		return dictionary;
	}

	// Token: 0x06005763 RID: 22371 RVA: 0x0018B460 File Offset: 0x00189660
	public static List<DragonCapData> ParseCapDragons(AttrList node)
	{
		List<DragonCapData> list = new List<DragonCapData>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				DragonCapData capDragons = ParserGameData.GetCapDragons(asList[i].AsDic);
				list.Add(capDragons);
			}
		}
		return list;
	}

	// Token: 0x06005764 RID: 22372 RVA: 0x0018B4CC File Offset: 0x001896CC
	public static List<string> ParseTestLevels(AttrList node)
	{
		List<string> list = new List<string>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				AttrDic asDic = asList[i].AsDic;
				string item = asDic[ParserGameData.SceneNamesKey].AsValue.ToString();
				list.Add(item);
			}
		}
		return list;
	}

	// Token: 0x06005765 RID: 22373 RVA: 0x0018B548 File Offset: 0x00189748
	public static Dictionary<int, TutorialStepData> ParseTutorial(AttrList node)
	{
		Dictionary<int, TutorialStepData> dictionary = new Dictionary<int, TutorialStepData>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				TutorialStepData stepData = ParserGameData.GetStepData(asList[i].AsDic);
				dictionary.Add(stepData.TutorialId, stepData);
			}
		}
		return dictionary;
	}

	// Token: 0x06005766 RID: 22374 RVA: 0x0018B5B8 File Offset: 0x001897B8
	public static Dictionary<int, TutorialConfigData> ParseTutorialsConfig(AttrList node)
	{
		Dictionary<int, TutorialConfigData> dictionary = new Dictionary<int, TutorialConfigData>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				TutorialConfigData tutorialConfigData = ParserGameData.GetTutorialConfigData(asList[i].AsDic);
				dictionary.Add(tutorialConfigData.IdConfigTutorial, tutorialConfigData);
			}
		}
		return dictionary;
	}

	// Token: 0x06005767 RID: 22375 RVA: 0x0018B628 File Offset: 0x00189828
	public static Dictionary<int, ItemData> ParseItems(AttrList node)
	{
		Dictionary<int, ItemData> dictionary = new Dictionary<int, ItemData>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				ItemData itemData = ParserGameData.GetItemData(asList[i].AsDic);
				dictionary[itemData.Id] = itemData;
			}
		}
		return dictionary;
	}

	// Token: 0x06005768 RID: 22376 RVA: 0x0018B698 File Offset: 0x00189898
	public static Dictionary<int, IAPData> ParseIAP(AttrList node)
	{
		Dictionary<int, IAPData> dictionary = new Dictionary<int, IAPData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Attr attr = enumerator.Current;
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				IAPData iapdata = ParserGameData.GetIAPData(asList[i].AsDic);
				dictionary[iapdata.Id] = iapdata;
			}
		}
		enumerator.Dispose();
		return dictionary;
	}

	// Token: 0x06005769 RID: 22377 RVA: 0x0018B710 File Offset: 0x00189910
	public static Dictionary<string, RenderData> ParseRenderSettings(AttrList node)
	{
		Dictionary<string, RenderData> dictionary = new Dictionary<string, RenderData>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				RenderData renderData = ParserGameData.GetRenderData(asList[i].AsDic);
				dictionary[renderData.Device] = renderData;
			}
		}
		return dictionary;
	}

	// Token: 0x0600576A RID: 22378 RVA: 0x0018B780 File Offset: 0x00189980
	public static List<GachaRewardListData> ParseGachaRewardListData(AttrList node)
	{
		List<GachaRewardListData> list = new List<GachaRewardListData>();
		foreach (Attr attr in node)
		{
			GachaRewardListData gachasListData = ParserGameData.GetGachasListData(attr.AsDic);
			list.Add(gachasListData);
		}
		return list;
	}

	// Token: 0x0600576B RID: 22379 RVA: 0x0018B7C4 File Offset: 0x001899C4
	public static Dictionary<int, List<GachaRewardData>> ParseGachaData(AttrDic node)
	{
		Dictionary<int, List<GachaRewardData>> dictionary = new Dictionary<int, List<GachaRewardData>>();
		int num = 0;
		IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			List<GachaRewardData> list = new List<GachaRewardData>();
			KeyValuePair<string, Attr> keyValuePair = enumerator.Current;
			AttrList asList = keyValuePair.Value.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				GachaRewardData gachasData = ParserGameData.GetGachasData(asList[i].AsDic);
				if (gachasData.Chance > 0f)
				{
					list.Add(gachasData);
				}
			}
			dictionary.Add(num, list);
			num++;
		}
		return dictionary;
	}

	// Token: 0x0600576C RID: 22380 RVA: 0x0018B864 File Offset: 0x00189A64
	public static List<GachaRewardData> ParseGachaListData(AttrDic node)
	{
		List<GachaRewardData> list = new List<GachaRewardData>();
		foreach (KeyValuePair<string, Attr> keyValuePair in node)
		{
			AttrList asList = keyValuePair.Value.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				GachaRewardData gachasData = ParserGameData.GetGachasData(asList[i].AsDic);
				list.Add(gachasData);
			}
		}
		return list;
	}

	// Token: 0x0600576D RID: 22381 RVA: 0x0018B8D8 File Offset: 0x00189AD8
	public static Dictionary<int, GachaRewardDataFirstTry> ParseGachaFirstTryReward(AttrDic node)
	{
		Dictionary<int, GachaRewardDataFirstTry> dictionary = new Dictionary<int, GachaRewardDataFirstTry>();
		foreach (KeyValuePair<string, Attr> keyValuePair in node)
		{
			AttrList asList = keyValuePair.Value.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				GachaRewardDataFirstTry gachasFirstTryData = ParserGameData.GetGachasFirstTryData(asList[i].AsDic);
				dictionary.Add(gachasFirstTryData.Id, gachasFirstTryData);
			}
		}
		return dictionary;
	}

	// Token: 0x0600576E RID: 22382 RVA: 0x0018B954 File Offset: 0x00189B54
	public static List<InGameTipsData> ParseInGameTipsData(AttrList node)
	{
		List<InGameTipsData> list = new List<InGameTipsData>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				InGameTipsData inGameTipsData = ParserGameData.GetInGameTipsData(asList[i].AsDic);
				list.Add(inGameTipsData);
			}
		}
		return list;
	}

	// Token: 0x0600576F RID: 22383 RVA: 0x0018B9C0 File Offset: 0x00189BC0
	public static List<GameModeData> ParseGameModes(AttrList node)
	{
		List<GameModeData> list = new List<GameModeData>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				GameModeData gameModesData = ParserGameData.GetGameModesData(asList[i].AsDic);
				list.Add(gameModesData);
			}
		}
		return list;
	}

	// Token: 0x06005770 RID: 22384 RVA: 0x0018BA2C File Offset: 0x00189C2C
	public static Dictionary<string, GlobalData> ParseGlobalSettings(AttrList node)
	{
		Dictionary<string, GlobalData> dictionary = new Dictionary<string, GlobalData>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				GlobalData globalData = ParserGameData.GetGlobalData(asList[i].AsDic);
				dictionary[globalData.Name] = globalData;
			}
		}
		return dictionary;
	}

	// Token: 0x06005771 RID: 22385 RVA: 0x0018BA9C File Offset: 0x00189C9C
	public static Dictionary<int, DialogsLevelBossesData> ParseDialogsLevelBossesData(AttrList node)
	{
		Dictionary<int, DialogsLevelBossesData> dictionary = new Dictionary<int, DialogsLevelBossesData>();
		for (int i = 0; i < node.Count; i++)
		{
			DialogsLevelBossesData dialogLevelBossData = ParserGameData.GetDialogLevelBossData(node[i].AsDic);
			dictionary[dialogLevelBossData.IdLevel] = dialogLevelBossData;
		}
		return dictionary;
	}

	// Token: 0x06005772 RID: 22386 RVA: 0x0018BAE8 File Offset: 0x00189CE8
	public static Dictionary<int, GoalsData> ParseGoals(AttrList node)
	{
		Dictionary<int, GoalsData> dictionary = new Dictionary<int, GoalsData>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				GoalsData goalsData = ParserGameData.GetGoalsData(asList[i].AsDic);
				dictionary[goalsData.Id] = goalsData;
			}
		}
		return dictionary;
	}

	// Token: 0x06005773 RID: 22387 RVA: 0x0018BB58 File Offset: 0x00189D58
	public static Dictionary<string, AssetBundleData> ParseAssetBundles(AttrList node)
	{
		Dictionary<string, AssetBundleData> dictionary = new Dictionary<string, AssetBundleData>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				AssetBundleData bundleData = ParserGameData.GetBundleData(asList[i].AsDic);
				dictionary[bundleData.Name] = bundleData;
			}
		}
		return dictionary;
	}

	// Token: 0x06005774 RID: 22388 RVA: 0x0018BBC8 File Offset: 0x00189DC8
	public static AssetBundleConfigData ParseAssetBundlesConfig(AttrList node)
	{
		AssetBundleConfigData result = null;
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			result = ParserGameData.GetAssetBundleConfigData(asList[0].AsDic);
		}
		return result;
	}

	// Token: 0x06005775 RID: 22389 RVA: 0x0018BC10 File Offset: 0x00189E10
	public static Dictionary<string, NotificationData> ParseNotificationData(AttrList node)
	{
		Dictionary<string, NotificationData> dictionary = new Dictionary<string, NotificationData>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				NotificationData notificationData = ParserGameData.GetNotificationData(asList[i].AsDic);
				dictionary[notificationData.Id] = notificationData;
			}
		}
		return dictionary;
	}

	// Token: 0x06005776 RID: 22390 RVA: 0x0018BC80 File Offset: 0x00189E80
	public static Dictionary<int, MultiplayerRewardData> ParseMPRewardData(AttrList node)
	{
		Dictionary<int, MultiplayerRewardData> dictionary = new Dictionary<int, MultiplayerRewardData>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				MultiplayerRewardData mprewardData = ParserGameData.GetMPRewardData(asList[i].AsDic);
				dictionary[mprewardData.Position] = mprewardData;
			}
		}
		return dictionary;
	}

	// Token: 0x06005777 RID: 22391 RVA: 0x0018BCF0 File Offset: 0x00189EF0
	private static Attr GetJsonFromFile(string fileName)
	{
		TextAsset textAsset = Resources.Load(fileName) as TextAsset;
		return new JsonAttrParser().ParseString(textAsset.ToString());
	}

	// Token: 0x06005778 RID: 22392 RVA: 0x0018BD1C File Offset: 0x00189F1C
	private static CampaignPhaseData GetCampaignData(AttrDic node)
	{
		string id = node[ParserGameData.campaignIdKey].AsValue.ToString();
		string name = node[ParserGameData.campaignNameKey].AsValue.ToString();
		string image = node[ParserGameData.campaignImageKey].AsValue.ToString();
		string levelsId = node[ParserGameData.campaignLevelsIdKey].AsValue.ToString();
		string nodemap = node[ParserGameData.campaignNodemapIdKey].AsValue.ToString();
		string campaingNext = node[ParserGameData.campaingNextKey].AsValue.ToString();
		int dragonRequired = node[ParserGameData.campaignDragonRequiredKey].AsValue.ToInt();
		int dragonUnlocked = node[ParserGameData.campaignDragonUnlockedKey].AsValue.ToInt();
		int dragonUnlockedLevel = node[ParserGameData.campaignDragonUnlockedLevelKey].AsValue.ToInt();
		bool unlockedByDefault = node[ParserGameData.campaignUnlockedByDefaultKey].AsValue.ToBool();
		bool available = node[ParserGameData.campaignAvailableKey].AsValue.ToBool();
		string cardName = node[ParserGameData.campaignCardNameKey].AsValue.ToString();
		int order = node[ParserGameData.campaignOrderKey].AsValue.ToInt();
		int defeatBossCrystals = node[ParserGameData.campaignBossRequiredCrystals].AsValue.ToInt();
		bool showCinematicNodemap = node[ParserGameData.campaignShowCinematicNodeMapKey].AsValue.ToBool();
		bool isVisible = node[ParserGameData.campaignVisibleKey].AsValue.ToBool();
		List<string> list = new List<string>();
		AttrList asList = node[ParserGameData.campaignInfoPremiumEpisodesKey].AsList;
		string[] array = new string[asList.Count];
		AttrList asList2 = node[ParserGameData.campaignGameModeToUnlockKey].AsList;
		if (asList2 != null)
		{
			for (int i = 0; i < asList2.Count; i++)
			{
				list.Add(asList2[i].AsValue.ToString());
			}
		}
		for (int j = 0; j < asList.Count; j++)
		{
			array[j] = asList[j].AsValue.ToString();
		}
		AttrList asList3 = node[ParserGameData.campaignColorCrystalsKey].AsList;
		Color white = Color.white;
		int index = 0;
		int index2 = 1;
		int index3 = 2;
		float num = 255f;
		if (asList3 != null && asList3.Count > 2)
		{
			white = new Color((float)asList3[index].AsValue.ToInt() / num, (float)asList3[index2].AsValue.ToInt() / num, (float)asList3[index3].AsValue.ToInt() / num);
		}
		ResourceData reward = new ResourceData(node[ParserGameData.campaignRewardKey].AsDic);
		ResourceData extraReward = null;
		AttrDic asDic = node[ParserGameData.campaignExtraRewardKey].AsDic;
		if (asDic != null && asDic.Count > 0)
		{
			extraReward = new ResourceData(asDic);
		}
		bool isPremium = node[ParserGameData.campaignIsPremiumEpisodesKey].AsValue.ToBool();
		AttrList asList4 = node[ParserGameData.campaignCostPremiumEpisodesKey].AsList;
		ResourceData[] array2 = new ResourceData[asList4.Count];
		for (int k = 0; k < asList4.Count; k++)
		{
			array2[k] = new ResourceData(asList4[k].AsDic);
		}
		return new CampaignPhaseData(id, name, image, levelsId, order, nodemap, campaingNext, dragonRequired, dragonUnlocked, dragonUnlockedLevel, unlockedByDefault, available, reward, extraReward, cardName, list, defeatBossCrystals, isPremium, array2, array, white, showCinematicNodemap, isVisible);
	}

	// Token: 0x06005779 RID: 22393 RVA: 0x0018C0C0 File Offset: 0x0018A2C0
	private static LevelData GetLevelData(AttrDic node)
	{
		int id = node[ParserGameData.levelIdKey].AsValue.ToInt();
		int lvlRequirement = node[ParserGameData.levelRequirementKey].AsValue.ToInt();
		int lvlworld = node[ParserGameData.levelWorldKey].AsValue.ToInt();
		int lvlNext = node[ParserGameData.levelNextKey].AsValue.ToInt();
		int keysRequired = node[ParserGameData.levelKeysRequiredKey].AsValue.ToInt();
		bool mainPathNode = node[ParserGameData.levelMainPathNodeKey].AsValue.ToBool();
		bool startNode = node[ParserGameData.levelStartNodeKey].AsValue.ToBool();
		bool unlockByDefault = node[ParserGameData.levelUnlockByDefaultKey].AsValue.ToBool();
		int nodeId = node[ParserGameData.levelNodeIdKey].AsValue.ToInt();
		string name = node[ParserGameData.levelNameKey].AsValue.ToString();
		string sceneName = node[ParserGameData.levelSceneNameKey].AsValue.ToString();
		string campaignId = node[ParserGameData.levelCampaignIdKey].AsValue.ToString();
		string empty = string.Empty;
		bool learnGlide = node[ParserGameData.levelLearnGlideKey].AsValue.ToBool();
		bool learnAttack = node[ParserGameData.levelLearnAttackKey].AsValue.ToBool();
		int timeLimit = node[ParserGameData.levelTimeLimitKey].AsValue.ToInt();
		int timeLimitAlert = node[ParserGameData.levelTimeLimitAlertKey].AsValue.ToInt();
		string text = node[ParserGameData.levelFirstFunnelKey].AsValue.ToString();
		int goal = node[ParserGameData.levelGoal1Key].AsValue.ToInt();
		int goal2 = node[ParserGameData.levelGoal2Key].AsValue.ToInt();
		int goal3 = node[ParserGameData.levelGoal3Key].AsValue.ToInt();
		string goalTitle = node[ParserGameData.levelGoalTitleKey].AsValue.ToString();
		string level_gametype = node[ParserGameData.levelGameTypeKey].AsValue.ToString();
		bool inmortal = node[ParserGameData.levelInmortalKey].AsValue.ToBool();
		string lastVersionRequired = node[ParserGameData.levelLastVersionRequiredKey].AsValue.ToString();
		string musicTrack = node[ParserGameData.levelMusicTrackKey].AsValue.ToString();
		int minInDangerTryTime = node[ParserGameData.levelInDangertryTimeKey].AsValue.ToInt();
		int minFailedLevelInARow = node[ParserGameData.levelMinFailedInARowKey].AsValue.ToInt();
		AttrDic asDic = node.Get(ParserGameData.levelDragonRequirementsKey).AsDic;
		DragonRequirements.Requirement req = DragonRequirements.Requirement.LIFE;
		if (asDic.ContainsKey(ParserGameData.levelDragonStatKey))
		{
			req = (DragonRequirements.Requirement)((int)Enum.Parse(typeof(DragonRequirements.Requirement), asDic.Get(ParserGameData.levelDragonStatKey).AsValue.ToString()));
		}
		int idDragon = -1;
		if (asDic.ContainsKey(ParserGameData.levelDragonKey))
		{
			idDragon = asDic.Get(ParserGameData.levelDragonKey).AsValue.ToInt();
		}
		string skill = string.Empty;
		if (asDic.ContainsKey(ParserGameData.levelSkillValueKey))
		{
			skill = asDic[ParserGameData.levelSkillValueKey].AsValue.ToString();
		}
		float value = 0f;
		if (asDic.ContainsKey(ParserGameData.levelStatValueKey))
		{
			value = asDic[ParserGameData.levelStatValueKey].AsValue.ToFloat();
		}
		bool mand = false;
		if (asDic.ContainsKey(ParserGameData.levelDragonStatMandatoryKey))
		{
			mand = asDic[ParserGameData.levelDragonStatMandatoryKey].AsValue.ToBool();
		}
		DragonRequirements dragonRequirements = new DragonRequirements(req, value, mand, idDragon, skill);
		if (text == "-")
		{
			text = string.Empty;
		}
		List<string> list = new List<string>();
		AttrList asList = node[ParserGameData.levelElement3DKey].AsList;
		if (asList != null)
		{
			for (int i = 0; i < asList.Count; i++)
			{
				list.Add(asList[i].AsValue.ToString());
			}
		}
		return new LevelData(id, lvlRequirement, lvlworld, lvlNext, mainPathNode, startNode, unlockByDefault, nodeId, name, sceneName, campaignId, empty, list, learnGlide, learnAttack, timeLimit, timeLimitAlert, text, goal, goal2, goal3, keysRequired, goalTitle, level_gametype, inmortal, lastVersionRequired, musicTrack, dragonRequirements, minInDangerTryTime, minFailedLevelInARow);
	}

	// Token: 0x0600577A RID: 22394 RVA: 0x0018C50C File Offset: 0x0018A70C
	private static UpdateNodesNextVersionData GetUpdatedNode(AttrDic node)
	{
		int levelToRemove = node[ParserGameData.levelIdNodeKey].AsValue.ToInt();
		int levelNew = node[ParserGameData.levelUpdatedIdNodeKey].AsValue.ToInt();
		string episodeId = node[ParserGameData.episodeIdNodeKey].AsValue.ToString();
		string action = node[ParserGameData.actionNodeKey].AsValue.ToString();
		string gameType = node[ParserGameData.typeLevelNodeKey].AsValue.ToString();
		return new UpdateNodesNextVersionData(episodeId, levelToRemove, levelNew, action, gameType);
	}

	// Token: 0x0600577B RID: 22395 RVA: 0x0018C594 File Offset: 0x0018A794
	private static LevelMpData GetLevelMpData(AttrDic node)
	{
		int id = node[ParserGameData.levelIdKey].AsValue.ToInt();
		string sceneName = node[ParserGameData.levelSceneNameKey].AsValue.ToString();
		string thumbnail = node[ParserGameData.thumbnailKey].AsValue.ToString();
		int minLevelReq = node[ParserGameData.minLevelReqKey].AsValue.ToInt();
		int maxLevelReq = node[ParserGameData.maxLevelReqKey].AsValue.ToInt();
		bool available = node[ParserGameData.levelAvailableKey].AsValue.ToBool();
		int downloadPriority = node[ParserGameData.levelDownloadPriorityKey].AsValue.ToInt();
		bool alwaysDownload = node[ParserGameData.levelAlwaysDownloadKey].AsValue.ToBool();
		MPCategory[] array = null;
		AttrList asList = node[ParserGameData.levelCategoryKey].AsList;
		if (asList != null)
		{
			array = new MPCategory[asList.Count];
			for (int i = 0; i < asList.Count; i++)
			{
				array[i] = (MPCategory)asList[i].AsValue.ToInt();
			}
		}
		return new LevelMpData(id, sceneName, thumbnail, minLevelReq, maxLevelReq, downloadPriority, available, alwaysDownload, array);
	}

	// Token: 0x0600577C RID: 22396 RVA: 0x0018C6CC File Offset: 0x0018A8CC
	private static GameResourcesData GetResourcesData(AttrDic node)
	{
		string text = node[ParserGameData.resourceTypeKey].AsValue.ToString();
		if (Enum.IsDefined(typeof(GameResourcesManager.ResourceType), text.ToUpper()))
		{
			string localizationStringSingular = node[ParserGameData.resourceLocalSingularKey].AsValue.ToString();
			string localizationStringPlural = node[ParserGameData.resourceLocalPluralKey].AsValue.ToString();
			string prefab = node[ParserGameData.resourcePrefabKey].AsValue.ToString();
			string prefabUI = node[ParserGameData.resourcePrefabUIKey].AsValue.ToString();
			string prefabGacha = node[ParserGameData.resourcePrefabGachaKey].AsValue.ToString();
			string iconResource = node[ParserGameData.resourceIconResourceKey].AsValue.ToString();
			float localScale = node[ParserGameData.resourceLocalScaleKey].AsValue.ToFloat();
			bool useLabelWhenCatch = node[ParserGameData.resourceUseLabelKey].AsValue.ToBool();
			return new GameResourcesData(text, localizationStringSingular, localizationStringPlural, prefab, prefabUI, prefabGacha, iconResource, localScale, useLabelWhenCatch);
		}
		Debug.Log(text);
		return null;
	}

	// Token: 0x0600577D RID: 22397 RVA: 0x0018C7E0 File Offset: 0x0018A9E0
	private static CollectableItemsLevelData GetCollectableItemsPerLevelData(AttrDic node)
	{
		int lvlId = node[ParserGameData.collectableItemLevelIdLevelKey].AsValue.ToInt();
		int collectableItemId = node[ParserGameData.collectableItemLevelIdKey].AsValue.ToInt();
		int spawnPoint = node[ParserGameData.collectableItemLevelSpawnPointKey].AsValue.ToInt();
		return new CollectableItemsLevelData(lvlId, collectableItemId, spawnPoint);
	}

	// Token: 0x0600577E RID: 22398 RVA: 0x0018C838 File Offset: 0x0018AA38
	private static SpawnResourceData GetSpawnedElements(AttrDic node)
	{
		int levelID = node[ParserGameData.episodeSpawnedElementsLevelIDKey].AsValue.ToInt();
		int resourceId = node[ParserGameData.episodeSpawnedElementsResourceIDKey].AsValue.ToInt();
		ResourceData resourceToSpawn = new ResourceData(node[ParserGameData.episodeSpawnedElementsResourceKey].AsDic);
		return new SpawnResourceData(levelID, resourceId, resourceToSpawn);
	}

	// Token: 0x0600577F RID: 22399 RVA: 0x0018C890 File Offset: 0x0018AA90
	private static CollectableItemData GetCollectableItemsData(AttrDic node)
	{
		int id = node[ParserGameData.collectableIdKey].AsValue.ToInt();
		int type = node[ParserGameData.collectableTypeKey].AsValue.ToInt();
		string prefab = node[ParserGameData.collectablePrefabKey].AsValue.ToString();
		string spriteEnabled = node[ParserGameData.collectableSpriteEnabledKey].AsValue.ToString();
		string spriteDisabled = node[ParserGameData.collectableSpriteDisabledKey].AsValue.ToString();
		int world = node[ParserGameData.collectableWorldKey].AsValue.ToInt();
		return new CollectableItemData(id, type, prefab, spriteEnabled, spriteDisabled, world);
	}

	// Token: 0x06005780 RID: 22400 RVA: 0x0018C930 File Offset: 0x0018AB30
	private static DragonData GetDragonData(AttrDic node)
	{
		int id = node[ParserGameData.dragonIdKey].AsValue.ToInt();
		string name = node[ParserGameData.dragonNameKey].AsValue.ToString();
		string campaignId = node[ParserGameData.dragonCampaignKey].AsValue.ToString();
		bool available = node[ParserGameData.dragonAvailableKey].AsValue.ToBool();
		int shopOrder = node[ParserGameData.dragonShopOrderKey].AsValue.ToInt();
		string bundle = node[ParserGameData.dragonBundleKey].AsValue.ToString();
		string prefabName = node[ParserGameData.dragonPrefabNameKey].AsValue.ToString();
		string prefabMultiplayerName = node[ParserGameData.dragonPreafbaNameMultiplayerKey].AsValue.ToString();
		string prefabGUIName = node[ParserGameData.dragonPrefabNameGUIKey].AsValue.ToString();
		string imageName = node[ParserGameData.dragonImageKey].AsValue.ToString();
		float specialAttackDuration = node[ParserGameData.dragonAttackDurationKey].AsValue.ToFloat();
		float specialAttackCooldown = node[ParserGameData.dragonAttackCooldownKey].AsValue.ToFloat();
		string text = node[ParserGameData.dragonElementsKey].AsValue.ToString();
		int maxLevel = node[ParserGameData.dragonMaxLevelKey].AsValue.ToInt();
		int startLevel = node[ParserGameData.dragonStartLevelKey].AsValue.ToInt();
		int skill = node[ParserGameData.dragonSkillKey].AsValue.ToInt();
		string skillMultiplayer = node[ParserGameData.dragonSkillKeyMultiplayer].AsValue.ToString();
		int skinSelected = node[ParserGameData.dragonSkinKey].AsValue.ToInt();
		bool comingSoon = node[ParserGameData.dragonCoomingSoonKey].AsValue.ToBool();
		string specialAttackName = node[ParserGameData.dragonAttackName].AsValue.ToString();
		string specialAttackIcon = node[ParserGameData.dragonAttackIcon].AsValue.ToString();
		string specialAttackDescription = node[ParserGameData.dragonAttackDescription].AsValue.ToString();
		float scale2D = node[ParserGameData.dragonScale2D].AsValue.ToFloat();
		int specialSkillId = node[ParserGameData.dragonSpecialSkillKey].AsValue.ToInt();
		int tier = node[ParserGameData.dragonTierKey].AsValue.ToInt();
		bool isPremium = node[ParserGameData.dragonIsPremiumKey].AsValue.ToBool();
		CostDragon costD = null;
		StatDragon statGold = null;
		StatDragon statAttackNumber = null;
		StatDragon statBoosterDuration = null;
		StatDragon statSpeed = null;
		string[] array = text.Split(new char[]
		{
			','
		});
		List<int> list = new List<int>();
		for (int i = 0; i < array.Length; i++)
		{
			list.Add(array[i].ToInt(0));
		}
		if (node[ParserGameData.dragonCostKey].AsDic.Count > 0)
		{
			KeyValuePair<string, Attr> keyValuePair = node[ParserGameData.dragonCostKey].AsDic.ElementAt(0);
			string key = keyValuePair.Key;
			costD = new CostDragon((!"g".Equals(key)) ? CostDragon.UseToBuy.GEMS : CostDragon.UseToBuy.COINS, keyValuePair.Value.AsValue.ToInt());
		}
		if (node[ParserGameData.dragonStatGoldKey].AsDic.Count > 0)
		{
			KeyValuePair<string, Attr> keyValuePair2 = node[ParserGameData.dragonStatGoldKey].AsDic.ElementAt(0);
			KeyValuePair<string, Attr> keyValuePair3 = node[ParserGameData.dragonStatGoldKey].AsDic.ElementAt(1);
			KeyValuePair<string, Attr> keyValuePair4 = node[ParserGameData.dragonStatGoldKey].AsDic.ElementAt(2);
			statGold = new StatDragon(DragonBonusEffects.GOLD, keyValuePair2.Value.AsValue.ToFloat(), keyValuePair3.Value.AsValue.ToFloat(), keyValuePair4.Value.AsValue.ToFloat());
		}
		if (node[ParserGameData.dragonStatAttackNumberKey].AsDic.Count > 0)
		{
			KeyValuePair<string, Attr> keyValuePair5 = node[ParserGameData.dragonStatAttackNumberKey].AsDic.ElementAt(0);
			KeyValuePair<string, Attr> keyValuePair6 = node[ParserGameData.dragonStatAttackNumberKey].AsDic.ElementAt(1);
			KeyValuePair<string, Attr> keyValuePair7 = node[ParserGameData.dragonStatAttackNumberKey].AsDic.ElementAt(2);
			statAttackNumber = new StatDragon(DragonBonusEffects.ATTACK_NUMBER, keyValuePair5.Value.AsValue.ToFloat(), keyValuePair6.Value.AsValue.ToFloat(), keyValuePair7.Value.AsValue.ToFloat());
		}
		if (node[ParserGameData.dragonStatBoosterDurationKey].AsDic.Count > 0)
		{
			KeyValuePair<string, Attr> keyValuePair8 = node[ParserGameData.dragonStatBoosterDurationKey].AsDic.ElementAt(0);
			KeyValuePair<string, Attr> keyValuePair9 = node[ParserGameData.dragonStatBoosterDurationKey].AsDic.ElementAt(1);
			KeyValuePair<string, Attr> keyValuePair10 = node[ParserGameData.dragonStatBoosterDurationKey].AsDic.ElementAt(2);
			KeyValuePair<string, Attr> keyValuePair11 = node[ParserGameData.dragonStatBoosterDurationKey].AsDic.ElementAt(3);
			statBoosterDuration = new StatDragon(DragonBonusEffects.BOOSTER_DURATION, keyValuePair8.Value.AsValue.ToFloat(), keyValuePair9.Value.AsValue.ToFloat(), keyValuePair10.Value.AsValue.ToFloat(), keyValuePair11.Value.AsValue.ToFloat());
		}
		if (node[ParserGameData.dragonStatSpeedKey].AsDic.Count > 0)
		{
			KeyValuePair<string, Attr> keyValuePair12 = node[ParserGameData.dragonStatSpeedKey].AsDic.ElementAt(0);
			KeyValuePair<string, Attr> keyValuePair13 = node[ParserGameData.dragonStatSpeedKey].AsDic.ElementAt(1);
			KeyValuePair<string, Attr> keyValuePair14 = node[ParserGameData.dragonStatSpeedKey].AsDic.ElementAt(2);
			KeyValuePair<string, Attr> keyValuePair15 = node[ParserGameData.dragonStatSpeedKey].AsDic.ElementAt(3);
			statSpeed = new StatDragon(DragonBonusEffects.SPEED, keyValuePair12.Value.AsValue.ToFloat(), keyValuePair13.Value.AsValue.ToFloat(), keyValuePair14.Value.AsValue.ToFloat(), keyValuePair15.Value.AsValue.ToFloat());
		}
		PassiveStats byUpgradeStats;
		PassiveStats baseStats;
		PassiveStats byLevelStats = baseStats = (byUpgradeStats = null);
		if (node.ContainsKey(ParserGameData.dragonBaseStatsKey))
		{
			float health = node[ParserGameData.dragonBaseStatsKey].AsDic[ParserGameData.dragonLifeKey].AsValue.ToFloat();
			float attackDMG = node[ParserGameData.dragonBaseStatsKey].AsDic[ParserGameData.dragonAttackDMGKey].AsValue.ToFloat();
			baseStats = new PassiveStats(health, attackDMG);
		}
		if (node.ContainsKey(ParserGameData.dragonStatByLevelKey))
		{
			float health = node[ParserGameData.dragonStatByLevelKey].AsDic[ParserGameData.dragonLifeKey].AsValue.ToFloat();
			float attackDMG = node[ParserGameData.dragonStatByLevelKey].AsDic[ParserGameData.dragonAttackDMGKey].AsValue.ToFloat();
			byLevelStats = new PassiveStats(health, attackDMG);
		}
		if (node.ContainsKey(ParserGameData.dragonStatByUpgradeKey))
		{
			float health = node[ParserGameData.dragonStatByUpgradeKey].AsDic[ParserGameData.dragonLifeKey].AsValue.ToFloat();
			float attackDMG = node[ParserGameData.dragonStatByUpgradeKey].AsDic[ParserGameData.dragonAttackDMGKey].AsValue.ToFloat();
			byUpgradeStats = new PassiveStats(health, attackDMG);
		}
		return new DragonData(id, name, campaignId, available, shopOrder, bundle, prefabName, prefabMultiplayerName, prefabGUIName, imageName, specialAttackDuration, specialAttackCooldown, list, costD, maxLevel, startLevel, skill, skillMultiplayer, skinSelected, statGold, statAttackNumber, statBoosterDuration, statSpeed, comingSoon, specialAttackName, specialAttackIcon, specialAttackDescription, scale2D, specialSkillId, baseStats, byLevelStats, byUpgradeStats, tier, isPremium);
	}

	// Token: 0x06005781 RID: 22401 RVA: 0x0018D0A4 File Offset: 0x0018B2A4
	private static OverrideDragonsLevelsData GetDragonOverride(AttrDic node)
	{
		int levelId = node[ParserGameData.levelToOverrideDragonKey].AsValue.ToInt();
		int dragonIdOverride = node[ParserGameData.dragonIdOverrideKey].AsValue.ToInt();
		return new OverrideDragonsLevelsData(levelId, dragonIdOverride);
	}

	// Token: 0x06005782 RID: 22402 RVA: 0x0018D0E4 File Offset: 0x0018B2E4
	private static SkinsDragon GetDragonSkinsData(AttrDic node)
	{
		int idDragon = node[ParserGameData.dragonSkinDragonIdKey].AsValue.ToInt();
		int num = node[ParserGameData.dragonSkinSkinIdKey].AsValue.ToInt();
		string prefab = node[ParserGameData.dragonSkinPrefabKey].AsValue.ToString();
		string texture = node[ParserGameData.dragonSkinTextureKey].AsValue.ToString();
		string shader = node[ParserGameData.dragonSkinShaderKey].AsValue.ToString();
		string secondaryTexture = node[ParserGameData.dragonSkinSecondaryTextureKey].AsValue.ToString();
		string thumb = node[ParserGameData.dragonSkinThumbKey].AsValue.ToString();
		string name = node[ParserGameData.dragonSkinNameKey].AsValue.ToString();
		int skinUnique = node[ParserGameData.dragonSkinIdUniqueKey].AsValue.ToInt();
		int tier = node[ParserGameData.dragonSkinTierKey].AsValue.ToInt();
		float overBright = node[ParserGameData.overBrightKey].AsValue.ToFloat();
		float reflectionAmount = node[ParserGameData.reflectionAmountKey].AsValue.ToFloat();
		string secondaryShader = node[ParserGameData.secondaryShaderKey].AsValue.ToString();
		bool inStore = node[ParserGameData.inStoreKey].AsValue.ToBool();
		CostDragon costD = null;
		if (node[ParserGameData.dragonSkinCostKey].AsDic.Count > 0)
		{
			List<string> list = node[ParserGameData.dragonSkinCostKey].AsDic.Keys.ToList<string>();
			string value = list[0];
			costD = new CostDragon((!"g".Equals(value)) ? CostDragon.UseToBuy.GEMS : CostDragon.UseToBuy.COINS, node[ParserGameData.dragonSkinCostKey].AsDic.Get(list[0]).AsValue.ToInt());
		}
		string type = "NONE";
		float bonus = 0f;
		if (num != 0 && node[ParserGameData.dragonSkinEffectKey].AsDic.Count > 0)
		{
			List<string> list2 = node[ParserGameData.dragonSkinEffectKey].AsDic.Keys.ToList<string>();
			if (list2.Count == 2)
			{
				type = node[ParserGameData.dragonSkinEffectKey].AsDic.Get(list2[0]).AsValue.ToString();
				bonus = node[ParserGameData.dragonSkinEffectKey].AsDic.Get(list2[1]).AsValue.ToFloat();
			}
		}
		return new SkinsDragon(idDragon, num, costD, type, bonus, prefab, texture, shader, secondaryTexture, thumb, name, skinUnique, tier, overBright, reflectionAmount, secondaryShader, inStore);
	}

	// Token: 0x06005783 RID: 22403 RVA: 0x0018D388 File Offset: 0x0018B588
	private static DragonUpgradeCostData GetDragonUpgradeCostData(AttrDic node)
	{
		int level = node[ParserGameData.dragonUpgradeLevelKey].AsValue.ToInt();
		UpgradeCostDragon upgradeD = null;
		if (node[ParserGameData.dragonCostKey].AsDic.Count > 0)
		{
			List<string> list = node[ParserGameData.dragonUpgradeCostKey].AsDic.Keys.ToList<string>();
			string value = list[0];
			upgradeD = new UpgradeCostDragon((!"g".Equals(value)) ? UpgradeCostDragon.UseToUpgrade.GEMS : UpgradeCostDragon.UseToUpgrade.COINS, node[ParserGameData.dragonUpgradeCostKey].AsDic.Get(list[0]).AsValue.ToInt());
		}
		return new DragonUpgradeCostData(level, upgradeD);
	}

	// Token: 0x06005784 RID: 22404 RVA: 0x0018D438 File Offset: 0x0018B638
	private static DragonCapData GetCapDragons(AttrDic node)
	{
		int tier = node[ParserGameData.dragonCapTierKey].AsValue.ToInt();
		int maxLevel = node[ParserGameData.MaxLevelKey].AsValue.ToInt();
		int upgradeTime = node[ParserGameData.TierUpgradeKey].AsValue.ToInt();
		int upgradeCost = node[ParserGameData.UpgradeCostKey].AsValue.ToInt();
		return new DragonCapData(tier, maxLevel, upgradeTime, upgradeCost);
	}

	// Token: 0x06005785 RID: 22405 RVA: 0x0018D4A8 File Offset: 0x0018B6A8
	private static ElementData GetElementData(AttrDic node)
	{
		int id = node[ParserGameData.elementIdKey].AsValue.ToInt();
		string name = node[ParserGameData.elementTypeKey].AsValue.ToString();
		string namePrefabGUI = node[ParserGameData.elementPrefabGUIKey].AsValue.ToString();
		string namePrefabGame = node[ParserGameData.elementPrefabKey].AsValue.ToString();
		return new ElementData(id, name, namePrefabGUI, namePrefabGame);
	}

	// Token: 0x06005786 RID: 22406 RVA: 0x0018D518 File Offset: 0x0018B718
	private static ItemData GetItemData(AttrDic node)
	{
		int id = node[ParserGameData.itemIdKey].AsValue.ToInt();
		int order = node[ParserGameData.itemOrderKey].AsValue.ToInt();
		string name = node[ParserGameData.itemNameKey].AsValue.ToString();
		string prefabName = node[ParserGameData.itemPrefabKey].AsValue.ToString();
		string prefabGUIName = node[ParserGameData.itemPrefabGUIKey].AsValue.ToString();
		string spriteName = node[ParserGameData.itemSpriteNameKey].AsValue.ToString();
		int coins = node[ParserGameData.itemCoinKey].AsValue.ToInt();
		int gems = node[ParserGameData.itemGemKey].AsValue.ToInt();
		bool inShop = node[ParserGameData.itemShopKey].AsValue.ToBool();
		bool canStore = node[ParserGameData.itemCanStoreKey].AsValue.ToBool();
		string type = node[ParserGameData.itemTypeKey].AsValue.ToString();
		string category = node[ParserGameData.itemCategoryKey].AsValue.ToString();
		int priority = node[ParserGameData.itemPriorityKey].AsValue.ToInt();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary[ParserGameData.itemDurationKey] = node[ParserGameData.itemExtraDurationKey].AsValue.ToString();
		dictionary[ParserGameData.itemSpeedMultiKey] = node[ParserGameData.itemExtraSpeedMultiKey].AsValue.ToString();
		dictionary[ParserGameData.itemJumpMultiKey] = node[ParserGameData.itemExtraJumpMultiKey].AsValue.ToString();
		bool onStorage = node[ParserGameData.itemShowOnStorageKey].AsValue.ToBool();
		return new ItemData(id, order, name, onStorage, prefabName, prefabGUIName, coins, gems, inShop, canStore, type, category, priority, dictionary, spriteName);
	}

	// Token: 0x06005787 RID: 22407 RVA: 0x0018D6EC File Offset: 0x0018B8EC
	private static IAPData GetIAPData(AttrDic node)
	{
		int id = node[ParserGameData.iapIdKey].AsValue.ToInt();
		string name = node[ParserGameData.iapNameKey].AsValue.ToString();
		string iap_id = node[ParserGameData.iapIdIAPKey].AsValue.ToString();
		int gems = node[ParserGameData.iapGemKey].AsValue.ToInt();
		int coins = node[ParserGameData.iapGoldKey].AsValue.ToInt();
		string image_name = node[ParserGameData.iapImageKey].AsValue.ToString();
		string extra_info = node[ParserGameData.iapExtraInfoKey].AsValue.ToString();
		bool flag = node[ParserGameData.iapPayedPurchase].AsValue.ToBool();
		bool show = node[ParserGameData.iapShow].AsValue.ToBool();
		bool inGame = node[ParserGameData.iapInGame].AsValue.ToBool();
		bool flag2 = node[ParserGameData.iapVideoAd].AsValue.ToBool();
		string shopOfferType = node[ParserGameData.iapShopOfferType].AsValue.ToString();
		int baseIAPId = node[ParserGameData.iapBaseId].AsValue.ToInt();
		ResourceData rd = null;
		if (!flag && !flag2)
		{
			rd = new ResourceData(node[ParserGameData.iapCostResource].AsDic);
		}
		return new IAPData(id, name, iap_id, gems, coins, image_name, extra_info, flag, rd, show, inGame, flag2, shopOfferType, baseIAPId);
	}

	// Token: 0x06005788 RID: 22408 RVA: 0x0018D868 File Offset: 0x0018BA68
	private static RenderData GetRenderData(AttrDic node)
	{
		return new RenderData(node[ParserGameData.renderDeviceKey].AsValue.ToString(), node[ParserGameData.renderFrameRateKey].AsValue.ToInt(), node[ParserGameData.renderFixedTimestepKey].AsValue.ToFloat(), node[ParserGameData.renderFixedTimestepConstKey].AsValue.ToFloat(), node[ParserGameData.renderHD].AsValue.ToBool(), node[ParserGameData.renderProcessorKey].AsValue.ToInt(), node[ParserGameData.dpiKey].AsValue.ToInt(), node[ParserGameData.percResolutionKey].AsValue.ToFloat(), node[ParserGameData.renderDeviceEnemyCullingKey].AsValue.ToFloat(), node[ParserGameData.renderDevicePlatformCullingKey].AsValue.ToFloat(), node[ParserGameData.renderDeviceShadowCullingKey].AsValue.ToFloat(), node[ParserGameData.renderDeviceParticleCullingKey].AsValue.ToFloat(), node[ParserGameData.renderDeviceScreenShotQualityKey].AsValue.ToFloat(), node[ParserGameData.renderGraphicMemory].AsValue.ToInt(), node[ParserGameData.renderTextureQuality].AsValue.ToInt());
	}

	// Token: 0x06005789 RID: 22409 RVA: 0x0018D9B8 File Offset: 0x0018BBB8
	private static GachaRewardListData GetGachasListData(AttrDic node)
	{
		int id = node[ParserGameData.gachaListIDKey].AsValue.ToInt();
		string icon = node[ParserGameData.gachaListIconKey].AsValue.ToString();
		string amount = node[ParserGameData.gachaListAmountKey].AsValue.ToString();
		string resource = node[ParserGameData.gachaListResourceKey].AsValue.ToString();
		return new GachaRewardListData(id, icon, amount, resource);
	}

	// Token: 0x0600578A RID: 22410 RVA: 0x0018DA28 File Offset: 0x0018BC28
	private static GachaRewardData GetGachasData(AttrDic node)
	{
		int id = node[ParserGameData.gachaIDKey].AsValue.ToInt();
		float chance = node[ParserGameData.gachaChanceKey].AsValue.ToFloat();
		ResourceData reward = new ResourceData(node[ParserGameData.gachaRewardKey].AsDic);
		bool premium = node[ParserGameData.gachaPremiumKey].AsValue.ToBool();
		float cost = node[ParserGameData.gachaCostKey].AsValue.ToFloat();
		return new GachaRewardData(id, chance, reward, premium, cost);
	}

	// Token: 0x0600578B RID: 22411 RVA: 0x0018DAB0 File Offset: 0x0018BCB0
	private static GachaRewardDataFirstTry GetGachasFirstTryData(AttrDic node)
	{
		int id = node[ParserGameData.gachaListNodeIDKey].AsValue.ToInt();
		ResourceData rewardFree = new ResourceData(node[ParserGameData.gachaListRewardFreeKey].AsDic);
		return new GachaRewardDataFirstTry(id, rewardFree);
	}

	// Token: 0x0600578C RID: 22412 RVA: 0x0018DAF0 File Offset: 0x0018BCF0
	private static InGameTipsData GetInGameTipsData(AttrDic node)
	{
		int id = node[ParserGameData.ingameIDKey].AsValue.ToInt();
		string tip = node[ParserGameData.ingameTipKey].AsValue.ToString();
		return new InGameTipsData(id, tip);
	}

	// Token: 0x0600578D RID: 22413 RVA: 0x0018DB30 File Offset: 0x0018BD30
	private static GameModeData GetGameModesData(AttrDic node)
	{
		int id = node[ParserGameData.gmIDKey].AsValue.ToInt();
		string type = node[ParserGameData.gmTypeKey].AsValue.ToString();
		bool showInLobby = node[ParserGameData.gmShowInLobby].AsValue.ToBool();
		bool comingSoon = node[ParserGameData.gmComingSoon].AsValue.ToBool();
		int orderInLobby = node[ParserGameData.gmOrder].AsValue.ToInt();
		string card = node[ParserGameData.gmCard].AsValue.ToString();
		bool hasGameState = node[ParserGameData.gmGameState].AsValue.ToBool();
		return new GameModeData(id, type, showInLobby, comingSoon, orderInLobby, card, hasGameState);
	}

	// Token: 0x0600578E RID: 22414 RVA: 0x0018DBEC File Offset: 0x0018BDEC
	public static Dictionary<int, RewardRoomData> ParseRewardRoomData(AttrList list)
	{
		Dictionary<int, RewardRoomData> dictionary = new Dictionary<int, RewardRoomData>();
		for (int i = 0; i < list.Count; i++)
		{
			AttrDic asDic = list[i].AsDic;
			int idRoom = asDic[ParserGameData.rewardRoomIdKey].AsValue.ToInt();
			int num = asDic[ParserGameData.rewardRoomLevelIdKey].AsValue.ToInt();
			int chestAvailable = asDic[ParserGameData.rewardRoomChestAvailableKey].AsValue.ToInt();
			List<ResourceData> rewards = ParserGameData.GetRewards(asDic[ParserGameData.rewardsRoomRewardKey].AsList);
			RewardRoomData value = new RewardRoomData(idRoom, num, chestAvailable, rewards);
			dictionary[num] = value;
		}
		return dictionary;
	}

	// Token: 0x0600578F RID: 22415 RVA: 0x0018DC98 File Offset: 0x0018BE98
	private static List<ResourceData> GetRewards(AttrList nodes)
	{
		List<ResourceData> list = new List<ResourceData>();
		for (int i = 0; i < nodes.Count; i++)
		{
			list.Add(new ResourceData(nodes[i].AsDic));
		}
		return list;
	}

	// Token: 0x06005790 RID: 22416 RVA: 0x0018DCDC File Offset: 0x0018BEDC
	private static GlobalData GetGlobalData(AttrDic node)
	{
		return new GlobalData(node[ParserGameData.globalNameKey].AsValue.ToString(), node[ParserGameData.globalValueKey].ToString());
	}

	// Token: 0x06005791 RID: 22417 RVA: 0x0018DD14 File Offset: 0x0018BF14
	private static DialogsLevelBossesData GetDialogLevelBossData(AttrDic node)
	{
		DialogsLevelBossesData dialogsLevelBossesData = new DialogsLevelBossesData(node[ParserGameData.idKey].AsValue.ToInt(), node[ParserGameData.prefabBossKey].AsValue.ToString(), node[ParserGameData.scaleBossGUI].AsValue.ToFloat());
		AttrList asList = node[ParserGameData.dialogsKey].AsList;
		for (int i = 0; i < asList.Count; i++)
		{
			AttrDic asDic = asList[i].AsDic;
			dialogsLevelBossesData.AddDialog(asDic.Keys.ToList<string>()[0], asDic[asDic.Keys.ToList<string>()[0]].AsValue.ToString());
		}
		return dialogsLevelBossesData;
	}

	// Token: 0x06005792 RID: 22418 RVA: 0x0018DDD4 File Offset: 0x0018BFD4
	private static GoalsData GetGoalsData(AttrDic node)
	{
		int id = node[ParserGameData.goalIdKey].AsValue.ToInt();
		string text = node[ParserGameData.goalTextKey].AsValue.ToString();
		string spriteName = node[ParserGameData.goalSpriteKey].AsValue.ToString();
		return new GoalsData(id, text, spriteName);
	}

	// Token: 0x06005793 RID: 22419 RVA: 0x0018DE2C File Offset: 0x0018C02C
	private static AssetBundleData GetBundleData(AttrDic json)
	{
		string name = json[ParserGameData.assetBundleNameKey].AsValue.ToString();
		string prefix = json[ParserGameData.assetBundlePrefixKey].AsValue.ToString();
		string parent = json[ParserGameData.assetBundleParentKey].AsValue.ToString();
		int version = json[ParserGameData.assetBundleVersionKey].AsValue.ToInt();
		int packageVersion = json[ParserGameData.assetBundlePackageVersionKey].AsValue.ToInt();
		long size = json[ParserGameData.assetBundleSizeKey].AsValue.ToLong();
		return new AssetBundleData(name, prefix, parent, version, packageVersion, size);
	}

	// Token: 0x06005794 RID: 22420 RVA: 0x0018DECC File Offset: 0x0018C0CC
	private static AssetBundleConfigData GetAssetBundleConfigData(AttrDic json)
	{
		string staticsIntUrl = json[ParserGameData.assetBundleConfigStaticsIntKey].AsValue.ToString();
		string staticsProdIosUrl = json[ParserGameData.assetBundleConfigStaticsProdIosKey].AsValue.ToString();
		string staticsProdAndroidUrl = json[ParserGameData.assetBundleConfigStaticsProdAndroidKey].AsValue.ToString();
		int expirationDelay = json[ParserGameData.assetBundleConfigExpirationDelayKey].AsValue.ToInt();
		return new AssetBundleConfigData(staticsIntUrl, staticsProdIosUrl, staticsProdAndroidUrl, expirationDelay);
	}

	// Token: 0x06005795 RID: 22421 RVA: 0x0018DF3C File Offset: 0x0018C13C
	private static NotificationData GetNotificationData(AttrDic json)
	{
		string id = json[ParserGameData.notificationsIdKey].AsValue.ToString();
		string textId = json[ParserGameData.notificationsTextIdKey].AsValue.ToString();
		double extraTime = json[ParserGameData.notificationsTimeKey].AsValue.ToDouble();
		bool enabled = json[ParserGameData.notificationsEnabledKey].AsValue.ToBool();
		string titleTextId = json[ParserGameData.notificationTidTitleKey].AsValue.ToString();
		return new NotificationData(id, textId, titleTextId, extraTime, enabled);
	}

	// Token: 0x06005796 RID: 22422 RVA: 0x0018DFC4 File Offset: 0x0018C1C4
	private static MultiplayerRewardData GetMPRewardData(AttrDic json)
	{
		int position = json[ParserGameData.mpRewardRankingKey].AsValue.ToInt();
		ResourceData reward = new ResourceData(json[ParserGameData.mpRewardRewardKey].AsDic);
		int points = json[ParserGameData.mpRewardPointsKey].AsValue.ToInt();
		float gemsRatio = json[ParserGameData.mpRewardGemsKey].AsValue.ToFloat();
		return new MultiplayerRewardData(position, reward, points, gemsRatio);
	}

	// Token: 0x06005797 RID: 22423 RVA: 0x0018E034 File Offset: 0x0018C234
	private static TutorialStepData GetStepData(AttrDic node)
	{
		int tutorialId = node[ParserGameData.tutorialIdKey].AsValue.ToInt();
		int idStep = node[ParserGameData.tutorialStepIdKey].AsValue.ToInt();
		int nextStepId = node[ParserGameData.tutorialNextStepIdKey].AsValue.ToInt();
		string funnelId = node[ParserGameData.tutorialfunnelIdKey].AsValue.ToString();
		string text = node[ParserGameData.tutorialtextKey].AsValue.ToString();
		int num = node[ParserGameData.tutorialRotationKey].AsValue.ToInt();
		float waitingTimeBeforeAppear = node[ParserGameData.tutorialWaitingTimeBeforeAppar].AsValue.ToFloat();
		string nameElementToPoint = node[ParserGameData.nametutorialToPointKey].AsValue.ToString();
		string nameClass = node[ParserGameData.nametutorialClassKey].AsValue.ToString();
		string parameters = node[ParserGameData.parametersTutorialKey].AsValue.ToString();
		bool blocking = node[ParserGameData.blockingTutorialKey].AsValue.ToBool();
		int rootTutorial = node[ParserGameData.rootTutorialKey].AsValue.ToInt();
		bool enabled = node[ParserGameData.tutorialEnabledKey].AsValue.ToBool();
		bool appearMentor = node[ParserGameData.tutorialShowMentorKey].AsValue.ToBool();
		Vector3 position = Vector3.one * -1f;
		PrototypeHelper.ConvertStringToVector3(node[ParserGameData.positionTutorialArrowKey].AsValue.ToString(), out position);
		string positionMentor = node[ParserGameData.typePositionTutorialMentorKey].AsValue.ToString();
		Vector3 offsetPositionMentor = Vector3.one * -1f;
		PrototypeHelper.ConvertStringToVector3(node[ParserGameData.offsetPositionTutorialMentorKey].AsValue.ToString(), out offsetPositionMentor);
		string typeTutorial = node[ParserGameData.typeTutorialKey].AsValue.ToString();
		return new TutorialStepData(tutorialId, nameClass, idStep, nextStepId, text, blocking, positionMentor, nameElementToPoint, position, (float)num, offsetPositionMentor, parameters, funnelId, rootTutorial, typeTutorial, enabled, waitingTimeBeforeAppear, appearMentor);
	}

	// Token: 0x06005798 RID: 22424 RVA: 0x0018E230 File Offset: 0x0018C430
	private static TutorialConfigData GetTutorialConfigData(AttrDic node)
	{
		int idConfig = node[ParserGameData.tutorialIdConfigKey].AsValue.ToInt();
		int idRoot = node[ParserGameData.tutorialIdRootConfigKey].AsValue.ToInt();
		string typeTutorial = node[ParserGameData.typeTutorialConfigKey].AsValue.ToString();
		return new TutorialConfigData(idConfig, idRoot, typeTutorial);
	}

	// Token: 0x06005799 RID: 22425 RVA: 0x0018E288 File Offset: 0x0018C488
	public static MultiplayerBoosterChances ParseMultiplayerBoosterChances(AttrList node)
	{
		MultiplayerBoosterChances multiplayerBoosterChances = new MultiplayerBoosterChances();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				multiplayerBoosterChances.SetRawData(i, asList[i].AsDic);
			}
		}
		return multiplayerBoosterChances;
	}

	// Token: 0x0600579A RID: 22426 RVA: 0x0018E2EC File Offset: 0x0018C4EC
	public static Dictionary<string, List<BotData>> ParseBotData(AttrDic node)
	{
		Dictionary<string, List<BotData>> dictionary = new Dictionary<string, List<BotData>>();
		foreach (KeyValuePair<string, Attr> keyValuePair in node)
		{
			string key = keyValuePair.Key;
			IEnumerator<KeyValuePair<string, Attr>> enumerator;
			KeyValuePair<string, Attr> keyValuePair2 = enumerator.Current;
			AttrList asList = keyValuePair2.Value.AsList;
			List<BotData> list = new List<BotData>();
			for (int i = 0; i < asList.Count; i++)
			{
				AttrDic asDic = asList[i].AsDic;
				int chance = asDic[ParserGameData.botDataChance].AsValue.ToInt();
				int minBoosterTime = asDic[ParserGameData.botDataBoosterMin].AsValue.ToInt();
				int maxBoosterTime = asDic[ParserGameData.botDataBoosterMax].AsValue.ToInt();
				int pathNormalChance = asDic[ParserGameData.botDataPathNormal].AsValue.ToInt();
				int pathBoosterChance = asDic[ParserGameData.botDataPathBooster].AsValue.ToInt();
				int minLevel = asDic[ParserGameData.botDataMinLevel].AsValue.ToInt();
				int maxLevel = asDic[ParserGameData.botDataMaxLevel].AsValue.ToInt();
				BotData item = new BotData(chance, minBoosterTime, maxBoosterTime, pathNormalChance, pathBoosterChance, minLevel, maxLevel);
				list.Add(item);
			}
			dictionary[key] = list;
		}
		return dictionary;
	}

	// Token: 0x0600579B RID: 22427 RVA: 0x0018E43C File Offset: 0x0018C63C
	public static Dictionary<int, PriorityPopups> ParsePopupPriority(AttrList node)
	{
		Dictionary<int, PriorityPopups> dictionary = new Dictionary<int, PriorityPopups>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				AttrDic asDic = asList[i].AsDic;
				int key = asDic[ParserGameData.popupPriority].AsValue.ToInt();
				PriorityPopups value = (PriorityPopups)asDic[ParserGameData.popupPriorityType].AsValue.ToInt();
				dictionary[key] = value;
			}
		}
		return dictionary;
	}

	// Token: 0x0600579C RID: 22428 RVA: 0x0018E4D4 File Offset: 0x0018C6D4
	public static Dictionary<int, SpecialSkillData> ParseSpecialSkillData(AttrDic node)
	{
		Dictionary<int, SpecialSkillData> dictionary = new Dictionary<int, SpecialSkillData>();
		foreach (KeyValuePair<string, Attr> keyValuePair in node)
		{
			AttrList asList = keyValuePair.Value.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				AttrDic asDic = asList[i].AsDic;
				int num = asDic["skill_id"].AsValue.ToInt();
				string name = asDic["name"].AsValue.ToString();
				int maxEnergy = asDic["max_energy"].AsValue.ToInt();
				int refillRateSec = asDic["refill_rate_sec"].AsValue.ToInt();
				int energyCost = asDic["energy_cost"].AsValue.ToInt();
				float damage = asDic["damage"].AsValue.ToFloat();
				float stunTime = asDic["stun_time"].AsValue.ToFloat();
				string iconName = asDic["icon_name"].AsValue.ToString();
				SpecialSkillData value = new SpecialSkillData(num, name, maxEnergy, refillRateSec, energyCost, damage, stunTime, iconName);
				dictionary[num] = value;
			}
		}
		return dictionary;
	}

	// Token: 0x0600579D RID: 22429 RVA: 0x0018E61C File Offset: 0x0018C81C
	public static DragonBoostCost ParseStatUpgrades(AttrList node)
	{
		List<BoosterCostInfo> list = new List<BoosterCostInfo>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				int level = asList[i].AsDic[ParserGameData.statLevelKey].AsValue.ToInt();
				ResourceData cost = new ResourceData(asList[i].AsDic[ParserGameData.statCostKey].AsDic);
				float percent = asList[i].AsDic[ParserGameData.statPercentKey].AsValue.ToFloat() / 100f;
				BoosterCostInfo item = new BoosterCostInfo(level, percent, cost);
				list.Add(item);
			}
		}
		return new DragonBoostCost(list);
	}

	// Token: 0x0600579E RID: 22430 RVA: 0x0018E6F4 File Offset: 0x0018C8F4
	public static DragonLevelExperience ParseExperienceDragon(AttrList node)
	{
		List<int> list = new List<int>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				int item = asList[i].AsDic[ParserGameData.experienceKey].AsValue.ToInt();
				list.Add(item);
			}
		}
		return new DragonLevelExperience(list);
	}

	// Token: 0x0600579F RID: 22431 RVA: 0x0018E778 File Offset: 0x0018C978
	public static PotionData ParsePotionData(AttrList node)
	{
		List<PotionItem> list = new List<PotionItem>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				int id = asList[i].AsDic[ParserGameData.potionIdKey].AsValue.ToInt();
				int experience = asList[i].AsDic[ParserGameData.potionExperienceKey].AsValue.ToInt();
				bool inShop = asList[i].AsDic[ParserGameData.potionInShopKey].AsValue.ToBool();
				string name = asList[i].AsDic[ParserGameData.potionNameKey].AsValue.ToString();
				string image = asList[i].AsDic[ParserGameData.potionImageKey].AsValue.ToString();
				string prefab = asList[i].AsDic[ParserGameData.potionPrefabKey].AsValue.ToString();
				ResourceData cost = new ResourceData(asList[i].AsDic[ParserGameData.potionCostKey].AsDic);
				string prefabGUI = asList[i].AsDic[ParserGameData.potionPrefabGUIKey].AsValue.ToString();
				string resourceImage = asList[i].AsDic[ParserGameData.potionResourceImageGUIKey].AsValue.ToString();
				PotionItem item = new PotionItem(id, name, experience, image, prefab, cost, inShop, prefabGUI, resourceImage);
				list.Add(item);
			}
		}
		return new PotionData(list);
	}

	// Token: 0x060057A0 RID: 22432 RVA: 0x0018E924 File Offset: 0x0018CB24
	public static Dictionary<int, Dictionary<string, int>> ParseBalancing(AttrList node)
	{
		Dictionary<int, Dictionary<string, int>> dictionary = new Dictionary<int, Dictionary<string, int>>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
				AttrDic asDic = asList[i].AsDic;
				int key = asDic["level_id"].AsValue.ToInt();
				foreach (string text in asDic.Keys)
				{
					if (text != "level_id")
					{
						dictionary2[text] = asDic[text].AsValue.ToInt();
					}
				}
				dictionary[key] = dictionary2;
			}
		}
		return dictionary;
	}

	// Token: 0x060057A1 RID: 22433 RVA: 0x0018EA2C File Offset: 0x0018CC2C
	public static GamePlayExperienceData ParseGameplayExpData(AttrList node)
	{
		Dictionary<GAMEPLAY_ITEM, int> dictionary = new Dictionary<GAMEPLAY_ITEM, int>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				GAMEPLAY_ITEM key = (GAMEPLAY_ITEM)((int)Enum.Parse(typeof(GAMEPLAY_ITEM), asList[i].AsDic[ParserGameData.gpXpIdKey].AsValue.ToString()));
				int value = asList[i].AsDic[ParserGameData.gpXpExpKey].AsValue.ToInt();
				dictionary.Add(key, value);
			}
		}
		return new GamePlayExperienceData(dictionary);
	}

	// Token: 0x060057A2 RID: 22434 RVA: 0x0018EAE4 File Offset: 0x0018CCE4
	public static GameplayElementsValues ParseGameplayElementValues(AttrDic baseValues, AttrDic campaignBalancing)
	{
		Dictionary<string, GameplayElementsValues.EnemyValues> baseEnemyData = ParserGameData.ParseBaseEnemyValues(baseValues.Get(ParserGameData.GamePlayBaseValuesEnemiesTab).AsList);
		Dictionary<string, GameplayElementsValues.TrapValues> baseTrapData = ParserGameData.ParseBaseTrapValues(baseValues.Get(ParserGameData.GamePlayBaseValuesTrapsTab).AsList);
		Dictionary<int, GameplayElementsValues.GameplayBalancingValues> balancingValues = ParserGameData.GetBalancingValues(campaignBalancing.Get(ParserGameData.GamePlayEpisodeBalancingTab).AsList);
		return new GameplayElementsValues(baseEnemyData, baseTrapData, balancingValues);
	}

	// Token: 0x060057A3 RID: 22435 RVA: 0x0018EB3C File Offset: 0x0018CD3C
	private static Dictionary<string, GameplayElementsValues.EnemyValues> ParseBaseEnemyValues(AttrList enemyValues)
	{
		Dictionary<string, GameplayElementsValues.EnemyValues> dictionary = new Dictionary<string, GameplayElementsValues.EnemyValues>();
		for (int i = 0; i < enemyValues.Count; i++)
		{
			AttrDic asDic = enemyValues[i].AsDic;
			string key = asDic[ParserGameData.GamePlayBaseValuesEnemy].AsValue.ToString();
			int health = asDic[ParserGameData.GamePlayBaseValuesHealth].AsValue.ToInt();
			int damage = asDic[ParserGameData.GamePlayBaseValuesDamage].AsValue.ToInt();
			dictionary[key] = new GameplayElementsValues.EnemyValues(health, damage);
		}
		return dictionary;
	}

	// Token: 0x060057A4 RID: 22436 RVA: 0x0018EBC8 File Offset: 0x0018CDC8
	private static Dictionary<string, GameplayElementsValues.TrapValues> ParseBaseTrapValues(AttrList trapValues)
	{
		Dictionary<string, GameplayElementsValues.TrapValues> dictionary = new Dictionary<string, GameplayElementsValues.TrapValues>();
		for (int i = 0; i < trapValues.Count; i++)
		{
			AttrDic asDic = trapValues[i].AsDic;
			string key = asDic[ParserGameData.GamePlayBaseValuesTrap].AsValue.ToString();
			int damage = asDic[ParserGameData.GamePlayBaseValuesDamage].AsValue.ToInt();
			dictionary[key] = new GameplayElementsValues.TrapValues(damage);
		}
		return dictionary;
	}

	// Token: 0x060057A5 RID: 22437 RVA: 0x0018EC3C File Offset: 0x0018CE3C
	private static Dictionary<int, GameplayElementsValues.GameplayBalancingValues> GetBalancingValues(AttrList campaignBalancing)
	{
		Dictionary<int, GameplayElementsValues.GameplayBalancingValues> dictionary = new Dictionary<int, GameplayElementsValues.GameplayBalancingValues>();
		for (int i = 0; i < campaignBalancing.Count; i++)
		{
			AttrDic asDic = campaignBalancing[i].AsDic;
			int key = asDic[ParserGameData.CampaignBalancingLevelKey].AsValue.ToInt();
			float enemyHealth = asDic[ParserGameData.CampaignBalancingEnemyHelathKey].AsValue.ToFloat();
			float enemyDamage = asDic[ParserGameData.CampaignBalancingEnemyDamageKey].AsValue.ToFloat();
			float trapDamage = asDic[ParserGameData.CampaignBalancingTrapDamageKey].AsValue.ToFloat();
			string difficulty = string.Empty;
			if (asDic.ContainsKey(ParserGameData.CampaignDifficulty))
			{
				difficulty = asDic[ParserGameData.CampaignDifficulty].AsValue.ToString();
			}
			Dictionary<string, GameplayElementsValues.EnemyValues> specificEnemies = ParserGameData.ParseBaseEnemyValues(asDic[ParserGameData.CampaignBalancingEnemiesSpecificKey].AsList);
			Dictionary<string, GameplayElementsValues.TrapValues> specificTraps = ParserGameData.ParseBaseTrapValues(asDic[ParserGameData.CampaignBalancingTrapsSpecificKey].AsList);
			GameplayElementsValues.GameplayBalancingValues value = new GameplayElementsValues.GameplayBalancingValues(enemyHealth, enemyDamage, trapDamage, specificEnemies, specificTraps, difficulty);
			dictionary[key] = value;
		}
		return dictionary;
	}

	// Token: 0x060057A6 RID: 22438 RVA: 0x0018ED48 File Offset: 0x0018CF48
	public static Dictionary<string, List<NavigationUIData>> ParserNavigationGameData(AttrDic navigationsDic)
	{
		Dictionary<string, List<NavigationUIData>> dictionary = new Dictionary<string, List<NavigationUIData>>();
		foreach (KeyValuePair<string, Attr> keyValuePair in navigationsDic)
		{
			List<NavigationUIData> list = new List<NavigationUIData>();
			AttrList asList = keyValuePair.Value.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				AttrDic asDic = asList[i].AsDic;
				list.Add(new NavigationUIData(asDic[ParserGameData.nameButtonKey].AsValue.ToString(), asDic[ParserGameData.leftKey].AsValue.ToString(), asDic[ParserGameData.rightKey].AsValue.ToString(), asDic[ParserGameData.upKey].AsValue.ToString(), asDic[ParserGameData.downKey].AsValue.ToString(), asDic[ParserGameData.genericKey].AsValue.ToBool(), asDic[ParserGameData.nameButtonNoGenericKey].AsValue.ToString(), asDic[ParserGameData.typeButtonKey].AsValue.ToString(), asDic[ParserGameData.firsClickableKey].AsValue.ToBool(), asDic[ParserGameData.typeHightLightKey].AsValue.ToString(), asDic[ParserGameData.offsetXScrollKey].AsValue.ToFloat(), asDic[ParserGameData.scalefactorhighlightKey].AsValue.ToFloat(), asDic[ParserGameData.rotationArrowKey].AsValue.ToFloat()));
			}
			dictionary[keyValuePair.Key] = list;
		}
		return dictionary;
	}

	// Token: 0x060057A7 RID: 22439 RVA: 0x0018EF20 File Offset: 0x0018D120
	public static Dictionary<string, AchievementData> ParseAchievement(AttrList achivementDic)
	{
		Dictionary<string, AchievementData> dictionary = new Dictionary<string, AchievementData>();
		foreach (Attr attr in achivementDic)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				AchievementData achievement = ParserGameData.GetAchievement(asList[i].AsDic);
				dictionary[achievement.IdAchievement] = achievement;
			}
		}
		return dictionary;
	}

	// Token: 0x060057A8 RID: 22440 RVA: 0x0018EF90 File Offset: 0x0018D190
	private static AchievementData GetAchievement(AttrDic node)
	{
		string idAchievement = node[ParserGameData.AchivementIdKey].AsValue.ToString();
		string typeAchivement = node[ParserGameData.AchivementTypeKey].AsValue.ToString();
		string idAchievementIOS = node[ParserGameData.AchievementIOSKey].AsValue.ToString();
		string idAchievementAndroid = node[ParserGameData.AchievementAndroidKey].AsValue.ToString();
		return new AchievementData(idAchievement, typeAchivement, idAchievementIOS, idAchievementAndroid);
	}

	// Token: 0x060057A9 RID: 22441 RVA: 0x0018F000 File Offset: 0x0018D200
	public static CampaignDynamicBalancingData ParseCampaignDynamicBalancing(AttrList node)
	{
		CampaignDynamicBalancingData result = null;
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			result = ParserGameData.GetCampaignDynamicBalancing(asList[0].AsDic);
		}
		return result;
	}

	// Token: 0x060057AA RID: 22442 RVA: 0x0018F048 File Offset: 0x0018D248
	private static CampaignDynamicBalancingData GetCampaignDynamicBalancing(AttrDic node)
	{
		bool enabled = node[ParserGameData.CDBEnabledIdKey].AsValue.ToBool();
		ResourceData resource = new ResourceData(node[ParserGameData.CDBResourceKey].AsDic);
		float normalReplacementValue = node[ParserGameData.CDBNormalReplacementKey].AsValue.ToFloat();
		float inDangerReplacementValue = node[ParserGameData.CDBInDangerReplacementKey].AsValue.ToFloat();
		int minNodeToEnableFeature = node[ParserGameData.CDBMinNodeToEnableFeatureKey].AsValue.ToInt();
		return new CampaignDynamicBalancingData(enabled, resource, normalReplacementValue, inDangerReplacementValue, minNodeToEnableFeature);
	}

	// Token: 0x060057AB RID: 22443 RVA: 0x0018F0D0 File Offset: 0x0018D2D0
	public static VideoAdsData ParseVideoAds(AttrList node)
	{
		VideoAdsData result = null;
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			result = ParserGameData.GetVideoAdsData(asList[0].AsDic);
		}
		return result;
	}

	// Token: 0x060057AC RID: 22444 RVA: 0x0018F118 File Offset: 0x0018D318
	private static VideoAdsData GetVideoAdsData(AttrDic json)
	{
		bool enable = json[ParserGameData.videoAdsEnableKey].AsValue.ToBool();
		int minLevelIdLivesRequired = json[ParserGameData.levelRequirementKey].AsValue.ToInt();
		int minLevelIdResourceRequired = json[ParserGameData.videoLevelRequirementResourceKey].AsValue.ToInt();
		int minLiveRequired = json[ParserGameData.videoAdsMinLiveRequiredKey].AsValue.ToInt();
		int dailyMax = json[ParserGameData.videoAdsMaxDailyLiveKey].AsValue.ToInt();
		float cooldown = json[ParserGameData.videoAdsCooldownLiveKey].AsValue.ToFloat();
		float cooldownRewardResources = json[ParserGameData.videoAdsCooldownResourcesKey].AsValue.ToFloat();
		float variabilityGold = json[ParserGameData.videoAdsVariabilityGoldKey].AsValue.ToFloat();
		ResourceData reward = new ResourceData(json[ParserGameData.videoAdsRewardLiveKey].AsDic);
		bool showAtLobby = json[ParserGameData.videoAdsShowAtLobbyKey].AsValue.ToBool();
		bool showAtNodemap = json[ParserGameData.videoAdsShowAtNodemap].AsValue.ToBool();
		List<ResourceData> list = new List<ResourceData>();
		AttrList asList = json[ParserGameData.videoAdsRewardResourcesKey].AsList;
		for (int i = 0; i < asList.Count; i++)
		{
			list.Add(new ResourceData(asList[i].AsDic));
		}
		return new VideoAdsData(enable, minLevelIdLivesRequired, minLevelIdResourceRequired, minLiveRequired, dailyMax, cooldown, reward, cooldownRewardResources, variabilityGold, list, showAtLobby, showAtNodemap);
	}

	// Token: 0x060057AD RID: 22445 RVA: 0x0018F288 File Offset: 0x0018D488
	public static Dictionary<int, ResourceData> ParseVideoAdsLevelRewards(AttrList node)
	{
		Dictionary<int, ResourceData> dictionary = new Dictionary<int, ResourceData>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				ParserGameData.GetLevelReward(asList[i].AsDic, dictionary);
			}
		}
		return dictionary;
	}

	// Token: 0x060057AE RID: 22446 RVA: 0x0018F2E8 File Offset: 0x0018D4E8
	public static void GetLevelReward(AttrDic node, Dictionary<int, ResourceData> videoAdsLevelRewards)
	{
		int key = node[ParserGameData.videoAdLevelRewardIdKey].AsValue.ToInt();
		ResourceData value = new ResourceData(node[ParserGameData.videoAdLevelRewardKey].AsDic);
		videoAdsLevelRewards.Add(key, value);
	}

	// Token: 0x060057AF RID: 22447 RVA: 0x0018F32C File Offset: 0x0018D52C
	public static OfferWallData ParseOfferWall(AttrList node)
	{
		OfferWallData result = null;
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			result = ParserGameData.GetOfferWallData(asList[0].AsDic);
		}
		return result;
	}

	// Token: 0x060057B0 RID: 22448 RVA: 0x0018F374 File Offset: 0x0018D574
	private static OfferWallData GetOfferWallData(AttrDic json)
	{
		bool enableForAndroid = json[ParserGameData.AndroidOffferWallEnableKey].AsValue.ToBool();
		bool enableForIOS = json[ParserGameData.IOSOffferWallEnableKey].AsValue.ToBool();
		return new OfferWallData(enableForAndroid, enableForIOS);
	}

	// Token: 0x060057B1 RID: 22449 RVA: 0x0018F3B4 File Offset: 0x0018D5B4
	public static Dictionary<string, Dictionary<string, ContainerGamePadData.ButtonData>> ParseGamePadContainer(AttrDic node)
	{
		Dictionary<string, Dictionary<string, ContainerGamePadData.ButtonData>> dictionary = new Dictionary<string, Dictionary<string, ContainerGamePadData.ButtonData>>();
		IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Dictionary<string, Dictionary<string, ContainerGamePadData.ButtonData>> dictionary2 = dictionary;
			KeyValuePair<string, Attr> keyValuePair = enumerator.Current;
			string key = keyValuePair.Key;
			KeyValuePair<string, Attr> keyValuePair2 = enumerator.Current;
			dictionary2.Add(key, ParserGameData.ParseGamePadList(keyValuePair2.Value.AsList));
		}
		return dictionary;
	}

	// Token: 0x060057B2 RID: 22450 RVA: 0x0018F40C File Offset: 0x0018D60C
	public static Dictionary<string, ContainerGamePadData.ButtonData> ParseGamePadList(AttrList node)
	{
		Dictionary<string, ContainerGamePadData.ButtonData> dictionary = new Dictionary<string, ContainerGamePadData.ButtonData>();
		for (int i = 0; i < node.Count; i++)
		{
			ContainerGamePadData.ButtonData gamePadData = ParserGameData.GetGamePadData(node[i].AsDic);
			dictionary.Add(gamePadData.IdButton, gamePadData);
		}
		return dictionary;
	}

	// Token: 0x060057B3 RID: 22451 RVA: 0x0018F458 File Offset: 0x0018D658
	private static ContainerGamePadData.ButtonData GetGamePadData(AttrDic node)
	{
		string idButton = node[ParserGameData.idGamePadKey].AsValue.ToString();
		string keyButton = node[ParserGameData.typeGamePadKey].AsValue.ToString();
		string secondaryKeyButton = node[ParserGameData.typeSecondaryGamePadKey].AsValue.ToString();
		bool isJoystick = node[ParserGameData.isJoystickKey].AsValue.ToBool();
		return new ContainerGamePadData.ButtonData(idButton, keyButton, secondaryKeyButton, isJoystick);
	}

	// Token: 0x060057B4 RID: 22452 RVA: 0x0018F4C8 File Offset: 0x0018D6C8
	public static OfferData GetOfferData(AttrList node)
	{
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		AttrDic attrDic = new AttrDic(null);
		while (enumerator.MoveNext())
		{
			Attr attr = enumerator.Current;
			foreach (Attr attr2 in attr.AsList)
			{
				AttrDic asDic = attr2.AsDic;
				attrDic.SetValue(asDic["name"].AsValue.ToString(), asDic["value"].AsValue.ToString());
			}
		}
		bool jsonActivated = attrDic[ParserGameData.offerActive].AsValue.ToBool();
		bool offerShop = attrDic[ParserGameData.offerShowShop].AsValue.ToBool();
		bool offerLobby = attrDic[ParserGameData.offerShowLobby].AsValue.ToBool();
		bool activeRevive = attrDic[ParserGameData.offerActiveRevive].AsValue.ToBool();
		bool activeEvolve = attrDic[ParserGameData.offerActiveEvolve].AsValue.ToBool();
		bool activeEvolveClose = attrDic[ParserGameData.offerActiveEvolveClose].AsValue.ToBool();
		bool activeBoostStats = attrDic[ParserGameData.offerActiveBoostStats].AsValue.ToBool();
		bool activeBoostStatsClose = attrDic[ParserGameData.offerActiveBoostStatsClose].AsValue.ToBool();
		bool activeBuyLives = attrDic[ParserGameData.offerActiveBuyLivesPopup].AsValue.ToBool();
		bool activeBuyEnergy = attrDic[ParserGameData.offerActiveBuyEnergyPopup].AsValue.ToBool();
		bool activeBuyItems = attrDic[ParserGameData.offerActiveBuyItems].AsValue.ToBool();
		bool activeBuyDragon = attrDic[ParserGameData.offerActiveBuyDragon].AsValue.ToBool();
		bool activeBuySkin = attrDic[ParserGameData.offerActiveBuySkin].AsValue.ToBool();
		bool activeBuyEpisode = attrDic[ParserGameData.offerActiveBuyEpisode].AsValue.ToBool();
		bool activeBuyEpisodeClose = attrDic[ParserGameData.offerActiveBuyEpisodeClose].AsValue.ToBool();
		bool onlyPayers = attrDic[ParserGameData.offerActiveOnlyNonPayers].AsValue.ToBool();
		int idPackOffered = attrDic[ParserGameData.offerIDPackOffered].AsValue.ToInt();
		int discountNumber = attrDic[ParserGameData.offerDiscount].AsValue.ToInt();
		int num = attrDic[ParserGameData.offerDuration].AsValue.ToInt();
		int num2 = attrDic[ParserGameData.offerCooldown].AsValue.ToInt();
		int unlockNode = attrDic[ParserGameData.offerUnlockNode].AsValue.ToInt();
		int unlockSession = attrDic[ParserGameData.offerUnlockSession].AsValue.ToInt();
		string offerID = attrDic[ParserGameData.offerOfferCost].AsValue.ToString();
		string text = attrDic[ParserGameData.offerImageName].AsValue.ToString();
		return new OfferData(jsonActivated, offerShop, offerLobby, activeRevive, activeEvolve, activeEvolveClose, activeBoostStats, activeBoostStatsClose, activeBuyLives, activeBuyEnergy, activeBuyItems, activeBuyDragon, activeBuySkin, activeBuyEpisode, activeBuyEpisodeClose, onlyPayers, idPackOffered, discountNumber, num, num2, unlockNode, unlockSession, offerID, text);
	}

	// Token: 0x060057B5 RID: 22453 RVA: 0x0018F7B0 File Offset: 0x0018D9B0
	public static List<CinematicScenesData> ParseCinematics(AttrList node)
	{
		List<CinematicScenesData> list = new List<CinematicScenesData>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				CinematicScenesData cinematic = ParserGameData.GetCinematic(asList[i].AsDic);
				list.Add(cinematic);
			}
		}
		return list;
	}

	// Token: 0x060057B6 RID: 22454 RVA: 0x0018F81C File Offset: 0x0018DA1C
	private static CinematicScenesData GetCinematic(AttrDic node)
	{
		int idCinematic = node[ParserGameData.idCinematicKey].AsValue.ToInt();
		int idLevel = node[ParserGameData.levelIdCinematicKey].AsValue.ToInt();
		string episodeId = node[ParserGameData.episodeIdCinematicKey].AsValue.ToString();
		string sceneName = node[ParserGameData.sceneNameKey].AsValue.ToString();
		return new CinematicScenesData(idCinematic, idLevel, episodeId, sceneName);
	}

	// Token: 0x04004793 RID: 18323
	private static readonly string ValueRewardMicro = "value";

	// Token: 0x04004794 RID: 18324
	private static readonly string RewardMicro = "reward";

	// Token: 0x04004795 RID: 18325
	private static readonly string RewardNodeMicro = "node_id";

	// Token: 0x04004796 RID: 18326
	private static readonly string GoldAmountMicro = "base_gold_amount";

	// Token: 0x04004797 RID: 18327
	private static readonly string levelDifficultyKey = "difficulty";

	// Token: 0x04004798 RID: 18328
	private static readonly string skillGlide = "glide";

	// Token: 0x04004799 RID: 18329
	private static readonly string skillClimb = "climb";

	// Token: 0x0400479A RID: 18330
	private static readonly string skillDash = "dash";

	// Token: 0x0400479B RID: 18331
	private static readonly string skillStomp = "stomp";

	// Token: 0x0400479C RID: 18332
	private static readonly string skillFlap = "flap";

	// Token: 0x0400479D RID: 18333
	private static readonly string levelDragonOverrideKey = "dragon_override";

	// Token: 0x0400479E RID: 18334
	private static readonly string spawnedResouresEpisodes = "episodes";

	// Token: 0x0400479F RID: 18335
	private static readonly string SceneNamesKey = "scene_names";

	// Token: 0x040047A0 RID: 18336
	private static readonly string campaignIdKey = "id";

	// Token: 0x040047A1 RID: 18337
	private static readonly string campaignNameKey = "name";

	// Token: 0x040047A2 RID: 18338
	private static readonly string campaignImageKey = "image";

	// Token: 0x040047A3 RID: 18339
	private static readonly string campaignLevelsIdKey = "levels_id";

	// Token: 0x040047A4 RID: 18340
	private static readonly string campaignNodemapIdKey = "nodemap";

	// Token: 0x040047A5 RID: 18341
	private static readonly string campaingNextKey = "campaign_next";

	// Token: 0x040047A6 RID: 18342
	private static readonly string campaignDragonRequiredKey = "dragon_required";

	// Token: 0x040047A7 RID: 18343
	private static readonly string campaignDragonUnlockedKey = "dragon_unlocked";

	// Token: 0x040047A8 RID: 18344
	private static readonly string campaignUnlockedByDefaultKey = "unlock_by_default";

	// Token: 0x040047A9 RID: 18345
	private static readonly string campaignAvailableKey = "available";

	// Token: 0x040047AA RID: 18346
	private static readonly string campaignVisibleKey = "visible";

	// Token: 0x040047AB RID: 18347
	private static readonly string campaignRewardKey = "reward";

	// Token: 0x040047AC RID: 18348
	private static readonly string campaignExtraRewardKey = "extra_reward";

	// Token: 0x040047AD RID: 18349
	private static readonly string campaignCardNameKey = "card_name";

	// Token: 0x040047AE RID: 18350
	private static readonly string campaignGameModeToUnlockKey = "unlock_gamemode";

	// Token: 0x040047AF RID: 18351
	private static readonly string campaignOrderKey = "order";

	// Token: 0x040047B0 RID: 18352
	private static readonly string campaignDragonUnlockedLevelKey = "dragon_unlocked_level";

	// Token: 0x040047B1 RID: 18353
	private static readonly string campaignBossRequiredCrystals = "boss_required_crystals";

	// Token: 0x040047B2 RID: 18354
	private static readonly string campaignIsPremiumEpisodesKey = "is_premium";

	// Token: 0x040047B3 RID: 18355
	private static readonly string campaignCostPremiumEpisodesKey = "cost_premium_episodes";

	// Token: 0x040047B4 RID: 18356
	private static readonly string campaignInfoPremiumEpisodesKey = "info_premium_episodes";

	// Token: 0x040047B5 RID: 18357
	private static readonly string campaignColorCrystalsKey = "crystal_color";

	// Token: 0x040047B6 RID: 18358
	private static readonly string campaignShowCinematicNodeMapKey = "show_cinematic_nodemap";

	// Token: 0x040047B7 RID: 18359
	private static readonly string levelIdKey = "lvl";

	// Token: 0x040047B8 RID: 18360
	private static readonly string levelRequirementKey = "lvlRequirement";

	// Token: 0x040047B9 RID: 18361
	private static readonly string levelWorldKey = "lvlWorld";

	// Token: 0x040047BA RID: 18362
	private static readonly string levelNextKey = "lvlNext";

	// Token: 0x040047BB RID: 18363
	private static readonly string levelDownloadPriorityKey = "download_priority";

	// Token: 0x040047BC RID: 18364
	private static readonly string levelAlwaysDownloadKey = "always_download";

	// Token: 0x040047BD RID: 18365
	private static readonly string levelMainPathNodeKey = "main_path";

	// Token: 0x040047BE RID: 18366
	private static readonly string levelStartNodeKey = "start_node";

	// Token: 0x040047BF RID: 18367
	private static readonly string levelUnlockByDefaultKey = "unlock_by_default";

	// Token: 0x040047C0 RID: 18368
	private static readonly string levelNodeIdKey = "node";

	// Token: 0x040047C1 RID: 18369
	private static readonly string levelNameKey = "name";

	// Token: 0x040047C2 RID: 18370
	private static readonly string levelSceneNameKey = "scene_name";

	// Token: 0x040047C3 RID: 18371
	private static readonly string levelCampaignIdKey = "campaign_id";

	// Token: 0x040047C4 RID: 18372
	private static readonly string levelElement3DKey = "nodemap_element3d";

	// Token: 0x040047C5 RID: 18373
	private static readonly string thumbnailKey = "thumbnail";

	// Token: 0x040047C6 RID: 18374
	private static readonly string minLevelReqKey = "min_level_req";

	// Token: 0x040047C7 RID: 18375
	private static readonly string maxLevelReqKey = "max_level_req";

	// Token: 0x040047C8 RID: 18376
	private static readonly string levelLearnGlideKey = "learn_glide";

	// Token: 0x040047C9 RID: 18377
	private static readonly string levelLearnAttackKey = "learn_attack";

	// Token: 0x040047CA RID: 18378
	private static readonly string levelTimeLimitKey = "time_limit";

	// Token: 0x040047CB RID: 18379
	private static readonly string levelTimeLimitAlertKey = "time_limit_alert";

	// Token: 0x040047CC RID: 18380
	private static readonly string levelFirstFunnelKey = "first_funnel";

	// Token: 0x040047CD RID: 18381
	private static readonly string levelGoal1Key = "goal1";

	// Token: 0x040047CE RID: 18382
	private static readonly string levelGoal2Key = "goal2";

	// Token: 0x040047CF RID: 18383
	private static readonly string levelGoal3Key = "goal3";

	// Token: 0x040047D0 RID: 18384
	private static readonly string levelGoalTitleKey = "goal_title";

	// Token: 0x040047D1 RID: 18385
	private static readonly string levelGameTypeKey = "level_game_type";

	// Token: 0x040047D2 RID: 18386
	private static readonly string levelInmortalKey = "inmortal";

	// Token: 0x040047D3 RID: 18387
	private static readonly string levelLastVersionRequiredKey = "last_version_required";

	// Token: 0x040047D4 RID: 18388
	private static readonly string levelMusicTrackKey = "music_track";

	// Token: 0x040047D5 RID: 18389
	private static readonly string levelCategoryKey = "tournament_categ";

	// Token: 0x040047D6 RID: 18390
	private static readonly string levelKeysRequiredKey = "keys_required";

	// Token: 0x040047D7 RID: 18391
	private static readonly string levelDragonRequirementsKey = "requirements";

	// Token: 0x040047D8 RID: 18392
	private static readonly string levelDragonStatKey = "stat";

	// Token: 0x040047D9 RID: 18393
	private static readonly string levelStatValueKey = "value";

	// Token: 0x040047DA RID: 18394
	private static readonly string levelSkillValueKey = "skill";

	// Token: 0x040047DB RID: 18395
	private static readonly string levelDragonKey = "dragon";

	// Token: 0x040047DC RID: 18396
	private static readonly string levelDragonStatMandatoryKey = "mandatory";

	// Token: 0x040047DD RID: 18397
	private static readonly string levelAvailableKey = "available";

	// Token: 0x040047DE RID: 18398
	private static readonly string levelInDangertryTimeKey = "in_danger_try_time";

	// Token: 0x040047DF RID: 18399
	private static readonly string levelMinFailedInARowKey = "min_failed_in_a_row";

	// Token: 0x040047E0 RID: 18400
	private static readonly string episodeIdNodeKey = "episode_id";

	// Token: 0x040047E1 RID: 18401
	private static readonly string levelIdNodeKey = "old_level_id";

	// Token: 0x040047E2 RID: 18402
	private static readonly string levelUpdatedIdNodeKey = "new_level_id";

	// Token: 0x040047E3 RID: 18403
	private static readonly string actionNodeKey = "action";

	// Token: 0x040047E4 RID: 18404
	private static readonly string typeLevelNodeKey = "type_level";

	// Token: 0x040047E5 RID: 18405
	private static readonly string resourceTypeKey = "type";

	// Token: 0x040047E6 RID: 18406
	private static readonly string resourceLocalSingularKey = "localization_string_singular";

	// Token: 0x040047E7 RID: 18407
	private static readonly string resourceLocalPluralKey = "localization_string_plural";

	// Token: 0x040047E8 RID: 18408
	private static readonly string resourcePrefabKey = "prefab";

	// Token: 0x040047E9 RID: 18409
	private static readonly string resourcePrefabUIKey = "prefab_ui";

	// Token: 0x040047EA RID: 18410
	private static readonly string resourcePrefabGachaKey = "prefab_gacha";

	// Token: 0x040047EB RID: 18411
	private static readonly string resourceIconResourceKey = "icon_resource";

	// Token: 0x040047EC RID: 18412
	private static readonly string resourceLocalScaleKey = "ingame_localScale";

	// Token: 0x040047ED RID: 18413
	private static readonly string resourceUseLabelKey = "ingame_useLabelWhenCatch";

	// Token: 0x040047EE RID: 18414
	private static readonly string collectableItemLevelIdLevelKey = "lvlId";

	// Token: 0x040047EF RID: 18415
	private static readonly string collectableItemLevelIdKey = "collectableItemId";

	// Token: 0x040047F0 RID: 18416
	private static readonly string collectableItemLevelSpawnPointKey = "spawnPoint";

	// Token: 0x040047F1 RID: 18417
	private static readonly string episodeSpawnedElementsLevelIDKey = "level_id";

	// Token: 0x040047F2 RID: 18418
	private static readonly string episodeSpawnedElementsResourceIDKey = "resource_id";

	// Token: 0x040047F3 RID: 18419
	private static readonly string episodeSpawnedElementsResourceKey = "resource";

	// Token: 0x040047F4 RID: 18420
	private static readonly string collectableIdKey = "id";

	// Token: 0x040047F5 RID: 18421
	private static readonly string collectableTypeKey = "type";

	// Token: 0x040047F6 RID: 18422
	private static readonly string collectablePrefabKey = "prefab";

	// Token: 0x040047F7 RID: 18423
	private static readonly string collectableSpriteEnabledKey = "2DSpriteEnabled";

	// Token: 0x040047F8 RID: 18424
	private static readonly string collectableSpriteDisabledKey = "2DSpriteDisabled";

	// Token: 0x040047F9 RID: 18425
	private static readonly string collectableWorldKey = "world";

	// Token: 0x040047FA RID: 18426
	private static readonly string dragonIdKey = "id";

	// Token: 0x040047FB RID: 18427
	private static readonly string dragonNameKey = "name";

	// Token: 0x040047FC RID: 18428
	private static readonly string dragonCampaignKey = "campaign_id";

	// Token: 0x040047FD RID: 18429
	private static readonly string dragonAvailableKey = "available";

	// Token: 0x040047FE RID: 18430
	private static readonly string dragonBundleKey = "bundle";

	// Token: 0x040047FF RID: 18431
	private static readonly string dragonPrefabNameKey = "prefab_name";

	// Token: 0x04004800 RID: 18432
	private static readonly string dragonPreafbaNameMultiplayerKey = "prefab_name_multiplayer";

	// Token: 0x04004801 RID: 18433
	private static readonly string dragonPrefabNameGUIKey = "prefab_gui_name";

	// Token: 0x04004802 RID: 18434
	private static readonly string dragonImageKey = "dragon_image";

	// Token: 0x04004803 RID: 18435
	private static readonly string dragonAttackDurationKey = "special_attack_duration";

	// Token: 0x04004804 RID: 18436
	private static readonly string dragonAttackCooldownKey = "special_attack_cooldown";

	// Token: 0x04004805 RID: 18437
	private static readonly string dragonElementsKey = "elements";

	// Token: 0x04004806 RID: 18438
	private static readonly string dragonCostKey = "cost";

	// Token: 0x04004807 RID: 18439
	private static readonly string dragonMaxLevelKey = "max_level";

	// Token: 0x04004808 RID: 18440
	private static readonly string dragonStartLevelKey = "start_level";

	// Token: 0x04004809 RID: 18441
	private static readonly string dragonSkillKey = "skill";

	// Token: 0x0400480A RID: 18442
	private static readonly string dragonSkillKeyMultiplayer = "skill_mp";

	// Token: 0x0400480B RID: 18443
	private static readonly string dragonSkinKey = "skin_selected";

	// Token: 0x0400480C RID: 18444
	private static readonly string dragonStatGoldKey = "stat_gold";

	// Token: 0x0400480D RID: 18445
	private static readonly string dragonStatAttackNumberKey = "stat_attack_number";

	// Token: 0x0400480E RID: 18446
	private static readonly string dragonStatBoosterDurationKey = "stat_booster_duration";

	// Token: 0x0400480F RID: 18447
	private static readonly string dragonStatSpeedKey = "stat_speed";

	// Token: 0x04004810 RID: 18448
	private static readonly string dragonCoomingSoonKey = "coming_soon";

	// Token: 0x04004811 RID: 18449
	private static readonly string dragonAttackName = "special_attack_name";

	// Token: 0x04004812 RID: 18450
	private static readonly string dragonAttackIcon = "special_attack_icon";

	// Token: 0x04004813 RID: 18451
	private static readonly string dragonAttackDescription = "special_attack_description";

	// Token: 0x04004814 RID: 18452
	private static readonly string dragonScale2D = "scale_2d";

	// Token: 0x04004815 RID: 18453
	private static readonly string dragonSpecialSkillKey = "special_skill";

	// Token: 0x04004816 RID: 18454
	private static readonly string dragonTierKey = "tier";

	// Token: 0x04004817 RID: 18455
	private static readonly string dragonBaseStatsKey = "base_stat";

	// Token: 0x04004818 RID: 18456
	private static readonly string dragonStatByLevelKey = "stat_by_level";

	// Token: 0x04004819 RID: 18457
	private static readonly string dragonStatByUpgradeKey = "stat_by_upgrade";

	// Token: 0x0400481A RID: 18458
	private static readonly string dragonLifeKey = "life";

	// Token: 0x0400481B RID: 18459
	private static readonly string dragonAttackDMGKey = "attack_dmg";

	// Token: 0x0400481C RID: 18460
	private static readonly string dragonShopOrderKey = "shop_order";

	// Token: 0x0400481D RID: 18461
	private static readonly string dragonIsPremiumKey = "is_premium";

	// Token: 0x0400481E RID: 18462
	private static readonly string levelToOverrideDragonKey = "level_id";

	// Token: 0x0400481F RID: 18463
	private static readonly string dragonIdOverrideKey = "dragon_override_id";

	// Token: 0x04004820 RID: 18464
	private static readonly string dragonSkinDragonIdKey = "dragon_id";

	// Token: 0x04004821 RID: 18465
	private static readonly string dragonSkinSkinIdKey = "skin_id";

	// Token: 0x04004822 RID: 18466
	private static readonly string dragonSkinCostKey = "cost";

	// Token: 0x04004823 RID: 18467
	private static readonly string dragonSkinEffectKey = "effect";

	// Token: 0x04004824 RID: 18468
	private static readonly string dragonSkinPrefabKey = "prefab";

	// Token: 0x04004825 RID: 18469
	private static readonly string dragonSkinTextureKey = "texture";

	// Token: 0x04004826 RID: 18470
	private static readonly string dragonSkinShaderKey = "shader";

	// Token: 0x04004827 RID: 18471
	private static readonly string dragonSkinSecondaryTextureKey = "secondary_texture";

	// Token: 0x04004828 RID: 18472
	private static readonly string dragonSkinThumbKey = "thumb";

	// Token: 0x04004829 RID: 18473
	private static readonly string dragonSkinNameKey = "name";

	// Token: 0x0400482A RID: 18474
	private static readonly string dragonSkinIdUniqueKey = "skin_id_unique";

	// Token: 0x0400482B RID: 18475
	private static readonly string dragonSkinTierKey = "tier";

	// Token: 0x0400482C RID: 18476
	private static readonly string overBrightKey = "over_bright";

	// Token: 0x0400482D RID: 18477
	private static readonly string reflectionAmountKey = "reflection_amount";

	// Token: 0x0400482E RID: 18478
	private static readonly string secondaryShaderKey = "secondary_shader";

	// Token: 0x0400482F RID: 18479
	private static readonly string inStoreKey = "in_store";

	// Token: 0x04004830 RID: 18480
	private static readonly string dragonUpgradeLevelKey = "level";

	// Token: 0x04004831 RID: 18481
	private static readonly string dragonUpgradeCostKey = "cost";

	// Token: 0x04004832 RID: 18482
	private static readonly string dragonCapTierKey = "dragon_tier";

	// Token: 0x04004833 RID: 18483
	private static readonly string MaxLevelKey = "max_level";

	// Token: 0x04004834 RID: 18484
	private static readonly string TierUpgradeKey = "upgrade_time";

	// Token: 0x04004835 RID: 18485
	private static readonly string UpgradeCostKey = "upgrade_cost";

	// Token: 0x04004836 RID: 18486
	private static readonly string elementIdKey = "id";

	// Token: 0x04004837 RID: 18487
	private static readonly string elementTypeKey = "type";

	// Token: 0x04004838 RID: 18488
	private static readonly string elementPrefabGUIKey = "prefabGUI";

	// Token: 0x04004839 RID: 18489
	private static readonly string elementPrefabKey = "prefabInGame";

	// Token: 0x0400483A RID: 18490
	private static readonly string itemIdKey = "id";

	// Token: 0x0400483B RID: 18491
	private static readonly string itemOrderKey = "order";

	// Token: 0x0400483C RID: 18492
	private static readonly string itemNameKey = "name";

	// Token: 0x0400483D RID: 18493
	private static readonly string itemPrefabKey = "prefab_name";

	// Token: 0x0400483E RID: 18494
	private static readonly string itemPrefabGUIKey = "prefab_gui_name";

	// Token: 0x0400483F RID: 18495
	private static readonly string itemSpriteNameKey = "sprite_name";

	// Token: 0x04004840 RID: 18496
	private static readonly string itemCoinKey = "coins_items";

	// Token: 0x04004841 RID: 18497
	private static readonly string itemGemKey = "gems_items";

	// Token: 0x04004842 RID: 18498
	private static readonly string itemShopKey = "in_shop";

	// Token: 0x04004843 RID: 18499
	private static readonly string itemCanStoreKey = "can_store";

	// Token: 0x04004844 RID: 18500
	private static readonly string itemTypeKey = "type";

	// Token: 0x04004845 RID: 18501
	private static readonly string itemCategoryKey = "category";

	// Token: 0x04004846 RID: 18502
	private static readonly string itemPriorityKey = "priority";

	// Token: 0x04004847 RID: 18503
	private static readonly string itemDurationKey = "duration_secs";

	// Token: 0x04004848 RID: 18504
	private static readonly string itemSpeedMultiKey = "speed_mult";

	// Token: 0x04004849 RID: 18505
	private static readonly string itemJumpMultiKey = "jump_mult";

	// Token: 0x0400484A RID: 18506
	private static readonly string itemExtraDurationKey = "extra_duration_secs";

	// Token: 0x0400484B RID: 18507
	private static readonly string itemExtraSpeedMultiKey = "extra_speed_mult";

	// Token: 0x0400484C RID: 18508
	private static readonly string itemExtraJumpMultiKey = "extra_jump_mult";

	// Token: 0x0400484D RID: 18509
	private static readonly string itemShowOnStorageKey = "show_always_on_storage";

	// Token: 0x0400484E RID: 18510
	private static readonly string iapIdKey = "id";

	// Token: 0x0400484F RID: 18511
	private static readonly string iapNameKey = "name";

	// Token: 0x04004850 RID: 18512
	private static readonly string iapIdIAPKey = "iap_id";

	// Token: 0x04004851 RID: 18513
	private static readonly string iapGemKey = "gems";

	// Token: 0x04004852 RID: 18514
	private static readonly string iapGoldKey = "gold";

	// Token: 0x04004853 RID: 18515
	private static readonly string iapImageKey = "image_name";

	// Token: 0x04004854 RID: 18516
	private static readonly string iapExtraInfoKey = "extra_info";

	// Token: 0x04004855 RID: 18517
	private static readonly string iapPayedPurchase = "paid_purchase";

	// Token: 0x04004856 RID: 18518
	private static readonly string iapCostResource = "cost_resource";

	// Token: 0x04004857 RID: 18519
	private static readonly string iapShow = "show";

	// Token: 0x04004858 RID: 18520
	private static readonly string iapInGame = "in_game";

	// Token: 0x04004859 RID: 18521
	private static readonly string iapVideoAd = "video_ad";

	// Token: 0x0400485A RID: 18522
	private static readonly string iapShopOfferType = "shop_offer_type";

	// Token: 0x0400485B RID: 18523
	private static readonly string iapBaseId = "base_iap_id";

	// Token: 0x0400485C RID: 18524
	private static readonly string renderDeviceKey = "device";

	// Token: 0x0400485D RID: 18525
	private static readonly string renderFrameRateKey = "target_framerate";

	// Token: 0x0400485E RID: 18526
	private static readonly string renderFixedTimestepKey = "fixed_timestep";

	// Token: 0x0400485F RID: 18527
	private static readonly string renderFixedTimestepConstKey = "fixed_timestep_const";

	// Token: 0x04004860 RID: 18528
	private static readonly string renderHD = "hd";

	// Token: 0x04004861 RID: 18529
	private static readonly string renderProcessorKey = "processor";

	// Token: 0x04004862 RID: 18530
	private static readonly string dpiKey = "dpi";

	// Token: 0x04004863 RID: 18531
	private static readonly string percResolutionKey = "perc_Resolution";

	// Token: 0x04004864 RID: 18532
	private static readonly string renderDeviceEnemyCullingKey = "enemy";

	// Token: 0x04004865 RID: 18533
	private static readonly string renderDevicePlatformCullingKey = "platform";

	// Token: 0x04004866 RID: 18534
	private static readonly string renderDeviceShadowCullingKey = "shadow";

	// Token: 0x04004867 RID: 18535
	private static readonly string renderDeviceParticleCullingKey = "particles";

	// Token: 0x04004868 RID: 18536
	private static readonly string renderDeviceScreenShotQualityKey = "screenshot_quality";

	// Token: 0x04004869 RID: 18537
	private static readonly string renderGraphicMemory = "graphic_memory";

	// Token: 0x0400486A RID: 18538
	private static readonly string renderTextureQuality = "texture_quality";

	// Token: 0x0400486B RID: 18539
	private static readonly string gachaListIDKey = "id";

	// Token: 0x0400486C RID: 18540
	private static readonly string gachaListIconKey = "icon";

	// Token: 0x0400486D RID: 18541
	private static readonly string gachaListAmountKey = "amount";

	// Token: 0x0400486E RID: 18542
	private static readonly string gachaListResourceKey = "resource";

	// Token: 0x0400486F RID: 18543
	private static readonly string gachaIDKey = "id";

	// Token: 0x04004870 RID: 18544
	private static readonly string gachaChanceKey = "chance";

	// Token: 0x04004871 RID: 18545
	private static readonly string gachaRewardKey = "reward";

	// Token: 0x04004872 RID: 18546
	private static readonly string gachaPremiumKey = "premium";

	// Token: 0x04004873 RID: 18547
	private static readonly string gachaCostKey = "cost";

	// Token: 0x04004874 RID: 18548
	private static readonly string gachaListNodeIDKey = "node_id";

	// Token: 0x04004875 RID: 18549
	private static readonly string gachaListRewardFreeKey = "reward_free";

	// Token: 0x04004876 RID: 18550
	private static readonly string ingameIDKey = "id";

	// Token: 0x04004877 RID: 18551
	private static readonly string ingameTipKey = "tip";

	// Token: 0x04004878 RID: 18552
	private static readonly string gmIDKey = "id";

	// Token: 0x04004879 RID: 18553
	private static readonly string gmTypeKey = "type";

	// Token: 0x0400487A RID: 18554
	private static readonly string gmShowInLobby = "show_in_lobby";

	// Token: 0x0400487B RID: 18555
	private static readonly string gmComingSoon = "coming_soon";

	// Token: 0x0400487C RID: 18556
	private static readonly string gmOrder = "order_in_lobby";

	// Token: 0x0400487D RID: 18557
	private static readonly string gmCard = "card_img";

	// Token: 0x0400487E RID: 18558
	private static readonly string gmGameState = "has_game_state";

	// Token: 0x0400487F RID: 18559
	private static readonly string rewardRoomIdKey = "room_id";

	// Token: 0x04004880 RID: 18560
	private static readonly string rewardRoomLevelIdKey = "level_id";

	// Token: 0x04004881 RID: 18561
	private static readonly string rewardRoomChestAvailableKey = "chest_available";

	// Token: 0x04004882 RID: 18562
	private static readonly string rewardsRoomRewardKey = "rewards";

	// Token: 0x04004883 RID: 18563
	private static readonly string globalNameKey = "name";

	// Token: 0x04004884 RID: 18564
	private static readonly string globalValueKey = "value";

	// Token: 0x04004885 RID: 18565
	private static readonly string idKey = "id";

	// Token: 0x04004886 RID: 18566
	private static readonly string dialogsKey = "dialogs";

	// Token: 0x04004887 RID: 18567
	private static readonly string prefabBossKey = "prefab_boss";

	// Token: 0x04004888 RID: 18568
	private static readonly string scaleBossGUI = "scale_boss_gui";

	// Token: 0x04004889 RID: 18569
	private static readonly string goalIdKey = "id";

	// Token: 0x0400488A RID: 18570
	private static readonly string goalTextKey = "text";

	// Token: 0x0400488B RID: 18571
	private static readonly string goalSpriteKey = "sprite";

	// Token: 0x0400488C RID: 18572
	private static readonly string assetBundleNameKey = "name";

	// Token: 0x0400488D RID: 18573
	private static readonly string assetBundlePrefixKey = "prefix";

	// Token: 0x0400488E RID: 18574
	private static readonly string assetBundleParentKey = "parent";

	// Token: 0x0400488F RID: 18575
	private static readonly string assetBundleVersionKey = "version";

	// Token: 0x04004890 RID: 18576
	private static readonly string assetBundlePackageVersionKey = "package_version";

	// Token: 0x04004891 RID: 18577
	private static readonly string assetBundleSizeKey = "size";

	// Token: 0x04004892 RID: 18578
	private static readonly string assetBundleConfigStaticsIntKey = "statics_int";

	// Token: 0x04004893 RID: 18579
	private static readonly string assetBundleConfigStaticsProdIosKey = "statics_prod_ios";

	// Token: 0x04004894 RID: 18580
	private static readonly string assetBundleConfigStaticsProdAndroidKey = "statics_prod_android";

	// Token: 0x04004895 RID: 18581
	private static readonly string assetBundleConfigExpirationDelayKey = "expiration_delay";

	// Token: 0x04004896 RID: 18582
	private static readonly string notificationsIdKey = "id";

	// Token: 0x04004897 RID: 18583
	private static readonly string notificationsTextIdKey = "tid";

	// Token: 0x04004898 RID: 18584
	private static readonly string notificationsTimeKey = "ExtraTime";

	// Token: 0x04004899 RID: 18585
	private static readonly string notificationsEnabledKey = "enabled";

	// Token: 0x0400489A RID: 18586
	private static readonly string notificationTidTitleKey = "tid_title";

	// Token: 0x0400489B RID: 18587
	private static readonly string mpRewardRankingKey = "ranking";

	// Token: 0x0400489C RID: 18588
	private static readonly string mpRewardRewardKey = "reward";

	// Token: 0x0400489D RID: 18589
	private static readonly string mpRewardPointsKey = "points";

	// Token: 0x0400489E RID: 18590
	private static readonly string mpRewardGemsKey = "perc_gems";

	// Token: 0x0400489F RID: 18591
	private static readonly string tutorialIdKey = "tutorial_id";

	// Token: 0x040048A0 RID: 18592
	private static readonly string tutorialStepIdKey = "step_id";

	// Token: 0x040048A1 RID: 18593
	private static readonly string tutorialNextStepIdKey = "next_step_id";

	// Token: 0x040048A2 RID: 18594
	private static readonly string tutorialfunnelIdKey = "funnel_id";

	// Token: 0x040048A3 RID: 18595
	private static readonly string tutorialtextKey = "text";

	// Token: 0x040048A4 RID: 18596
	private static readonly string tutorialRotationKey = "rotation";

	// Token: 0x040048A5 RID: 18597
	private static readonly string tutorialWaitingTimeBeforeAppar = "waiting_time_before_appear";

	// Token: 0x040048A6 RID: 18598
	private static readonly string nametutorialToPointKey = "name_element_to_point";

	// Token: 0x040048A7 RID: 18599
	private static readonly string nametutorialClassKey = "name_class";

	// Token: 0x040048A8 RID: 18600
	private static readonly string parametersTutorialKey = "parameters";

	// Token: 0x040048A9 RID: 18601
	private static readonly string blockingTutorialKey = "blocking";

	// Token: 0x040048AA RID: 18602
	private static readonly string positionTutorialArrowKey = "position_arrow";

	// Token: 0x040048AB RID: 18603
	private static readonly string typePositionTutorialMentorKey = "type_position_mentor";

	// Token: 0x040048AC RID: 18604
	private static readonly string offsetPositionTutorialMentorKey = "offset_position_mentor";

	// Token: 0x040048AD RID: 18605
	private static readonly string rootTutorialKey = "root_tutorial";

	// Token: 0x040048AE RID: 18606
	private static readonly string typeTutorialKey = "type_tutorial";

	// Token: 0x040048AF RID: 18607
	private static readonly string tutorialEnabledKey = "tutorial_enabled";

	// Token: 0x040048B0 RID: 18608
	private static readonly string tutorialShowMentorKey = "show_mentor";

	// Token: 0x040048B1 RID: 18609
	private static readonly string tutorialIdConfigKey = "id_config_tutorial";

	// Token: 0x040048B2 RID: 18610
	private static readonly string tutorialIdRootConfigKey = "id_root_tutorial";

	// Token: 0x040048B3 RID: 18611
	private static readonly string typeTutorialConfigKey = "type_tutorial";

	// Token: 0x040048B4 RID: 18612
	private static readonly string botDataChance = "chance";

	// Token: 0x040048B5 RID: 18613
	private static readonly string botDataBoosterMin = "booster_time_min";

	// Token: 0x040048B6 RID: 18614
	private static readonly string botDataBoosterMax = "booster_time_max";

	// Token: 0x040048B7 RID: 18615
	private static readonly string botDataPathNormal = "path_normal_chance";

	// Token: 0x040048B8 RID: 18616
	private static readonly string botDataPathBooster = "path_booster_chance";

	// Token: 0x040048B9 RID: 18617
	private static readonly string botDataMinLevel = "min_level";

	// Token: 0x040048BA RID: 18618
	private static readonly string botDataMaxLevel = "max_level";

	// Token: 0x040048BB RID: 18619
	private static readonly string popupPriorityType = "popup_type";

	// Token: 0x040048BC RID: 18620
	private static readonly string popupPriority = "priority";

	// Token: 0x040048BD RID: 18621
	private static readonly string statLevelKey = "level";

	// Token: 0x040048BE RID: 18622
	private static readonly string statCostKey = "cost";

	// Token: 0x040048BF RID: 18623
	private static readonly string statPercentKey = "percent";

	// Token: 0x040048C0 RID: 18624
	private static readonly string experienceKey = "experience";

	// Token: 0x040048C1 RID: 18625
	private static readonly string potionIdKey = "id";

	// Token: 0x040048C2 RID: 18626
	private static readonly string potionNameKey = "name";

	// Token: 0x040048C3 RID: 18627
	private static readonly string potionExperienceKey = "experience";

	// Token: 0x040048C4 RID: 18628
	private static readonly string potionImageKey = "image";

	// Token: 0x040048C5 RID: 18629
	private static readonly string potionPrefabKey = "prefab";

	// Token: 0x040048C6 RID: 18630
	private static readonly string potionCostKey = "cost";

	// Token: 0x040048C7 RID: 18631
	private static readonly string potionInShopKey = "in_shop";

	// Token: 0x040048C8 RID: 18632
	private static readonly string potionPrefabGUIKey = "prefab_gui";

	// Token: 0x040048C9 RID: 18633
	private static readonly string potionResourceImageGUIKey = "resource_image";

	// Token: 0x040048CA RID: 18634
	private static readonly string gpXpIdKey = "id";

	// Token: 0x040048CB RID: 18635
	private static readonly string gpXpExpKey = "experience";

	// Token: 0x040048CC RID: 18636
	private static readonly string GamePlayBaseValuesEnemiesTab = "enemies";

	// Token: 0x040048CD RID: 18637
	private static readonly string GamePlayBaseValuesTrapsTab = "traps";

	// Token: 0x040048CE RID: 18638
	private static readonly string GamePlayBaseValuesEnemy = "enemy";

	// Token: 0x040048CF RID: 18639
	private static readonly string GamePlayBaseValuesTrap = "trap";

	// Token: 0x040048D0 RID: 18640
	private static readonly string GamePlayBaseValuesHealth = "health";

	// Token: 0x040048D1 RID: 18641
	private static readonly string GamePlayBaseValuesDamage = "damage";

	// Token: 0x040048D2 RID: 18642
	private static readonly string GamePlayEpisodeBalancingTab = "episodes";

	// Token: 0x040048D3 RID: 18643
	private static readonly string CampaignBalancingLevelKey = "level";

	// Token: 0x040048D4 RID: 18644
	private static readonly string CampaignBalancingEnemyHelathKey = "enemy_health";

	// Token: 0x040048D5 RID: 18645
	private static readonly string CampaignBalancingEnemyDamageKey = "enemy_damage";

	// Token: 0x040048D6 RID: 18646
	private static readonly string CampaignBalancingTrapDamageKey = "trap_damage";

	// Token: 0x040048D7 RID: 18647
	private static readonly string CampaignDifficulty = "difficulty";

	// Token: 0x040048D8 RID: 18648
	private static readonly string CampaignBalancingEnemiesSpecificKey = "enemies_specific";

	// Token: 0x040048D9 RID: 18649
	private static readonly string CampaignBalancingTrapsSpecificKey = "traps_specific";

	// Token: 0x040048DA RID: 18650
	private static readonly string nameButtonKey = "name_button";

	// Token: 0x040048DB RID: 18651
	private static readonly string leftKey = "left";

	// Token: 0x040048DC RID: 18652
	private static readonly string rightKey = "right";

	// Token: 0x040048DD RID: 18653
	private static readonly string upKey = "up";

	// Token: 0x040048DE RID: 18654
	private static readonly string downKey = "down";

	// Token: 0x040048DF RID: 18655
	private static readonly string genericKey = "generic";

	// Token: 0x040048E0 RID: 18656
	private static readonly string nameButtonNoGenericKey = "name_no_generic_button";

	// Token: 0x040048E1 RID: 18657
	private static readonly string typeButtonKey = "type_button";

	// Token: 0x040048E2 RID: 18658
	private static readonly string firsClickableKey = "first_clickable";

	// Token: 0x040048E3 RID: 18659
	private static readonly string typeHightLightKey = "type_highlight";

	// Token: 0x040048E4 RID: 18660
	private static readonly string offsetXScrollKey = "offset_x_scroll";

	// Token: 0x040048E5 RID: 18661
	private static readonly string scalefactorhighlightKey = "scale_factor_hightlight";

	// Token: 0x040048E6 RID: 18662
	private static readonly string rotationArrowKey = "rotation_arrow";

	// Token: 0x040048E7 RID: 18663
	private static readonly string AchivementIdKey = "achievement_id";

	// Token: 0x040048E8 RID: 18664
	private static readonly string AchivementTypeKey = "achievement_type";

	// Token: 0x040048E9 RID: 18665
	private static readonly string AchievementIOSKey = "achievement_ios";

	// Token: 0x040048EA RID: 18666
	private static readonly string AchievementAndroidKey = "achievement_android";

	// Token: 0x040048EB RID: 18667
	private static readonly string CDBEnabledIdKey = "enabled";

	// Token: 0x040048EC RID: 18668
	private static readonly string CDBResourceKey = "resource";

	// Token: 0x040048ED RID: 18669
	private static readonly string CDBNormalReplacementKey = "normal_replacement_percentage";

	// Token: 0x040048EE RID: 18670
	private static readonly string CDBInDangerReplacementKey = "in_danger_replacement_percentage";

	// Token: 0x040048EF RID: 18671
	private static readonly string CDBMinNodeToEnableFeatureKey = "min_node_to_enable_feature";

	// Token: 0x040048F0 RID: 18672
	private static readonly string videoAdsEnableKey = "enable";

	// Token: 0x040048F1 RID: 18673
	private static readonly string videoLevelRequirementResourceKey = "lvlRequirementResource";

	// Token: 0x040048F2 RID: 18674
	private static readonly string videoAdsMinLiveRequiredKey = "min_live_required";

	// Token: 0x040048F3 RID: 18675
	private static readonly string videoAdsMaxDailyLiveKey = "max_daily_live";

	// Token: 0x040048F4 RID: 18676
	private static readonly string videoAdsCooldownLiveKey = "cooldown_live";

	// Token: 0x040048F5 RID: 18677
	private static readonly string videoAdsRewardLiveKey = "reward_live";

	// Token: 0x040048F6 RID: 18678
	private static readonly string videoAdsCooldownResourcesKey = "cooldown_resources";

	// Token: 0x040048F7 RID: 18679
	private static readonly string videoAdsVariabilityGoldKey = "variability_gold";

	// Token: 0x040048F8 RID: 18680
	private static readonly string videoAdsRewardResourcesKey = "reward_resources";

	// Token: 0x040048F9 RID: 18681
	private static readonly string videoAdsShowAtLobbyKey = "show_at_lobby";

	// Token: 0x040048FA RID: 18682
	private static readonly string videoAdsShowAtNodemap = "show_at_nodemap";

	// Token: 0x040048FB RID: 18683
	private static readonly string videoAdLevelRewardIdKey = "node_id";

	// Token: 0x040048FC RID: 18684
	private static readonly string videoAdLevelRewardKey = "reward";

	// Token: 0x040048FD RID: 18685
	private static readonly string AndroidOffferWallEnableKey = "enable_for_android";

	// Token: 0x040048FE RID: 18686
	private static readonly string IOSOffferWallEnableKey = "enable_for_ios";

	// Token: 0x040048FF RID: 18687
	private static readonly string idGamePadKey = "id";

	// Token: 0x04004900 RID: 18688
	private static readonly string typeGamePadKey = "type_key";

	// Token: 0x04004901 RID: 18689
	private static readonly string typeSecondaryGamePadKey = "type_secondary_key";

	// Token: 0x04004902 RID: 18690
	private static readonly string isJoystickKey = "is_joystick";

	// Token: 0x04004903 RID: 18691
	private static readonly string offerActive = "active";

	// Token: 0x04004904 RID: 18692
	private static readonly string offerIDPackOffered = "id_pack_offered";

	// Token: 0x04004905 RID: 18693
	private static readonly string offerOfferCost = "offer_cost";

	// Token: 0x04004906 RID: 18694
	private static readonly string offerImageName = "offer_image_name";

	// Token: 0x04004907 RID: 18695
	private static readonly string offerDiscount = "discount_number";

	// Token: 0x04004908 RID: 18696
	private static readonly string offerDuration = "offer_duration";

	// Token: 0x04004909 RID: 18697
	private static readonly string offerCooldown = "offer_cooldown";

	// Token: 0x0400490A RID: 18698
	private static readonly string offerShowShop = "show_offer_at_shop";

	// Token: 0x0400490B RID: 18699
	private static readonly string offerShowLobby = "show_offer_at_lobby";

	// Token: 0x0400490C RID: 18700
	private static readonly string offerUnlockNode = "unlock_node";

	// Token: 0x0400490D RID: 18701
	private static readonly string offerUnlockSession = "unlock_session";

	// Token: 0x0400490E RID: 18702
	private static readonly string offerActiveRevive = "active_revive";

	// Token: 0x0400490F RID: 18703
	private static readonly string offerActiveEvolve = "active_evolve";

	// Token: 0x04004910 RID: 18704
	private static readonly string offerActiveEvolveClose = "active_evolve_close";

	// Token: 0x04004911 RID: 18705
	private static readonly string offerActiveBoostStats = "active_boost_stats";

	// Token: 0x04004912 RID: 18706
	private static readonly string offerActiveBoostStatsClose = "active_boost_stats_close";

	// Token: 0x04004913 RID: 18707
	private static readonly string offerActiveBuyLivesPopup = "active_buy_lives_popup";

	// Token: 0x04004914 RID: 18708
	private static readonly string offerActiveBuyEnergyPopup = "active_buy_energy_popup";

	// Token: 0x04004915 RID: 18709
	private static readonly string offerActiveBuyItems = "active_buy_items";

	// Token: 0x04004916 RID: 18710
	private static readonly string offerActiveBuyDragon = "active_buy_dragon";

	// Token: 0x04004917 RID: 18711
	private static readonly string offerActiveBuySkin = "active_buy_skin";

	// Token: 0x04004918 RID: 18712
	private static readonly string offerActiveBuyEpisode = "active_buy_episode";

	// Token: 0x04004919 RID: 18713
	private static readonly string offerActiveBuyEpisodeClose = "active_buy_episode_close";

	// Token: 0x0400491A RID: 18714
	private static readonly string offerActiveOnlyNonPayers = "feature_only_for_non_payers";

	// Token: 0x0400491B RID: 18715
	private static readonly string idCinematicKey = "id";

	// Token: 0x0400491C RID: 18716
	private static readonly string episodeIdCinematicKey = "episode_id";

	// Token: 0x0400491D RID: 18717
	private static readonly string levelIdCinematicKey = "level_id";

	// Token: 0x0400491E RID: 18718
	private static readonly string sceneNameKey = "scene_name";
}
