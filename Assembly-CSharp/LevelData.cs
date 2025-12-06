using System;
using System.Collections.Generic;

// Token: 0x02000B3C RID: 2876
public class LevelData
{
	// Token: 0x0600563C RID: 22076 RVA: 0x00187534 File Offset: 0x00185734
	public LevelData(int id, int lvlRequirement, int lvlworld, int lvlNext, bool mainPathNode, bool startNode, bool unlockByDefault, int nodeId, string name, string sceneName, string campaignId, string element3D, List<string> elements3d, bool learnGlide, bool learnAttack, int timeLimit, int timeLimitAlert, string funnel, int goal1, int goal2, int goal3, int keysRequired, string goalTitle, string level_gametype, bool inmortal, string lastVersionRequired, string musicTrack, DragonRequirements dragonRequirements, int minInDangerTryTime, int minFailedLevelInARow)
	{
		this._id = id;
		this._lvlRequirement = lvlRequirement;
		this._lvlNext = lvlNext;
		this._lvlworld = lvlworld;
		this._isMainPathNode = mainPathNode;
		this._isStartNode = startNode;
		this._unlockByDefault = unlockByDefault;
		this._keysRequired = keysRequired;
		this._nodeId = nodeId;
		this._name = name;
		this._sceneName = sceneName;
		this._campaignId = campaignId;
		this._element3D = element3D;
		this._elements3D = elements3d;
		this._learnGlide = learnGlide;
		this._learnAttack = learnAttack;
		this._timeLimit = timeLimit;
		this._timeLimitAlert = timeLimitAlert;
		this._funnel = funnel;
		this._goal1 = goal1;
		this._goal2 = goal2;
		this._goal3 = goal3;
		this._goalTitle = goalTitle;
		this._inmortal = inmortal;
		this._lastVersionRequired = lastVersionRequired;
		this._musicTrack = musicTrack;
		this._dragonRequirements = dragonRequirements;
		this._minInDangerTryTime = minInDangerTryTime;
		this._minFailedLevelInARow = minFailedLevelInARow;
		this._levelGameType = (LevelData.GameType)((!string.IsNullOrEmpty(level_gametype)) ? ((int)Enum.Parse(typeof(LevelData.GameType), level_gametype)) : 0);
	}

	// Token: 0x0600563D RID: 22077 RVA: 0x0018765C File Offset: 0x0018585C
	public LevelData(int id, string sceneName, LevelData.Difficulty difficulty, LevelData.GameType levelGametype, string musicTrack, List<LevelData.PlayableSkill> playableSkills, List<DragonOverrideData> dragonOverrides)
	{
		this._id = id;
		this._sceneName = sceneName;
		this._difficulty = difficulty;
		this._levelGameType = levelGametype;
		this._musicTrack = musicTrack;
		this._playableSkills = playableSkills;
		this._dragonOverrides = dragonOverrides;
	}

	// Token: 0x17000A28 RID: 2600
	// (get) Token: 0x0600563F RID: 22079 RVA: 0x001876A8 File Offset: 0x001858A8
	public int Id
	{
		get
		{
			return this._id;
		}
	}

	// Token: 0x17000A29 RID: 2601
	// (get) Token: 0x06005640 RID: 22080 RVA: 0x001876B0 File Offset: 0x001858B0
	public int lvlRequirement
	{
		get
		{
			return this._lvlRequirement;
		}
	}

	// Token: 0x17000A2A RID: 2602
	// (get) Token: 0x06005641 RID: 22081 RVA: 0x001876B8 File Offset: 0x001858B8
	public int LvlNext
	{
		get
		{
			return this._lvlNext;
		}
	}

	// Token: 0x17000A2B RID: 2603
	// (get) Token: 0x06005642 RID: 22082 RVA: 0x001876C0 File Offset: 0x001858C0
	public int lvlworld
	{
		get
		{
			return this._lvlworld;
		}
	}

