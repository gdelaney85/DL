using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000DB3 RID: 3507
public class MicroSeriesUserState
{
	// Token: 0x17000BEE RID: 3054
	// (get) Token: 0x060069C4 RID: 27076 RVA: 0x001EE0A8 File Offset: 0x001EC2A8
	public int LevelsCompleted
	{
		get
		{
			return this._index;
		}
	}

	// Token: 0x17000BEF RID: 3055
	// (get) Token: 0x060069C5 RID: 27077 RVA: 0x001EE0B0 File Offset: 0x001EC2B0
	public int CurrentLevel
	{
		get
		{
			return this._index + 1;
		}
	}

	// Token: 0x17000BF0 RID: 3056
	// (get) Token: 0x060069C6 RID: 27078 RVA: 0x001EE0BC File Offset: 0x001EC2BC
	public int NumLevels
	{
		get
		{
			return this._numLevels;
		}
	}

	// Token: 0x17000BF1 RID: 3057
	// (get) Token: 0x060069C7 RID: 27079 RVA: 0x001EE0C4 File Offset: 0x001EC2C4
	public int LivesLeft
	{
		get
		{
			return this._lives;
		}
	}

	// Token: 0x17000BF2 RID: 3058
	// (get) Token: 0x060069C8 RID: 27080 RVA: 0x001EE0CC File Offset: 0x001EC2CC
	public int CoinsCollected
	{
		get
		{
			return this._coinsCollected;
		}
	}

	// Token: 0x17000BF3 RID: 3059
	// (get) Token: 0x060069C9 RID: 27081 RVA: 0x001EE0D4 File Offset: 0x001EC2D4
	public int RewardsSpawned
	{
		get
		{
			return this._rewardsSpawned;
		}
	}

	// Token: 0x17000BF4 RID: 3060
	// (get) Token: 0x060069CA RID: 27082 RVA: 0x001EE0DC File Offset: 0x001EC2DC
	public int WaypointsCleared
	{
		get
		{
			return this._waypointsCleared;
		}
	}

	// Token: 0x17000BF5 RID: 3061
	// (get) Token: 0x060069CB RID: 27083 RVA: 0x001EE0E4 File Offset: 0x001EC2E4
	public List<int> WhichWaypointsCleared
	{
		get
		{
			return this._whichWaypointsCleared;
		}
	}

	// Token: 0x17000BF6 RID: 3062
	// (get) Token: 0x060069CC RID: 27084 RVA: 0x001EE0EC File Offset: 0x001EC2EC
	public string DeathSource
	{
		get
		{
			return this._deathSource;
		}
	}

	// Token: 0x060069CD RID: 27085 RVA: 0x001EE0F4 File Offset: 0x001EC2F4
	public void Init()
	{
		this._playingLevels = new List<int>();
		this._playingDragons = new List<DragonData>();
		this._playingSkins = new List<SkinsDragon>();
		this._dragonPreloading = new Queue<GameObject>();
		this._levelsPlayed = GameData.Instance.MicroLevelsPlayed;
		this.LoadSeries();
		this.FillLevelDifficulties();
		this._filterCachedLevels = true;
		this._index = 0;
		this._coinsCollected = 0;
		this._rewardsSpawned = 0;
		this._waypointsCleared = 0;
		this._whichWaypointsCleared = new List<int>();
		this._deathSource = string.Empty;
		this._lives = GameData.Instance.GetGlobalMicroSeriesByKey("lives").AsInt;
		this._numLevels = GameData.Instance.GetGlobalMicroSeriesByKey("num_levels").AsInt;
	}

	// Token: 0x060069CE RID: 27086 RVA: 0x001EE1B8 File Offset: 0x001EC3B8
	public void Cleanup()
	{
		if (this._dragonPreloading != null)
		{
			foreach (GameObject obj in this._dragonPreloading)
			{
				UnityEngine.Object.Destroy(obj);
			}
			this._dragonPreloading.Clear();
		}
	}

	// Token: 0x060069CF RID: 27087 RVA: 0x001EE234 File Offset: 0x001EC434
	public LevelData GetCurrentLevelData()
	{
		while (this._index >= this._playingLevels.Count)
		{
			this.AddLevelInQueue(this._index, this._filterCachedLevels);
		}
		return GameData.Instance.GetLevelById(this._playingLevels[this._index]);
	}

	// Token: 0x060069D0 RID: 27088 RVA: 0x001EE28C File Offset: 0x001EC48C
	public DragonData GetCurrentDragonData()
	{
		return this._playingDragons[this._index];
	}

