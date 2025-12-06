using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Events;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.BasicApi.Nearby;
using GooglePlayGames.BasicApi.Quests;
using GooglePlayGames.BasicApi.SavedGame;
using GooglePlayGames.OurUtils;
using UnityEngine;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
	// Token: 0x02000112 RID: 274
	public class PlayGamesPlatform : ISocialPlatform
	{
		// Token: 0x0600092E RID: 2350 RVA: 0x00023B8C File Offset: 0x00021D8C
		private PlayGamesPlatform(PlayGamesClientConfiguration configuration)
		{
			this.mLocalUser = new PlayGamesLocalUser(this);
			this.mConfiguration = configuration;
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x00023BC0 File Offset: 0x00021DC0
		internal PlayGamesPlatform(IPlayGamesClient client)
		{
			this.mClient = Misc.CheckNotNull<IPlayGamesClient>(client);
			this.mLocalUser = new PlayGamesLocalUser(this);
			this.mConfiguration = PlayGamesClientConfiguration.DefaultConfiguration;
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x00023C08 File Offset: 0x00021E08
		public static void InitializeInstance(PlayGamesClientConfiguration configuration)
		{
			if (PlayGamesPlatform.sInstance != null)
			{
				GooglePlayGames.OurUtils.Logger.w("PlayGamesPlatform already initialized. Ignoring this call.");
				return;
			}
			PlayGamesPlatform.sInstance = new PlayGamesPlatform(configuration);
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000932 RID: 2354 RVA: 0x00023C3C File Offset: 0x00021E3C
		public static PlayGamesPlatform Instance
		{
			get
			{
				if (PlayGamesPlatform.sInstance == null)
				{
					GooglePlayGames.OurUtils.Logger.d("Instance was not initialized, using default configuration.");
					PlayGamesPlatform.InitializeInstance(PlayGamesClientConfiguration.DefaultConfiguration);
				}
				return PlayGamesPlatform.sInstance;
			}
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x00023C68 File Offset: 0x00021E68
		public static void InitializeNearby(Action<INearbyConnectionClient> callback)
		{
			Debug.Log("Calling InitializeNearby!");
			if (PlayGamesPlatform.sNearbyConnectionClient == null)
			{
				NearbyConnectionClientFactory.Create(delegate(INearbyConnectionClient client)
				{
					Debug.Log("Nearby Client Created!!");
					PlayGamesPlatform.sNearbyConnectionClient = client;
					if (callback != null)
					{
						callback(client);
					}
					else
					{
						Debug.Log("Initialize Nearby callback is null");
					}
				});
			}
			else if (callback != null)
			{
				Debug.Log("Nearby Already initialized: calling callback directly");
				callback(PlayGamesPlatform.sNearbyConnectionClient);
			}
			else
			{
				Debug.Log("Nearby Already initialized");
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000934 RID: 2356 RVA: 0x00023CE4 File Offset: 0x00021EE4
		public static INearbyConnectionClient Nearby
		{
			get
			{
				if (PlayGamesPlatform.sNearbyConnectionClient == null && !PlayGamesPlatform.sNearbyInitializePending)
				{
					PlayGamesPlatform.sNearbyInitializePending = true;
					PlayGamesPlatform.InitializeNearby(null);
				}
				return PlayGamesPlatform.sNearbyConnectionClient;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x00023D14 File Offset: 0x00021F14
		// (set) Token: 0x06000936 RID: 2358 RVA: 0x00023D1C File Offset: 0x00021F1C
		public static bool DebugLogEnabled
		{
			get
			{
				return GooglePlayGames.OurUtils.Logger.DebugLogEnabled;
			}
			set
			{
				GooglePlayGames.OurUtils.Logger.DebugLogEnabled = value;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000937 RID: 2359 RVA: 0x00023D24 File Offset: 0x00021F24
		public IRealTimeMultiplayerClient RealTime
		{
			get
			{
				return this.mClient.GetRtmpClient();
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000938 RID: 2360 RVA: 0x00023D34 File Offset: 0x00021F34
		public ITurnBasedMultiplayerClient TurnBased
		{
			get
			{
				return this.mClient.GetTbmpClient();
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000939 RID: 2361 RVA: 0x00023D44 File Offset: 0x00021F44
		public ISavedGameClient SavedGame
		{
			get
			{
				return this.mClient.GetSavedGameClient();
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600093A RID: 2362 RVA: 0x00023D54 File Offset: 0x00021F54
		public IEventsClient Events
		{
			get
			{
				return this.mClient.GetEventsClient();
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600093B RID: 2363 RVA: 0x00023D64 File Offset: 0x00021F64
		public IQuestsClient Quests
		{
			get
			{
				return this.mClient.GetQuestsClient();
			}
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x00023D74 File Offset: 0x00021F74
		public IntPtr GetApiClient()
		{
			return this.mClient.GetApiClient();
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x00023D84 File Offset: 0x00021F84
		public static PlayGamesPlatform Activate()
		{
			GooglePlayGames.OurUtils.Logger.d("Activating PlayGamesPlatform.");
			Social.Active = PlayGamesPlatform.Instance;
			GooglePlayGames.OurUtils.Logger.d("PlayGamesPlatform activated: " + Social.Active);
			return PlayGamesPlatform.Instance;
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x00023DB4 File Offset: 0x00021FB4
		public void AddIdMapping(string fromId, string toId)
		{
			this.mIdMap[fromId] = toId;
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x00023DC4 File Offset: 0x00021FC4
		public void Authenticate(Action<bool> callback)
		{
			this.Authenticate(callback, false);
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x00023DD0 File Offset: 0x00021FD0
		public void Authenticate(Action<bool> callback, bool silent)
		{
			if (this.mClient == null)
			{
				GooglePlayGames.OurUtils.Logger.d("Creating platform-specific Play Games client.");
				this.mClient = PlayGamesClientFactory.GetPlatformPlayGamesClient(this.mConfiguration);
			}
			this.mClient.Authenticate(callback, silent);
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x00023E08 File Offset: 0x00022008
		public void Authenticate(ILocalUser unused, Action<bool> callback)
		{
			this.Authenticate(callback, false);
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x00023E14 File Offset: 0x00022014
		public bool IsAuthenticated()
		{
			return this.mClient != null && this.mClient.IsAuthenticated();
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x00023E30 File Offset: 0x00022030
		public void SignOut()
		{
			if (this.mClient != null)
			{
				this.mClient.SignOut();
			}
			this.mLocalUser = new PlayGamesLocalUser(this);
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x00023E60 File Offset: 0x00022060
		public void LoadUsers(string[] userIds, Action<IUserProfile[]> callback)
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("GetUserId() can only be called after authentication.");
				callback(new IUserProfile[0]);
			}
			this.mClient.LoadUsers(userIds, callback);
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x00023E9C File Offset: 0x0002209C
		public string GetUserId()
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("GetUserId() can only be called after authentication.");
				return "0";
			}
			return this.mClient.GetUserId();
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x00023ED0 File Offset: 0x000220D0
		public string GetIdToken()
		{
			if (this.mClient != null)
			{
				return this.mClient.GetIdToken();
			}
			return null;
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x00023EEC File Offset: 0x000220EC
		public string GetAccessToken()
		{
			if (this.mClient != null)
			{
				return this.mClient.GetAccessToken();
			}
			return null;
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x00023F08 File Offset: 0x00022108
		public string GetUserEmail()
		{
			if (this.mClient != null)
			{
				return this.mClient.GetUserEmail();
			}
			return null;
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x00023F24 File Offset: 0x00022124
		public void GetPlayerStats(Action<CommonStatusCodes, PlayGamesLocalUser.PlayerStats> callback)
		{
			if (this.mClient != null && this.mClient.IsAuthenticated())
			{
				this.mClient.GetPlayerStats(callback);
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.e("GetPlayerStats can only be called after authentication.");
				callback(CommonStatusCodes.SignInRequired, null);
			}
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x00023F70 File Offset: 0x00022170
		public GooglePlayGames.BasicApi.Achievement GetAchievement(string achievementId)
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("GetAchievement can only be called after authentication.");
				return null;
			}
			return this.mClient.GetAchievement(achievementId);
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x00023F98 File Offset: 0x00022198
		public string GetUserDisplayName()
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("GetUserDisplayName can only be called after authentication.");
				return string.Empty;
			}
			return this.mClient.GetUserDisplayName();
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x00023FCC File Offset: 0x000221CC
		public string GetUserImageUrl()
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("GetUserImageUrl can only be called after authentication.");
				return null;
			}
			return this.mClient.GetUserImageUrl();
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x00023FFC File Offset: 0x000221FC
		public void ReportProgress(string achievementID, double progress, Action<bool> callback)
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("ReportProgress can only be called after authentication.");
				if (callback != null)
				{
					callback(false);
				}
				return;
			}
			GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
			{
				"ReportProgress, ",
				achievementID,
				", ",
				progress
			}));
			achievementID = this.MapId(achievementID);
			if (progress < 1E-06)
			{
				GooglePlayGames.OurUtils.Logger.d("Progress 0.00 interpreted as request to reveal.");
				this.mClient.RevealAchievement(achievementID, callback);
				return;
			}
			int num = 0;
			int num2 = 0;
			GooglePlayGames.BasicApi.Achievement achievement = this.mClient.GetAchievement(achievementID);
			bool flag;
			if (achievement == null)
			{
				GooglePlayGames.OurUtils.Logger.w("Unable to locate achievement " + achievementID);
				GooglePlayGames.OurUtils.Logger.w("As a quick fix, assuming it's standard.");
				flag = false;
			}
			else
			{
				flag = achievement.IsIncremental;
				num = achievement.CurrentSteps;
				num2 = achievement.TotalSteps;
				GooglePlayGames.OurUtils.Logger.d("Achievement is " + ((!flag) ? "STANDARD" : "INCREMENTAL"));
				if (flag)
				{
					GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
					{
						"Current steps: ",
						num,
						"/",
						num2
					}));
				}
			}
			if (flag)
			{
				GooglePlayGames.OurUtils.Logger.d("Progress " + progress + " interpreted as incremental target (approximate).");
				if (progress >= 0.0 && progress <= 1.0)
				{
					GooglePlayGames.OurUtils.Logger.w("Progress " + progress + " is less than or equal to 1. You might be trying to use values in the range of [0,1], while values are expected to be within the range [0,100]. If you are using the latter, you can safely ignore this message.");
				}
				int num3 = (int)(progress / 100.0 * (double)num2);
				int num4 = num3 - num;
				GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
				{
					"Target steps: ",
					num3,
					", cur steps:",
					num
				}));
				GooglePlayGames.OurUtils.Logger.d("Steps to increment: " + num4);
				if (num4 >= 0)
				{
					this.mClient.IncrementAchievement(achievementID, num4, callback);
				}
			}
			else if (progress >= 100.0)
			{
				GooglePlayGames.OurUtils.Logger.d("Progress " + progress + " interpreted as UNLOCK.");
				this.mClient.UnlockAchievement(achievementID, callback);
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.d("Progress " + progress + " not enough to unlock non-incremental achievement.");
			}
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x00024260 File Offset: 0x00022460
		public void IncrementAchievement(string achievementID, int steps, Action<bool> callback)
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("IncrementAchievement can only be called after authentication.");
				if (callback != null)
				{
					callback(false);
				}
				return;
			}
			GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
			{
				"IncrementAchievement: ",
				achievementID,
				", steps ",
				steps
			}));
			achievementID = this.MapId(achievementID);
			this.mClient.IncrementAchievement(achievementID, steps, callback);
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x000242D4 File Offset: 0x000224D4
		public void SetStepsAtLeast(string achievementID, int steps, Action<bool> callback)
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("SetStepsAtLeast can only be called after authentication.");
				if (callback != null)
				{
					callback(false);
				}
				return;
			}
			GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
			{
				"SetStepsAtLeast: ",
				achievementID,
				", steps ",
				steps
			}));
			achievementID = this.MapId(achievementID);
			this.mClient.SetStepsAtLeast(achievementID, steps, callback);
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x00024348 File Offset: 0x00022548
		public void LoadAchievementDescriptions(Action<IAchievementDescription[]> callback)
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("LoadAchievementDescriptions can only be called after authentication.");
				callback(null);
			}
			this.mClient.LoadAchievements(delegate(GooglePlayGames.BasicApi.Achievement[] ach)
			{
				IAchievementDescription[] array = new IAchievementDescription[ach.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = new PlayGamesAchievement(ach[i]);
				}
				callback(array);
			});
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x0002439C File Offset: 0x0002259C
		public void LoadAchievements(Action<IAchievement[]> callback)
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("LoadAchievements can only be called after authentication.");
				callback(null);
			}
			this.mClient.LoadAchievements(delegate(GooglePlayGames.BasicApi.Achievement[] ach)
			{
				IAchievement[] array = new IAchievement[ach.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = new PlayGamesAchievement(ach[i]);
				}
				callback(array);
			});
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x000243F0 File Offset: 0x000225F0
		public IAchievement CreateAchievement()
		{
			return new PlayGamesAchievement();
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x000243F8 File Offset: 0x000225F8
		public void ReportScore(long score, string board, Action<bool> callback)
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("ReportScore can only be called after authentication.");
				if (callback != null)
				{
					callback(false);
				}
				return;
			}
			GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
			{
				"ReportScore: score=",
				score,
				", board=",
				board
			}));
			string leaderboardId = this.MapId(board);
			this.mClient.SubmitScore(leaderboardId, score, callback);
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x0002446C File Offset: 0x0002266C
		public void ReportScore(long score, string board, string metadata, Action<bool> callback)
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("ReportScore can only be called after authentication.");
				if (callback != null)
				{
					callback(false);
				}
				return;
			}
			GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
			{
				"ReportScore: score=",
				score,
				", board=",
				board,
				" metadata=",
				metadata
			}));
			string leaderboardId = this.MapId(board);
			this.mClient.SubmitScore(leaderboardId, score, metadata, callback);
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x000244F0 File Offset: 0x000226F0
		public void LoadScores(string leaderboardId, Action<IScore[]> callback)
		{
			this.LoadScores(leaderboardId, LeaderboardStart.PlayerCentered, this.mClient.LeaderboardMaxResults(), LeaderboardCollection.Public, LeaderboardTimeSpan.AllTime, delegate(LeaderboardScoreData scoreData)
			{
				callback(scoreData.Scores);
			});
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x0002452C File Offset: 0x0002272C
		public void LoadScores(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, Action<LeaderboardScoreData> callback)
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("LoadScores can only be called after authentication.");
				callback(new LeaderboardScoreData(leaderboardId, ResponseStatus.NotAuthorized));
				return;
			}
			this.mClient.LoadScores(leaderboardId, start, rowCount, collection, timeSpan, callback);
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x00024574 File Offset: 0x00022774
		public void LoadMoreScores(ScorePageToken token, int rowCount, Action<LeaderboardScoreData> callback)
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("LoadMoreScores can only be called after authentication.");
				callback(new LeaderboardScoreData(token.LeaderboardId, ResponseStatus.NotAuthorized));
				return;
			}
			this.mClient.LoadMoreScores(token, rowCount, callback);
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x000245B8 File Offset: 0x000227B8
		public ILeaderboard CreateLeaderboard()
		{
			return new PlayGamesLeaderboard(this.mDefaultLbUi);
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x000245C8 File Offset: 0x000227C8
		public void ShowAchievementsUI()
		{
			this.ShowAchievementsUI(null);
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x000245D4 File Offset: 0x000227D4
		public void ShowAchievementsUI(Action<UIStatus> callback)
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("ShowAchievementsUI can only be called after authentication.");
				return;
			}
			GooglePlayGames.OurUtils.Logger.d("ShowAchievementsUI callback is " + callback);
			this.mClient.ShowAchievementsUI(callback);
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x00024614 File Offset: 0x00022814
		public void ShowLeaderboardUI()
		{
			GooglePlayGames.OurUtils.Logger.d("ShowLeaderboardUI with default ID");
			this.ShowLeaderboardUI(this.MapId(this.mDefaultLbUi), null);
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x00024634 File Offset: 0x00022834
		public void ShowLeaderboardUI(string lbId)
		{
			if (lbId != null)
			{
				lbId = this.MapId(lbId);
			}
			this.mClient.ShowLeaderboardUI(lbId, LeaderboardTimeSpan.AllTime, null);
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x00024654 File Offset: 0x00022854
		public void ShowLeaderboardUI(string lbId, Action<UIStatus> callback)
		{
			this.ShowLeaderboardUI(lbId, LeaderboardTimeSpan.AllTime, callback);
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x00024660 File Offset: 0x00022860
		public void ShowLeaderboardUI(string lbId, LeaderboardTimeSpan span, Action<UIStatus> callback)
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("ShowLeaderboardUI can only be called after authentication.");
				callback(UIStatus.NotAuthorized);
				return;
			}
			GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
			{
				"ShowLeaderboardUI, lbId=",
				lbId,
				" callback is ",
				callback
			}));
			this.mClient.ShowLeaderboardUI(lbId, span, callback);
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x000246C4 File Offset: 0x000228C4
		public void SetDefaultLeaderboardForUI(string lbid)
		{
			GooglePlayGames.OurUtils.Logger.d("SetDefaultLeaderboardForUI: " + lbid);
			if (lbid != null)
			{
				lbid = this.MapId(lbid);
			}
			this.mDefaultLbUi = lbid;
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x000246F8 File Offset: 0x000228F8
		public void LoadFriends(ILocalUser user, Action<bool> callback)
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("LoadFriends can only be called after authentication.");
				if (callback != null)
				{
					callback(false);
				}
			}
			this.mClient.LoadFriends(callback);
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x00024734 File Offset: 0x00022934
		public void LoadScores(ILeaderboard board, Action<bool> callback)
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.e("LoadScores can only be called after authentication.");
				if (callback != null)
				{
					callback(false);
				}
			}
			LeaderboardTimeSpan timeSpan;
			switch (board.timeScope)
			{
			case TimeScope.Today:
				timeSpan = LeaderboardTimeSpan.Daily;
				break;
			case TimeScope.Week:
				timeSpan = LeaderboardTimeSpan.Weekly;
				break;
			case TimeScope.AllTime:
				timeSpan = LeaderboardTimeSpan.AllTime;
				break;
			default:
				timeSpan = LeaderboardTimeSpan.AllTime;
				break;
			}
			((PlayGamesLeaderboard)board).loading = true;
			GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
			{
				"LoadScores, board=",
				board,
				" callback is ",
				callback
			}));
			this.mClient.LoadScores(board.id, LeaderboardStart.PlayerCentered, (board.range.count <= 0) ? this.mClient.LeaderboardMaxResults() : board.range.count, (board.userScope != UserScope.FriendsOnly) ? LeaderboardCollection.Public : LeaderboardCollection.Social, timeSpan, delegate(LeaderboardScoreData scoreData)
			{
				this.HandleLoadingScores((PlayGamesLeaderboard)board, scoreData, callback);
			});
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x00024884 File Offset: 0x00022A84
		internal void HandleLoadingScores(PlayGamesLeaderboard board, LeaderboardScoreData scoreData, Action<bool> callback)
		{
			bool flag = board.SetFromData(scoreData);
			if (flag && !board.HasAllScores() && scoreData.NextPageToken != null)
			{
				int rowCount = board.range.count - board.ScoreCount;
				this.mClient.LoadMoreScores(scoreData.NextPageToken, rowCount, delegate(LeaderboardScoreData nextScoreData)
				{
					this.HandleLoadingScores(board, nextScoreData, callback);
				});
			}
			else
			{
				callback(flag);
			}
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x0002492C File Offset: 0x00022B2C
		public bool GetLoading(ILeaderboard board)
		{
			return board != null && board.loading;
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000964 RID: 2404 RVA: 0x00024940 File Offset: 0x00022B40
		public ILocalUser localUser
		{
			get
			{
				return this.mLocalUser;
			}
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x00024948 File Offset: 0x00022B48
		public void RegisterInvitationDelegate(InvitationReceivedDelegate deleg)
		{
			this.mClient.RegisterInvitationDelegate(deleg);
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x00024958 File Offset: 0x00022B58
		private string MapId(string id)
		{
			if (id == null)
			{
				return null;
			}
			if (this.mIdMap.ContainsKey(id))
			{
				string text = this.mIdMap[id];
				GooglePlayGames.OurUtils.Logger.d("Mapping alias " + id + " to ID " + text);
				return text;
			}
			return id;
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x000249A4 File Offset: 0x00022BA4
		internal IUserProfile[] GetFriends()
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.d("Cannot get friends when not authenticated!");
				return new IUserProfile[0];
			}
			return this.mClient.GetFriends();
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x000249D0 File Offset: 0x00022BD0
		public string GetToken()
		{
			return this.mClient.GetToken();
		}

		// Token: 0x040007B3 RID: 1971
		private static volatile PlayGamesPlatform sInstance;

		// Token: 0x040007B4 RID: 1972
		private readonly PlayGamesClientConfiguration mConfiguration;

		// Token: 0x040007B5 RID: 1973
		private PlayGamesLocalUser mLocalUser;

		// Token: 0x040007B6 RID: 1974
		private IPlayGamesClient mClient;

		// Token: 0x040007B7 RID: 1975
		private static volatile bool sNearbyInitializePending;

		// Token: 0x040007B8 RID: 1976
		private static volatile INearbyConnectionClient sNearbyConnectionClient;

		// Token: 0x040007B9 RID: 1977
		private string mDefaultLbUi;

		// Token: 0x040007BA RID: 1978
		private Dictionary<string, string> mIdMap = new Dictionary<string, string>();
	}
}
