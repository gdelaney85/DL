using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using UnityEngine;

// Token: 0x02000DAB RID: 3499
public class CampaignPhaseUserState
{
	// Token: 0x06006916 RID: 26902 RVA: 0x001EC428 File Offset: 0x001EA628
	public CampaignPhaseUserState()
	{
		this.CurrentLevel = -1;
		this.MaxLevelReached = -1;
		this.CompletedLevel = -1;
		this.CompletedLevelAnimation = false;
		this.CompleteStatus = CompleteType.Locked;
		this.StatusChanged = false;
		this.Levels = new Dictionary<int, LevelUserState>();
		this.BossUnlocked = false;
	}

	// Token: 0x06006917 RID: 26903 RVA: 0x001EC478 File Offset: 0x001EA678
	public CampaignPhaseUserState(AttrDic node)
	{
		this.CurrentLevel = node["CurrentLevel"].AsValue.ToInt();
		this.MaxLevelReached = node["MaxLevel"].AsValue.ToInt();
		this.CompletedLevel = node["CompletedLevel"].AsValue.ToInt();
		this.CompletedLevelAnimation = node["CompletedLevelAnimation"].AsValue.ToBool();
		this.CompleteStatus = (CompleteType)node["Status"].AsValue.ToInt();
		this.StatusChanged = node["StatusChanged"].AsValue.ToBool();
		this.Levels = AttrHelper.ParseLevels(node["Levels"].AsDic);
		this.BossUnlocked = node["BossUnlocked"].AsValue.ToBool();
	}

	// Token: 0x06006918 RID: 26904 RVA: 0x001EC564 File Offset: 0x001EA764
	public CampaignPhaseUserState(CampaignPhaseData campaignData, Dictionary<int, LevelData> levels) : this()
	{
		this.Init(campaignData);
		this.AddLevels(levels);
		this.UnlockStartNode(levels);
	}

	// Token: 0x17000BBF RID: 3007
	// (get) Token: 0x06006919 RID: 26905 RVA: 0x001EC58C File Offset: 0x001EA78C
	// (set) Token: 0x0600691A RID: 26906 RVA: 0x001EC594 File Offset: 0x001EA794
	public int CurrentLevel { get; private set; }

	// Token: 0x17000BC0 RID: 3008
	// (get) Token: 0x0600691B RID: 26907 RVA: 0x001EC5A0 File Offset: 0x001EA7A0
	// (set) Token: 0x0600691C RID: 26908 RVA: 0x001EC5A8 File Offset: 0x001EA7A8
	public int MaxLevelReached { get; private set; }

	// Token: 0x17000BC1 RID: 3009
	// (get) Token: 0x0600691D RID: 26909 RVA: 0x001EC5B4 File Offset: 0x001EA7B4
	// (set) Token: 0x0600691E RID: 26910 RVA: 0x001EC5BC File Offset: 0x001EA7BC
	public int CompletedLevel { get; private set; }

	// Token: 0x17000BC2 RID: 3010
	// (get) Token: 0x0600691F RID: 26911 RVA: 0x001EC5C8 File Offset: 0x001EA7C8
	// (set) Token: 0x06006920 RID: 26912 RVA: 0x001EC5D0 File Offset: 0x001EA7D0
	public bool CompletedLevelAnimation { get; private set; }

	// Token: 0x17000BC3 RID: 3011
	// (get) Token: 0x06006921 RID: 26913 RVA: 0x001EC5DC File Offset: 0x001EA7DC
	// (set) Token: 0x06006922 RID: 26914 RVA: 0x001EC5E4 File Offset: 0x001EA7E4
	public CompleteType CompleteStatus { get; private set; }

	// Token: 0x17000BC4 RID: 3012
	// (get) Token: 0x06006923 RID: 26915 RVA: 0x001EC5F0 File Offset: 0x001EA7F0
	// (set) Token: 0x06006924 RID: 26916 RVA: 0x001EC5F8 File Offset: 0x001EA7F8
	public bool StatusChanged { get; private set; }

	// Token: 0x17000BC5 RID: 3013
	// (get) Token: 0x06006925 RID: 26917 RVA: 0x001EC604 File Offset: 0x001EA804
	// (set) Token: 0x06006926 RID: 26918 RVA: 0x001EC60C File Offset: 0x001EA80C
	public Dictionary<int, LevelUserState> Levels { get; private set; }

