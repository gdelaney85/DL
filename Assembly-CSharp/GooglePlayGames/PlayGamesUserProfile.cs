using System;
using System.Collections;
using GooglePlayGames.OurUtils;
using UnityEngine;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
	// Token: 0x02000114 RID: 276
	public class PlayGamesUserProfile : IUserProfile
	{
		// Token: 0x06000973 RID: 2419 RVA: 0x00024AC4 File Offset: 0x00022CC4
		internal PlayGamesUserProfile(string displayName, string playerId, string avatarUrl)
		{
			this.mDisplayName = displayName;
			this.mPlayerId = playerId;
			this.mAvatarUrl = avatarUrl;
			this.mImageLoading = false;
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x00024AF8 File Offset: 0x00022CF8
		protected void ResetIdentity(string displayName, string playerId, string avatarUrl)
		{
			this.mDisplayName = displayName;
			this.mPlayerId = playerId;
			this.mAvatarUrl = avatarUrl;
			this.mImageLoading = false;
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000975 RID: 2421 RVA: 0x00024B18 File Offset: 0x00022D18
		public string userName
		{
			get
			{
				return this.mDisplayName;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000976 RID: 2422 RVA: 0x00024B20 File Offset: 0x00022D20
		public string id
		{
			get
			{
				return this.mPlayerId;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000977 RID: 2423 RVA: 0x00024B28 File Offset: 0x00022D28
		public bool isFriend
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000978 RID: 2424 RVA: 0x00024B2C File Offset: 0x00022D2C
		public UnityEngine.SocialPlatforms.UserState state
		{
			get
			{
				return UnityEngine.SocialPlatforms.UserState.Online;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000979 RID: 2425 RVA: 0x00024B30 File Offset: 0x00022D30
		public Texture2D image
		{
			get
			{
				if (!this.mImageLoading && this.mImage == null && !string.IsNullOrEmpty(this.AvatarURL))
				{
					Debug.Log("Starting to load image: " + this.AvatarURL);
					this.mImageLoading = true;
					PlayGamesHelperObject.RunCoroutine(this.LoadImage());
				}
				return this.mImage;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600097A RID: 2426 RVA: 0x00024B9C File Offset: 0x00022D9C
		public string AvatarURL
		{
			get
			{
				return this.mAvatarUrl;
			}
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x00024BA4 File Offset: 0x00022DA4
		internal IEnumerator LoadImage()
		{
			if (!string.IsNullOrEmpty(this.AvatarURL))
			{
				WWW www = new WWW(this.AvatarURL);
				while (!www.isDone)
				{
					yield return null;
				}
				if (www.error == null)
				{
					this.mImage = www.texture;
				}
				else
				{
					this.mImage = Texture2D.blackTexture;
					Debug.Log("Error downloading image: " + www.error);
				}
				this.mImageLoading = false;
			}
			else
			{
				Debug.Log("No URL found.");
				this.mImage = Texture2D.blackTexture;
				this.mImageLoading = false;
			}
			yield break;
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x00024BC0 File Offset: 0x00022DC0
		public override bool Equals(object obj)
		{
			return obj != null && (object.ReferenceEquals(this, obj) || (typeof(object).IsSubclassOf(typeof(PlayGamesUserProfile)) && this.mPlayerId.Equals(((PlayGamesUserProfile)obj).mPlayerId)));
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x00024C1C File Offset: 0x00022E1C
		public override int GetHashCode()
		{
			return typeof(PlayGamesUserProfile).GetHashCode() ^ this.mPlayerId.GetHashCode();
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x00024C3C File Offset: 0x00022E3C
		public override string ToString()
		{
			return string.Format("[Player: '{0}' (id {1})]", this.mDisplayName, this.mPlayerId);
		}

		// Token: 0x040007C1 RID: 1985
		private string mDisplayName;

		// Token: 0x040007C2 RID: 1986
		private string mPlayerId;

		// Token: 0x040007C3 RID: 1987
		private string mAvatarUrl;

		// Token: 0x040007C4 RID: 1988
		private volatile bool mImageLoading;

		// Token: 0x040007C5 RID: 1989
		private Texture2D mImage;
	}
}
