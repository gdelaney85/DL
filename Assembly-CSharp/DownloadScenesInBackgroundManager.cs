using System;
using System.Collections;
using System.Collections.Generic;
using SocialPoint.Utils;
using UnityEngine;

// Token: 0x02000D4C RID: 3404
public class DownloadScenesInBackgroundManager : MonoBehaviour
{
	// Token: 0x17000B65 RID: 2917
	// (get) Token: 0x0600651B RID: 25883 RVA: 0x001DAB28 File Offset: 0x001D8D28
	public static DownloadScenesInBackgroundManager Instance
	{
		get
		{
			if (DownloadScenesInBackgroundManager._instance == null)
			{
				DownloadScenesInBackgroundManager._instance = new GameObject("DownloadScenesInBackgroundManager").AddComponent<DownloadScenesInBackgroundManager>();
				UnityEngine.Object.DontDestroyOnLoad(DownloadScenesInBackgroundManager._instance.gameObject);
			}
			return DownloadScenesInBackgroundManager._instance;
		}
	}

	// Token: 0x0600651C RID: 25884 RVA: 0x001DAB70 File Offset: 0x001D8D70
	private void Awake()
	{
		this.SetEnable(true);
	}

	// Token: 0x0600651D RID: 25885 RVA: 0x001DAB7C File Offset: 0x001D8D7C
	private void Update()
	{
		if (this._enabled && !this._downloading)
		{
			this.PrepareDownload();
		}
	}

	// Token: 0x0600651E RID: 25886 RVA: 0x001DAB9C File Offset: 0x001D8D9C
	private void SetEnable(bool enable)
	{
		this._enabled = enable;
	}

	// Token: 0x0600651F RID: 25887 RVA: 0x001DABA8 File Offset: 0x001D8DA8
	public void Setup(GAMEMODE gameMode, string campaignId, int levelId, bool resetQueue = true)
	{
		this.SetEnable(true);
		this._currentRequest = this.SetupRequest(gameMode, campaignId, levelId, resetQueue, this._currentRequest);
	}

	// Token: 0x06006520 RID: 25888 RVA: 0x001DABD4 File Offset: 0x001D8DD4
	private DownloadScenesInBackgroundManager.SceneBundleRequest SetupRequest(GAMEMODE gameMode, string campaignId, int levelId, bool resetQueue, DownloadScenesInBackgroundManager.SceneBundleRequest defaultRequest)
	{
		bool flag = (!resetQueue) ? (this._currentGameMode != gameMode || this._currentCampaign != campaignId) : (this._queueGameMode != gameMode || this._queueCampaign != campaignId);
		if (flag)
		{
			this.StopDownload();
			this._currentGameMode = gameMode;
			this._currentCampaign = campaignId;
			if (resetQueue)
			{
				this._queueGameMode = gameMode;
				this._queueCampaign = campaignId;
			}
			if (GameData.IsCampaignMode(gameMode))
			{
				LevelData levelById = GameData.Instance.GetLevelById(gameMode, campaignId, levelId);
				if (levelById != null)
				{
					return new DownloadScenesInBackgroundManager.SceneBundleRequest(levelById.Id, levelById.CampaignId, gameMode, true);
				}
			}
			else
			{
				if (gameMode == GAMEMODE.MICRO_SERIES)
				{
					return new DownloadScenesInBackgroundManager.SceneBundleRequest(levelId, string.Empty, gameMode, false);
				}
				if (gameMode == GAMEMODE.MULTIPLAYER)
				{
					return new DownloadScenesInBackgroundManager.SceneBundleRequest(levelId, string.Empty, gameMode, false);
				}
			}
		}
		return defaultRequest;
	}