	// Token: 0x17000BC6 RID: 3014
	// (get) Token: 0x06006927 RID: 26919 RVA: 0x001EC618 File Offset: 0x001EA818
	public bool IsLocked
	{
		get
		{
			return this.CompleteStatus.Equals(CompleteType.Locked);
		}
	}

	// Token: 0x17000BC7 RID: 3015
	// (get) Token: 0x06006928 RID: 26920 RVA: 0x001EC630 File Offset: 0x001EA830
	public bool IsUnlocked
	{
		get
		{
			return this.CompleteStatus.Equals(CompleteType.Unlocked);
		}
	}

	// Token: 0x17000BC8 RID: 3016
	// (get) Token: 0x06006929 RID: 26921 RVA: 0x001EC648 File Offset: 0x001EA848
	public bool IsComplete
	{
		get
		{
			return this.CompleteStatus.Equals(CompleteType.Complete);
		}
	}

	// Token: 0x17000BC9 RID: 3017
	// (get) Token: 0x0600692A RID: 26922 RVA: 0x001EC660 File Offset: 0x001EA860
	public bool IsReadyToBuy
	{
		get
		{
			return this.CompleteStatus.Equals(CompleteType.ToBuy);
		}
	}

	// Token: 0x17000BCA RID: 3018
	// (get) Token: 0x0600692B RID: 26923 RVA: 0x001EC678 File Offset: 0x001EA878
	public bool IsAvailable
	{
		get
		{
			return this.IsUnlocked || this.IsComplete || this.IsReadyToBuy;
		}
	}

	// Token: 0x17000BCB RID: 3019
	// (get) Token: 0x0600692C RID: 26924 RVA: 0x001EC69C File Offset: 0x001EA89C
	public bool IsReadyToPlay
	{
		get
		{
			return this.IsUnlocked || this.IsComplete;
		}
	}

	// Token: 0x17000BCC RID: 3020
	// (get) Token: 0x0600692D RID: 26925 RVA: 0x001EC6B4 File Offset: 0x001EA8B4
	// (set) Token: 0x0600692E RID: 26926 RVA: 0x001EC6BC File Offset: 0x001EA8BC
	public bool BossUnlocked { get; private set; }

	// Token: 0x0600692F RID: 26927 RVA: 0x001EC6C8 File Offset: 0x001EA8C8
	private void UnlockStartNode(Dictionary<int, LevelData> levels)
	{
		if (levels == null)
		{
			return;
		}
		foreach (KeyValuePair<int, LevelData> keyValuePair in levels)
		{
			if (keyValuePair.Value.IsStartNode)
			{
				this.CurrentLevel = keyValuePair.Key;
				this.MaxLevelReached = keyValuePair.Key;
				break;
			}
		}
	}

