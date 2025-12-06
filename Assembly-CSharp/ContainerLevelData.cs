using System;
using System.Collections.Generic;

// Token: 0x02000AFC RID: 2812
public class ContainerLevelData
{
	// Token: 0x0600534A RID: 21322 RVA: 0x0017ED84 File Offset: 0x0017CF84
	public ContainerLevelData(Dictionary<string, Dictionary<int, LevelData>> levels)
	{
		this.Levels = levels;
	}

	// Token: 0x17000954 RID: 2388
	// (get) Token: 0x0600534B RID: 21323 RVA: 0x0017ED94 File Offset: 0x0017CF94
	// (set) Token: 0x0600534C RID: 21324 RVA: 0x0017ED9C File Offset: 0x0017CF9C
	public Dictionary<string, Dictionary<int, LevelData>> Levels { get; private set; }

	// Token: 0x0600534D RID: 21325 RVA: 0x0017EDA8 File Offset: 0x0017CFA8
	public LevelData GetLevelById(string containerId, int levelId)
	{
		Dictionary<int, LevelData> dictionary = null;
		if (!this.Levels.TryGetValue(containerId, out dictionary))
		{
			return null;
		}
		LevelData result = null;
		if (dictionary.TryGetValue(levelId, out result))
		{
			return result;
		}
		return null;
	}

	// Token: 0x0600534E RID: 21326 RVA: 0x0017EDE0 File Offset: 0x0017CFE0
	public LevelData GetLevelById(int levelId)
	{
		foreach (KeyValuePair<string, Dictionary<int, LevelData>> keyValuePair in this.Levels)
		{
			if (keyValuePair.Value.ContainsKey(levelId))
			{
				return keyValuePair.Value[levelId];
			}
		}
		return null;
	}

	// Token: 0x0600534F RID: 21327 RVA: 0x0017EE68 File Offset: 0x0017D068
	public LevelData GetLevelBySceneName(string sceneName, out string campaignName)
	{
		campaignName = null;
		foreach (KeyValuePair<string, Dictionary<int, LevelData>> keyValuePair in this.Levels)
		{
			foreach (KeyValuePair<int, LevelData> keyValuePair2 in keyValuePair.Value)
			{
				if (keyValuePair2.Value.SceneName.Equals(sceneName))
				{
					campaignName = keyValuePair.Key;
					return keyValuePair2.Value;
				}
			}
		}
		return null;
	}

	// Token: 0x06005350 RID: 21328 RVA: 0x0017EF4C File Offset: 0x0017D14C
	public Dictionary<int, LevelData> GetLevels(string containerId)
	{
		Dictionary<int, LevelData> result = null;
		if (this.Levels.TryGetValue(containerId, out result))
		{
			return result;
		}
		return null;
	}

	// Token: 0x06005351 RID: 21329 RVA: 0x0017EF74 File Offset: 0x0017D174
	public int GetLevelCount(string containerId)
	{
		if (this.Levels.ContainsKey(containerId))
		{
			return this.Levels[containerId].Count;
		}
		return 1;
	}

	// Token: 0x06005352 RID: 21330 RVA: 0x0017EFA8 File Offset: 0x0017D1A8
	public List<int> GetRequiredLevels(int id)
	{
		List<int> list = new List<int>();
		for (LevelData levelById = this.GetLevelById(id); levelById != null; levelById = this.GetLevelById(levelById.lvlRequirement))
		{
			list.Add(levelById.Id);
		}
		list.Reverse();
		return list;
	}

	// Token: 0x06005353 RID: 21331 RVA: 0x0017EFF0 File Offset: 0x0017D1F0
	public LevelData GetLevelByDownloadPriority(string containerId, int priority)
	{
		Dictionary<int, LevelData> dictionary = null;
		if (this.Levels.TryGetValue(containerId, out dictionary))
		{
			foreach (KeyValuePair<int, LevelData> keyValuePair in dictionary)
			{
				if (keyValuePair.Value.DownloadPriority == priority)
				{
					return keyValuePair.Value;
				}
			}
		}
		return null;
	}

	// Token: 0x06005354 RID: 21332 RVA: 0x0017F084 File Offset: 0x0017D284
	public LevelData GetFirstLevelInCampaign(string containerId)
	{
		Dictionary<int, LevelData> dictionary = null;
		if (this.Levels.TryGetValue(containerId, out dictionary))
		{
			foreach (KeyValuePair<int, LevelData> keyValuePair in dictionary)
			{
				if (keyValuePair.Value.IsStartNode)
				{
					return keyValuePair.Value;
				}
			}
		}
		return null;
	}

	// Token: 0x06005355 RID: 21333 RVA: 0x0017F114 File Offset: 0x0017D314
	public List<LevelData> GetAllLevels()
	{
		List<LevelData> list = new List<LevelData>();
		foreach (KeyValuePair<string, Dictionary<int, LevelData>> keyValuePair in this.Levels)
		{
			foreach (KeyValuePair<int, LevelData> keyValuePair2 in keyValuePair.Value)
			{
				list.Add(keyValuePair2.Value);
			}
		}
		return list;
	}

	// Token: 0x06005356 RID: 21334 RVA: 0x0017F1D8 File Offset: 0x0017D3D8
	public List<int> GetLevelsByDifficulty(LevelData.Difficulty difficulty)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<string, Dictionary<int, LevelData>> keyValuePair in this.Levels)
		{
			foreach (KeyValuePair<int, LevelData> keyValuePair2 in keyValuePair.Value)
			{
				if (difficulty == keyValuePair2.Value.Dificulty)
				{
					list.Add(keyValuePair2.Value.Id);
				}
			}
		}
		return list;
	}

	// Token: 0x06005357 RID: 21335 RVA: 0x0017F2B4 File Offset: 0x0017D4B4
	public int GetLevelNodeId(string containerId, int id)
	{
		Dictionary<int, LevelData> dictionary = null;
		int result = -1;
		if (this.Levels.TryGetValue(containerId, out dictionary))
		{
			Dictionary<int, LevelData>.Enumerator enumerator = dictionary.GetEnumerator();
			while (enumerator.MoveNext())
			{
				KeyValuePair<int, LevelData> keyValuePair = enumerator.Current;
				if (keyValuePair.Value.Id == id)
				{
					KeyValuePair<int, LevelData> keyValuePair2 = enumerator.Current;
					result = keyValuePair2.Value.NodeId;
					break;
				}
			}
			enumerator.Dispose();
		}
		return result;
	}
}