	// Token: 0x06006521 RID: 25889 RVA: 0x001DACB8 File Offset: 0x001D8EB8
	private DownloadScenesInBackgroundManager.SceneBundleRequest PrepareNextRequest(int levelId, string campaignId)
	{
		if (GameData.IsCampaignMode(this._currentGameMode))
		{
			if (!(this._currentCampaign == this._queueCampaign))
			{
				return this.StartMicroSeriesRequest(LevelData.Difficulty.MEDIUM);
			}
			LevelData levelById = GameData.Instance.GetLevelById(this._currentGameMode, campaignId, levelId);
			if (levelById != null)
			{
				int priority = levelById.DownloadPriority + 1;
				LevelData levelByDownloadPriority = GameData.Instance.GetLevelByDownloadPriority(this._currentGameMode, campaignId, priority);
				if (levelByDownloadPriority != null)
				{
					return new DownloadScenesInBackgroundManager.SceneBundleRequest(levelByDownloadPriority.Id, levelByDownloadPriority.CampaignId, this._currentGameMode, false);
				}
				if (levelById.CampaignId == this._queueCampaign)
				{
					return this.StartNextCampaingRequest();
				}
			}
		}
		else
		{
			if (this._currentGameMode == GAMEMODE.MICRO_SERIES)
			{
				return this.PrepareNextMicroSeriesRequest(this._currentDifficulty);
			}
			if (this._currentGameMode == GAMEMODE.MULTIPLAYER)
			{
				return this.PrepareNextMPRequest(levelId);
			}
		}
		return this.SetupRequest(GAMEMODE.NONE, string.Empty, -1, false, null);
	}

	// Token: 0x06006522 RID: 25890 RVA: 0x001DADAC File Offset: 0x001D8FAC
	private DownloadScenesInBackgroundManager.SceneBundleRequest StartNextCampaingRequest()
	{
		CampaignPhaseData campaign = GameData.Instance.GetCampaign(this._currentGameMode, this._currentCampaign);
		if (campaign != null)
		{
			CampaignPhaseData campaign2 = GameData.Instance.GetCampaign(this._currentGameMode, campaign.CampaingNext);
			if (campaign2 != null)
			{
				LevelData firstLevelInCampaign = GameData.Instance.GetFirstLevelInCampaign(this._currentGameMode, campaign2.Id);
				if (firstLevelInCampaign != null)
				{
					return this.SetupRequest(this._currentGameMode, campaign2.Id, firstLevelInCampaign.Id, false, null);
				}
			}
		}
		return this.StartMicroSeriesRequest(LevelData.Difficulty.MEDIUM);
	}

	// Token: 0x06006523 RID: 25891 RVA: 0x001DAE34 File Offset: 0x001D9034
	private static LevelData.Difficulty GetNextDifficulty(LevelData.Difficulty difficulty)
	{
		switch (difficulty)
		{
		case LevelData.Difficulty.EASY:
			return LevelData.Difficulty.EXPERT;
		case LevelData.Difficulty.MEDIUM:
			return LevelData.Difficulty.HARD;
		case LevelData.Difficulty.HARD:
			return LevelData.Difficulty.EASY;
		case LevelData.Difficulty.EXPERT:
			return LevelData.Difficulty.NONE;
		default:
			return LevelData.Difficulty.NONE;
		}
	}

	// Token: 0x06006524 RID: 25892 RVA: 0x001DAE68 File Offset: 0x001D9068
	private DownloadScenesInBackgroundManager.SceneBundleRequest StartMicroSeriesRequest(LevelData.Difficulty difficulty)
	{
		if (!GameData.Instance.IsGlobalEnabled("download_fast_track", true) || difficulty == LevelData.Difficulty.NONE)
		{
			return this.StartMPRequest();
		}
		this._currentDifficulty = difficulty;
		List<int> levelsIdsMicroByDifficulty = GameData.Instance.GetLevelsIdsMicroByDifficulty(difficulty);
		this._currentMicroSeriesIds = new Queue<int>(levelsIdsMicroByDifficulty.ToArray());
		if (this._currentMicroSeriesIds.Count > 0)
		{
			return this.SetupRequest(GAMEMODE.MICRO_SERIES, difficulty.ToString(), this._currentMicroSeriesIds.Dequeue(), true, null);
		}
		return this.StartMicroSeriesRequest(DownloadScenesInBackgroundManager.GetNextDifficulty(this._currentDifficulty));
	}

