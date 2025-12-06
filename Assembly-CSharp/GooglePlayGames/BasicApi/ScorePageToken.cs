using System;

namespace GooglePlayGames.BasicApi
{
	// Token: 0x0200010C RID: 268
	public class ScorePageToken
	{
		// Token: 0x060008DC RID: 2268 RVA: 0x00023240 File Offset: 0x00021440
		internal ScorePageToken(object internalObject, string id, LeaderboardCollection collection, LeaderboardTimeSpan timespan)
		{
			this.mInternalObject = internalObject;
			this.mId = id;
			this.mCollection = collection;
			this.mTimespan = timespan;
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060008DD RID: 2269 RVA: 0x00023268 File Offset: 0x00021468
		public LeaderboardCollection Collection
		{
			get
			{
				return this.mCollection;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060008DE RID: 2270 RVA: 0x00023270 File Offset: 0x00021470
		public LeaderboardTimeSpan TimeSpan
		{
			get
			{
				return this.mTimespan;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060008DF RID: 2271 RVA: 0x00023278 File Offset: 0x00021478
		public string LeaderboardId
		{
			get
			{
				return this.mId;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060008E0 RID: 2272 RVA: 0x00023280 File Offset: 0x00021480
		internal object InternalObject
		{
			get
			{
				return this.mInternalObject;
			}
		}

		// Token: 0x04000786 RID: 1926
		private string mId;

		// Token: 0x04000787 RID: 1927
		private object mInternalObject;

		// Token: 0x04000788 RID: 1928
		private LeaderboardCollection mCollection;

		// Token: 0x04000789 RID: 1929
		private LeaderboardTimeSpan mTimespan;
	}
}
