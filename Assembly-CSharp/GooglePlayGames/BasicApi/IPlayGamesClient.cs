using System;
using GooglePlayGames.BasicApi.Events;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.BasicApi.Quests;
using GooglePlayGames.BasicApi.SavedGame;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames.BasicApi
{
	// Token: 0x020000DF RID: 223
	public interface IPlayGamesClient
	{
		// Token: 0x060007CC RID: 1996
		void Authenticate(Action<bool> callback, bool silent);

		// Token: 0x060007CD RID: 1997
		bool IsAuthenticated();

		// Token: 0x060007CE RID: 1998
		void SignOut();

		// Token: 0x060007CF RID: 1999
		string GetToken();

		// Token: 0x060007D0 RID: 2000
		string GetUserId();

		// Token: 0x060007D1 RID: 2001
		void LoadFriends(Action<bool> callback);

		// Token: 0x060007D2 RID: 2002
		string GetUserDisplayName();

		// Token: 0x060007D3 RID: 2003
		string GetAccessToken();

		// Token: 0x060007D4 RID: 2004
		string GetIdToken();

		// Token: 0x060007D5 RID: 2005
		string GetUserEmail();

		// Token: 0x060007D6 RID: 2006
		string GetUserImageUrl();

		// Token: 0x060007D7 RID: 2007
		void GetPlayerStats(Action<CommonStatusCodes, PlayGamesLocalUser.PlayerStats> callback);

		// Token: 0x060007D8 RID: 2008
		void LoadUsers(string[] userIds, Action<IUserProfile[]> callback);

		// Token: 0x060007D9 RID: 2009
		Achievement GetAchievement(string achievementId);

		// Token: 0x060007DA RID: 2010
		void LoadAchievements(Action<Achievement[]> callback);

		// Token: 0x060007DB RID: 2011
		void UnlockAchievement(string achievementId, Action<bool> successOrFailureCalllback);

		// Token: 0x060007DC RID: 2012
		void RevealAchievement(string achievementId, Action<bool> successOrFailureCalllback);

		// Token: 0x060007DD RID: 2013
		void IncrementAchievement(string achievementId, int steps, Action<bool> successOrFailureCalllback);

		// Token: 0x060007DE RID: 2014
		void SetStepsAtLeast(string achId, int steps, Action<bool> callback);

		// Token: 0x060007DF RID: 2015
		void ShowAchievementsUI(Action<UIStatus> callback);

		// Token: 0x060007E0 RID: 2016
		void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan span, Action<UIStatus> callback);

		// Token: 0x060007E1 RID: 2017
		void LoadScores(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, Action<LeaderboardScoreData> callback);

		// Token: 0x060007E2 RID: 2018
		void LoadMoreScores(ScorePageToken token, int rowCount, Action<LeaderboardScoreData> callback);

		// Token: 0x060007E3 RID: 2019
		int LeaderboardMaxResults();

		// Token: 0x060007E4 RID: 2020
		void SubmitScore(string leaderboardId, long score, Action<bool> successOrFailureCalllback);

		// Token: 0x060007E5 RID: 2021
		void SubmitScore(string leaderboardId, long score, string metadata, Action<bool> successOrFailureCalllback);

		// Token: 0x060007E6 RID: 2022
		IRealTimeMultiplayerClient GetRtmpClient();

		// Token: 0x060007E7 RID: 2023
		ITurnBasedMultiplayerClient GetTbmpClient();

		// Token: 0x060007E8 RID: 2024
		ISavedGameClient GetSavedGameClient();

		// Token: 0x060007E9 RID: 2025
		IEventsClient GetEventsClient();

		// Token: 0x060007EA RID: 2026
		IQuestsClient GetQuestsClient();

		// Token: 0x060007EB RID: 2027
		void RegisterInvitationDelegate(InvitationReceivedDelegate invitationDelegate);

		// Token: 0x060007EC RID: 2028
		IUserProfile[] GetFriends();

		// Token: 0x060007ED RID: 2029
		IntPtr GetApiClient();
	}
}