	// Token: 0x17000A2C RID: 2604
	// (get) Token: 0x06005643 RID: 22083 RVA: 0x001876C8 File Offset: 0x001858C8
	public int DownloadPriority
	{
		get
		{
			return this._nodeId;
		}
	}

	// Token: 0x17000A2D RID: 2605
	// (get) Token: 0x06005644 RID: 22084 RVA: 0x001876D0 File Offset: 0x001858D0
	public int KeysRequired
	{
		get
		{
			return this._keysRequired;
		}
	}

	// Token: 0x17000A2E RID: 2606
	// (get) Token: 0x06005645 RID: 22085 RVA: 0x001876D8 File Offset: 0x001858D8
	public int NodeId
	{
		get
		{
			return this._nodeId;
		}
	}

	// Token: 0x17000A2F RID: 2607
	// (get) Token: 0x06005646 RID: 22086 RVA: 0x001876E0 File Offset: 0x001858E0
	public string Name
	{
		get
		{
			return this._name;
		}
	}

	// Token: 0x17000A30 RID: 2608
	// (get) Token: 0x06005647 RID: 22087 RVA: 0x001876E8 File Offset: 0x001858E8
	public string SceneName
	{
		get
		{
			return this._sceneName;
		}
	}

	// Token: 0x17000A31 RID: 2609
	// (get) Token: 0x06005648 RID: 22088 RVA: 0x001876F0 File Offset: 0x001858F0
	public string CampaignId
	{
		get
		{
			return this._campaignId;
		}
	}

	// Token: 0x17000A32 RID: 2610
	// (get) Token: 0x06005649 RID: 22089 RVA: 0x001876F8 File Offset: 0x001858F8
	public string Element3D
	{
		get
		{
			return this._element3D;
		}
	}

	// Token: 0x17000A33 RID: 2611
	// (get) Token: 0x0600564A RID: 22090 RVA: 0x00187700 File Offset: 0x00185900
	public List<string> Elements3D
	{
		get
		{
			return this._elements3D;
		}
	}

	// Token: 0x17000A34 RID: 2612
	// (get) Token: 0x0600564B RID: 22091 RVA: 0x00187708 File Offset: 0x00185908
	public bool LearnGlide
	{
		get
		{
			return this._learnGlide;
		}
	}

	// Token: 0x17000A35 RID: 2613
	// (get) Token: 0x0600564C RID: 22092 RVA: 0x00187710 File Offset: 0x00185910
	public bool LearnAttack
	{
		get
		{
			return this._learnAttack;
		}
	}

	// Token: 0x17000A36 RID: 2614
	// (get) Token: 0x0600564D RID: 22093 RVA: 0x00187718 File Offset: 0x00185918
	public int TimeLimit
	{
		get
		{
			return this._timeLimit;
		}
	}

	// Token: 0x17000A37 RID: 2615
	// (get) Token: 0x0600564E RID: 22094 RVA: 0x00187720 File Offset: 0x00185920
	public int TimeLimitAlert
	{
		get
		{
			return this._timeLimitAlert;
		}
	}

	// Token: 0x17000A38 RID: 2616
	// (get) Token: 0x0600564F RID: 22095 RVA: 0x00187728 File Offset: 0x00185928
	public string Funnel
	{
		get
		{
			return this._funnel;
		}
	}

	// Token: 0x17000A39 RID: 2617
	// (get) Token: 0x06005650 RID: 22096 RVA: 0x00187730 File Offset: 0x00185930
	public int Goal1
	{
		get
		{
			return this._goal1;
		}
	}

	// Token: 0x17000A3A RID: 2618
	// (get) Token: 0x06005651 RID: 22097 RVA: 0x00187738 File Offset: 0x00185938
	public int Goal2
	{
		get
		{
			return this._goal2;
		}
	}

	// Token: 0x17000A3B RID: 2619
	// (get) Token: 0x06005652 RID: 22098 RVA: 0x00187740 File Offset: 0x00185940
	public int Goal3
	{
		get
		{
			return this._goal3;
		}
	}

