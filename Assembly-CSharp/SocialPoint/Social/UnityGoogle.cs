using System;
using System.Collections.Generic;
using System.Linq;
using GooglePlayGames;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Quests;
using SocialPoint.Attributes;
using SocialPoint.Base;
using UnityEngine;
using UnityEngine.SocialPlatforms;

namespace SocialPoint.Social
{
	// Token: 0x0200058C RID: 1420
	public class UnityGoogle : MonoBehaviour, IGoogle
	{
		// Token: 0x14000088 RID: 136
		// (add) Token: 0x060030FA RID: 12538 RVA: 0x000D658C File Offset: 0x000D478C
		// (remove) Token: 0x060030FB RID: 12539 RVA: 0x000D65A8 File Offset: 0x000D47A8
		public event GoogleStateChangeDelegate StateChangeEvent;

		// Token: 0x14000089 RID: 137
		// (add) Token: 0x060030FC RID: 12540 RVA: 0x000D65C4 File Offset: 0x000D47C4
		// (remove) Token: 0x060030FD RID: 12541 RVA: 0x000D65E0 File Offset: 0x000D47E0
		public event TrackEventDelegate TrackEvent;

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x060030FE RID: 12542 RVA: 0x000D65FC File Offset: 0x000D47FC
		public List<GoogleUser> Friends
		{
			get
			{
				return this._friends;
			}
		}

		// Token: 0x060030FF RID: 12543 RVA: 0x000D6604 File Offset: 0x000D4804
		public void Login(bool silent, ErrorDelegate cbk = null)
		{
			if (this.IsConnected)
			{
				if (cbk != null)
				{
					cbk(null);
				}
				return;
			}
			this.CreateLoginSessionUID();
			SocialEventTracker.TrackLoginStartEvent(this.GetLoginSessionUID(), "gp", this.TrackEvent);
			this._platform = PlayGamesPlatform.Instance;
			this._loginCallback = cbk;
			this._platform.Authenticate(delegate(bool success)
			{
				this._loginSuccess = success;
				this.DispatchMainThread(new Action(this.UpdateAfterLogin));
			}, silent);
		}

		// Token: 0x06003100 RID: 12544 RVA: 0x000D6670 File Offset: 0x000D4870
		private void UpdateAfterLogin()
		{
			if (this._loginCallback != null)
			{
				this.OnLogin();
			}
		}

		// Token: 0x06003101 RID: 12545 RVA: 0x000D6684 File Offset: 0x000D4884
		private void LoadDescriptionAchievements()
		{
			this._platform.LoadAchievementDescriptions(delegate(IAchievementDescription[] descriptions)
			{
				if (descriptions.Length > 0)
				{
					string text = "Achievement Descriptions:\n";
					foreach (IAchievementDescription achievementDescription in descriptions)
					{
						string text2 = text;
						text = string.Concat(new string[]
						{
							text2,
							"\t",
							achievementDescription.id,
							" ",
							achievementDescription.title,
							" ",
							achievementDescription.unachievedDescription,
							"\n"
						});
					}
				}
			});
		}

		// Token: 0x06003102 RID: 12546 RVA: 0x000D66BC File Offset: 0x000D48BC
		private void OnLogin()
		{
			if (this._loginSuccess)
			{
				if (this._loadDescriptionAchievements)
				{
					this.LoadDescriptionAchievements();
				}
				this.LoginLoadPlayerData(delegate(Error err)
				{
					if (!Error.IsNullOrEmpty(err))
					{
						this.DispatchMainThread(delegate
						{
							this.OnLoginEnd(err, this._loginCallback);
						});
					}
					else
					{
						this.DownloadAchievements(delegate(Error err2)
						{
							this.DispatchMainThread(delegate
							{
								this.OnLoginEnd(err2, this._loginCallback);
							});
						});
					}
				});
			}
			else
			{
				this.DispatchMainThread(delegate
				{
					this.OnLoginEnd(new Error("Cannot connect to Google Play Games"), this._loginCallback);
				});
			}
		}

