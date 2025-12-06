using System;
using System.Collections.Generic;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames.BasicApi
{
	// Token: 0x020000E0 RID: 224
	public class LeaderboardScoreData
	{
		// Token: 0x060007EE RID: 2030 RVA: 0x000225F8 File Offset: 0x000207F8
		internal LeaderboardScoreData(string leaderboardId)
		{
			this.mId = leaderboardId;
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x00022614 File Offset: 0x00020814
		internal LeaderboardScoreData(string leaderboardId, ResponseStatus status)
		{
			this.mId = leaderboardId;
			this.mStatus = status;
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060007F0 RID: 2032 RVA: 0x00022638 File Offset: 0x00020838
		public bool Valid
		{
			get
			{
				return this.mStatus == ResponseStatus.Success || this.mStatus == ResponseStatus.SuccessWithStale;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x00022654 File Offset: 0x00020854
		// (set) Token: 0x060007F2 RID: 2034 RVA: 0x0002265C File Offset: 0x0002085C
		public ResponseStatus Status
		{
			get
			{
				return this.mStatus;
			}
			internal set
			{
				this.mStatus = value;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060007F3 RID: 2035 RVA: 0x00022668 File Offset: 0x00020868
		// (set) Token: 0x060007F4 RID: 2036 RVA: 0x00022670 File Offset: 0x00020870
		public ulong ApproximateCount
		{
			get
			{
				return this.mApproxCount;
			}
			internal set
			{
				this.mApproxCount = value;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060007F5 RID: 2037 RVA: 0x0002267C File Offset: 0x0002087C
		// (set) Token: 0x060007F6 RID: 2038 RVA: 0x00022684 File Offset: 0x00020884
		public string Title
		{
			get
			{
				return this.mTitle;
			}
			internal set
			{
				this.mTitle = value;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060007F7 RID: 2039 RVA: 0x00022690 File Offset: 0x00020890
		// (set) Token: 0x060007F8 RID: 2040 RVA: 0x00022698 File Offset: 0x00020898
		public string Id
		{
			get
			{
				return this.mId;
			}
			internal set
			{
				this.mId = value;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060007F9 RID: 2041 RVA: 0x000226A4 File Offset: 0x000208A4
		// (set) Token: 0x060007FA RID: 2042 RVA: 0x000226AC File Offset: 0x000208AC
		public IScore PlayerScore
		{
			get
			{
				return this.mPlayerScore;
			}
			internal set
			{
				this.mPlayerScore = value;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060007FB RID: 2043 RVA: 0x000226B8 File Offset: 0x000208B8
		public IScore[] Scores
		{
			get
			{
				return this.mScores.ToArray();
			}
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x000226C8 File Offset: 0x000208C8
		internal int AddScore(PlayGamesScore score)
		{
			this.mScores.Add(score);
			return this.mScores.Count;
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x000226E4 File Offset: 0x000208E4
		// (set) Token: 0x060007FE RID: 2046 RVA: 0x000226EC File Offset: 0x000208EC
		public ScorePageToken PrevPageToken
		{
			get
			{
				return this.mPrevPage;
			}
			internal set
			{
				this.mPrevPage = value;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060007FF RID: 2047 RVA: 0x000226F8 File Offset: 0x000208F8
		// (set) Token: 0x06000800 RID: 2048 RVA: 0x00022700 File Offset: 0x00020900
		public ScorePageToken NextPageToken
		{
			get
			{
				return this.mNextPage;
			}
			internal set
			{
				this.mNextPage = value;
			}
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x0002270C File Offset: 0x0002090C
		public override string ToString()
		{
			return string.Format("[LeaderboardScoreData: mId={0},  mStatus={1}, mApproxCount={2}, mTitle={3}]", new object[]
			{
				this.mId,
				this.mStatus,
				this.mApproxCount,
				this.mTitle
			});
		}

		// Token: 0x040006D2 RID: 1746
		private string mId;

		// Token: 0x040006D3 RID: 1747
		private ResponseStatus mStatus;

		// Token: 0x040006D4 RID: 1748
		private ulong mApproxCount;

		// Token: 0x040006D5 RID: 1749
		private string mTitle;

		// Token: 0x040006D6 RID: 1750
		private IScore mPlayerScore;

		// Token: 0x040006D7 RID: 1751
		private ScorePageToken mPrevPage;

		// Token: 0x040006D8 RID: 1752
		private ScorePageToken mNextPage;

		// Token: 0x040006D9 RID: 1753
		private List<PlayGamesScore> mScores = new List<PlayGamesScore>();
	}
}
