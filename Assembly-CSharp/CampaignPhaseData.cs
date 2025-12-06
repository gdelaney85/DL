using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000AF7 RID: 2807
public class CampaignPhaseData
{
	// Token: 0x06005308 RID: 21256 RVA: 0x0017E9C4 File Offset: 0x0017CBC4
	public CampaignPhaseData(string id, string name, string image, string levelsId, int order, string nodemap, string campaingNext, int dragonRequired, int dragonUnlocked, int dragonUnlockedLevel, bool unlockedByDefault, bool available, ResourceData reward, ResourceData extraReward, string cardName, List<string> gameModesToUnlock, int defeatBossCrystals, bool isPremium, ResourceData[] costPremiumEpisodes, string[] infoPremiumNodes, Color color, bool showCinematicNodemap, bool isVisible)
	{
		this.Id = id;
		this.Name = name;
		this.Image = image;
		this.LevelsId = levelsId;
		this.Nodemap = nodemap;
		this.CampaingNext = campaingNext;
		this.DragonRequired = dragonRequired;
		this.DragonUnlocked = dragonUnlocked;
		this.DragonUnlockedLevel = dragonUnlockedLevel;
		this.IsUnlockedByDefault = unlockedByDefault;
		this.IsAvailable = available;
		this.Reward = reward;
		this.ExtraReward = extraReward;
		this.CardName = cardName;
		this.GameModesToUnlock = gameModesToUnlock;
		this.Order = order;
		this.DefeatBossCrystals = defeatBossCrystals;
		this.IsPremium = isPremium;
		this.CostPremiumEpisodes = costPremiumEpisodes;
		this.InfoPremiumEpisodes = infoPremiumNodes;
		this.CrystalColor = color;
		this.ShowCinematicNodemap = showCinematicNodemap;
		this.IsVisbleEpisode = isVisible;
	}

	// Token: 0x17000930 RID: 2352
	// (get) Token: 0x06005309 RID: 21257 RVA: 0x0017EA8C File Offset: 0x0017CC8C
	// (set) Token: 0x0600530A RID: 21258 RVA: 0x0017EA94 File Offset: 0x0017CC94
	public string Id { get; private set; }

	// Token: 0x17000931 RID: 2353
	// (get) Token: 0x0600530B RID: 21259 RVA: 0x0017EAA0 File Offset: 0x0017CCA0
	// (set) Token: 0x0600530C RID: 21260 RVA: 0x0017EAA8 File Offset: 0x0017CCA8
	public string Name { get; private set; }

	// Token: 0x17000932 RID: 2354
	// (get) Token: 0x0600530D RID: 21261 RVA: 0x0017EAB4 File Offset: 0x0017CCB4
	// (set) Token: 0x0600530E RID: 21262 RVA: 0x0017EABC File Offset: 0x0017CCBC
	public string Image { get; private set; }

	// Token: 0x17000933 RID: 2355
	// (get) Token: 0x0600530F RID: 21263 RVA: 0x0017EAC8 File Offset: 0x0017CCC8
	// (set) Token: 0x06005310 RID: 21264 RVA: 0x0017EAD0 File Offset: 0x0017CCD0
	public string LevelsId { get; private set; }

	// Token: 0x17000934 RID: 2356
	// (get) Token: 0x06005311 RID: 21265 RVA: 0x0017EADC File Offset: 0x0017CCDC
	// (set) Token: 0x06005312 RID: 21266 RVA: 0x0017EAE4 File Offset: 0x0017CCE4
	public string Nodemap { get; private set; }

	// Token: 0x17000935 RID: 2357
	// (get) Token: 0x06005313 RID: 21267 RVA: 0x0017EAF0 File Offset: 0x0017CCF0
	// (set) Token: 0x06005314 RID: 21268 RVA: 0x0017EAF8 File Offset: 0x0017CCF8
	public string CampaingNext { get; private set; }

	// Token: 0x17000936 RID: 2358
	// (get) Token: 0x06005315 RID: 21269 RVA: 0x0017EB04 File Offset: 0x0017CD04
	// (set) Token: 0x06005316 RID: 21270 RVA: 0x0017EB0C File Offset: 0x0017CD0C
	public int DragonRequired { get; private set; }

	// Token: 0x17000937 RID: 2359
	// (get) Token: 0x06005317 RID: 21271 RVA: 0x0017EB18 File Offset: 0x0017CD18
	// (set) Token: 0x06005318 RID: 21272 RVA: 0x0017EB20 File Offset: 0x0017CD20
	public int DragonUnlocked { get; private set; }

	// Token: 0x17000938 RID: 2360
	// (get) Token: 0x06005319 RID: 21273 RVA: 0x0017EB2C File Offset: 0x0017CD2C
	// (set) Token: 0x0600531A RID: 21274 RVA: 0x0017EB34 File Offset: 0x0017CD34
	public int DragonUnlockedLevel { get; private set; }

