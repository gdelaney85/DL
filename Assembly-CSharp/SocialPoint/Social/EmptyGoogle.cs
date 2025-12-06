using System;
using System.Collections.Generic;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Social
{
	// Token: 0x02000581 RID: 1409
	public class EmptyGoogle : IGoogle
	{
		// Token: 0x0600308B RID: 12427 RVA: 0x000D5F88 File Offset: 0x000D4188
		public EmptyGoogle(string id, string name)
		{
			this._user = new GoogleUser(id, name, string.Empty, GoogleUser.AgeGroup.Unknown);
		}

		// Token: 0x14000084 RID: 132
		// (add) Token: 0x0600308C RID: 12428 RVA: 0x000D5FBC File Offset: 0x000D41BC
		// (remove) Token: 0x0600308D RID: 12429 RVA: 0x000D5FD8 File Offset: 0x000D41D8
		public event GoogleStateChangeDelegate StateChangeEvent;

		// Token: 0x14000085 RID: 133
		// (add) Token: 0x0600308E RID: 12430 RVA: 0x000D5FF4 File Offset: 0x000D41F4
		// (remove) Token: 0x0600308F RID: 12431 RVA: 0x000D6010 File Offset: 0x000D4210
		public event TrackEventDelegate TrackEvent;

		// Token: 0x06003090 RID: 12432 RVA: 0x000D602C File Offset: 0x000D422C
		public void Login(bool silent, ErrorDelegate cbk)
		{
			this.CreateLoginSessionUID();
			SocialEventTracker.TrackLoginStartEvent(this.GetLoginSessionUID(), "gp", this.TrackEvent);
			this._isConnected = true;
			if (cbk != null)
			{
				cbk(null);
			}
			if (this.StateChangeEvent != null)
			{
				this.StateChangeEvent();
			}
			SocialEventTracker.TrackLoginEndEvent(this.GetLoginSessionUID(), EmptyGoogle.States.LoggedIn.ToString(), "gp", this.TrackEvent);
			this.ClearLoginSessionUID();
		}

		// Token: 0x06003091 RID: 12433 RVA: 0x000D60A8 File Offset: 0x000D42A8
		public void Logout(ErrorDelegate cbk)
		{
			if (cbk != null)
			{
				cbk(new Error("Empty Google implementation"));
			}
		}

		// Token: 0x06003092 RID: 12434 RVA: 0x000D60C0 File Offset: 0x000D42C0
		public void UpdateAchievement(GoogleAchievement achievement, GoogleAchievementDelegate cbk = null)
		{
			if (cbk != null)
			{
				cbk(achievement, new Error("Empty Google implementation"));
			}
		}

		// Token: 0x06003093 RID: 12435 RVA: 0x000D60DC File Offset: 0x000D42DC
		public void ResetAchievement(GoogleAchievement achievement, GoogleAchievementDelegate cbk = null)
		{
			if (cbk != null)
			{
				cbk(achievement, new Error("Empty Google implementation"));
			}
		}

		// Token: 0x06003094 RID: 12436 RVA: 0x000D60F8 File Offset: 0x000D42F8
		public void ShowAchievementsUI()
		{
		}

		// Token: 0x06003095 RID: 12437 RVA: 0x000D60FC File Offset: 0x000D42FC
		public void LoadLeaderboard(GoogleLeaderboard ldb, uint rowCount, GoogleLeaderboardDelegate cbk)
		{
			if (cbk != null)
			{
				cbk(ldb, new Error("Empty Google implementation"));
			}
		}

		// Token: 0x06003096 RID: 12438 RVA: 0x000D6118 File Offset: 0x000D4318
		public void UpdateLeaderboard(GoogleLeaderboard ldb, GoogleLeaderboardDelegate cbk = null)
		{
			if (cbk != null)
			{
				cbk(ldb, new Error("Empty Google implementation"));
			}
		}

		// Token: 0x06003097 RID: 12439 RVA: 0x000D6134 File Offset: 0x000D4334
		public void ShowLeaderboardsUI(string id = null)
		{
		}

		// Token: 0x06003098 RID: 12440 RVA: 0x000D6138 File Offset: 0x000D4338
		public void IncrementEvent(string id, uint quantity = 1U)
		{
		}

		// Token: 0x06003099 RID: 12441 RVA: 0x000D613C File Offset: 0x000D433C
		public void ShowViewQuestsUI(GoogleQuestEventDelegate cbk = null)
		{
			if (cbk != null)
			{
				cbk(GoogleQuestEvent.Empty, new Error("Empty Google implementation"));
			}
		}

		// Token: 0x0600309A RID: 12442 RVA: 0x000D615C File Offset: 0x000D435C
		public string GetAccessToken()
		{
			return "google_play_unity_editor_accesstoken";
		}

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x0600309B RID: 12443 RVA: 0x000D6164 File Offset: 0x000D4364
		public GoogleUser User
		{
			get
			{
				return this._user;
			}
		}

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x0600309C RID: 12444 RVA: 0x000D616C File Offset: 0x000D436C
		public bool IsConnected
		{
			get
			{
				return this._isConnected;
			}
		}

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x0600309D RID: 12445 RVA: 0x000D6174 File Offset: 0x000D4374
		public IEnumerable<GoogleAchievement> Achievements
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x0600309E RID: 12446 RVA: 0x000D6178 File Offset: 0x000D4378
		public List<GoogleUser> Friends
		{
			get
			{
				return this._friends;
			}
		}

		// Token: 0x0600309F RID: 12447 RVA: 0x000D6180 File Offset: 0x000D4380
		public Texture2D GetUserPhoto(string userID)
		{
			return null;
		}

		// Token: 0x060030A0 RID: 12448 RVA: 0x000D6184 File Offset: 0x000D4384
		private void CreateLoginSessionUID()
		{
			this._loginSessionUID = SocialEventTracker.CreateLoginSessionUID();
		}

		// Token: 0x060030A1 RID: 12449 RVA: 0x000D6194 File Offset: 0x000D4394
		private void ClearLoginSessionUID()
		{
			this._loginSessionUID = string.Empty;
		}

		// Token: 0x060030A2 RID: 12450 RVA: 0x000D61A4 File Offset: 0x000D43A4
		private string GetLoginSessionUID()
		{
			return this._loginSessionUID;
		}

		// Token: 0x0400221A RID: 8730
		private bool _isConnected;

		// Token: 0x0400221B RID: 8731
		private GoogleUser _user;

		// Token: 0x0400221C RID: 8732
		private List<GoogleUser> _friends = new List<GoogleUser>();

		// Token: 0x0400221D RID: 8733
		private string _loginSessionUID;

		// Token: 0x02000582 RID: 1410
		public enum States
		{
			// Token: 0x04002221 RID: 8737
			LoggedIn,
			// Token: 0x04002222 RID: 8738
			LoggingIn,
			// Token: 0x04002223 RID: 8739
			LoggedOut,
			// Token: 0x04002224 RID: 8740
			Error
		}
	}
}