	// Token: 0x06006930 RID: 26928 RVA: 0x001EC75C File Offset: 0x001EA95C
	public Attr Serialize()
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("CurrentLevel", this.CurrentLevel);
		attrDic.SetValue("MaxLevel", this.MaxLevelReached);
		attrDic.SetValue("CompletedLevel", this.CompletedLevel);
		attrDic.SetValue("CompletedLevelAnimation", this.CompletedLevelAnimation);
		attrDic.SetValue("Status", (int)this.CompleteStatus);
		attrDic.SetValue("StatusChanged", this.StatusChanged);
		attrDic.Set("Levels", AttrHelper.Serialize(this.Levels));
		attrDic.SetValue("BossUnlocked", this.BossUnlocked);
		return attrDic;
	}

	// Token: 0x06006931 RID: 26929 RVA: 0x001EC808 File Offset: 0x001EAA08
	private void Init(CampaignPhaseData campaignData)
	{
		this.CompleteStatus = ((!campaignData.IsUnlockedByDefault) ? CompleteType.Locked : CompleteType.Unlocked);
	}

	// Token: 0x06006932 RID: 26930 RVA: 0x001EC824 File Offset: 0x001EAA24
	public void UnlockBoss()
	{
		this.BossUnlocked = true;
	}

	// Token: 0x06006933 RID: 26931 RVA: 0x001EC830 File Offset: 0x001EAA30
	public void AddLevels(Dictionary<int, LevelData> levelsData)
	{
		foreach (KeyValuePair<int, LevelData> keyValuePair in levelsData)
		{
			if (!this.Levels.ContainsKey(keyValuePair.Key))
			{
				LevelUserState levelUserState = new LevelUserState();
				if (keyValuePair.Value.IsUnlockedByDefault)
				{
					levelUserState.UnlockLevel();
				}
				this.Levels[keyValuePair.Key] = levelUserState;
			}
		}
	}

	// Token: 0x06006934 RID: 26932 RVA: 0x001EC8D4 File Offset: 0x001EAAD4
	public void UnlockLevels(Dictionary<int, LevelData> levelsData, UserState userState, bool patchMode)
	{
		foreach (KeyValuePair<int, LevelData> keyValuePair in levelsData)
		{
			LevelData value = keyValuePair.Value;
			if (value != null)
			{
				LevelUserState levelUserState = this.Levels[value.Id];
				if (levelUserState != null)
				{
					if (levelUserState.IsComplete)
					{
						this.CompleteLevel(value, levelsData, userState, patchMode);
					}
				}
			}
		}
	}

	// Token: 0x06006935 RID: 26933 RVA: 0x001EC974 File Offset: 0x001EAB74
	public void LoadingLevel(LevelData levelData, bool sendEvent = true)
	{
		this.CurrentLevel = levelData.Id;
		if (sendEvent)
		{
			EventTrackerHelper.Loading(levelData.Name, (long)levelData.Id, levelData.NodeId, levelData.lvlworld, GameData.Instance.GameModeString, levelData.CampaignId);
		}
	}

	// Token: 0x06006936 RID: 26934 RVA: 0x001EC9C4 File Offset: 0x001EABC4
	public void ExitLevel()
	{
		this.CompletedLevel = -1;
	}

	// Token: 0x06006937 RID: 26935 RVA: 0x001EC9D0 File Offset: 0x001EABD0
	public bool CompleteLevel(LevelData levelData, Dictionary<int, LevelData> levels, UserState userState, bool patchMode)
	{
		bool flag = false;
		if (!patchMode)
		{
			this.CompletedLevel = -1;
		}
		if (this.Levels.ContainsKey(levelData.Id))
		{
			flag = this.Levels[levelData.Id].IsComplete;
		}
		this.CompleteLevel(levelData);
		this.UnlockNextLevel(levelData, userState);
		this.UnlockRequiredLevels(levelData, levels);
		if (levelData.IsNormalNode)
		{
			userState.UpdateLevelInfo(this.MaxLevelReached, levelData.Id);
		}
		return this.CompletedLevel != -1 && !flag;
	}

	// Token: 0x06006938 RID: 26936 RVA: 0x001ECA64 File Offset: 0x001EAC64
	public void ProcessCompletelLevelAnimation()
	{
		this.CompletedLevelAnimation = false;
	}

	// Token: 0x06006939 RID: 26937 RVA: 0x001ECA70 File Offset: 0x001EAC70
	public void ForceCurrentLevel(int levelForced)
	{
		this.CurrentLevel = levelForced;
	}

	// Token: 0x0600693A RID: 26938 RVA: 0x001ECA7C File Offset: 0x001EAC7C
	private void RemoveLevel(int level)
	{
		if (this.Levels.ContainsKey(level))
		{
			this.Levels.Remove(level);
		}
	}

	// Token: 0x0600693B RID: 26939 RVA: 0x001ECAA8 File Offset: 0x001EACA8
	private void UpdateLevel(int levelToRemove, int levelNew, bool forceUnlock)
	{
		if (this.Levels.ContainsKey(levelToRemove) && this.Levels.ContainsKey(levelNew))
		{
			if (forceUnlock)
			{
				this.Levels[levelNew] = new LevelUserState();
				this.Levels[levelNew].UnlockLevel();
			}
			else
			{
				this.Levels[levelNew] = this.Levels[levelToRemove];
			}
			this.Levels.Remove(levelToRemove);
		}
	}

	// Token: 0x0600693C RID: 26940 RVA: 0x001ECB2C File Offset: 0x001EAD2C
	public void UpdateLevel(int levelToRemove, UpdateNodesNextVersionData.ACTION action, int levelNew, bool forceUnlock)
	{
		if (action != UpdateNodesNextVersionData.ACTION.REMOVE)
		{
			if (action == UpdateNodesNextVersionData.ACTION.UPDATE)
			{
				this.UpdateLevel(levelToRemove, levelNew, forceUnlock);
			}
		}
		else
		{
			this.RemoveLevel(levelToRemove);
		}
	}

	// Token: 0x0600693D RID: 26941 RVA: 0x001ECB6C File Offset: 0x001EAD6C
	public void ForceLevel(int levelReturned, int levelMax, int lastLevelCompleted, bool forceUnlock)
	{
		if (this.CurrentLevel > levelReturned)
		{
			this.CurrentLevel = levelReturned;
		}
		if (this.MaxLevelReached > levelReturned)
		{
			this.MaxLevelReached = levelReturned;
		}
		if (this.CompletedLevel > lastLevelCompleted)
		{
			this.CompletedLevel = lastLevelCompleted;
		}
		for (int i = levelMax; i > levelReturned; i--)
		{
			if (this.Levels.ContainsKey(i))
			{
				this.Levels.Remove(i);
			}
		}
		if (forceUnlock)
		{
			this.Levels[levelReturned] = new LevelUserState();
			this.Levels[levelReturned].UnlockLevel();
		}
	}

	// Token: 0x0600693E RID: 26942 RVA: 0x001ECC0C File Offset: 0x001EAE0C
	private void CompleteLevel(LevelData levelData)
	{
		if (this.Levels.ContainsKey(levelData.Id))
		{
			this.Levels[levelData.Id].ChangeStateLevel(CompleteType.Complete);
			if (levelData.IsBossNode)
			{
				this.UnlockBoss();
			}
		}
	}

	// Token: 0x0600693F RID: 26943 RVA: 0x001ECC58 File Offset: 0x001EAE58
	private void RecalculateMaxLevelReached(ContainerLevelData containerLevelData)
	{
		int maxLevel = this.GetMaxLevel(true, containerLevelData);
		this.MaxLevelReached = Mathf.Min(maxLevel, this.MaxLevelReached);
	}

	// Token: 0x06006940 RID: 26944 RVA: 0x001ECC80 File Offset: 0x001EAE80
	private int GetMaxLevel(bool canCheckUnlocked, ContainerLevelData containerLevel)
	{
		int num = 0;
		Dictionary<int, LevelUserState>.Enumerator enumerator = this.Levels.GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<int, LevelUserState> keyValuePair = enumerator.Current;
			if (!keyValuePair.Value.IsComplete)
			{
				if (!canCheckUnlocked)
				{
					continue;
				}
				KeyValuePair<int, LevelUserState> keyValuePair2 = enumerator.Current;
				if (!keyValuePair2.Value.IsUnlocked)
				{
					continue;
				}
			}
			KeyValuePair<int, LevelUserState> keyValuePair3 = enumerator.Current;
			LevelData levelById = containerLevel.GetLevelById(keyValuePair3.Key);
			if (levelById != null && levelById.IsNormalNode)
			{
				num = Mathf.Max(num, levelById.Id);
			}
		}
		enumerator.Dispose();
		return num;
	}

	// Token: 0x06006941 RID: 26945 RVA: 0x001ECD24 File Offset: 0x001EAF24
	private void RecalculateCurrentLevel()
	{
		this.CurrentLevel = this.MaxLevelReached;
	}

	// Token: 0x06006942 RID: 26946 RVA: 0x001ECD34 File Offset: 0x001EAF34
	private void RecalculateLevelCompleted(ContainerLevelData containerLevelData)
	{
		int maxLevel = this.GetMaxLevel(false, containerLevelData);
		if (maxLevel != 0)
		{
			this.CompletedLevel = maxLevel;
		}
	}

	// Token: 0x06006943 RID: 26947 RVA: 0x001ECD58 File Offset: 0x001EAF58
	public void RecalculateMaxLevelReachedAndCurrentLevel(UserState userState, ContainerLevelData containerLevelData)
	{
		if (this.CompletedLevel == 0)
		{
			return;
		}
		if (containerLevelData.GetLevelById(this.MaxLevelReached) == null)
		{
			this.RecalculateMaxLevelReached(containerLevelData);
			userState.UpdateLevelInfo(this.MaxLevelReached, this.CompletedLevel);
		}
		if (containerLevelData.GetLevelById(this.CurrentLevel) == null)
		{
			this.RecalculateCurrentLevel();
		}
		if (containerLevelData.GetLevelById(this.CompletedLevel) == null)
		{
			this.RecalculateLevelCompleted(containerLevelData);
			userState.UpdateLevelInfo(this.MaxLevelReached, this.CompletedLevel);
		}
	}

	// Token: 0x06006944 RID: 26948 RVA: 0x001ECDE4 File Offset: 0x001EAFE4
	private void UnlockNextLevel(LevelData levelData, UserState userState)
	{
		int lvlNext = levelData.LvlNext;
		if (lvlNext == -1)
		{
			return;
		}
		if (this.Levels.ContainsKey(lvlNext))
		{
			LevelUserState levelUserState = this.Levels[lvlNext];
			if (levelUserState.UnlockLevel())
			{
				this.CompletedLevel = levelData.Id;
				this.CompletedLevelAnimation = true;
				if (levelData.IsNormalNode && lvlNext != this.MaxLevelReached)
				{
					this.MaxLevelReached = lvlNext;
				}
			}
		}
		else if (userState.CompleteCampaign(levelData.Id, levelData.LvlNext))
		{
			this.CompletedLevel = levelData.Id;
			this.CompleteStatus = CompleteType.Complete;
		}
	}

	// Token: 0x06006945 RID: 26949 RVA: 0x001ECE8C File Offset: 0x001EB08C
	private void UnlockRequiredLevels(LevelData levelData, Dictionary<int, LevelData> levels)
	{
		foreach (KeyValuePair<int, LevelUserState> keyValuePair in this.Levels)
		{
			if (levels.ContainsKey(keyValuePair.Key))
			{
				LevelData levelData2 = levels[keyValuePair.Key];
				if (levelData2.lvlRequirement == levelData.Id)
				{
					keyValuePair.Value.UnlockLevel();
				}
			}
		}
	}

	// Token: 0x06006946 RID: 26950 RVA: 0x001ECF2C File Offset: 0x001EB12C
	public bool Unlock(string campaignId)
	{
		if (this.CompleteStatus.Equals(CompleteType.Locked))
		{
			if (NodeMapHelper.IsPremiumEpisodeLocked(campaignId, this))
			{
				this.CompleteStatus = CompleteType.ToBuy;
			}
			else
			{
				this.CompleteStatus = CompleteType.Unlocked;
			}
			this.StatusChanged = true;
			return true;
		}
		return false;
	}

	// Token: 0x06006947 RID: 26951 RVA: 0x001ECF80 File Offset: 0x001EB180
	public bool Buy()
	{
		if (this.CompleteStatus.Equals(CompleteType.ToBuy))
		{
			this.CompleteStatus = CompleteType.Unlocked;
			return true;
		}
		return false;
	}

	// Token: 0x06006948 RID: 26952 RVA: 0x001ECFA8 File Offset: 0x001EB1A8
	public void ProcessStatusChanged()
	{
		this.StatusChanged = false;
	}

	// Token: 0x06006949 RID: 26953 RVA: 0x001ECFB4 File Offset: 0x001EB1B4
	public void PatchPremium()
	{
		if (this.IsUnlocked)
		{
			if (this.HasAnyLevelCompleted())
			{
				return;
			}
			this.CompleteStatus = CompleteType.ToBuy;
		}
	}

	// Token: 0x0600694A RID: 26954 RVA: 0x001ECFD4 File Offset: 0x001EB1D4
	public bool HasAnyLevelCompleted()
	{
		bool result = false;
		Dictionary<int, LevelUserState>.Enumerator enumerator = this.Levels.GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<int, LevelUserState> keyValuePair = enumerator.Current;
			if (keyValuePair.Value.IsComplete)
			{
				result = true;
				break;
			}
		}
		enumerator.Dispose();
		return result;
	}

	// Token: 0x0600694B RID: 26955 RVA: 0x001ED028 File Offset: 0x001EB228
	public void AdminUnlock()
	{
		this.Unlock(string.Empty);
		foreach (KeyValuePair<int, LevelUserState> keyValuePair in this.Levels)
		{
			keyValuePair.Value.UnlockLevel();
		}
	}

	// Token: 0x040059B1 RID: 22961
	private const string CampaignCurrentLevelAttrKey = "CurrentLevel";

	// Token: 0x040059B2 RID: 22962
	private const string CampaignMaxLevelAttrKey = "MaxLevel";

	// Token: 0x040059B3 RID: 22963
	private const string CampaignCompletedLevelAttrKey = "CompletedLevel";

	// Token: 0x040059B4 RID: 22964
	private const string CampaignCompletedLevelAnimationAttrKey = "CompletedLevelAnimation";

	// Token: 0x040059B5 RID: 22965
	private const string CampaignStatusAttrKey = "Status";

	// Token: 0x040059B6 RID: 22966
	private const string CampaignStatusChangedAttrKey = "StatusChanged";

	// Token: 0x040059B7 RID: 22967
	private const string CampaignLevelsAttrKey = "Levels";

	// Token: 0x040059B8 RID: 22968
	private const string CampaignBossUnlockedAttrKey = "BossUnlocked";
}