		// Token: 0x06003103 RID: 12547 RVA: 0x000D6710 File Offset: 0x000D4910
		private void OnLoginEnd(Error err, ErrorDelegate cbk = null)
		{
			if (this.StateChangeEvent != null)
			{
				this.StateChangeEvent();
			}
			if (cbk != null)
			{
				cbk(err);
			}
			string result = UnityGoogle.States.LoggedIn.ToString();
			if (!Error.IsNullOrEmpty(err))
			{
				result = UnityGoogle.States.Error.ToString();
			}
			SocialEventTracker.TrackLoginEndEvent(this.GetLoginSessionUID(), result, "gp", this.TrackEvent);
			this.ClearLoginSessionUID();
			this._loginCallback = null;
		}

		// Token: 0x06003104 RID: 12548 RVA: 0x000D6788 File Offset: 0x000D4988
		private void LoginLoadPlayerData(ErrorDelegate cbk = null)
		{
			ILocalUser localUser = this._platform.localUser;
			if (!localUser.authenticated)
			{
				this._user = null;
				if (cbk != null)
				{
					cbk(new Error("Could not login."));
				}
			}
			else
			{
				this._user = new GoogleUser(localUser.id, localUser.userName, this._platform.GetUserImageUrl(), (!localUser.underage) ? GoogleUser.AgeGroup.Adult : GoogleUser.AgeGroup.Underage);
				this._platform.GetPlayerStats(new Action<CommonStatusCodes, PlayGamesLocalUser.PlayerStats>(this.RetrievePlayerStats));
				this._platform.LoadFriends(this._platform.localUser, delegate(bool bolean)
				{
					this._friends = new List<GoogleUser>();
					IUserProfile[] friends = this._platform.GetFriends();
					foreach (IUserProfile userProfile in friends)
					{
						this._friends.Add(new GoogleUser(userProfile.id, userProfile.userName, string.Empty, GoogleUser.AgeGroup.Unknown));
					}
					if (cbk != null)
					{
						cbk(null);
					}
				});
			}
		}

		// Token: 0x06003105 RID: 12549 RVA: 0x000D685C File Offset: 0x000D4A5C
		public void Logout(ErrorDelegate cbk)
		{
			this._platform.SignOut();
			this._platform = null;
			this._user = null;
			this._achievements = null;
			if (this.StateChangeEvent != null)
			{
				this.StateChangeEvent();
			}
			if (cbk != null)
			{
				cbk(null);
			}
		}

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x06003106 RID: 12550 RVA: 0x000D68AC File Offset: 0x000D4AAC
		public GoogleUser User
		{
			get
			{
				return this._user;
			}
		}

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x06003107 RID: 12551 RVA: 0x000D68B4 File Offset: 0x000D4AB4
		public bool IsConnected
		{
			get
			{
				return this._platform != null && this._platform.IsAuthenticated();
			}
		}

		// Token: 0x06003108 RID: 12552 RVA: 0x000D68D0 File Offset: 0x000D4AD0
		public void ResetAchievement(GoogleAchievement achi, GoogleAchievementDelegate cbk = null)
		{
			if (!this.IsConnected)
			{
				if (cbk != null)
				{
					cbk(achi, new Error("Google is not logged in"));
				}
				return;
			}
			string accessToken = this._platform.GetAccessToken();
			Error err = null;
			if (!string.IsNullOrEmpty(accessToken))
			{
				string url = string.Format("https://www.googleapis.com/games/v1management/achievements/{0}/reset", achi.Id);
				WWWForm wwwform = new WWWForm();
				wwwform.AddField("access_token", this._platform.GetAccessToken());
				WWW www = new WWW(url, wwwform);
				while (!www.isDone)
				{
				}
				if (!string.IsNullOrEmpty(www.error))
				{
					err = new Error(www.error);
				}
			}
			else
			{
				err = new Error("Invalid access token. " + accessToken);
			}
			if (cbk != null)
			{
				cbk(achi, err);
			}
		}