	// Token: 0x06006525 RID: 25893 RVA: 0x001DAF00 File Offset: 0x001D9100
	private DownloadScenesInBackgroundManager.SceneBundleRequest PrepareNextMicroSeriesRequest(LevelData.Difficulty difficulty)
	{
		if (this._currentMicroSeriesIds.Count > 0)
		{
			return new DownloadScenesInBackgroundManager.SceneBundleRequest(this._currentMicroSeriesIds.Dequeue(), string.Empty, this._currentGameMode, false);
		}
		return this.StartMicroSeriesRequest(DownloadScenesInBackgroundManager.GetNextDifficulty(difficulty));
	}

	// Token: 0x06006526 RID: 25894 RVA: 0x001DAF48 File Offset: 0x001D9148
	private DownloadScenesInBackgroundManager.SceneBundleRequest StartMPRequest()
	{
		if (GameData.Instance.IsGlobalEnabled("download_mp", true) && UserState.IsValid && UserState.Instance.MultiplayerIsUnlocked())
		{
			LevelMpData firstLevelMpDownloadPriority = GameData.Instance.GetFirstLevelMpDownloadPriority();
			if (firstLevelMpDownloadPriority != null)
			{
				return this.SetupRequest(GAMEMODE.MULTIPLAYER, string.Empty, firstLevelMpDownloadPriority.Id, false, null);
			}
		}
		return this.SetupRequest(GAMEMODE.NONE, string.Empty, -1, false, null);
	}

	// Token: 0x06006527 RID: 25895 RVA: 0x001DAFB8 File Offset: 0x001D91B8
	private DownloadScenesInBackgroundManager.SceneBundleRequest PrepareNextMPRequest(int levelId)
	{
		LevelMpData levelMpById = GameData.Instance.GetLevelMpById(levelId);
		if (levelMpById == null)
		{
			return this.SetupRequest(GAMEMODE.NONE, string.Empty, -1, false, null);
		}
		int priority = levelMpById.DownloadPriority + 1;
		LevelMpData levelMpByDownloadPriority = GameData.Instance.GetLevelMpByDownloadPriority(priority);
		if (levelMpByDownloadPriority != null)
		{
			return new DownloadScenesInBackgroundManager.SceneBundleRequest(levelMpByDownloadPriority.Id, string.Empty, GAMEMODE.MULTIPLAYER, false);
		}
		return this.SetupRequest(GAMEMODE.NONE, string.Empty, -1, false, null);
	}

	// Token: 0x06006528 RID: 25896 RVA: 0x001DB024 File Offset: 0x001D9224
	private void PrepareDownload()
	{
		if (this._currentRequest != null)
		{
			if (this._currentRequest.IsDownloadRequired())
			{
				base.StartCoroutine(this.DownloadSceneBundle());
			}
			else
			{
				this._currentRequest = this.PrepareNextRequest(this._currentRequest.LevelId, this._currentRequest.CampaignId);
			}
		}
	}

	// Token: 0x06006529 RID: 25897 RVA: 0x001DB080 File Offset: 0x001D9280
	private IEnumerator DownloadSceneBundle()
	{
		this._downloading = true;
		for (int i = 0; i < this._currentRequest.Requests.Count; i++)
		{
			DownloadScenesInBackgroundManager.AssetBundleRequest assetBundleRequest = this._currentRequest.Requests[i];
			if (assetBundleRequest.IsDownloadRequired())
			{
				string assetBundleName = assetBundleRequest.AssetBundleName;
				assetBundleRequest.Start();
				yield return base.StartCoroutine(DownloadManager.Instance.WaitDownload(assetBundleName));
				string error = DownloadManager.Instance.GetError(assetBundleName);
				if (error != null)
				{
					yield return base.StartCoroutine(CoroutineUtils.WaitForRealSeconds(60f));
				}
				else
				{
					assetBundleRequest.Finish();
					yield return base.StartCoroutine(CoroutineUtils.WaitForRealSeconds(10f));
				}
			}
		}
		this._downloading = false;
		yield break;
	}

	// Token: 0x0600652A RID: 25898 RVA: 0x001DB09C File Offset: 0x001D929C
	private void StopDownload()
	{
		if (this._downloading)
		{
			base.StopAllCoroutines();
			if (this._currentRequest != null)
			{
				this._currentRequest.Stop();
			}
			this._downloading = false;
		}
	}

	// Token: 0x0600652B RID: 25899 RVA: 0x001DB0D8 File Offset: 0x001D92D8
	public void Stop()
	{
		this.StopDownload();
		this.SetEnable(false);
	}

