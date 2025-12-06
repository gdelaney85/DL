using System;
using System.Collections.Generic;
using SocialPoint.Base;
using SocialPoint.Utils;
using UnityEngine;
using UnityEngine.SocialPlatforms;
using UnityEngine.SocialPlatforms.GameCenter;

namespace SocialPoint.Social
{
	// Token: 0x0200057F RID: 1407
	public class UnityGameCenter : IGameCenter
	{
		// Token: 0x0600306F RID: 12399 RVA: 0x000D58C4 File Offset: 0x000D3AC4
		public UnityGameCenter(bool playerVerification = true)
		{
			this._friends = new List<GameCenterUser>();
			this._user = new GameCenterUser(string.Empty, string.Empty, string.Empty, GameCenterUser.AgeGroup.Unknown);
			this.ShowLoginWindow = false;
			this.State = UnityGameCenter.States.LoggedOut;
			this.PlayerVerification = playerVerification;
		}

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06003071 RID: 12401 RVA: 0x000D5920 File Offset: 0x000D3B20
		public override GameCenterUser User
		{
			get
			{
				return this._user;
			}
		}

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x06003072 RID: 12402 RVA: 0x000D5928 File Offset: 0x000D3B28
		// (set) Token: 0x06003073 RID: 12403 RVA: 0x000D5930 File Offset: 0x000D3B30
		public Dictionary<string, double> Achievements { get; private set; }

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x06003074 RID: 12404 RVA: 0x000D593C File Offset: 0x000D3B3C
		// (set) Token: 0x06003075 RID: 12405 RVA: 0x000D5944 File Offset: 0x000D3B44
		public bool ShowLoginWindow { get; private set; }

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x06003076 RID: 12406 RVA: 0x000D5950 File Offset: 0x000D3B50
		// (set) Token: 0x06003077 RID: 12407 RVA: 0x000D5958 File Offset: 0x000D3B58
		public bool PlayerVerification { get; private set; }

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06003078 RID: 12408 RVA: 0x000D5964 File Offset: 0x000D3B64
		// (set) Token: 0x06003079 RID: 12409 RVA: 0x000D596C File Offset: 0x000D3B6C
		public UnityGameCenter.States State
		{
			get
			{
				return this._state;
			}
			private set
			{
				if (this._state != value)
				{
					this._state = value;
					base.NotifyStateChanged();
				}
			}
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x0600307A RID: 12410 RVA: 0x000D5988 File Offset: 0x000D3B88
		public override List<GameCenterUser> Friends
		{
			get
			{
				return this._friends;
			}
		}

		// Token: 0x0600307B RID: 12411 RVA: 0x000D5990 File Offset: 0x000D3B90
		private void LoginFinish(Error err, ErrorDelegate cbk = null)
		{
			if (!Error.IsNullOrEmpty(err))
			{
				this.State = UnityGameCenter.States.Error;
			}
			else
			{
				this.State = UnityGameCenter.States.LoggedIn;
			}
			if (cbk != null)
			{
				cbk(err);
			}
			base.TrackLoginEndEvent(this.GetLoginSessionUID(), this.State.ToString());
			this.ClearLoginSessionUID();
		}

		// Token: 0x0600307C RID: 12412 RVA: 0x000D59EC File Offset: 0x000D3BEC
		private void LoginLoadPlayerData(ErrorDelegate cbk = null)
		{
			if (!Social.Active.localUser.authenticated)
			{
				this._friends.Clear();
				this._user = new GameCenterUser(string.Empty, string.Empty, string.Empty, GameCenterUser.AgeGroup.Unknown);
				this.State = UnityGameCenter.States.LoggedOut;
				if (cbk != null)
				{
					cbk(new Error("Could not login."));
				}
			}
			else
			{
				GameCenterUser gameCenterUser = new GameCenterUser(Social.Active.localUser.id, Social.Active.localUser.userName, Social.Active.localUser.userName, (!Social.Active.localUser.underage) ? GameCenterUser.AgeGroup.Adult : GameCenterUser.AgeGroup.Underage);
				if (this._user != gameCenterUser)
				{
					this.State = UnityGameCenter.States.LoggingIn;
				}
				this._user = gameCenterUser;
				if (cbk != null)
				{
					cbk(null);
				}
			}
		}

		// Token: 0x0600307D RID: 12413 RVA: 0x000D5AD0 File Offset: 0x000D3CD0
		private void LoginDownloadFriends(ErrorDelegate cbk, bool initial = true)
		{
			if ((Social.Active.localUser.friends == null || Social.Active.localUser.friends.Length == 0) && initial)
			{
				Social.Active.localUser.LoadFriends(delegate(bool success)
				{
					if (success)
					{
						this.LoginDownloadFriends(cbk, false);
					}
					else if (cbk != null)
					{
						cbk(new Error("Could not load friends."));
					}
				});
				return;
			}
			if (Social.Active.localUser.friends.Length > 0)
			{
				this.Friends.Clear();
				for (int i = 0; i < Social.Active.localUser.friends.Length; i++)
				{
					if (Social.Active.localUser.friends[i] != null && Social.Active.localUser.friends[i] is IUserProfile)
					{
						IUserProfile userProfile = Social.Active.localUser.friends[i];
						this.Friends.Add(new GameCenterUser(userProfile.id, userProfile.userName, userProfile.userName, GameCenterUser.AgeGroup.Unknown));
					}
				}
			}
			if (cbk != null)
			{
				cbk(null);
			}
		}

		// Token: 0x0600307E RID: 12414 RVA: 0x000D5C00 File Offset: 0x000D3E00
		private void DoUpdateAchievement(GameCenterAchievement achi, GameCenterAchievementDelegate cbk = null)
		{
			GKAchievementReporter.ReportAchievement(achi.Id, 100f, true);
		}

		// Token: 0x0600307F RID: 12415 RVA: 0x000D5C14 File Offset: 0x000D3E14
		private void DownloadAchievements(ErrorDelegate cbk)
		{
			if (this.Achievements != null)
			{
				if (cbk != null)
				{
					cbk(null);
				}
				return;
			}
			Social.LoadAchievements(delegate(IAchievement[] achievements)
			{
				if (achievements != null)
				{
					this.Achievements = new Dictionary<string, double>();
					for (int i = 0; i < achievements.Length; i++)
					{
						if (achievements[i] != null && achievements[i] is IAchievement)
						{
							IAchievement achievement = achievements[i];
							this.Achievements.Add(achievement.id, achievement.percentCompleted);
						}
					}
					Debug.Log("Got " + achievements.Length + " achievement instances");
					string text = "My achievements:\n";
					foreach (IAchievement achievement2 in achievements)
					{
						string text2 = text;
						text = string.Concat(new object[]
						{
							text2,
							"\t",
							achievement2.id,
							" ",
							achievement2.percentCompleted,
							" ",
							achievement2.completed,
							" ",
							achievement2.lastReportedDate,
							"\n"
						});
					}
					Debug.Log(text);
				}
				else
				{
					Debug.Log("No achievements returned");
				}
				if (cbk != null)
				{
					Error err = null;
					if (this.Achievements == null)
					{
						err = new Error("Could not download achievements.");
					}
					cbk(err);
				}
			});
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06003080 RID: 12416 RVA: 0x000D5C6C File Offset: 0x000D3E6C
		public override bool IsConnected
		{
			get
			{
				return this.State == UnityGameCenter.States.LoggedIn;
			}
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06003081 RID: 12417 RVA: 0x000D5C78 File Offset: 0x000D3E78
		public override bool IsConnecting
		{
			get
			{
				return this.State == UnityGameCenter.States.LoggingIn;
			}
		}

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06003082 RID: 12418 RVA: 0x000D5C84 File Offset: 0x000D3E84
		public override bool HasError
		{
			get
			{
				return this.State == UnityGameCenter.States.Error;
			}
		}

		// Token: 0x06003083 RID: 12419 RVA: 0x000D5C90 File Offset: 0x000D3E90
		public override void Login(ErrorDelegate cbk)
		{
			Social.Active = new GameCenterPlatform();
			Error err;
			if (this.State != UnityGameCenter.States.LoggedOut && this.State != UnityGameCenter.States.Error)
			{
				if (cbk != null)
				{
					if (this.State == UnityGameCenter.States.LoggingIn)
					{
						err = new Error("Currently logging in.");
					}
					else
					{
						err = new Error("Invalid game center state.");
					}
					cbk(err);
				}
				return;
			}
			this.CreateLoginSessionUID();
			base.TrackLoginStartEvent(this.GetLoginSessionUID());
			this.State = UnityGameCenter.States.LoggingIn;
			Social.Active.localUser.Authenticate(delegate(bool success)
			{
				if (success)
				{
					this.LoginLoadPlayerData(delegate(Error err)
					{
						if (!Error.IsNullOrEmpty(err))
						{
							this.LoginFinish(err, cbk);
						}
						else
						{
							this.LoginDownloadFriends(delegate(Error err2)
							{
								if (!Error.IsNullOrEmpty(err2))
								{
									this.LoginFinish(err2, cbk);
								}
								else
								{
									this.DownloadAchievements(delegate(Error err3)
									{
										this.LoginFinish(err3, cbk);
									});
								}
							}, true);
						}
					});
				}
				else
				{
					this.LoginFinish(new Error("Could not login"), cbk);
				}
			});
		}

		// Token: 0x06003084 RID: 12420 RVA: 0x000D5D48 File Offset: 0x000D3F48
		public override void UpdateScore(GameCenterScore score, GameCenterScoreDelegate cbk = null)
		{
			if (this.State != UnityGameCenter.States.LoggedIn)
			{
				if (cbk != null)
				{
					cbk(score, new Error("GameCenter is not logged in"));
				}
				return;
			}
			Social.Active.ReportScore(score.Value, score.Category, delegate(bool success)
			{
				if (cbk != null)
				{
					Error err = null;
					if (!success)
					{
						err = new Error(string.Format("Could not update score in '{0}'.", score.Category));
					}
					cbk(score, err);
				}
			});
		}

		// Token: 0x06003085 RID: 12421 RVA: 0x000D5DC8 File Offset: 0x000D3FC8
		public override void ResetAchievements(ErrorDelegate cbk = null)
		{
			if (this.State != UnityGameCenter.States.LoggedIn)
			{
				if (cbk != null)
				{
					cbk(new Error("GameCenter is not logged in"));
				}
				return;
			}
			GameCenterPlatform.ResetAllAchievements(delegate(bool success)
			{
				Debug.Log("Hemos reseteado los achievements " + success);
				if (cbk != null)
				{
					Error err = null;
					if (!success)
					{
						err = new Error("Could not reset achievements.");
					}
					cbk(err);
				}
			});
		}

		// Token: 0x06003086 RID: 12422 RVA: 0x000D5E20 File Offset: 0x000D4020
		public override void UpdateAchievement(GameCenterAchievement achi, GameCenterAchievementDelegate cbk = null)
		{
			if (this.State != UnityGameCenter.States.LoggedIn)
			{
				if (cbk != null)
				{
					cbk(achi, new Error("GameCenter is not logged in"));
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

		// Token: 0x06003087 RID: 12423 RVA: 0x000D5E8C File Offset: 0x000D408C
		public override void LoadPhoto(string userId, uint photoSize, GameCenterPhotoDelegate cbk = null)
		{
			if (this.State != UnityGameCenter.States.LoggedIn)
			{
				if (cbk != null)
				{
					cbk(null, new Error("GameCenter is not logged in"));
				}
				return;
			}
			string tmpFilePath = string.Concat(new string[]
			{
				Application.temporaryCachePath,
				"/",
				UnityGameCenter.PhotosCacheFolder,
				"/",
				userId,
				"_",
				photoSize.ToString(),
				".png"
			});
			Social.Active.LoadUsers(new string[]
			{
				userId
			}, delegate(IUserProfile[] users)
			{
				Error err;
				if (users == null || users.Length == 0)
				{
					err = new Error(string.Format("User with id {0} not found.", userId));
				}
				else
				{
					IUserProfile userProfile = users[0];
					if (userProfile.image != null)
					{
						Texture2D texture2D = UnityEngine.Object.Instantiate<Texture2D>(userProfile.image);
						texture2D.Resize((int)photoSize, (int)photoSize);
						err = ImageUtils.SaveTextureToFile(texture2D, tmpFilePath);
					}
					else
					{
						tmpFilePath = null;
						err = new Error(string.Format("User with id {0} does not have an image.", userId));
					}
				}
				if (cbk != null)
				{
					cbk(tmpFilePath, err);
				}
			});
		}

		// Token: 0x06003088 RID: 12424 RVA: 0x000D5F60 File Offset: 0x000D4160
		private void CreateLoginSessionUID()
		{
			this._loginSessionUID = SocialEventTracker.CreateLoginSessionUID();
		}

		// Token: 0x06003089 RID: 12425 RVA: 0x000D5F70 File Offset: 0x000D4170
		private void ClearLoginSessionUID()
		{
			this._loginSessionUID = string.Empty;
		}

		// Token: 0x0600308A RID: 12426 RVA: 0x000D5F80 File Offset: 0x000D4180
		private string GetLoginSessionUID()
		{
			return this._loginSessionUID;
		}

		// Token: 0x0400220D RID: 8717
		private static readonly string PhotosCacheFolder = "GameCenter";

		// Token: 0x0400220E RID: 8718
		private GameCenterUser _user;

		// Token: 0x0400220F RID: 8719
		private UnityGameCenter.States _state;

		// Token: 0x04002210 RID: 8720
		private List<GameCenterUser> _friends;

		// Token: 0x04002211 RID: 8721
		private string _loginSessionUID;

		// Token: 0x02000580 RID: 1408
		public enum States
		{
			// Token: 0x04002216 RID: 8726
			LoggedIn,
			// Token: 0x04002217 RID: 8727
			LoggingIn,
			// Token: 0x04002218 RID: 8728
			LoggedOut,
			// Token: 0x04002219 RID: 8729
			Error
		}
	}
}
