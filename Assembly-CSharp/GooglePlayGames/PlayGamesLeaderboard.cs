using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi;
using UnityEngine;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
	// Token: 0x0200010F RID: 271
	public class PlayGamesLeaderboard : ILeaderboard
	{
		// Token: 0x060008F7 RID: 2295 RVA: 0x000235A4 File Offset: 0x000217A4
		public PlayGamesLeaderboard(string id)
		{
			this.mId = id;
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x000235C0 File Offset: 0x000217C0
		public void SetUserFilter(string[] userIDs)
		{
			this.mFilteredUserIds = userIDs;
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x000235CC File Offset: 0x000217CC
		public void LoadScores(Action<bool> callback)
		{
			PlayGamesPlatform.Instance.LoadScores(this, callback);
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060008FA RID: 2298 RVA: 0x000235DC File Offset: 0x000217DC
		// (set) Token: 0x060008FB RID: 2299 RVA: 0x000235E4 File Offset: 0x000217E4
		public bool loading
		{
			get
			{
				return this.mLoading;
			}
			internal set
			{
				this.mLoading = value;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060008FC RID: 2300 RVA: 0x000235F0 File Offset: 0x000217F0
		// (set) Token: 0x060008FD RID: 2301 RVA: 0x000235F8 File Offset: 0x000217F8
		public string id
		{
			get
			{
				return this.mId;
			}
			set
			{
				this.mId = value;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060008FE RID: 2302 RVA: 0x00023604 File Offset: 0x00021804
		// (set) Token: 0x060008FF RID: 2303 RVA: 0x0002360C File Offset: 0x0002180C
		public UserScope userScope
		{
			get
			{
				return this.mUserScope;
			}
			set
			{
				this.mUserScope = value;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000900 RID: 2304 RVA: 0x00023618 File Offset: 0x00021818
		// (set) Token: 0x06000901 RID: 2305 RVA: 0x00023620 File Offset: 0x00021820
		public Range range
		{
			get
			{
				return this.mRange;
			}
			set
			{
				this.mRange = value;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000902 RID: 2306 RVA: 0x0002362C File Offset: 0x0002182C
		// (set) Token: 0x06000903 RID: 2307 RVA: 0x00023634 File Offset: 0x00021834
		public TimeScope timeScope
		{
			get
			{
				return this.mTimeScope;
			}
			set
			{
				this.mTimeScope = value;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000904 RID: 2308 RVA: 0x00023640 File Offset: 0x00021840
		public IScore localUserScore
		{
			get
			{
				return this.mLocalUserScore;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000905 RID: 2309 RVA: 0x00023648 File Offset: 0x00021848
		public uint maxRange
		{
			get
			{
				return this.mMaxRange;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000906 RID: 2310 RVA: 0x00023650 File Offset: 0x00021850
		public IScore[] scores
		{
			get
			{
				PlayGamesScore[] array = new PlayGamesScore[this.mScoreList.Count];
				this.mScoreList.CopyTo(array);
				return array;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000907 RID: 2311 RVA: 0x0002367C File Offset: 0x0002187C
		public string title
		{
			get
			{
				return this.mTitle;
			}
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x00023684 File Offset: 0x00021884
		internal bool SetFromData(LeaderboardScoreData data)
		{
			if (data.Valid)
			{
				Debug.Log("Setting leaderboard from: " + data);
				this.SetMaxRange(data.ApproximateCount);
				this.SetTitle(data.Title);
				this.SetLocalUserScore((PlayGamesScore)data.PlayerScore);
				foreach (IScore score in data.Scores)
				{
					this.AddScore((PlayGamesScore)score);
				}
				this.mLoading = (data.Scores.Length == 0 || this.HasAllScores());
			}
			return data.Valid;
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x00023724 File Offset: 0x00021924
		internal void SetMaxRange(ulong val)
		{
			this.mMaxRange = (uint)val;
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x00023730 File Offset: 0x00021930
		internal void SetTitle(string value)
		{
			this.mTitle = value;
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x0002373C File Offset: 0x0002193C
		internal void SetLocalUserScore(PlayGamesScore score)
		{
			this.mLocalUserScore = score;
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x00023748 File Offset: 0x00021948
		internal int AddScore(PlayGamesScore score)
		{
			if (this.mFilteredUserIds == null || this.mFilteredUserIds.Length == 0)
			{
				this.mScoreList.Add(score);
			}
			else
			{
				foreach (string text in this.mFilteredUserIds)
				{
					if (text.Equals(score.userID))
					{
						return this.mScoreList.Count;
					}
				}
				this.mScoreList.Add(score);
			}
			return this.mScoreList.Count;
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x000237D4 File Offset: 0x000219D4
		public int ScoreCount
		{
			get
			{
				return this.mScoreList.Count;
			}
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x000237E4 File Offset: 0x000219E4
		internal bool HasAllScores()
		{
			return this.mScoreList.Count >= this.mRange.count || (long)this.mScoreList.Count >= (long)((ulong)this.maxRange);
		}

		// Token: 0x0400079F RID: 1951
		private string mId;

		// Token: 0x040007A0 RID: 1952
		private UserScope mUserScope;

		// Token: 0x040007A1 RID: 1953
		private Range mRange;

		// Token: 0x040007A2 RID: 1954
		private TimeScope mTimeScope;

		// Token: 0x040007A3 RID: 1955
		private string[] mFilteredUserIds;

		// Token: 0x040007A4 RID: 1956
		private bool mLoading;

		// Token: 0x040007A5 RID: 1957
		private IScore mLocalUserScore;

		// Token: 0x040007A6 RID: 1958
		private uint mMaxRange;

		// Token: 0x040007A7 RID: 1959
		private List<PlayGamesScore> mScoreList = new List<PlayGamesScore>();

		// Token: 0x040007A8 RID: 1960
		private string mTitle;
	}
}