	// Token: 0x17000A3C RID: 2620
	// (get) Token: 0x06005653 RID: 22099 RVA: 0x00187748 File Offset: 0x00185948
	public string GoalTitle
	{
		get
		{
			return this._goalTitle;
		}
	}

	// Token: 0x17000A3D RID: 2621
	// (get) Token: 0x06005655 RID: 22101 RVA: 0x0018775C File Offset: 0x0018595C
	// (set) Token: 0x06005654 RID: 22100 RVA: 0x00187750 File Offset: 0x00185950
	public LevelData.GameType LevelGameType
	{
		get
		{
			return this._levelGameType;
		}
		set
		{
			this._levelGameType = value;
		}
	}

	// Token: 0x17000A3E RID: 2622
	// (get) Token: 0x06005656 RID: 22102 RVA: 0x00187764 File Offset: 0x00185964
	public bool IsSceneDownloadRequired
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000A3F RID: 2623
	// (get) Token: 0x06005657 RID: 22103 RVA: 0x00187768 File Offset: 0x00185968
	public string LastVersionRequired
	{
		get
		{
			return this._lastVersionRequired;
		}
	}

	// Token: 0x17000A40 RID: 2624
	// (get) Token: 0x06005658 RID: 22104 RVA: 0x00187770 File Offset: 0x00185970
	public string MusicTrack
	{
		get
		{
			return this._musicTrack;
		}
	}

	// Token: 0x17000A41 RID: 2625
	// (get) Token: 0x06005659 RID: 22105 RVA: 0x00187778 File Offset: 0x00185978
	public bool Inmortal
	{
		get
		{
			return this._inmortal;
		}
	}

	// Token: 0x17000A42 RID: 2626
	// (get) Token: 0x0600565A RID: 22106 RVA: 0x00187780 File Offset: 0x00185980
	public bool IsStartNode
	{
		get
		{
			return this._isStartNode;
		}
	}

	// Token: 0x17000A43 RID: 2627
	// (get) Token: 0x0600565B RID: 22107 RVA: 0x00187788 File Offset: 0x00185988
	public bool IsNormalNode
	{
		get
		{
			return this._isMainPathNode;
		}
	}

	// Token: 0x17000A44 RID: 2628
	// (get) Token: 0x0600565C RID: 22108 RVA: 0x00187790 File Offset: 0x00185990
	public bool IsBossNode
	{
		get
		{
			return this._levelGameType == LevelData.GameType.BOSS;
		}
	}

	// Token: 0x17000A45 RID: 2629
	// (get) Token: 0x0600565D RID: 22109 RVA: 0x0018779C File Offset: 0x0018599C
	public bool IsUnlockedByDefault
	{
		get
		{
			return this._unlockByDefault;
		}
	}

	// Token: 0x17000A46 RID: 2630
	// (get) Token: 0x0600565E RID: 22110 RVA: 0x001877A4 File Offset: 0x001859A4
	public DragonRequirements DragonRequirements
	{
		get
		{
			return this._dragonRequirements;
		}
	}

	// Token: 0x17000A47 RID: 2631
	// (get) Token: 0x0600565F RID: 22111 RVA: 0x001877AC File Offset: 0x001859AC
	public bool IsKeysRequired
	{
		get
		{
			return this.KeysRequired > 0;
		}
	}

	// Token: 0x17000A48 RID: 2632
	// (get) Token: 0x06005660 RID: 22112 RVA: 0x001877B8 File Offset: 0x001859B8
	public LevelData.Difficulty Dificulty
	{
		get
		{
			return this._difficulty;
		}
	}

	// Token: 0x17000A49 RID: 2633
	// (get) Token: 0x06005661 RID: 22113 RVA: 0x001877C0 File Offset: 0x001859C0
	public int MinInDangerTryTime
	{
		get
		{
			return this._minInDangerTryTime;
		}
	}