		// Token: 0x06003109 RID: 12553 RVA: 0x000D69A4 File Offset: 0x000D4BA4
		public Texture2D GetUserPhoto(string userID)
		{
			IUserProfile[] friends = this._platform.GetFriends();
			foreach (IUserProfile userProfile in friends)
			{
				if (userProfile.id == userID)
				{
					return userProfile.image;
				}
			}
			return null;
		}

		// Token: 0x0600310A RID: 12554 RVA: 0x000D69F0 File Offset: 0x000D4BF0
		public void UpdateAchievement(GoogleAchievement achi, GoogleAchievementDelegate cbk = null)
		{
			if (!this.IsConnected)
			{
				if (cbk != null)
				{
					cbk(achi, new Error("Google is not logged in"));
				}
				return;
			}
			this.DownloadAchievements(delegate(Error err)
			{
				if (!Error.IsNullOrEmpty(err))
				{
					if (cbk != null)
					{
						cbk(achi, err);
					}
				}
				else
				{
					this.DoUpdateAchievement(achi, cbk);
				}
			});
		}

		// Token: 0x0600310B RID: 12555 RVA: 0x000D6A5C File Offset: 0x000D4C5C
		private void DoUpdateAchievement(GoogleAchievement achi, GoogleAchievementDelegate cbk = null)
		{
			if (this._achievements == null)
			{
				if (cbk != null)
				{
					cbk(achi, new Error("Failed to download the list of existing achievements"));
				}
				return;
			}
			string id = achi.Id;
			GoogleAchievement achievement = this.GetAchievement(id);
			if (achievement != null && !achievement.IsUnlocked)
			{
				int num = achi.CurrentSteps - achievement.CurrentSteps;
				if (num > 0)
				{
					if (achievement.IsIncremental)
					{
						this._platform.IncrementAchievement(id, num, delegate(bool success)
						{
							this._achievements[id] = this.GetAchievement(id);
							if (cbk != null)
							{
								cbk(achi, (!success) ? new Error("Error incrementing achievement steps") : null);
							}
						});
					}
					else
					{
						this._platform.ReportProgress(id, 100.0, delegate(bool success)
						{
							this._achievements[id] = this.GetAchievement(id);
							if (cbk != null)
							{
								cbk(achi, (!success) ? new Error("Error unlocking achievement") : null);
							}
						});
					}
				}
			}
		}

		// Token: 0x0600310C RID: 12556 RVA: 0x000D6B54 File Offset: 0x000D4D54
		public string GetAccessToken()
		{
			return this._platform.GetAccessToken();
		}

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x0600310D RID: 12557 RVA: 0x000D6B64 File Offset: 0x000D4D64
		public IEnumerable<GoogleAchievement> Achievements
		{
			get
			{
				IEnumerable<GoogleAchievement> result;
				if (this._achievements != null)
				{
					IEnumerable<GoogleAchievement> values = this._achievements.Values;
					result = values;
				}
				else
				{
					result = Enumerable.Empty<GoogleAchievement>();
				}
				return result;
			}
		}

		// Token: 0x0600310E RID: 12558 RVA: 0x000D6B94 File Offset: 0x000D4D94
		private GoogleAchievement GetAchievement(string id)
		{
			GooglePlayGames.BasicApi.Achievement achievement = this._platform.GetAchievement(id);
			GoogleAchievement googleAchievement = null;
			if (achievement != null)
			{
				googleAchievement = new GoogleAchievement(achievement.Id, achievement.CurrentSteps);
				googleAchievement.SetInfo(achievement.Name, achievement.Description, achievement.IsUnlocked, achievement.TotalSteps, achievement.IsIncremental, (!achievement.IsUnlocked) ? achievement.RevealedImageUrl : achievement.UnlockedImageUrl);
			}
			return googleAchievement;
		}