	// Token: 0x060069D1 RID: 27089 RVA: 0x001EE2A0 File Offset: 0x001EC4A0
	public SkinsDragon GetCurrentSkinData()
	{
		return this._playingSkins[this._index];
	}

	// Token: 0x060069D2 RID: 27090 RVA: 0x001EE2B4 File Offset: 0x001EC4B4
	public LevelData GetNextLevelData()
	{
		while (this._index + 1 >= this._playingLevels.Count)
		{
			this.AddLevelInQueue(this._index + 1, this._filterCachedLevels);
		}
		return GameData.Instance.GetLevelById(this._playingLevels[this._index + 1]);
	}

	// Token: 0x060069D3 RID: 27091 RVA: 0x001EE310 File Offset: 0x001EC510
	public void SetDeathSource(string deathSource)
	{
		this._deathSource = deathSource;
	}

	// Token: 0x060069D4 RID: 27092 RVA: 0x001EE31C File Offset: 0x001EC51C
	private void AddLevelInQueue(int seriesSelector, bool filterRequired)
	{
		if (MicroSeriesUserState.AdminAutomaticDebug)
		{
			List<LevelData> allLevels = GameData.Instance.LevelsMicro.GetAllLevels();
			this.SetLevelInList(allLevels[seriesSelector % allLevels.Count].Id);
			return;
		}
		if (MicroSeriesUserState.AdminForceMicroLevel != -1)
		{
			this.SetLevelInList(MicroSeriesUserState.AdminForceMicroLevel);
			return;
		}
		LevelData.Difficulty difficulty;
		if (seriesSelector < this._serieBase.Count)
		{
			difficulty = this._serieBase[seriesSelector];
		}
		else
		{
			difficulty = this._serieLoop[(seriesSelector - this._serieBase.Count) % this._serieLoop.Count];
		}
		switch (difficulty)
		{
		case LevelData.Difficulty.EASY:
			this.AddLevelRandomly(this._levelsEasy, this._levelsPlayed[LevelData.Difficulty.EASY], filterRequired);
			break;
		case LevelData.Difficulty.MEDIUM:
			this.AddLevelRandomly(this._levelsMedium, this._levelsPlayed[LevelData.Difficulty.MEDIUM], filterRequired);
			break;
		case LevelData.Difficulty.HARD:
			this.AddLevelRandomly(this._levelsHard, this._levelsPlayed[LevelData.Difficulty.HARD], filterRequired);
			break;
		case LevelData.Difficulty.EXPERT:
			this.AddLevelRandomly(this._levelsExpert, this._levelsPlayed[LevelData.Difficulty.EXPERT], filterRequired);
			break;
		}
		this._filterCachedLevels = false;
	}

