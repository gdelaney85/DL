using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000921 RID: 2337
public class NetworkGameInfo
{
	// Token: 0x060042F5 RID: 17141 RVA: 0x001250F8 File Offset: 0x001232F8
	private NetworkGameInfo()
	{
		this.DragonHolders = new List<GameObject>();
	}

	// Token: 0x17000882 RID: 2178
	// (get) Token: 0x060042F6 RID: 17142 RVA: 0x00125134 File Offset: 0x00123334
	public static NetworkGameInfo Instance
	{
		get
		{
			if (NetworkGameInfo._instance == null)
			{
				NetworkGameInfo._instance = new NetworkGameInfo();
			}
			return NetworkGameInfo._instance;
		}
	}

	// Token: 0x17000883 RID: 2179
	// (get) Token: 0x060042F7 RID: 17143 RVA: 0x00125150 File Offset: 0x00123350
	public static bool IsValid
	{
		get
		{
			return NetworkGameInfo._instance != null;
		}
	}

	// Token: 0x060042F8 RID: 17144 RVA: 0x00125160 File Offset: 0x00123360
	public void Init()
	{
		this.LevelId = -1;
		this.Players = null;
		this.Dragons = new List<int>(4);
		this.Skins = new List<int>(4);
		this.Levels = new List<int>(4);
		this.BotsList = new bool[4];
		this.Ranking = new List<Pair<int, int>>();
		for (int i = 0; i < 4; i++)
		{
			this.Ranking.Add(new Pair<int, int>(i, i));
		}
		this.RankingPos = -1;
		this.WinnerReceivedGem = false;
	}

	// Token: 0x060042F9 RID: 17145 RVA: 0x001251E8 File Offset: 0x001233E8
	public void SetupDragons(int[] dragons, int[] skins, int[] levels)
	{
		this.Dragons = new List<int>(dragons);
		this.Skins = new List<int>(skins);
		this.Levels = new List<int>(levels);
		this.SetupGameObjects();
	}

	// Token: 0x060042FA RID: 17146 RVA: 0x00125220 File Offset: 0x00123420
	public void SetCategory(MPCategory category)
	{
		this.Category = category;
	}

	// Token: 0x060042FB RID: 17147 RVA: 0x0012522C File Offset: 0x0012342C
	public void SetPlayerAsBot(int index, bool value, BotData botData)
	{
		this.BotsList[index] = value;
		this.BotDataByID[index] = botData;
	}

	// Token: 0x060042FC RID: 17148 RVA: 0x00125244 File Offset: 0x00123444
	private void SetupGameObjects()
	{
		this.ClearGameObjects();
		for (int i = 0; i < this.Dragons.Count; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(ResourcesEx.Load(GameData.Instance.GetDragonById(this.Dragons[i]).PrefabName)) as GameObject;
			gameObject.name = "UserPrefabAssetReference";
			gameObject.SetActive(false);
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			SkinEffect component = gameObject.GetComponent<SkinEffect>();
			if (component != null)
			{
				component.ApplySkin(this.Dragons[i], this.Skins[i], 1);
			}
			this.DragonHolders.Add(gameObject);
		}
	}

	// Token: 0x060042FD RID: 17149 RVA: 0x001252F4 File Offset: 0x001234F4
	public void ClearGameObjects()
	{
		for (int i = 0; i < this.DragonHolders.Count; i++)
		{
			UnityEngine.Object.Destroy(this.DragonHolders[i]);
		}
		this.DragonHolders.Clear();
	}

	// Token: 0x060042FE RID: 17150 RVA: 0x0012533C File Offset: 0x0012353C
	public bool IsBot(int index)
	{
		int num = index - 1;
		return this.BotsList.Length > num && this.BotsList[num];
	}

	// Token: 0x060042FF RID: 17151 RVA: 0x00125368 File Offset: 0x00123568
	public BotData GetBotData(int index)
	{
		if (this.BotDataByID.ContainsKey(index))
		{
			return this.BotDataByID[index];
		}
		return null;
	}

	// Token: 0x06004300 RID: 17152 RVA: 0x0012538C File Offset: 0x0012358C
	public bool IsAnyBot()
	{
		if (this.Players == null)
		{
			return false;
		}
		for (int i = 0; i < this.Players.Length; i++)
		{
			if (this.BotsList[i])
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06004301 RID: 17153 RVA: 0x001253D0 File Offset: 0x001235D0
	public int BotCount()
	{
		if (this.Players == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < this.Players.Length; i++)
		{
			if (this.Players[i] == null)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x06004302 RID: 17154 RVA: 0x00125418 File Offset: 0x00123618
	public void SetRanking(int playerId, int rankingPos)
	{
		this.Ranking[playerId] = new Pair<int, int>(playerId, rankingPos);
	}

	// Token: 0x0400350E RID: 13582
	private static NetworkGameInfo _instance;

	// Token: 0x0400350F RID: 13583
	public float RoomCreatedTime;

	// Token: 0x04003510 RID: 13584
	public float LoadLevelTime;

	// Token: 0x04003511 RID: 13585
	public int LevelId;

	// Token: 0x04003512 RID: 13586
	public PhotonPlayer[] Players;

	// Token: 0x04003513 RID: 13587
	public List<int> Dragons;

	// Token: 0x04003514 RID: 13588
	public List<int> Skins;

	// Token: 0x04003515 RID: 13589
	public List<int> Levels;

	// Token: 0x04003516 RID: 13590
	public bool[] BotsList;

	// Token: 0x04003517 RID: 13591
	public List<GameObject> DragonHolders;

	// Token: 0x04003518 RID: 13592
	public List<Pair<int, int>> Ranking;

	// Token: 0x04003519 RID: 13593
	public int RankingPos;

	// Token: 0x0400351A RID: 13594
	public Dictionary<int, string> NameByID = new Dictionary<int, string>();

	// Token: 0x0400351B RID: 13595
	public Dictionary<int, long> BackendByID = new Dictionary<int, long>();

	// Token: 0x0400351C RID: 13596
	public bool WinnerReceivedGem;

	// Token: 0x0400351D RID: 13597
	public MPCategory Category;

	// Token: 0x0400351E RID: 13598
	public Dictionary<int, BotData> BotDataByID = new Dictionary<int, BotData>();

	// Token: 0x0400351F RID: 13599
	public NetworkBoosterType debugBoosterType = NetworkBoosterType.NONE;
}