		// Token: 0x0600310F RID: 12559 RVA: 0x000D6C0C File Offset: 0x000D4E0C
		private void DownloadAchievements(ErrorDelegate cbk)
		{
			if (this._achievements != null)
			{
				if (cbk != null)
				{
					cbk(null);
				}
				return;
			}
			this._platform.LoadAchievements(delegate(IAchievement[] achievements)
			{
				if (achievements != null)
				{
					this._achievements = new Dictionary<string, GoogleAchievement>();
					foreach (IAchievement achievement in achievements)
					{
						this._achievements.Add(achievement.id, this.GetAchievement(achievement.id));
					}
				}
				if (cbk != null)
				{
					Error err = null;
					if (this._achievements == null)
					{
						err = new Error("Could not download achievements.");
					}
					cbk(err);
				}
			});
		}

		// Token: 0x06003110 RID: 12560 RVA: 0x000D6C68 File Offset: 0x000D4E68
		public void ShowAchievementsUI()
		{
			if (this._platform != null)
			{
				this._platform.ShowAchievementsUI();
			}
		}

		// Token: 0x06003111 RID: 12561 RVA: 0x000D6C80 File Offset: 0x000D4E80
		public void LoadLeaderboard(GoogleLeaderboard ldb, uint rowCount, GoogleLeaderboardDelegate cbk)
		{
			if (!this.IsConnected)
			{
				if (cbk != null)
				{
					cbk(ldb, new Error("Google is not logged in"));
				}
				return;
			}
			this._platform.LoadScores(ldb.Id, (!ldb.PlayerCentered) ? LeaderboardStart.TopScores : LeaderboardStart.PlayerCentered, (int)rowCount, (!ldb.FriendsOnly) ? LeaderboardCollection.Public : LeaderboardCollection.Social, (LeaderboardTimeSpan)ldb.Scope, delegate(LeaderboardScoreData scoredata)
			{
				if (cbk != null)
				{
					if (scoredata.Valid)
					{
						GoogleLeaderboard leaderboard = new GoogleLeaderboard(scoredata.Id, scoredata.Title, scoredata.PlayerScore.value, ldb.FriendsOnly, ldb.PlayerCentered, ldb.Scope);
						Dictionary<string, GoogleLeaderboardScoreEntry> scores = new Dictionary<string, GoogleLeaderboardScoreEntry>();
						foreach (IScore score in scoredata.Scores)
						{
							GoogleLeaderboardScoreEntry googleLeaderboardScoreEntry = new GoogleLeaderboardScoreEntry();
							googleLeaderboardScoreEntry.Score = score.value;
							googleLeaderboardScoreEntry.Rank = (long)score.rank;
							scores.Add(score.userID, googleLeaderboardScoreEntry);
							leaderboard.Scores.Add(googleLeaderboardScoreEntry);
						}
						this._platform.LoadUsers(scores.Keys.ToArray<string>(), delegate(IUserProfile[] users)
						{
							foreach (IUserProfile userProfile in users)
							{
								scores[userProfile.id].Name = userProfile.userName;
							}
							if (cbk != null)
							{
								cbk(leaderboard, null);
							}
						});
					}
					else
					{
						cbk(null, new Error("Couldn't load leaderboad scores"));
					}
				}
			});
		}

		// Token: 0x06003112 RID: 12562 RVA: 0x000D6D38 File Offset: 0x000D4F38
		public void UpdateLeaderboard(GoogleLeaderboard ldb, GoogleLeaderboardDelegate cbk = null)
		{
			if (!this.IsConnected)
			{
				if (cbk != null)
				{
					cbk(ldb, new Error("Google is not logged in"));
				}
				return;
			}
			this._platform.ReportScore(ldb.UserScore, ldb.Id, delegate(bool success)
			{
				if (cbk != null)
				{
					cbk(ldb, (!success) ? new Error("Couldn't update leaderboard") : null);
				}
			});
		}

		// Token: 0x06003113 RID: 12563 RVA: 0x000D6DB8 File Offset: 0x000D4FB8
		public void ShowLeaderboardsUI(string id = null)
		{
			if (this._platform != null)
			{
				this._platform.ShowLeaderboardUI(id);
			}
		}

