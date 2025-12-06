using System;

namespace GooglePlayGames.BasicApi
{
	// Token: 0x020000D3 RID: 211
	public class Achievement
	{
		// Token: 0x06000784 RID: 1924 RVA: 0x00022224 File Offset: 0x00020424
		public override string ToString()
		{
			return string.Format("[Achievement] id={0}, name={1}, desc={2}, type={3}, revealed={4}, unlocked={5}, steps={6}/{7}", new object[]
			{
				this.mId,
				this.mName,
				this.mDescription,
				(!this.mIsIncremental) ? "STANDARD" : "INCREMENTAL",
				this.mIsRevealed,
				this.mIsUnlocked,
				this.mCurrentSteps,
				this.mTotalSteps
			});
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000785 RID: 1925 RVA: 0x000222B4 File Offset: 0x000204B4
		// (set) Token: 0x06000786 RID: 1926 RVA: 0x000222BC File Offset: 0x000204BC
		public bool IsIncremental
		{
			get
			{
				return this.mIsIncremental;
			}
			set
			{
				this.mIsIncremental = value;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000787 RID: 1927 RVA: 0x000222C8 File Offset: 0x000204C8
		// (set) Token: 0x06000788 RID: 1928 RVA: 0x000222D0 File Offset: 0x000204D0
		public int CurrentSteps
		{
			get
			{
				return this.mCurrentSteps;
			}
			set
			{
				this.mCurrentSteps = value;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000789 RID: 1929 RVA: 0x000222DC File Offset: 0x000204DC
		// (set) Token: 0x0600078A RID: 1930 RVA: 0x000222E4 File Offset: 0x000204E4
		public int TotalSteps
		{
			get
			{
				return this.mTotalSteps;
			}
			set
			{
				this.mTotalSteps = value;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600078B RID: 1931 RVA: 0x000222F0 File Offset: 0x000204F0
		// (set) Token: 0x0600078C RID: 1932 RVA: 0x000222F8 File Offset: 0x000204F8
		public bool IsUnlocked
		{
			get
			{
				return this.mIsUnlocked;
			}
			set
			{
				this.mIsUnlocked = value;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600078D RID: 1933 RVA: 0x00022304 File Offset: 0x00020504
		// (set) Token: 0x0600078E RID: 1934 RVA: 0x0002230C File Offset: 0x0002050C
		public bool IsRevealed
		{
			get
			{
				return this.mIsRevealed;
			}
			set
			{
				this.mIsRevealed = value;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600078F RID: 1935 RVA: 0x00022318 File Offset: 0x00020518
		// (set) Token: 0x06000790 RID: 1936 RVA: 0x00022320 File Offset: 0x00020520
		public string Id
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

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x0002232C File Offset: 0x0002052C
		// (set) Token: 0x06000792 RID: 1938 RVA: 0x00022334 File Offset: 0x00020534
		public string Description
		{
			get
			{
				return this.mDescription;
			}
			set
			{
				this.mDescription = value;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000793 RID: 1939 RVA: 0x00022340 File Offset: 0x00020540
		// (set) Token: 0x06000794 RID: 1940 RVA: 0x00022348 File Offset: 0x00020548
		public string Name
		{
			get
			{
				return this.mName;
			}
			set
			{
				this.mName = value;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000795 RID: 1941 RVA: 0x00022354 File Offset: 0x00020554
		// (set) Token: 0x06000796 RID: 1942 RVA: 0x00022378 File Offset: 0x00020578
		public DateTime LastModifiedTime
		{
			get
			{
				return Achievement.UnixEpoch.AddMilliseconds((double)this.mLastModifiedTime);
			}
			set
			{
				this.mLastModifiedTime = (long)(value - Achievement.UnixEpoch).TotalMilliseconds;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000797 RID: 1943 RVA: 0x000223A0 File Offset: 0x000205A0
		// (set) Token: 0x06000798 RID: 1944 RVA: 0x000223A8 File Offset: 0x000205A8
		public ulong Points
		{
			get
			{
				return this.mPoints;
			}
			set
			{
				this.mPoints = value;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000799 RID: 1945 RVA: 0x000223B4 File Offset: 0x000205B4
		// (set) Token: 0x0600079A RID: 1946 RVA: 0x000223BC File Offset: 0x000205BC
		public string RevealedImageUrl
		{
			get
			{
				return this.mRevealedImageUrl;
			}
			set
			{
				this.mRevealedImageUrl = value;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600079B RID: 1947 RVA: 0x000223C8 File Offset: 0x000205C8
		// (set) Token: 0x0600079C RID: 1948 RVA: 0x000223D0 File Offset: 0x000205D0
		public string UnlockedImageUrl
		{
			get
			{
				return this.mUnlockedImageUrl;
			}
			set
			{
				this.mUnlockedImageUrl = value;
			}
		}

		// Token: 0x0400068B RID: 1675
		private static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);

		// Token: 0x0400068C RID: 1676
		private string mId = string.Empty;

		// Token: 0x0400068D RID: 1677
		private bool mIsIncremental;

		// Token: 0x0400068E RID: 1678
		private bool mIsRevealed;

		// Token: 0x0400068F RID: 1679
		private bool mIsUnlocked;

		// Token: 0x04000690 RID: 1680
		private int mCurrentSteps;

		// Token: 0x04000691 RID: 1681
		private int mTotalSteps;

		// Token: 0x04000692 RID: 1682
		private string mDescription = string.Empty;

		// Token: 0x04000693 RID: 1683
		private string mName = string.Empty;

		// Token: 0x04000694 RID: 1684
		private long mLastModifiedTime;

		// Token: 0x04000695 RID: 1685
		private ulong mPoints;

		// Token: 0x04000696 RID: 1686
		private string mRevealedImageUrl;

		// Token: 0x04000697 RID: 1687
		private string mUnlockedImageUrl;
	}
}