	// Token: 0x0600652C RID: 25900 RVA: 0x001DB0E8 File Offset: 0x001D92E8
	public void Resume()
	{
		this.SetEnable(true);
	}

	// Token: 0x0600652D RID: 25901 RVA: 0x001DB0F4 File Offset: 0x001D92F4
	private void OnLevelWasLoaded(int level)
	{
		if (GameData.Instance.GameMode == GAMEMODE.EPISODE || GameData.Instance.GameMode == GAMEMODE.NONE)
		{
			this.Resume();
		}
	}

	// Token: 0x040056B9 RID: 22201
	private const string GlobalMPEnabled = "download_mp";

	// Token: 0x040056BA RID: 22202
	private const string GlobalFastTrackEnabled = "download_fast_track";

	// Token: 0x040056BB RID: 22203
	private const float downloadCooldownOnSuccess = 10f;

	// Token: 0x040056BC RID: 22204
	private const float downloadCooldownOnError = 60f;

	// Token: 0x040056BD RID: 22205
	private bool _downloading;

	// Token: 0x040056BE RID: 22206
	private bool _enabled;

	// Token: 0x040056BF RID: 22207
	private string _currentCampaign = string.Empty;

	// Token: 0x040056C0 RID: 22208
	private string _queueCampaign = string.Empty;

	// Token: 0x040056C1 RID: 22209
	private GAMEMODE _currentGameMode = GAMEMODE.NONE;

	// Token: 0x040056C2 RID: 22210
	private GAMEMODE _queueGameMode = GAMEMODE.NONE;

	// Token: 0x040056C3 RID: 22211
	private LevelData.Difficulty _currentDifficulty;

	// Token: 0x040056C4 RID: 22212
	private Queue<int> _currentMicroSeriesIds;

	// Token: 0x040056C5 RID: 22213
	private DownloadScenesInBackgroundManager.SceneBundleRequest _currentRequest;

	// Token: 0x040056C6 RID: 22214
	private static DownloadScenesInBackgroundManager _instance;

	// Token: 0x02000D4D RID: 3405
	private class AssetBundleRequest
	{
		// Token: 0x0600652E RID: 25902 RVA: 0x001DB128 File Offset: 0x001D9328
		public AssetBundleRequest(string assetName)
		{
			this.AssetName = assetName;
			if (string.IsNullOrEmpty(assetName))
			{
				this.Exists = false;
				this.Required = false;
			}
			else
			{
				this.AssetBundleName = DownloadManager.Instance.AddBundleSuffix(assetName);
				this.Exists = DownloadManager.Instance.IsInBundle(assetName);
				this.Required = !DownloadManager.Instance.IsAssetCached(this.AssetBundleName);
			}
		}

		// Token: 0x0600652F RID: 25903 RVA: 0x001DB19C File Offset: 0x001D939C
		public bool IsDownloadRequired()
		{
			return this.Exists && this.Required;
		}

		// Token: 0x06006530 RID: 25904 RVA: 0x001DB1B4 File Offset: 0x001D93B4
		public void Start()
		{
			this.Started = true;
		}

		// Token: 0x06006531 RID: 25905 RVA: 0x001DB1C0 File Offset: 0x001D93C0
		public void Finish()
		{
			this.Required = false;
			this.Started = false;
			DownloadManager.Instance.DisposeWWW(this.AssetBundleName);
		}

		// Token: 0x06006532 RID: 25906 RVA: 0x001DB1E0 File Offset: 0x001D93E0
		public void Stop()
		{
			if (this.Started)
			{
				DownloadManager.Instance.DisposeWWW(this.AssetBundleName);
				this.Started = false;
			}
		}

		// Token: 0x040056C7 RID: 22215
		public string AssetName;

		// Token: 0x040056C8 RID: 22216
		public string AssetBundleName;

		// Token: 0x040056C9 RID: 22217
		public bool Exists;

		// Token: 0x040056CA RID: 22218
		public bool Required;

		// Token: 0x040056CB RID: 22219
		public bool Started;
	}