		// Token: 0x06003114 RID: 12564 RVA: 0x000D6DD4 File Offset: 0x000D4FD4
		public void IncrementEvent(string id, uint quantity = 1U)
		{
			if (this.IsConnected && !string.IsNullOrEmpty(id))
			{
				this._platform.Events.IncrementEvent(id, quantity);
			}
		}

		// Token: 0x06003115 RID: 12565 RVA: 0x000D6E0C File Offset: 0x000D500C
		public void ShowViewQuestsUI(GoogleQuestEventDelegate cbk = null)
		{
			if (!this.IsConnected)
			{
				if (cbk != null)
				{
					cbk(GoogleQuestEvent.Empty, new Error("Google is not logged in"));
				}
				return;
			}
			this._platform.Quests.ShowAllQuestsUI(delegate(QuestUiResult result, IQuest quest, IQuestMilestone milestone)
			{
				if (result != QuestUiResult.UserRequestsQuestAcceptance)
				{
					if (result != QuestUiResult.UserRequestsMilestoneClaiming)
					{
						if (cbk != null)
						{
							cbk(GoogleQuestEvent.Empty, new Error((int)result, "Quest view error: " + result.ToString()));
						}
					}
					else
					{
						this.ClaimMilestone(milestone, cbk);
					}
				}
				else
				{
					this.AcceptQuest(quest, cbk);
				}
			});
		}

		// Token: 0x06003116 RID: 12566 RVA: 0x000D6E7C File Offset: 0x000D507C
		private void AcceptQuest(IQuest toAccept, GoogleQuestEventDelegate cbk = null)
		{
			this._platform.Quests.Accept(toAccept, delegate(QuestAcceptStatus status, IQuest quest)
			{
				if (status != QuestAcceptStatus.Success)
				{
					if (cbk != null)
					{
						cbk(GoogleQuestEvent.Empty, new Error((int)status, "Error accepting quest"));
					}
				}
				else if (cbk != null)
				{
					cbk(GoogleQuestEvent.CreateAcceptEvent(quest.Id), null);
				}
			});
		}

		// Token: 0x06003117 RID: 12567 RVA: 0x000D6EB4 File Offset: 0x000D50B4
		private void ClaimMilestone(IQuestMilestone toClaim, GoogleQuestEventDelegate cbk = null)
		{
			this._platform.Quests.ClaimMilestone(toClaim, delegate(QuestClaimMilestoneStatus status, IQuest quest, IQuestMilestone milestone)
			{
				if (status != QuestClaimMilestoneStatus.Success)
				{
					if (cbk != null)
					{
						cbk(GoogleQuestEvent.Empty, new Error((int)status, "Error claiming quest milestone"));
					}
				}
				else if (cbk != null)
				{
					cbk(GoogleQuestEvent.CreateMilestoneEvent(quest.Id, milestone.Id), null);
				}
			});
		}

		// Token: 0x06003118 RID: 12568 RVA: 0x000D6EEC File Offset: 0x000D50EC
		private void RetrievePlayerStats(CommonStatusCodes statusCode, PlayGamesLocalUser.PlayerStats playerStats)
		{
			if ((statusCode == CommonStatusCodes.Success || statusCode == CommonStatusCodes.SuccessCached) && this.TrackEvent != null)
			{
				AttrDic attrDic = new AttrDic(null);
				AttrDic attrDic2 = new AttrDic(null);
				attrDic.Set("user", attrDic2);
				attrDic2.SetValue("avg_session_length", playerStats.AvgSessonLength);
				attrDic2.SetValue("churn_probability", playerStats.ChurnProbability);
				attrDic2.SetValue("days_since_last_played", playerStats.DaysSinceLastPlayed);
				attrDic2.SetValue("number_purchases", playerStats.NumberOfPurchases);
				attrDic2.SetValue("number_sessions", playerStats.NumOfSessions);
				attrDic2.SetValue("session_percentile", playerStats.SessPercentile);
				attrDic2.SetValue("spend_percentile", playerStats.SpendPercentile);
				attrDic2.SetValue("spend_probability", -1f);
				this.TrackEvent("user.google_player_stats", attrDic, null);
			}
		}