	// Token: 0x17000A4A RID: 2634
	// (get) Token: 0x06005662 RID: 22114 RVA: 0x001877C8 File Offset: 0x001859C8
	public int MinFailedLevelInARow
	{
		get
		{
			return this._minFailedLevelInARow;
		}
	}

	// Token: 0x06005663 RID: 22115 RVA: 0x001877D0 File Offset: 0x001859D0
	public List<SpecialSkillData> GetPlayableSpecialSkills()
	{
		List<SpecialSkillData> list = new List<SpecialSkillData>();
		foreach (LevelData.PlayableSkill playableSkill in this._playableSkills)
		{
			SpecialSkillData specialSkillByName = GameData.Instance.GetSpecialSkillByName(playableSkill.ToString());
			if (specialSkillByName != null)
			{
				list.Add(specialSkillByName);
			}
		}
		return list;
	}

	// Token: 0x06005664 RID: 22116 RVA: 0x0018785C File Offset: 0x00185A5C
	public List<DragonOverrideData> GetDragonOverrides()
	{
		return this._dragonOverrides;
	}

	// Token: 0x06005665 RID: 22117 RVA: 0x00187864 File Offset: 0x00185A64
	public int GetSumOfCoinRewards(int currentPlayerStarNumber, int newStarGainedNumber)
	{
		int num = 0;
		foreach (int num2 in this.GetCoinRewardsForStarData(currentPlayerStarNumber, newStarGainedNumber))
		{
			num += num2;
		}
		return num;
	}

	// Token: 0x06005666 RID: 22118 RVA: 0x0018789C File Offset: 0x00185A9C
	public int[] GetCoinRewardsForStarData(int currentPlayerStarNumber, int newStarGainedNumber)
	{
		int[] array = new int[4];
		for (int i = currentPlayerStarNumber; i <= newStarGainedNumber; i++)
		{
			array[i] = this.GetCoinRewardForStarWithNumber();
		}
		return array;
	}

	// Token: 0x06005667 RID: 22119 RVA: 0x001878CC File Offset: 0x00185ACC
	public int GetCoinRewardForStarWithNumber()
	{
		return 0;
	}

	// Token: 0x06005668 RID: 22120 RVA: 0x001878D0 File Offset: 0x00185AD0
	public int GetRequirementByStart()
	{
		return 0;
	}

	// Token: 0x06005669 RID: 22121 RVA: 0x001878D4 File Offset: 0x00185AD4
	public bool CanBeLoadedByVersion()
	{
		return double.Parse(this._lastVersionRequired) <= double.Parse(GlobalAppData.Version);
	}

	// Token: 0x040046A3 RID: 18083
	public const int InvalidId = -1;

	// Token: 0x040046A4 RID: 18084
	public const int FirstId = 0;

	// Token: 0x040046A5 RID: 18085
	private const int kMaxStarsNumber = 3;

	// Token: 0x040046A6 RID: 18086
	public static string BossMusicName = "dp_1022_boss_music";

	// Token: 0x040046A7 RID: 18087
	private int _id;

	// Token: 0x040046A8 RID: 18088
	private int _lvlRequirement;

	// Token: 0x040046A9 RID: 18089
	private int _lvlworld;

	// Token: 0x040046AA RID: 18090
	private int _lvlNext;

	// Token: 0x040046AB RID: 18091
	private int _keysRequired;

	// Token: 0x040046AC RID: 18092
	private string _name;

	// Token: 0x040046AD RID: 18093
	private string _sceneName;

	// Token: 0x040046AE RID: 18094
	private string _campaignId;

	// Token: 0x040046AF RID: 18095
	private int _nodeId;

	// Token: 0x040046B0 RID: 18096
	private string _element3D;

	// Token: 0x040046B1 RID: 18097
	private List<string> _elements3D;

	// Token: 0x040046B2 RID: 18098
	private bool _isMainPathNode;

	// Token: 0x040046B3 RID: 18099
	private bool _isStartNode;

	// Token: 0x040046B4 RID: 18100
	private bool _unlockByDefault;

