using System;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
	// Token: 0x02000113 RID: 275
	public class PlayGamesScore : IScore
	{
		// Token: 0x06000969 RID: 2409 RVA: 0x000249E0 File Offset: 0x00022BE0
		internal PlayGamesScore(DateTime date, string leaderboardId, ulong rank, string playerId, ulong value, string metadata)
		{
			this.mDate = date;
			this.mLbId = this.leaderboardID;
			this.mRank = rank;
			this.mPlayerId = playerId;
			this.mValue = (long)value;
			this.mMetadata = metadata;
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x00024A50 File Offset: 0x00022C50
		public void ReportScore(Action<bool> callback)
		{
			PlayGamesPlatform.Instance.ReportScore(this.mValue, this.mLbId, this.mMetadata, callback);
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600096B RID: 2411 RVA: 0x00024A70 File Offset: 0x00022C70
		// (set) Token: 0x0600096C RID: 2412 RVA: 0x00024A78 File Offset: 0x00022C78
		public string leaderboardID
		{
			get
			{
				return this.mLbId;
			}
			set
			{
				this.mLbId = value;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600096D RID: 2413 RVA: 0x00024A84 File Offset: 0x00022C84
		// (set) Token: 0x0600096E RID: 2414 RVA: 0x00024A8C File Offset: 0x00022C8C
		public long value
		{
			get
			{
				return this.mValue;
			}
			set
			{
				this.mValue = value;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600096F RID: 2415 RVA: 0x00024A98 File Offset: 0x00022C98
		public DateTime date
		{
			get
			{
				return this.mDate;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000970 RID: 2416 RVA: 0x00024AA0 File Offset: 0x00022CA0
		public string formattedValue
		{
			get
			{
				return this.mValue.ToString();
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000971 RID: 2417 RVA: 0x00024AB0 File Offset: 0x00022CB0
		public string userID
		{
			get
			{
				return this.mPlayerId;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000972 RID: 2418 RVA: 0x00024AB8 File Offset: 0x00022CB8
		public int rank
		{
			get
			{
				return (int)this.mRank;
			}
		}

		// Token: 0x040007BB RID: 1979
		private string mLbId;

		// Token: 0x040007BC RID: 1980
		private long mValue;

		// Token: 0x040007BD RID: 1981
		private ulong mRank;

		// Token: 0x040007BE RID: 1982
		private string mPlayerId = string.Empty;

		// Token: 0x040007BF RID: 1983
		private string mMetadata = string.Empty;

		// Token: 0x040007C0 RID: 1984
		private DateTime mDate = new DateTime(1970, 1, 1, 0, 0, 0);
	}
}