		// Token: 0x06003119 RID: 12569 RVA: 0x000D6FD0 File Offset: 0x000D51D0
		private void LateUpdate()
		{
			this.DispatchPending();
		}

		// Token: 0x0600311A RID: 12570 RVA: 0x000D6FD8 File Offset: 0x000D51D8
		private void DispatchPending()
		{
			if (this._dispatched != null)
			{
				this._dispatched();
				this._dispatched = null;
			}
		}

		// Token: 0x0600311B RID: 12571 RVA: 0x000D6FF8 File Offset: 0x000D51F8
		private void DispatchMainThread(Action action)
		{
			this._dispatched = (Action)Delegate.Combine(this._dispatched, action);
		}

		// Token: 0x0600311C RID: 12572 RVA: 0x000D7014 File Offset: 0x000D5214
		private void CreateLoginSessionUID()
		{
			this._loginSessionUID = SocialEventTracker.CreateLoginSessionUID();
		}

		// Token: 0x0600311D RID: 12573 RVA: 0x000D7024 File Offset: 0x000D5224
		private void ClearLoginSessionUID()
		{
			this._loginSessionUID = string.Empty;
		}

		// Token: 0x0600311E RID: 12574 RVA: 0x000D7034 File Offset: 0x000D5234
		private string GetLoginSessionUID()
		{
			return this._loginSessionUID;
		}

		// Token: 0x04002249 RID: 8777
		private const string AttrKeyAvgSessionLength = "avg_session_length";

		// Token: 0x0400224A RID: 8778
		private const string AttrKeyChurnProbability = "churn_probability";

		// Token: 0x0400224B RID: 8779
		private const string AttrKeyDaysSinceLastPlayed = "days_since_last_played";

		// Token: 0x0400224C RID: 8780
		private const string AttrKeyNumberPurchases = "number_purchases";

		// Token: 0x0400224D RID: 8781
		private const string AttrKeyNumberSessions = "number_sessions";

		// Token: 0x0400224E RID: 8782
		private const string AttrKeySessionPercentile = "session_percentile";

		// Token: 0x0400224F RID: 8783
		private const string AttrKeySpendPercentile = "spend_percentile";

		// Token: 0x04002250 RID: 8784
		private const string AttrKeySpendProbability = "spend_probability";

		// Token: 0x04002251 RID: 8785
		private const string AttrKeyUser = "user";

		// Token: 0x04002252 RID: 8786
		private const string PlayerStatsEventName = "user.google_player_stats";

		// Token: 0x04002253 RID: 8787
		private bool _loadDescriptionAchievements;

		// Token: 0x04002254 RID: 8788
		private GoogleUser _user;

		// Token: 0x04002255 RID: 8789
		private PlayGamesPlatform _platform;

		// Token: 0x04002256 RID: 8790
		private Dictionary<string, GoogleAchievement> _achievements;

		// Token: 0x04002257 RID: 8791
		private bool _loginSuccess;

		// Token: 0x04002258 RID: 8792
		private ErrorDelegate _loginCallback;

		// Token: 0x04002259 RID: 8793
		private List<GoogleUser> _friends;

		// Token: 0x0400225A RID: 8794
		private string _loginSessionUID;

		// Token: 0x0400225B RID: 8795
		private Action _dispatched;

		// Token: 0x0200058D RID: 1421
		public enum States
		{
			// Token: 0x04002260 RID: 8800
			LoggedIn,
			// Token: 0x04002261 RID: 8801
			LoggingIn,
			// Token: 0x04002262 RID: 8802
			LoggedOut,
			// Token: 0x04002263 RID: 8803
			Error
		}
	}
}
