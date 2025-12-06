using System;
using GooglePlayGames.BasicApi;
using UnityEngine;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
	// Token: 0x0200010E RID: 270
	internal class PlayGamesAchievement : IAchievementDescription, IAchievement
	{
		// Token: 0x060008E6 RID: 2278 RVA: 0x00023348 File Offset: 0x00021548
		internal PlayGamesAchievement() : this(new ReportProgress(PlayGamesPlatform.Instance.ReportProgress))
		{
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x00023364 File Offset: 0x00021564
		internal PlayGamesAchievement(ReportProgress progressCallback)
		{
			this.mProgressCallback = progressCallback;
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x000233CC File Offset: 0x000215CC
		internal PlayGamesAchievement(GooglePlayGames.BasicApi.Achievement ach) : this()
		{
			this.mId = ach.Id;
			this.mPercentComplete = (double)ach.CurrentSteps / (double)ach.TotalSteps;
			this.mCompleted = ach.IsUnlocked;
			this.mHidden = !ach.IsRevealed;
			this.mLastModifiedTime = ach.LastModifiedTime;
			this.mTitle = ach.Name;
			this.mDescription = ach.Description;
			this.mPoints = ach.Points;
			this.mRevealedImageUrl = ach.RevealedImageUrl;
			this.mUnlockedImageUrl = ach.UnlockedImageUrl;
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x00023464 File Offset: 0x00021664
		public void ReportProgress(Action<bool> callback)
		{
			this.mProgressCallback(this.mId, this.mPercentComplete, callback);
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x00023480 File Offset: 0x00021680
		private Texture2D LoadImage()
		{
			if (this.hidden)
			{
				return null;
			}
			string text = (!this.completed) ? this.mRevealedImageUrl : this.mUnlockedImageUrl;
			if (!string.IsNullOrEmpty(text))
			{
				if (this.mImageFetcher == null || this.mImageFetcher.url != text)
				{
					this.mImageFetcher = new WWW(text);
					this.mImage = null;
				}
				if (this.mImage != null)
				{
					return this.mImage;
				}
				if (this.mImageFetcher.isDone)
				{
					this.mImage = this.mImageFetcher.texture;
					return this.mImage;
				}
			}
			return null;
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060008EB RID: 2283 RVA: 0x00023538 File Offset: 0x00021738
		// (set) Token: 0x060008EC RID: 2284 RVA: 0x00023540 File Offset: 0x00021740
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

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060008ED RID: 2285 RVA: 0x0002354C File Offset: 0x0002174C
		// (set) Token: 0x060008EE RID: 2286 RVA: 0x00023554 File Offset: 0x00021754
		public double percentCompleted
		{
			get
			{
				return this.mPercentComplete;
			}
			set
			{
				this.mPercentComplete = value;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060008EF RID: 2287 RVA: 0x00023560 File Offset: 0x00021760
		public bool completed
		{
			get
			{
				return this.mCompleted;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060008F0 RID: 2288 RVA: 0x00023568 File Offset: 0x00021768
		public bool hidden
		{
			get
			{
				return this.mHidden;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060008F1 RID: 2289 RVA: 0x00023570 File Offset: 0x00021770
		public DateTime lastReportedDate
		{
			get
			{
				return this.mLastModifiedTime;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060008F2 RID: 2290 RVA: 0x00023578 File Offset: 0x00021778
		public string title
		{
			get
			{
				return this.mTitle;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060008F3 RID: 2291 RVA: 0x00023580 File Offset: 0x00021780
		public Texture2D image
		{
			get
			{
				return this.LoadImage();
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060008F4 RID: 2292 RVA: 0x00023588 File Offset: 0x00021788
		public string achievedDescription
		{
			get
			{
				return this.mDescription;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060008F5 RID: 2293 RVA: 0x00023590 File Offset: 0x00021790
		public string unachievedDescription
		{
			get
			{
				return this.mDescription;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060008F6 RID: 2294 RVA: 0x00023598 File Offset: 0x00021798
		public int points
		{
			get
			{
				return (int)this.mPoints;
			}
		}

		// Token: 0x04000792 RID: 1938
		private readonly ReportProgress mProgressCallback;

		// Token: 0x04000793 RID: 1939
		private string mId = string.Empty;

		// Token: 0x04000794 RID: 1940
		private double mPercentComplete;

		// Token: 0x04000795 RID: 1941
		private bool mCompleted;

		// Token: 0x04000796 RID: 1942
		private bool mHidden;

		// Token: 0x04000797 RID: 1943
		private DateTime mLastModifiedTime = new DateTime(1970, 1, 1, 0, 0, 0, 0);

		// Token: 0x04000798 RID: 1944
		private string mTitle = string.Empty;

		// Token: 0x04000799 RID: 1945
		private string mRevealedImageUrl = string.Empty;

		// Token: 0x0400079A RID: 1946
		private string mUnlockedImageUrl = string.Empty;

		// Token: 0x0400079B RID: 1947
		private WWW mImageFetcher;

		// Token: 0x0400079C RID: 1948
		private Texture2D mImage;

		// Token: 0x0400079D RID: 1949
		private string mDescription = string.Empty;

		// Token: 0x0400079E RID: 1950
		private ulong mPoints;
	}
}
