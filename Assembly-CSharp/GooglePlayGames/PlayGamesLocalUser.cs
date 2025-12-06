using System;
using GooglePlayGames.BasicApi;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
	// Token: 0x02000110 RID: 272
	public class PlayGamesLocalUser : PlayGamesUserProfile, IUserProfile, ILocalUser
	{
		// Token: 0x0600090F RID: 2319 RVA: 0x00023828 File Offset: 0x00021A28
		internal PlayGamesLocalUser(PlayGamesPlatform plaf) : base("localUser", string.Empty, string.Empty)
		{
			this.mPlatform = plaf;
			this.emailAddress = null;
			this.mStats = null;
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x00023860 File Offset: 0x00021A60
		public void Authenticate(Action<bool> callback)
		{
			this.mPlatform.Authenticate(callback);
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x00023870 File Offset: 0x00021A70
		public void Authenticate(Action<bool> callback, bool silent)
		{
			this.mPlatform.Authenticate(callback, silent);
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x00023880 File Offset: 0x00021A80
		public void LoadFriends(Action<bool> callback)
		{
			this.mPlatform.LoadFriends(this, callback);
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x00023890 File Offset: 0x00021A90
		public IUserProfile[] friends
		{
			get
			{
				return this.mPlatform.GetFriends();
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000914 RID: 2324 RVA: 0x000238A0 File Offset: 0x00021AA0
		public bool authenticated
		{
			get
			{
				return this.mPlatform.IsAuthenticated();
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x000238B0 File Offset: 0x00021AB0
		public bool underage
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x000238B4 File Offset: 0x00021AB4
		public new string userName
		{
			get
			{
				string text = string.Empty;
				if (this.authenticated)
				{
					text = this.mPlatform.GetUserDisplayName();
					if (!base.userName.Equals(text))
					{
						base.ResetIdentity(text, this.mPlatform.GetUserId(), this.mPlatform.GetUserImageUrl());
					}
				}
				return text;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000917 RID: 2327 RVA: 0x00023910 File Offset: 0x00021B10
		public new string id
		{
			get
			{
				string text = string.Empty;
				if (this.authenticated)
				{
					text = this.mPlatform.GetUserId();
					if (!base.id.Equals(text))
					{
						base.ResetIdentity(this.mPlatform.GetUserDisplayName(), text, this.mPlatform.GetUserImageUrl());
					}
				}
				return text;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000918 RID: 2328 RVA: 0x0002396C File Offset: 0x00021B6C
		public string idToken
		{
			get
			{
				return (!this.authenticated) ? string.Empty : this.mPlatform.GetIdToken();
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000919 RID: 2329 RVA: 0x0002399C File Offset: 0x00021B9C
		public string accessToken
		{
			get
			{
				return (!this.authenticated) ? string.Empty : this.mPlatform.GetAccessToken();
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600091A RID: 2330 RVA: 0x000239CC File Offset: 0x00021BCC
		public new bool isFriend
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x0600091B RID: 2331 RVA: 0x000239D0 File Offset: 0x00021BD0
		public new UnityEngine.SocialPlatforms.UserState state
		{
			get
			{
				return UnityEngine.SocialPlatforms.UserState.Online;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600091C RID: 2332 RVA: 0x000239D4 File Offset: 0x00021BD4
		public new string AvatarURL
		{
			get
			{
				string text = string.Empty;
				if (this.authenticated)
				{
					text = this.mPlatform.GetUserImageUrl();
					if (!base.id.Equals(text))
					{
						base.ResetIdentity(this.mPlatform.GetUserDisplayName(), this.mPlatform.GetUserId(), text);
					}
				}
				return text;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600091D RID: 2333 RVA: 0x00023A30 File Offset: 0x00021C30
		public string Email
		{
			get
			{
				if (this.authenticated && string.IsNullOrEmpty(this.emailAddress))
				{
					this.emailAddress = this.mPlatform.GetUserEmail();
					this.emailAddress = (this.emailAddress ?? string.Empty);
				}
				return (!this.authenticated) ? string.Empty : this.emailAddress;
			}
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x00023A9C File Offset: 0x00021C9C
		public void GetStats(Action<CommonStatusCodes, PlayGamesLocalUser.PlayerStats> callback)
		{
			if (this.mStats == null)
			{
				this.mPlatform.GetPlayerStats(delegate(CommonStatusCodes rc, PlayGamesLocalUser.PlayerStats stats)
				{
					this.mStats = stats;
					callback(rc, stats);
				});
			}
			else
			{
				callback(CommonStatusCodes.Success, this.mStats);
			}
		}

		// Token: 0x040007A9 RID: 1961
		internal PlayGamesPlatform mPlatform;

		// Token: 0x040007AA RID: 1962
		private string emailAddress;

		// Token: 0x040007AB RID: 1963
		private PlayGamesLocalUser.PlayerStats mStats;

		// Token: 0x02000111 RID: 273
		public class PlayerStats
		{
			// Token: 0x17000131 RID: 305
			// (get) Token: 0x06000920 RID: 2336 RVA: 0x00023B00 File Offset: 0x00021D00
			// (set) Token: 0x06000921 RID: 2337 RVA: 0x00023B08 File Offset: 0x00021D08
			public int NumberOfPurchases { get; set; }

			// Token: 0x17000132 RID: 306
			// (get) Token: 0x06000922 RID: 2338 RVA: 0x00023B14 File Offset: 0x00021D14
			// (set) Token: 0x06000923 RID: 2339 RVA: 0x00023B1C File Offset: 0x00021D1C
			public float AvgSessonLength { get; set; }

			// Token: 0x17000133 RID: 307
			// (get) Token: 0x06000924 RID: 2340 RVA: 0x00023B28 File Offset: 0x00021D28
			// (set) Token: 0x06000925 RID: 2341 RVA: 0x00023B30 File Offset: 0x00021D30
			public int DaysSinceLastPlayed { get; set; }

			// Token: 0x17000134 RID: 308
			// (get) Token: 0x06000926 RID: 2342 RVA: 0x00023B3C File Offset: 0x00021D3C
			// (set) Token: 0x06000927 RID: 2343 RVA: 0x00023B44 File Offset: 0x00021D44
			public int NumOfSessions { get; set; }

			// Token: 0x17000135 RID: 309
			// (get) Token: 0x06000928 RID: 2344 RVA: 0x00023B50 File Offset: 0x00021D50
			// (set) Token: 0x06000929 RID: 2345 RVA: 0x00023B58 File Offset: 0x00021D58
			public float SessPercentile { get; set; }

			// Token: 0x17000136 RID: 310
			// (get) Token: 0x0600092A RID: 2346 RVA: 0x00023B64 File Offset: 0x00021D64
			// (set) Token: 0x0600092B RID: 2347 RVA: 0x00023B6C File Offset: 0x00021D6C
			public float SpendPercentile { get; set; }

			// Token: 0x17000137 RID: 311
			// (get) Token: 0x0600092C RID: 2348 RVA: 0x00023B78 File Offset: 0x00021D78
			// (set) Token: 0x0600092D RID: 2349 RVA: 0x00023B80 File Offset: 0x00021D80
			public float ChurnProbability { get; set; }
		}
	}
}