	// Token: 0x17000939 RID: 2361
	// (get) Token: 0x0600531B RID: 21275 RVA: 0x0017EB40 File Offset: 0x0017CD40
	// (set) Token: 0x0600531C RID: 21276 RVA: 0x0017EB48 File Offset: 0x0017CD48
	public bool IsUnlockedByDefault { get; private set; }

	// Token: 0x1700093A RID: 2362
	// (get) Token: 0x0600531D RID: 21277 RVA: 0x0017EB54 File Offset: 0x0017CD54
	// (set) Token: 0x0600531E RID: 21278 RVA: 0x0017EB5C File Offset: 0x0017CD5C
	public bool IsAvailable { get; private set; }

	// Token: 0x1700093B RID: 2363
	// (get) Token: 0x0600531F RID: 21279 RVA: 0x0017EB68 File Offset: 0x0017CD68
	// (set) Token: 0x06005320 RID: 21280 RVA: 0x0017EB70 File Offset: 0x0017CD70
	public ResourceData Reward { get; private set; }

	// Token: 0x1700093C RID: 2364
	// (get) Token: 0x06005321 RID: 21281 RVA: 0x0017EB7C File Offset: 0x0017CD7C
	// (set) Token: 0x06005322 RID: 21282 RVA: 0x0017EB84 File Offset: 0x0017CD84
	public ResourceData ExtraReward { get; private set; }

	// Token: 0x1700093D RID: 2365
	// (get) Token: 0x06005323 RID: 21283 RVA: 0x0017EB90 File Offset: 0x0017CD90
	// (set) Token: 0x06005324 RID: 21284 RVA: 0x0017EB98 File Offset: 0x0017CD98
	public string CardName { get; private set; }

	// Token: 0x1700093E RID: 2366
	// (get) Token: 0x06005325 RID: 21285 RVA: 0x0017EBA4 File Offset: 0x0017CDA4
	// (set) Token: 0x06005326 RID: 21286 RVA: 0x0017EBAC File Offset: 0x0017CDAC
	public List<string> GameModesToUnlock { get; private set; }

	// Token: 0x1700093F RID: 2367
	// (get) Token: 0x06005327 RID: 21287 RVA: 0x0017EBB8 File Offset: 0x0017CDB8
	// (set) Token: 0x06005328 RID: 21288 RVA: 0x0017EBC0 File Offset: 0x0017CDC0
	public int Order { get; private set; }

	// Token: 0x17000940 RID: 2368
	// (get) Token: 0x06005329 RID: 21289 RVA: 0x0017EBCC File Offset: 0x0017CDCC
	// (set) Token: 0x0600532A RID: 21290 RVA: 0x0017EBD4 File Offset: 0x0017CDD4
	public int DefeatBossCrystals { get; private set; }

	// Token: 0x17000941 RID: 2369
	// (get) Token: 0x0600532B RID: 21291 RVA: 0x0017EBE0 File Offset: 0x0017CDE0
	// (set) Token: 0x0600532C RID: 21292 RVA: 0x0017EBE8 File Offset: 0x0017CDE8
	public bool IsPremium { get; private set; }

	// Token: 0x17000942 RID: 2370
	// (get) Token: 0x0600532D RID: 21293 RVA: 0x0017EBF4 File Offset: 0x0017CDF4
	// (set) Token: 0x0600532E RID: 21294 RVA: 0x0017EBFC File Offset: 0x0017CDFC
	public string[] InfoPremiumEpisodes { get; private set; }

	// Token: 0x17000943 RID: 2371
	// (get) Token: 0x0600532F RID: 21295 RVA: 0x0017EC08 File Offset: 0x0017CE08
	// (set) Token: 0x06005330 RID: 21296 RVA: 0x0017EC10 File Offset: 0x0017CE10
	public Color CrystalColor { get; private set; }

	// Token: 0x17000944 RID: 2372
	// (get) Token: 0x06005331 RID: 21297 RVA: 0x0017EC1C File Offset: 0x0017CE1C
	// (set) Token: 0x06005332 RID: 21298 RVA: 0x0017EC24 File Offset: 0x0017CE24
	public bool ShowCinematicNodemap { get; private set; }

	// Token: 0x17000945 RID: 2373
	// (get) Token: 0x06005333 RID: 21299 RVA: 0x0017EC30 File Offset: 0x0017CE30
	// (set) Token: 0x06005334 RID: 21300 RVA: 0x0017EC38 File Offset: 0x0017CE38
	public bool IsVisbleEpisode { get; private set; }

	// Token: 0x17000946 RID: 2374
	// (get) Token: 0x06005335 RID: 21301 RVA: 0x0017EC44 File Offset: 0x0017CE44
	public bool IsPremiumEpisode
	{
		get
		{
			return GameData.Instance.GetGlobalSettingsByKeyBool("premium_episodes", false) && this.IsPremium;
		}
	}

	// Token: 0x040043A5 RID: 17317
	public ResourceData[] CostPremiumEpisodes;
}
