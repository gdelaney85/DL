using System;
using System.Collections;
using SocialPoint.Base;
using UnityEngine;

// Token: 0x02000A70 RID: 2672
public class FriendPortrait : AssetReferenceComponent
{
	// Token: 0x06004E78 RID: 20088 RVA: 0x001622CC File Offset: 0x001604CC
	private void OnStart()
	{
		if (this.LoadingObj == null)
		{
			this.Background.enabled = false;
			this.PortraitTexture.enabled = false;
		}
	}

	// Token: 0x06004E79 RID: 20089 RVA: 0x001622F8 File Offset: 0x001604F8
	private void OnEnable()
	{
		if (this.LoadingObj == null)
		{
			this.Background.enabled = false;
			this.PortraitTexture.enabled = false;
		}
	}

	// Token: 0x06004E7A RID: 20090 RVA: 0x00162324 File Offset: 0x00160524
	public void SetFriend(UserState.SocialFriend friend)
	{
		if (this.LoadingObj != null)
		{
			this.LoadingObj.SetActive(true);
		}
		if (!friend.isFake())
		{
			this.SetFriend(friend.Platform, friend.socialId);
		}
		else
		{
			this.LoadFakeImage(friend.socialId);
		}
	}

	// Token: 0x06004E7B RID: 20091 RVA: 0x0016237C File Offset: 0x0016057C
	public void SetFriend(string provider, string id, Texture fakeText = null)
	{
		UserState.SocialPlatform socialPlatform = UserState.SocialPlatform.FAKE;
		switch (provider)
		{
		case "fb":
			socialPlatform = UserState.SocialPlatform.FACEBOOK;
			break;
		case "gp":
			socialPlatform = UserState.SocialPlatform.GOOGLE_PLAY;
			break;
		case "gc":
			socialPlatform = UserState.SocialPlatform.GAME_CENTER;
			break;
		}
		if (socialPlatform == UserState.SocialPlatform.FAKE)
		{
			return;
		}
		this.SetFriend(socialPlatform, id);
	}

	// Token: 0x06004E7C RID: 20092 RVA: 0x0016241C File Offset: 0x0016061C
	private void DownloadDragonThumbnail()
	{
		TextureDownloader textureDownloader = base.gameObject.GetComponent<TextureDownloader>();
		if (textureDownloader == null)
		{
			textureDownloader = base.gameObject.AddComponent<TextureDownloader>();
		}
		textureDownloader.LoadingSprite = this.LoadingObj;
		textureDownloader.TextureObject = this.PortraitTexture;
		textureDownloader.SetTexture("dragon_no_thumbnail");
	}

	// Token: 0x06004E7D RID: 20093 RVA: 0x00162470 File Offset: 0x00160670
	private void SetFriend(UserState.SocialPlatform platform, string id)
	{
		this._userId = id;
		string id2 = platform + "_" + id;
		if (!ServiceLocator.Instance.SocialPictureReference.IsStored(id2))
		{
			if (platform == UserState.SocialPlatform.FACEBOOK)
			{
				base.StartCoroutine(this.LoadFacebookImage(id));
			}
			else if (platform == UserState.SocialPlatform.GAME_CENTER)
			{
				this.LoadGameCenterImage(id);
			}
			else if (platform == UserState.SocialPlatform.GOOGLE_PLAY)
			{
				this.LoadGooglePlayImage(id);
			}
		}
		else
		{
			this.SetImage(ServiceLocator.Instance.SocialPictureReference.GetTexture(id2));
		}
	}

	// Token: 0x06004E7E RID: 20094 RVA: 0x00162500 File Offset: 0x00160700
	private void SetImage(Texture text)
	{
		if (text != null)
		{
			this.PortraitTexture.mainTexture = text;
			this.Background.enabled = true;
			this.PortraitTexture.enabled = true;
		}
		if (this.LoadingObj != null)
		{
			this.LoadingObj.SetActive(false);
		}
	}

