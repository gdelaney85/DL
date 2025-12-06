using System;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.BasicApi.SavedGame
{
	// Token: 0x0200010A RID: 266
	public struct SavedGameMetadataUpdate
	{
		// Token: 0x060008D1 RID: 2257 RVA: 0x00023128 File Offset: 0x00021328
		private SavedGameMetadataUpdate(SavedGameMetadataUpdate.Builder builder)
		{
			this.mDescriptionUpdated = builder.mDescriptionUpdated;
			this.mNewDescription = builder.mNewDescription;
			this.mCoverImageUpdated = builder.mCoverImageUpdated;
			this.mNewPngCoverImage = builder.mNewPngCoverImage;
			this.mNewPlayedTime = builder.mNewPlayedTime;
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060008D2 RID: 2258 RVA: 0x00023178 File Offset: 0x00021378
		public bool IsDescriptionUpdated
		{
			get
			{
				return this.mDescriptionUpdated;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060008D3 RID: 2259 RVA: 0x00023180 File Offset: 0x00021380
		public string UpdatedDescription
		{
			get
			{
				return this.mNewDescription;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060008D4 RID: 2260 RVA: 0x00023188 File Offset: 0x00021388
		public bool IsCoverImageUpdated
		{
			get
			{
				return this.mCoverImageUpdated;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060008D5 RID: 2261 RVA: 0x00023190 File Offset: 0x00021390
		public byte[] UpdatedPngCoverImage
		{
			get
			{
				return this.mNewPngCoverImage;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060008D6 RID: 2262 RVA: 0x00023198 File Offset: 0x00021398
		public bool IsPlayedTimeUpdated
		{
			get
			{
				return this.mNewPlayedTime != null;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060008D7 RID: 2263 RVA: 0x000231B4 File Offset: 0x000213B4
		public TimeSpan? UpdatedPlayedTime
		{
			get
			{
				return this.mNewPlayedTime;
			}
		}

		// Token: 0x0400077C RID: 1916
		private readonly bool mDescriptionUpdated;

		// Token: 0x0400077D RID: 1917
		private readonly string mNewDescription;

		// Token: 0x0400077E RID: 1918
		private readonly bool mCoverImageUpdated;

		// Token: 0x0400077F RID: 1919
		private readonly byte[] mNewPngCoverImage;

		// Token: 0x04000780 RID: 1920
		private readonly TimeSpan? mNewPlayedTime;

		// Token: 0x0200010B RID: 267
		public struct Builder
		{
			// Token: 0x060008D8 RID: 2264 RVA: 0x000231BC File Offset: 0x000213BC
			public SavedGameMetadataUpdate.Builder WithUpdatedDescription(string description)
			{
				this.mNewDescription = Misc.CheckNotNull<string>(description);
				this.mDescriptionUpdated = true;
				return this;
			}

			// Token: 0x060008D9 RID: 2265 RVA: 0x000231D8 File Offset: 0x000213D8
			public SavedGameMetadataUpdate.Builder WithUpdatedPngCoverImage(byte[] newPngCoverImage)
			{
				this.mCoverImageUpdated = true;
				this.mNewPngCoverImage = newPngCoverImage;
				return this;
			}

			// Token: 0x060008DA RID: 2266 RVA: 0x000231F0 File Offset: 0x000213F0
			public SavedGameMetadataUpdate.Builder WithUpdatedPlayedTime(TimeSpan newPlayedTime)
			{
				if (newPlayedTime.TotalMilliseconds > 1.8446744073709552E+19)
				{
					throw new InvalidOperationException("Timespans longer than ulong.MaxValue milliseconds are not allowed");
				}
				this.mNewPlayedTime = new TimeSpan?(newPlayedTime);
				return this;
			}

			// Token: 0x060008DB RID: 2267 RVA: 0x00023230 File Offset: 0x00021430
			public SavedGameMetadataUpdate Build()
			{
				return new SavedGameMetadataUpdate(this);
			}

			// Token: 0x04000781 RID: 1921
			internal bool mDescriptionUpdated;

			// Token: 0x04000782 RID: 1922
			internal string mNewDescription;

			// Token: 0x04000783 RID: 1923
			internal bool mCoverImageUpdated;

			// Token: 0x04000784 RID: 1924
			internal byte[] mNewPngCoverImage;

			// Token: 0x04000785 RID: 1925
			internal TimeSpan? mNewPlayedTime;
		}
	}
}