	// Token: 0x060069D5 RID: 27093 RVA: 0x001EE458 File Offset: 0x001EC658
	private void AddLevelRandomly(List<int> levelIds, List<int> levelsPlayed, bool filterCachedLevels)
	{
		if (levelsPlayed == null)
		{
			levelsPlayed = new List<int>();
		}
		if (levelsPlayed.Count >= levelIds.Count)
		{
			levelsPlayed.Clear();
		}
		List<int> list = new List<int>(levelIds);
		if (filterCachedLevels)
		{
			foreach (int num in levelIds)
			{
				LevelData levelById = GameData.Instance.GetLevelById(GAMEMODE.MICRO_SERIES, num);
				if (levelById == null)
				{
					list.Remove(num);
				}
				else if (!DownloadManager.Instance.IsAssetCached(DownloadManager.Instance.AddBundleSuffix(levelById.SceneName)))
				{
					list.Remove(num);
				}
			}
		}
		foreach (int item in levelsPlayed)
		{
			if (list.Contains(item))
			{
				list.Remove(item);
			}
		}
		if (list.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, list.Count);
			int num2 = list[index];
			this.SetLevelInList(num2);
			if (!levelsPlayed.Contains(num2))
			{
				levelsPlayed.Add(num2);
			}
		}
		else
		{
			int index2 = UnityEngine.Random.Range(0, levelIds.Count);
			int num3 = levelIds[index2];
			this.SetLevelInList(num3);
			if (!levelsPlayed.Contains(num3))
			{
				levelsPlayed.Add(num3);
			}
		}
	}

	// Token: 0x060069D6 RID: 27094 RVA: 0x001EE608 File Offset: 0x001EC808
	private void SetLevelInList(int levelId)
	{
		this._playingLevels.Add(levelId);
		LevelData levelById = GameData.Instance.GetLevelById(levelId);
		DragonData dragonData = MicroSeriesUserState.ChoseAndGetDragonToPlay(levelById);
		SkinsDragon skinsDragon = MicroSeriesUserState.ChooseAndGetSkinId(levelById, dragonData);
		this._playingDragons.Add(dragonData);
		this._playingSkins.Add(skinsDragon);
		GameObject gameObject = UnityEngine.Object.Instantiate(ResourcesEx.Load(dragonData.PrefabName)) as GameObject;
		gameObject.name = "PreloadDragon_" + skinsDragon.Name;
		gameObject.SetActive(false);
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		SkinEffect component = gameObject.GetComponent<SkinEffect>();
		if (component != null)
		{
			component.LoadDefaultShader = true;
			component.ApplySkin(dragonData.Id, skinsDragon.SkinID, 1);
		}
		this._dragonPreloading.Enqueue(gameObject);
		if (this._dragonPreloading.Count > 2)
		{
			UnityEngine.Object.Destroy(this._dragonPreloading.Peek());
			this._dragonPreloading.Dequeue();
		}
	}

	// Token: 0x060069D7 RID: 27095 RVA: 0x001EE6F8 File Offset: 0x001EC8F8
	public void LevelCompleted(int coinsCollected)
	{
		this._coinsCollected += coinsCollected;
		this._index++;
		if (this.IsCompleted())
		{
			UserState.Instance.MicroSerieFinished();
		}
	}

	// Token: 0x060069D8 RID: 27096 RVA: 0x001EE72C File Offset: 0x001EC92C
	private void RewardSpawned()
	{
		this._rewardsSpawned++;
	}

	// Token: 0x060069D9 RID: 27097 RVA: 0x001EE73C File Offset: 0x001EC93C
	public void LifeLost(int coinsCollected)
	{
		this._coinsCollected += coinsCollected;
		this._lives--;
		if (this.IsFailed())
		{
			UserState.Instance.MicroSerieFinished();
		}
	}

	// Token: 0x060069DA RID: 27098 RVA: 0x001EE770 File Offset: 0x001EC970
	public bool IsCompleted()
	{
		return false;
	}

	// Token: 0x060069DB RID: 27099 RVA: 0x001EE774 File Offset: 0x001EC974
	public bool IsFailed()
	{
		return this._lives <= 0;
	}

	// Token: 0x060069DC RID: 27100 RVA: 0x001EE784 File Offset: 0x001EC984
	public void WaypointCleared(int waypoint)
	{
		this.RewardSpawned();
		this._waypointsCleared++;
		this._whichWaypointsCleared.Add(waypoint);
		UserState.Instance.WaypointCleared(waypoint);
	}

	// Token: 0x060069DD RID: 27101 RVA: 0x001EE7B4 File Offset: 0x001EC9B4
	private void LoadSeries()
	{
		string asString = GameData.Instance.GetGlobalMicroSeriesByKey("serie_base").AsString;
		string asString2 = GameData.Instance.GetGlobalMicroSeriesByKey("serie_loop").AsString;
		string[] array = asString.Split(new char[]
		{
			','
		});
		string[] array2 = asString2.Split(new char[]
		{
			','
		});
		this._serieBase = new List<LevelData.Difficulty>();
		this._serieLoop = new List<LevelData.Difficulty>();
		for (int i = 0; i < array.Length; i++)
		{
			LevelData.Difficulty item = (LevelData.Difficulty)((int)Enum.Parse(typeof(LevelData.Difficulty), array[i]));
			this._serieBase.Add(item);
		}
		for (int j = 0; j < array2.Length; j++)
		{
			LevelData.Difficulty item2 = (LevelData.Difficulty)((int)Enum.Parse(typeof(LevelData.Difficulty), array2[j]));
			this._serieLoop.Add(item2);
		}
	}

	// Token: 0x060069DE RID: 27102 RVA: 0x001EE8A4 File Offset: 0x001ECAA4
	private void FillLevelDifficulties()
	{
		this._levelsEasy = GameData.Instance.GetLevelsIdsMicroByDifficulty(LevelData.Difficulty.EASY);
		this._levelsMedium = GameData.Instance.GetLevelsIdsMicroByDifficulty(LevelData.Difficulty.MEDIUM);
		this._levelsHard = GameData.Instance.GetLevelsIdsMicroByDifficulty(LevelData.Difficulty.HARD);
		this._levelsExpert = GameData.Instance.GetLevelsIdsMicroByDifficulty(LevelData.Difficulty.EXPERT);
	}

	// Token: 0x060069DF RID: 27103 RVA: 0x001EE8F8 File Offset: 0x001ECAF8
	private static DragonData ChoseAndGetDragonToPlay(LevelData ld)
	{
		List<DragonData> list = new List<DragonData>();
		List<DragonOverrideData> dragonOverrides = ld.GetDragonOverrides();
		if (dragonOverrides != null && dragonOverrides.Count > 0)
		{
			for (int i = 0; i < dragonOverrides.Count; i++)
			{
				list.Add(GameData.Instance.GetDragonById(dragonOverrides[i].DragonId));
			}
		}
		if (list.Count == 0)
		{
			List<SpecialSkillData> playableSpecialSkills = ld.GetPlayableSpecialSkills();
			foreach (SpecialSkillData skd in playableSpecialSkills)
			{
				List<DragonData> dragonsWithSkill = GameData.Instance.GetDragonsWithSkill(skd);
				foreach (DragonData dragonData in dragonsWithSkill)
				{
					if (dragonData.Available && dragonData.IsPremium)
					{
						list.Add(dragonData);
					}
				}
			}
		}
		if (list.Count > 0)
		{
			return list[UnityEngine.Random.Range(0, list.Count)];
		}
		Debug.LogError("Could not find any dragon matching the caracteristics in the micro level, returning default");
		return GameData.Instance.GetDragonById(UserState.Instance.CurrentDragonID);
	}

	// Token: 0x060069E0 RID: 27104 RVA: 0x001EEA74 File Offset: 0x001ECC74
	private static SkinsDragon ChooseAndGetSkinId(LevelData ld, DragonData dragon)
	{
		List<DragonOverrideData> dragonOverrides = ld.GetDragonOverrides();
		if (dragonOverrides != null && dragonOverrides.Count > 0)
		{
			List<SkinsDragon> list = new List<SkinsDragon>();
			for (int i = 0; i < dragonOverrides.Count; i++)
			{
				if (dragon.Id == dragonOverrides[i].DragonId)
				{
					list.Add(GameData.Instance.GetDragonSkinByDragonIdAndSkinId(dragonOverrides[i].DragonId, dragonOverrides[i].SkinId));
				}
			}
			if (list.Count > 0)
			{
				return list[UnityEngine.Random.Range(0, list.Count)];
			}
		}
		return GameData.Instance.GetDragonSkinByDragonIdAndSkinId(dragon.Id, 0);
	}

	// Token: 0x040059ED RID: 23021
	public static bool AdminAutomaticDebug;

	// Token: 0x040059EE RID: 23022
	public static int AdminForceMicroLevel = -1;

	// Token: 0x040059EF RID: 23023
	private List<int> _levelsEasy;

	// Token: 0x040059F0 RID: 23024
	private List<int> _levelsMedium;

	// Token: 0x040059F1 RID: 23025
	private List<int> _levelsHard;

	// Token: 0x040059F2 RID: 23026
	private List<int> _levelsExpert;

	// Token: 0x040059F3 RID: 23027
	private List<int> _playingLevels;

	// Token: 0x040059F4 RID: 23028
	private Dictionary<LevelData.Difficulty, List<int>> _levelsPlayed;

	// Token: 0x040059F5 RID: 23029
	private List<LevelData.Difficulty> _serieBase;

	// Token: 0x040059F6 RID: 23030
	private List<LevelData.Difficulty> _serieLoop;

	// Token: 0x040059F7 RID: 23031
	private bool _filterCachedLevels;

	// Token: 0x040059F8 RID: 23032
	private int _index;

	// Token: 0x040059F9 RID: 23033
	private int _lives;

	// Token: 0x040059FA RID: 23034
	private int _numLevels;

	// Token: 0x040059FB RID: 23035
	private int _coinsCollected;

	// Token: 0x040059FC RID: 23036
	private int _rewardsSpawned;

	// Token: 0x040059FD RID: 23037
	private int _waypointsCleared;

	// Token: 0x040059FE RID: 23038
	private List<int> _whichWaypointsCleared;

	// Token: 0x040059FF RID: 23039
	private string _deathSource;

	// Token: 0x04005A00 RID: 23040
	private List<DragonData> _playingDragons;

	// Token: 0x04005A01 RID: 23041
	private List<SkinsDragon> _playingSkins;

	// Token: 0x04005A02 RID: 23042
	private Queue<GameObject> _dragonPreloading;
}