	// Token: 0x06004E7F RID: 20095 RVA: 0x0016255C File Offset: 0x0016075C
	private IEnumerator LoadFacebookImage(string userId)
	{
		string url = "http://graph.facebook.com/" + userId + "/picture?width=128&height=128";
		WWW www = new WWW(url);
		yield return www;
		if (string.IsNullOrEmpty(www.error))
		{
			ServiceLocator.Instance.SocialPictureReference.SetTexture(UserState.SocialPlatform.FACEBOOK + "_" + this._userId, www.texture);
			this.SetPortraitTexture(www.texture);
		}
		else
		{
			this.DownloadDragonThumbnail();
		}
		yield break;
	}

	// Token: 0x06004E80 RID: 20096 RVA: 0x00162588 File Offset: 0x00160788
	private void LoadGameCenterImage(string userId)
	{
		this.DownloadDragonThumbnail();
	}

	// Token: 0x06004E81 RID: 20097 RVA: 0x00162590 File Offset: 0x00160790
	private void LoadGooglePlayImage(string socialId)
	{
		Texture2D googleFriendPhoto = HttpConnectionManager.Instance.GetGoogleFriendPhoto(socialId);
		if (googleFriendPhoto != null)
		{
			ServiceLocator.Instance.SocialPictureReference.SetTexture(UserState.SocialPlatform.GOOGLE_PLAY + "_" + this._userId, googleFriendPhoto);
			this.SetPortraitTexture(googleFriendPhoto);
		}
		else
		{
			this.DownloadDragonThumbnail();
		}
	}

	// Token: 0x06004E82 RID: 20098 RVA: 0x001625F0 File Offset: 0x001607F0
	private void LoadFakeImage(string fakeId)
	{
		string text = "fb_thumb_" + fakeId;
		if (DownloadManager.Instance.IsInBundle(text))
		{
			UnityEngine.Object assetOrDownload = base.GetAssetOrDownload(text, true, 1);
			if (assetOrDownload != null)
			{
				this.SetPortraitTexture(assetOrDownload as Texture2D);
			}
		}
	}

	// Token: 0x06004E83 RID: 20099 RVA: 0x0016263C File Offset: 0x0016083C
	private void SetPortraitTexture(Texture2D tex)
	{
		if (this.LoadingObj != null)
		{
			this.LoadingObj.SetActive(false);
		}
		if (tex != null)
		{
			this.PortraitTexture.mainTexture = tex;
			this.Background.enabled = true;
			this.PortraitTexture.enabled = true;
		}
	}

	// Token: 0x06004E84 RID: 20100 RVA: 0x0016269C File Offset: 0x0016089C
	public override void OnAssetLoaded(UnityEngine.Object loadedAsset)
	{
		base.OnAssetLoaded(loadedAsset);
		if (loadedAsset != null)
		{
			this.SetPortraitTexture(loadedAsset as Texture2D);
		}
	}

	// Token: 0x06004E85 RID: 20101 RVA: 0x001626C0 File Offset: 0x001608C0
	private IEnumerator GameCenterPhotoCallback(string path, Error error)
	{
		if (string.IsNullOrEmpty(path) || !SocialPoint.Base.Error.IsNullOrEmpty(error))
		{
			if (error == null || error.HasError)
			{
			}
			this.DownloadDragonThumbnail();
		}
		else
		{
			string url = string.Empty;
			if (path[0] == '/')
			{
				url = "file://" + path;
			}
			else
			{
				url = "file:///" + path;
			}
			WWW www = new WWW(url);
			yield return www;
			if (www.error != null)
			{
				this.DownloadDragonThumbnail();
			}
			ServiceLocator.Instance.SocialPictureReference.SetTexture(UserState.SocialPlatform.GAME_CENTER + "_" + this._userId, www.texture);
			this.SetPortraitTexture(www.texture);
		}
		yield break;
	}

	// Token: 0x04003DF5 RID: 15861
	public UISprite Background;

	// Token: 0x04003DF6 RID: 15862
	public UITexture PortraitTexture;

	// Token: 0x04003DF7 RID: 15863
	public GameObject LoadingObj;

	// Token: 0x04003DF8 RID: 15864
	private string _userId;

	// Token: 0x02000A71 RID: 2673
	public enum FriendType
	{
		// Token: 0x04003DFB RID: 15867
		FACEBOOK,
		// Token: 0x04003DFC RID: 15868
		GAME_CENTER,
		// Token: 0x04003DFD RID: 15869
		GOOGLE_PLAY,
		// Token: 0x04003DFE RID: 15870
		FAKE
	}
}