	// Token: 0x040046B5 RID: 18101
	private bool _learnGlide;

	// Token: 0x040046B6 RID: 18102
	private bool _learnAttack;

	// Token: 0x040046B7 RID: 18103
	private int _timeLimit;

	// Token: 0x040046B8 RID: 18104
	private int _timeLimitAlert;

	// Token: 0x040046B9 RID: 18105
	private string _funnel;

	// Token: 0x040046BA RID: 18106
	private int _goal1;

	// Token: 0x040046BB RID: 18107
	private int _goal2;

	// Token: 0x040046BC RID: 18108
	private int _goal3;

	// Token: 0x040046BD RID: 18109
	private string _goalTitle;

	// Token: 0x040046BE RID: 18110
	private Treasure _award;

	// Token: 0x040046BF RID: 18111
	private LevelData.GameType _levelGameType;

	// Token: 0x040046C0 RID: 18112
	private bool _inmortal;

	// Token: 0x040046C1 RID: 18113
	private string _lastVersionRequired;

	// Token: 0x040046C2 RID: 18114
	private string _musicTrack;

	// Token: 0x040046C3 RID: 18115
	private DragonRequirements _dragonRequirements;

	// Token: 0x040046C4 RID: 18116
	private LevelData.Difficulty _difficulty;

	// Token: 0x040046C5 RID: 18117
	private List<LevelData.PlayableSkill> _playableSkills;

	// Token: 0x040046C6 RID: 18118
	private List<DragonOverrideData> _dragonOverrides;

	// Token: 0x040046C7 RID: 18119
	private int _minInDangerTryTime;

	// Token: 0x040046C8 RID: 18120
	private int _minFailedLevelInARow;

	// Token: 0x02000B3D RID: 2877
	public enum GameType
	{
		// Token: 0x040046CA RID: 18122
		NORMAL,
		// Token: 0x040046CB RID: 18123
		LATERAL,
		// Token: 0x040046CC RID: 18124
		COLLECT_FRUITS,
		// Token: 0x040046CD RID: 18125
		COLLECT_ENEMIES,
		// Token: 0x040046CE RID: 18126
		RACE,
		// Token: 0x040046CF RID: 18127
		BONUS,
		// Token: 0x040046D0 RID: 18128
		TIME_ATTACK,
		// Token: 0x040046D1 RID: 18129
		AUTOSCROLL,
		// Token: 0x040046D2 RID: 18130
		BOSS,
		// Token: 0x040046D3 RID: 18131
		REWARD,
		// Token: 0x040046D4 RID: 18132
		MULTIPLAYER_GRINDING,
		// Token: 0x040046D5 RID: 18133
		DRAGON_GRINDING,
		// Token: 0x040046D6 RID: 18134
		MICRO,
		// Token: 0x040046D7 RID: 18135
		NONE
	}

	// Token: 0x02000B3E RID: 2878
	public enum Difficulty
	{
		// Token: 0x040046D9 RID: 18137
		EASY,
		// Token: 0x040046DA RID: 18138
		MEDIUM,
		// Token: 0x040046DB RID: 18139
		HARD,
		// Token: 0x040046DC RID: 18140
		EXPERT,
		// Token: 0x040046DD RID: 18141
		NONE
	}

	// Token: 0x02000B3F RID: 2879
	public enum PlayableSkill
	{
		// Token: 0x040046DF RID: 18143
		NONE = -1,
		// Token: 0x040046E0 RID: 18144
		GLIDE,
		// Token: 0x040046E1 RID: 18145
		WALL_CLIMB,
		// Token: 0x040046E2 RID: 18146
		WALL_JUMP,
		// Token: 0x040046E3 RID: 18147
		FLAP_WINGS,
		// Token: 0x040046E4 RID: 18148
		CLAW,
		// Token: 0x040046E5 RID: 18149
		STOMP,
		// Token: 0x040046E6 RID: 18150
		DASH
	}
}
