using System;
using System.Collections;
using System.Collections.Generic;
using Facebook.MiniJSON;
using Facebook.Unity;
using UnityEngine;

// Token: 0x02000C39 RID: 3129
public class SocialPictureManager : MonoBehaviour
{
	// Token: 0x17000B25 RID: 2853
	// (get) Token: 0x06005DFA RID: 24058 RVA: 0x001AEE78 File Offset: 0x001AD078
	public static SocialPictureManager Instance
	{
		get
		{
			return SocialPictureManager._instance;
		}
	}

	// Token: 0x06005DFB RID: 24059 RVA: 0x001AEE80 File Offset: 0x001AD080
	private void Awake()
	{
		SocialPictureManager._instance = this;
	}

	// Token: 0x06005DFC RID: 24060 RVA: 0x001AEE88 File Offset: 0x001AD088
	private void Start()
	{
		this._sFBAvatars = new Dictionary<string, SocialPictureManager.FacebookAvatar>();
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x06005DFD RID: 24061 RVA: 0x001AEEA0 File Offset: 0x001AD0A0
	private void OnDestroy()
	{
		SocialPictureManager._instance = null;
	}

	// Token: 0x06005DFE RID: 24062 RVA: 0x001AEEA8 File Offset: 0x001AD0A8
	public void getAvatar(string userId, SocialPictureManager.Callback callback)
	{
		if (this._sFBAvatars.ContainsKey(userId))
		{
			SocialPictureManager.FacebookAvatar facebookAvatar = this._sFBAvatars[userId];
			if (facebookAvatar.texture == null)
			{
				SocialPictureManager.FacebookAvatar facebookAvatar2 = facebookAvatar;
				facebookAvatar2.callback = (SocialPictureManager.Callback)Delegate.Combine(facebookAvatar2.callback, callback);
			}
			else
			{
				callback(facebookAvatar.texture);
			}
		}
		else
		{
			SocialPictureManager.FacebookAvatar fbAvatar = new SocialPictureManager.FacebookAvatar();
			this._sFBAvatars.Add(userId, fbAvatar);
			SocialPictureManager.FacebookAvatar fbAvatar2 = fbAvatar;
			fbAvatar2.callback = (SocialPictureManager.Callback)Delegate.Combine(fbAvatar2.callback, callback);
			if (userId.Length > 2)
			{
				this.LoadPictureAPI(SocialPictureManager.GetPictureURL(userId, new int?(64), new int?(64), null), delegate(Texture pictureTexture)
				{
					if (pictureTexture != null)
					{
						fbAvatar.texture = pictureTexture;
						if (fbAvatar.callback != null)
						{
							fbAvatar.callback(pictureTexture);
							fbAvatar.callback = null;
						}
					}
				});
			}
			else
			{
				string url = string.Concat(new string[]
				{
					"file://",
					Application.streamingAssetsPath,
					"/FriendThumbs/fb_thumb_",
					userId,
					".jpg"
				});
				base.StartCoroutine(this.LoadPictureEnumerator(url, delegate(Texture pictureTexture)
				{
					if (pictureTexture != null)
					{
						fbAvatar.texture = pictureTexture;
						if (fbAvatar.callback != null)
						{
							fbAvatar.callback(pictureTexture);
							fbAvatar.callback = null;
						}
					}
				}));
			}
		}
	}

	// Token: 0x06005DFF RID: 24063 RVA: 0x001AEFD4 File Offset: 0x001AD1D4
	public void cancelGetAvatar(string userId, SocialPictureManager.Callback callback)
	{
		if (this._sFBAvatars.ContainsKey(userId))
		{
			SocialPictureManager.FacebookAvatar facebookAvatar = this._sFBAvatars[userId];
			facebookAvatar.callback = (SocialPictureManager.Callback)Delegate.Remove(facebookAvatar.callback, callback);
		}
	}

	// Token: 0x06005E00 RID: 24064 RVA: 0x001AF00C File Offset: 0x001AD20C
	public static string GetPictureURL(string facebookID, int? width = null, int? height = null, string type = null)
	{
		string text = string.Format("/{0}/picture", facebookID);
		string text2 = (width == null) ? string.Empty : ("&width=" + width.ToString());
		text2 += ((height == null) ? string.Empty : ("&height=" + height.ToString()));
		text2 += ((type == null) ? string.Empty : ("&type=" + type));
		text2 += "&redirect=false";
		if (text2 != string.Empty)
		{
			text = text + "?g" + text2;
		}
		return text;
	}

	// Token: 0x06005E01 RID: 24065 RVA: 0x001AF0C8 File Offset: 0x001AD2C8
	public static string DeserializePictureURLString(string response)
	{
		return SocialPictureManager.DeserializePictureURLObject(Json.Deserialize(response));
	}

	// Token: 0x06005E02 RID: 24066 RVA: 0x001AF0D8 File Offset: 0x001AD2D8
	public static string DeserializePictureURLObject(object pictureObj)
	{
		Dictionary<string, object> dictionary = (Dictionary<string, object>)((Dictionary<string, object>)pictureObj)["data"];
		object obj = null;
		if (dictionary.TryGetValue("url", out obj))
		{
			return (string)obj;
		}
		return null;
	}

	// Token: 0x06005E03 RID: 24067 RVA: 0x001AF118 File Offset: 0x001AD318
	private IEnumerator LoadPictureEnumerator(string url, SocialPictureManager.LoadPictureCallback callback)
	{
		WWW www = new WWW(url);
		yield return www;
		callback(www.texture);
		yield break;
	}

	// Token: 0x06005E04 RID: 24068 RVA: 0x001AF148 File Offset: 0x001AD348
	private void LoadPictureAPI(string url, SocialPictureManager.LoadPictureCallback callback)
	{
		FB.API(url, HttpMethod.GET, delegate(IGraphResult result)
		{
			if (result.Error != null)
			{
				Debug.LogError(result.Error);
				return;
			}
			string url2 = SocialPictureManager.DeserializePictureURLString(result.RawResult);
			this.StartCoroutine(this.LoadPictureEnumerator(url2, callback));
		}, null);
	}

	// Token: 0x06005E05 RID: 24069 RVA: 0x001AF180 File Offset: 0x001AD380
	private void LoadPictureURL(string url, SocialPictureManager.LoadPictureCallback callback)
	{
		base.StartCoroutine(this.LoadPictureEnumerator(url, callback));
	}

	// Token: 0x04004E77 RID: 20087
	private Dictionary<string, SocialPictureManager.FacebookAvatar> _sFBAvatars;

	// Token: 0x04004E78 RID: 20088
	private static SocialPictureManager _instance;

	// Token: 0x02000C3A RID: 3130
	public class FacebookAvatar
	{
		// Token: 0x04004E79 RID: 20089
		public SocialPictureManager.Callback callback;

		// Token: 0x04004E7A RID: 20090
		public Texture texture;
	}

	// Token: 0x02000E9B RID: 3739
	// (Invoke) Token: 0x0600702A RID: 28714
	public delegate void Callback(Texture texture);

	// Token: 0x02000E9C RID: 3740
	// (Invoke) Token: 0x0600702E RID: 28718
	private delegate void LoadPictureCallback(Texture texture);
}
