using System;
using GooglePlayGames.BasicApi.Events;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.BasicApi.Quests;
using GooglePlayGames.BasicApi.SavedGame;
using GooglePlayGames.OurUtils;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames.BasicApi
{
	// Token: 0x020000DB RID: 219
	public class DummyClient : IPlayGamesClient
	{
		// Token: 0x0600079E RID: 1950 RVA: 0x000223E4 File Offset: 0x000205E4
		public void Authenticate(Action<bool> callback, bool silent)
		{
			DummyClient.LogUsage();
			if (callback != null)
			{
				callback(false);
			}
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x000223F8 File Offset: 0x000205F8
		public bool IsAuthenticated()
		{
			DummyClient.LogUsage();
			return false;
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x00022400 File Offset: 0x00020600
		public void SignOut()
		{
			DummyClient.LogUsage();
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x00022408 File Offset: 0x00020608
		public string GetAccessToken()
		{
			DummyClient.LogUsage();
			return "DummyAccessToken";
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x00022414 File Offset: 0x00020614
		public string GetIdToken()
		{
			DummyClient.LogUsage();
			return "DummyIdToken";
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x00022420 File Offset: 0x00020620
		public string GetUserId()
		{
			DummyClient.LogUsage();
			return "DummyID";
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x0002242C File Offset: 0x0002062C
		public string GetToken()
		{
			return "DummyToken";
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x00022434 File Offset: 0x00020634
		public string GetUserEmail()
		{
			return string.Empty;
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x0002243C File Offset: 0x0002063C
		public void GetPlayerStats(Action<CommonStatusCodes, PlayGamesLocalUser.PlayerStats> callback)
		{
			DummyClient.LogUsage();
			callback(CommonStatusCodes.ApiNotConnected, new PlayGamesLocalUser.PlayerStats());
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x00022450 File Offset: 0x00020650
		public string GetUserDisplayName()
		{
			DummyClient.LogUsage();
			return "Player";
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x0002245C File Offset: 0x0002065C
		public string GetUserImageUrl()
		{
			DummyClient.LogUsage();
			return null;
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x00022464 File Offset: 0x00020664
		public void LoadUsers(string[] userIds, Action<IUserProfile[]> callback)
		{
			DummyClient.LogUsage();
			if (callback != null)
			{
				callback(null);
			}
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x00022478 File Offset: 0x00020678
		public void LoadAchievements(Action<Achievement[]> callback)
		{
			DummyClient.LogUsage();
			if (callback != null)
			{
				callback(null);
			}
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x0002248C File Offset: 0x0002068C
		public Achievement GetAchievement(string achId)
		{
			DummyClient.LogUsage();
			return null;
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x00022494 File Offset: 0x00020694
		public void UnlockAchievement(string achId, Action<bool> callback)
		{
			DummyClient.LogUsage();
			if (callback != null)
			{
				callback(false);
			}
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x000224A8 File Offset: 0x000206A8
		public void RevealAchievement(string achId, Action<bool> callback)
		{
			DummyClient.LogUsage();
			if (callback != null)
			{
				callback(false);
			}
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x000224BC File Offset: 0x000206BC
		public void IncrementAchievement(string achId, int steps, Action<bool> callback)
		{
			DummyClient.LogUsage();
			if (callback != null)
			{
				callback(false);
			}
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x000224D0 File Offset: 0x000206D0
		public void SetStepsAtLeast(string achId, int steps, Action<bool> callback)
		{
			DummyClient.LogUsage();
			if (callback != null)
			{
				callback(false);
			}
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x000224E4 File Offset: 0x000206E4
		public void ShowAchievementsUI(Action<UIStatus> callback)
		{
			DummyClient.LogUsage();
			if (callback != null)
			{
				callback(UIStatus.VersionUpdateRequired);
			}
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x000224FC File Offset: 0x000206FC
		public void ShowLeaderboardUI(string lbId, LeaderboardTimeSpan span, Action<UIStatus> callback)
		{
			DummyClient.LogUsage();
			if (callback != null)
			{
				callback(UIStatus.VersionUpdateRequired);
			}
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x00022514 File Offset: 0x00020714
		public int LeaderboardMaxResults()
		{
			return 25;
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x00022518 File Offset: 0x00020718
		public void LoadScores(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, Action<LeaderboardScoreData> callback)
		{
			DummyClient.LogUsage();
			if (callback != null)
			{
				callback(new LeaderboardScoreData(leaderboardId, ResponseStatus.LicenseCheckFailed));
			}
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x00022534 File Offset: 0x00020734
		public void LoadMoreScores(ScorePageToken token, int rowCount, Action<LeaderboardScoreData> callback)
		{
			DummyClient.LogUsage();
			if (callback != null)
			{
				callback(new LeaderboardScoreData(token.LeaderboardId, ResponseStatus.LicenseCheckFailed));
			}
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00022554 File Offset: 0x00020754
		public void SubmitScore(string lbId, long score, Action<bool> callback)
		{
			DummyClient.LogUsage();
			if (callback != null)
			{
				callback(false);
			}
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x00022568 File Offset: 0x00020768
		public void SubmitScore(string lbId, long score, string metadata, Action<bool> callback)
		{
			DummyClient.LogUsage();
			if (callback != null)
			{
				callback(false);
			}
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x00022580 File Offset: 0x00020780
		public IRealTimeMultiplayerClient GetRtmpClient()
		{
			DummyClient.LogUsage();
			return null;
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x00022588 File Offset: 0x00020788
		public ITurnBasedMultiplayerClient GetTbmpClient()
		{
			DummyClient.LogUsage();
			return null;
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x00022590 File Offset: 0x00020790
		public ISavedGameClient GetSavedGameClient()
		{
			DummyClient.LogUsage();
			return null;
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x00022598 File Offset: 0x00020798
		public IEventsClient GetEventsClient()
		{
			DummyClient.LogUsage();
			return null;
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x000225A0 File Offset: 0x000207A0
		public IQuestsClient GetQuestsClient()
		{
			DummyClient.LogUsage();
			return null;
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x000225A8 File Offset: 0x000207A8
		public void RegisterInvitationDelegate(InvitationReceivedDelegate deleg)
		{
			DummyClient.LogUsage();
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x000225B0 File Offset: 0x000207B0
		public Invitation GetInvitationFromNotification()
		{
			DummyClient.LogUsage();
			return null;
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x000225B8 File Offset: 0x000207B8
		public bool HasInvitationFromNotification()
		{
			DummyClient.LogUsage();
			return false;
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x000225C0 File Offset: 0x000207C0
		public void LoadFriends(Action<bool> callback)
		{
			DummyClient.LogUsage();
			callback(false);
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x000225D0 File Offset: 0x000207D0
		public IUserProfile[] GetFriends()
		{
			DummyClient.LogUsage();
			return new IUserProfile[0];
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x000225E0 File Offset: 0x000207E0
		public IntPtr GetApiClient()
		{
			DummyClient.LogUsage();
			return IntPtr.Zero;
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x000225EC File Offset: 0x000207EC
		private static void LogUsage()
		{
			Logger.d("Received method call on DummyClient - using stub implementation.");
		}
	}
}