	// Token: 0x02000D4E RID: 3406
	private class SceneBundleRequest
	{
		// Token: 0x06006533 RID: 25907 RVA: 0x001DB210 File Offset: 0x001D9410
		public SceneBundleRequest(int levelId, string campaignId, GAMEMODE gameMode, bool isFirstLevel)
		{
			this.LevelId = levelId;
			this.CampaignId = campaignId;
			this.GameMode = gameMode;
			this.Requests = new List<DownloadScenesInBackgroundManager.AssetBundleRequest>();
			if (GameData.IsCampaignMode(this.GameMode))
			{
				LevelData levelById = GameData.Instance.GetLevelById(gameMode, campaignId, levelId);
				if (levelById != null)
				{
					if (isFirstLevel)
					{
						this.Requests.Add(new DownloadScenesInBackgroundManager.AssetBundleRequest(DownloadManager.Instance.GetDefinititionImage(GameData.Instance.GetCampaign(gameMode, campaignId).Image)));
					}
					this.Requests.Add(new DownloadScenesInBackgroundManager.AssetBundleRequest(levelById.SceneName));
					string levelAudioResourceName = GameData.Instance.GetLevelAudioResourceName(levelById);
					if (!string.IsNullOrEmpty(levelAudioResourceName))
					{
						this.Requests.Add(new DownloadScenesInBackgroundManager.AssetBundleRequest(levelAudioResourceName));
					}
					if (levelById.LevelGameType == LevelData.GameType.BOSS)
					{
						this.Requests.Add(new DownloadScenesInBackgroundManager.AssetBundleRequest(LevelData.BossMusicName));
					}
				}
			}
			else if (gameMode == GAMEMODE.MICRO_SERIES)
			{
				LevelData levelById2 = GameData.Instance.GetLevelById(gameMode, levelId);
				if (levelById2 != null)
				{
					this.Requests.Add(new DownloadScenesInBackgroundManager.AssetBundleRequest(levelById2.SceneName));
					if (!DownloadScenesInBackgroundManager.SceneBundleRequest._dragonsRequested)
					{
						List<DragonData> availableDragons = GameData.Instance.GetAvailableDragons();
						foreach (DragonData dragonData in availableDragons)
						{
							if (dragonData.IsPremium)
							{
								this.Requests.Add(new DownloadScenesInBackgroundManager.AssetBundleRequest(dragonData.Bundle));
								SkinsDragon dragonSkinByDragonIdAndSkinId = GameData.Instance.GetDragonSkinByDragonIdAndSkinId(dragonData.Id, 0);
								if (dragonSkinByDragonIdAndSkinId != null)
								{
									this.Requests.Add(new DownloadScenesInBackgroundManager.AssetBundleRequest(dragonSkinByDragonIdAndSkinId.Texture));
								}
							}
						}
						DownloadScenesInBackgroundManager.SceneBundleRequest._dragonsRequested = true;
					}
				}
			}
			else if (gameMode == GAMEMODE.MULTIPLAYER)
			{
				LevelMpData levelMpById = GameData.Instance.GetLevelMpById(levelId);
				if (levelMpById != null)
				{
					this.Requests.Add(new DownloadScenesInBackgroundManager.AssetBundleRequest(levelMpById.SceneName));
				}
			}
		}

		// Token: 0x06006535 RID: 25909 RVA: 0x001DB42C File Offset: 0x001D962C
		public bool IsDownloadRequired()
		{
			bool flag = false;
			for (int i = 0; i < this.Requests.Count; i++)
			{
				flag = (flag || this.Requests[i].IsDownloadRequired());
			}
			return flag;
		}

		// Token: 0x06006536 RID: 25910 RVA: 0x001DB474 File Offset: 0x001D9674
		public void Stop()
		{
			for (int i = 0; i < this.Requests.Count; i++)
			{
				this.Requests[i].Stop();
			}
		}

		// Token: 0x040056CC RID: 22220
		public int LevelId;

		// Token: 0x040056CD RID: 22221
		public string CampaignId;

		// Token: 0x040056CE RID: 22222
		public GAMEMODE GameMode;

		// Token: 0x040056CF RID: 22223
		public List<DownloadScenesInBackgroundManager.AssetBundleRequest> Requests;

		// Token: 0x040056D0 RID: 22224
		private static bool _dragonsRequested;
	}
}
