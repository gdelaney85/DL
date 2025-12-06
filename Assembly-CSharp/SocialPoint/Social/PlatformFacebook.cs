using System;
using System.Collections;
using System.Collections.Generic;
using Facebook.Unity;
using SocialPoint.Attributes;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Social
{
	// Token: 0x02000574 RID: 1396
	public class PlatformFacebook : IFacebook
	{
		// Token: 0x06003001 RID: 12289 RVA: 0x000D4868 File Offset: 0x000D2A68
		public PlatformFacebook(MonoBehaviour behaviour)
		{
			this._behaviour = behaviour;
		}

		// Token: 0x14000081 RID: 129
		// (add) Token: 0x06003002 RID: 12290 RVA: 0x000D489C File Offset: 0x000D2A9C
		// (remove) Token: 0x06003003 RID: 12291 RVA: 0x000D48B8 File Offset: 0x000D2AB8
		private event ErrorDelegate _eventCallback;

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06003004 RID: 12292 RVA: 0x000D48D4 File Offset: 0x000D2AD4
		// (set) Token: 0x06003005 RID: 12293 RVA: 0x000D48DC File Offset: 0x000D2ADC
		public PlatformFacebook.States State
		{
			get
			{
				return this._state;
			}
			private set
			{
				if (this._state != value)
				{
					this._state = value;
					base.NotifyStateChanged();
				}
			}
		}

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06003006 RID: 12294 RVA: 0x000D48F8 File Offset: 0x000D2AF8
		public override List<string> LoginPermissions
		{
			get
			{
				return this._loginPermissions;
			}
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06003007 RID: 12295 RVA: 0x000D4900 File Offset: 0x000D2B00
		public override bool IsConnected
		{
			get
			{
				return this.State == PlatformFacebook.States.LoggedIn;
			}
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06003008 RID: 12296 RVA: 0x000D490C File Offset: 0x000D2B0C
		public override bool IsConnecting
		{
			get
			{
				return this.State == PlatformFacebook.States.LoggingIn || this.State == PlatformFacebook.States.LoggingOut;
			}
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06003009 RID: 12297 RVA: 0x000D4928 File Offset: 0x000D2B28
		public override bool HasError
		{
			get
			{
				return this.State == PlatformFacebook.States.Error;
			}
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x0600300A RID: 12298 RVA: 0x000D4934 File Offset: 0x000D2B34
		public override List<FacebookUser> Friends
		{
			get
			{
				return this._friends;
			}
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x0600300B RID: 12299 RVA: 0x000D493C File Offset: 0x000D2B3C
		public override FacebookUser User
		{
			get
			{
				return this._user;
			}
		}

		// Token: 0x0600300C RID: 12300 RVA: 0x000D4944 File Offset: 0x000D2B44
		public override void SendAppRequest(FacebookAppRequest req, FacebookAppRequestDelegate cbk = null)
		{
			FB.AppRequest(req.Message ?? string.Empty, (req.To.Count <= 0) ? null : req.To.ToArray(), req.Filters, req.ExcludeIds, null, req.AdditionalDataToString(), req.Title ?? string.Empty, delegate(IAppRequestResult response)
			{
				Error err = null;
				if (!string.IsNullOrEmpty(response.Error))
				{
					err = new Error(response.Error);
				}
				if (!string.IsNullOrEmpty(response.RawResult))
				{
					req.ResultUrl = response.RawResult;
					if (req.RequestCancelled)
					{
						err = new Error(IFacebook.ErrorDialogCancelled);
					}
				}
				if (this.SuccessResponse(err))
				{
					List<string> list = new List<string>(req.ResultParams["to"].ToString().Split(new char[]
					{
						','
					}));
					int num = 0;
					while (list != null && num < list.Count)
					{
						string text = list[num];
						if (!string.IsNullOrEmpty(text) && !req.Processed.Contains(text))
						{
							req.Processed.Add(text);
						}
						num++;
					}
				}
				if (this.FinishResponse(err, req) && cbk != null)
				{
					cbk(req, err);
				}
			});
		}

		// Token: 0x0600300D RID: 12301 RVA: 0x000D4A04 File Offset: 0x000D2C04
		private bool SuccessResponse(Error err)
		{
			return err == null || !err.HasError;
		}

		// Token: 0x0600300E RID: 12302 RVA: 0x000D4A18 File Offset: 0x000D2C18
		private bool FinishResponse(Error err, FacebookAppRequest req)
		{
			return (err != null && err.HasError) || req.To == null || req.To.Count == 0 || req.Processed.Count == req.To.Count;
		}

		// Token: 0x0600300F RID: 12303 RVA: 0x000D4A6C File Offset: 0x000D2C6C
		public override void PostOnWallWithDialog(FacebookWallPost post, FacebookWallPostDelegate cbk = null)
		{
			string text = post.To;
			if (text == "me")
			{
				text = string.Empty;
			}
			FB.FeedShare(text, post.Link, post.Name, post.Caption, post.Description, post.Picture, string.Empty, delegate(IShareResult response)
			{
				Error err = null;
				if (!string.IsNullOrEmpty(response.Error))
				{
					err = new Error(response.Error);
				}
				if (!string.IsNullOrEmpty(response.RawResult))
				{
					JsonAttrParser jsonAttrParser = new JsonAttrParser();
					Attr attr = jsonAttrParser.ParseString(response.RawResult);
					post.PostId = attr.AsDic.GetValue("post_id").ToString();
				}
				if (cbk != null)
				{
					cbk(post, err);
				}
			});
		}

		// Token: 0x06003010 RID: 12304 RVA: 0x000D4B00 File Offset: 0x000D2D00
		private bool HasPermissions(List<string> permissions)
		{
			List<string>.Enumerator enumerator = permissions.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (this._userPermissions == null || !this._userPermissions.Contains(enumerator.Current))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06003011 RID: 12305 RVA: 0x000D4B4C File Offset: 0x000D2D4C
		public override void AskForPermissions(List<string> permissions, FacebookPermissionsDelegate cbk = null)
		{
			List<string> userPermissions = this._userPermissions;
			Error err = null;
			if (!this.HasPermissions(permissions))
			{
				err = new Error("User does not have the requested permissions.");
			}
			if (cbk != null)
			{
				cbk(userPermissions, err);
			}
		}

		// Token: 0x06003012 RID: 12306 RVA: 0x000D4B88 File Offset: 0x000D2D88
		private void SessionCompletionHandler(Error err)
		{
			if (this.State == PlatformFacebook.States.LoggingIn)
			{
				this.DidLogin(err, this._eventCallback);
			}
			else if (this.State == PlatformFacebook.States.LoggingOut)
			{
				this.DidLogout(err, this._eventCallback);
			}
			else if (this.State == PlatformFacebook.States.LoginCancelled)
			{
				this.State = PlatformFacebook.States.LoggedOut;
				this.DidLoginCancelled(err, this._eventCallback);
			}
			this._eventCallback = null;
		}

		// Token: 0x06003013 RID: 12307 RVA: 0x000D4BF8 File Offset: 0x000D2DF8
		private void DidLogin(Error err, ErrorDelegate cbk)
		{
			if (!Error.IsNullOrEmpty(err))
			{
				if (this._loginRetries < this._maxLoginRetries)
				{
					this._loginRetries += 1U;
					FB.LogOut();
					this.DoLogin(cbk, true);
					return;
				}
				this.State = PlatformFacebook.States.Error;
				if (cbk != null)
				{
					cbk(err);
				}
			}
			else
			{
				this.GetLoginSessionInfo(cbk);
			}
		}

		// Token: 0x06003014 RID: 12308 RVA: 0x000D4C60 File Offset: 0x000D2E60
		private void OnLoginEnd(Error err, ErrorDelegate cbk)
		{
			if (!Error.IsNullOrEmpty(err))
			{
				this.State = PlatformFacebook.States.Error;
			}
			else
			{
				this.State = PlatformFacebook.States.LoggedIn;
			}
			if (cbk != null)
			{
				cbk(err);
			}
			if (!string.IsNullOrEmpty(this.GetLoginSessionUID()))
			{
				string result = this.State.ToString();
				if (!Error.IsNullOrEmpty(err) && (err.Code == IFacebook.ErrorDialogButtonCancelled || err.Code == IFacebook.ErrorDialogCancelled))
				{
					result = PlatformFacebook.States.LoginCancelled.ToString();
				}
				base.TrackLoginEndEvent(this.GetLoginSessionUID(), result);
				this.ClearLoginSessionUID();
			}
		}

		// Token: 0x06003015 RID: 12309 RVA: 0x000D4D04 File Offset: 0x000D2F04
		private void OnLoginEndWithoutErrors(Error err, ErrorDelegate cbk)
		{
			if (cbk != null)
			{
				cbk(err);
			}
			this.State = PlatformFacebook.States.LoggedIn;
			if (!string.IsNullOrEmpty(this.GetLoginSessionUID()))
			{
				base.TrackLoginEndEvent(this.GetLoginSessionUID(), this.State.ToString());
				this.ClearLoginSessionUID();
			}
		}

		// Token: 0x06003016 RID: 12310 RVA: 0x000D4D58 File Offset: 0x000D2F58
		private void DidLogout(Error err, ErrorDelegate cbk)
		{
			this._user = new FacebookUser(string.Empty, string.Empty, false);
			this._friends.Clear();
			if (!Error.IsNullOrEmpty(err))
			{
				this.State = PlatformFacebook.States.Error;
			}
			else
			{
				this.State = PlatformFacebook.States.LoggedOut;
			}
			if (cbk != null)
			{
				cbk(err);
			}
		}

		// Token: 0x06003017 RID: 12311 RVA: 0x000D4DB4 File Offset: 0x000D2FB4
		private void DidLoginCancelled(Error err, ErrorDelegate cbk)
		{
			if (cbk != null)
			{
				Error err2 = (err == null) ? new Error(IFacebook.ErrorDialogCancelled) : err;
				cbk(err2);
			}
		}

		// Token: 0x06003018 RID: 12312 RVA: 0x000D4DE8 File Offset: 0x000D2FE8
		private FacebookUser ParseUser(AttrDic dicUser)
		{
			string text = dicUser.GetValue("id").ToString();
			string text2 = dicUser.GetValue("name").ToString();
			if (text != null && text2 != null)
			{
				bool usesApp = dicUser.GetValue("installed").ToBool();
				FacebookUser facebookUser = new FacebookUser(text, text2, usesApp);
				AttrDic asDic = dicUser.Get("picture").AsDic.Get("data").AsDic;
				if (!asDic.GetValue("is_silhouette").ToBool())
				{
					facebookUser.PhotoUrl = asDic.GetValue("url").ToString();
				}
				return facebookUser;
			}
			return null;
		}

		// Token: 0x06003019 RID: 12313 RVA: 0x000D4E90 File Offset: 0x000D3090
		private void GetLoginSessionInfo(ErrorDelegate cbk)
		{
			uint userPhotoSize = this.UserPhotoSize;
			string query = string.Concat(new object[]
			{
				"me?fields=id,name,installed,picture.width(",
				userPhotoSize,
				").height(",
				userPhotoSize,
				")"
			});
			FB.API(query, HttpMethod.GET, delegate(IGraphResult result)
			{
				if (!string.IsNullOrEmpty(result.Error))
				{
					if (cbk != null)
					{
						cbk(new Error(result.Error));
					}
				}
				else
				{
					JsonAttrParser jsonAttrParser = new JsonAttrParser();
					Attr attr = jsonAttrParser.ParseString(result.RawResult);
					this._user = this.ParseUser(attr.AsDic);
					if (this._user != null)
					{
						this._user.AccessToken = AccessToken.CurrentAccessToken.TokenString;
						this._userPermissions = new List<string>(AccessToken.CurrentAccessToken.Permissions);
						this.GetLoginFriendsInfo("/me/friends", delegate(Error err)
						{
							if (!Error.IsNullOrEmpty(err))
							{
								this.OnLoginEndWithoutErrors(err, cbk);
							}
							else
							{
								this.GetLoginFriendsInfo("/me/invitable_friends", delegate(Error err2)
								{
									this.OnLoginEndWithoutErrors(null, cbk);
								});
							}
						});
					}
					else if (cbk != null)
					{
						cbk(new Error("Could not read the user json"));
					}
				}
			}, null);
		}

		// Token: 0x0600301A RID: 12314 RVA: 0x000D4F04 File Offset: 0x000D3104
		public override void GetLoginFriendsInfo(string path, ErrorDelegate cbk)
		{
			uint userPhotoSize = this.UserPhotoSize;
			string text = string.Concat(new object[]
			{
				path,
				"?fields=id,name,installed,picture.width(",
				userPhotoSize,
				").height(",
				userPhotoSize,
				")"
			});
			FB.API(text.ToString(), HttpMethod.GET, delegate(IGraphResult result)
			{
				Error err = new Error(result.Error);
				if (Error.IsNullOrEmpty(err))
				{
					JsonAttrParser jsonAttrParser = new JsonAttrParser();
					Attr attr = jsonAttrParser.ParseString(result.RawResult);
					AttrList asList = attr.AsDic.Get("data").AsList;
					for (int i = 0; i < asList.Count; i++)
					{
						FacebookUser facebookUser = this.ParseUser(asList[i].AsDic);
						if (facebookUser != null && !this._friends.Contains(facebookUser))
						{
							this._friends.Add(facebookUser);
						}
					}
				}
				if (cbk != null)
				{
					cbk(err);
				}
			}, null);
		}

		// Token: 0x0600301B RID: 12315 RVA: 0x000D4F80 File Offset: 0x000D3180
		public override void Login(ErrorDelegate cbk = null, bool withUi = true)
		{
			if (this.State == PlatformFacebook.States.LoggedIn)
			{
				if (cbk != null)
				{
					cbk(null);
				}
				return;
			}
			if (this.State != PlatformFacebook.States.LoggedOut && this.State != PlatformFacebook.States.Error)
			{
				if (cbk != null)
				{
					Error err = null;
					if (this.State == PlatformFacebook.States.LoggingIn)
					{
						err = new Error("Currently logging in.");
					}
					if (this.State == PlatformFacebook.States.LoggingOut)
					{
						err = new Error("Currently logging out.");
					}
					cbk(err);
				}
				return;
			}
			this.CreateLoginSessionUID();
			base.TrackLoginStartEvent(this.GetLoginSessionUID());
			this.State = PlatformFacebook.States.LoggingIn;
			if (!string.IsNullOrEmpty(FB.AppId))
			{
				this.checkHasAccess(cbk, withUi);
			}
			else
			{
				FB.Init(delegate()
				{
					this.checkHasAccess(cbk, withUi);
				}, null, null);
			}
		}

		// Token: 0x0600301C RID: 12316 RVA: 0x000D5080 File Offset: 0x000D3280
		private void checkHasAccess(ErrorDelegate cbk, bool withUi)
		{
			if (AccessToken.CurrentAccessToken != null)
			{
				this.DidLogin(null, cbk);
			}
			else
			{
				this.DoLogin(cbk, withUi);
			}
		}

		// Token: 0x0600301D RID: 12317 RVA: 0x000D50A4 File Offset: 0x000D32A4
		private void DoLogin(ErrorDelegate cbk, bool withUi)
		{
			if (!withUi && AccessToken.CurrentAccessToken == null)
			{
				if (cbk != null)
				{
					Error err = new Error(IFacebook.ErrorLoginNeedsUI, "Login needs ui.");
					cbk(err);
				}
				return;
			}
			this._eventCallback = (ErrorDelegate)Delegate.Combine(this._eventCallback, new ErrorDelegate(delegate(Error epet)
			{
				this.OnLoginEnd(epet, cbk);
			}));
			FB.LogInWithReadPermissions(this._loginPermissions, delegate(ILoginResult response)
			{
				Error err2 = new Error(response.Error);
				if (Error.IsNullOrEmpty(err2) && !FB.IsLoggedIn)
				{
					err2 = new Error(IFacebook.ErrorDialogCancelled, "Login cancelled.");
					this.State = PlatformFacebook.States.LoginCancelled;
				}
				this.SessionCompletionHandler(err2);
			});
		}

		// Token: 0x0600301E RID: 12318 RVA: 0x000D5138 File Offset: 0x000D3338
		public override void QueryGraph(FacebookGraphQuery query, FacebookGraphQueryDelegate cbk = null)
		{
			Dictionary<string, string> flatParams = query.FlatParams;
			FacebookGraphQuery.MethodType method = query.Method;
			HttpMethod method2;
			if (method != FacebookGraphQuery.MethodType.POST)
			{
				if (method != FacebookGraphQuery.MethodType.DELETE)
				{
					method2 = HttpMethod.GET;
				}
				else
				{
					method2 = HttpMethod.DELETE;
				}
			}
			else
			{
				method2 = HttpMethod.POST;
			}
			FB.API(query.Path, method2, delegate(IGraphResult response)
			{
				Error err = new Error(response.Error);
				if (Error.IsNullOrEmpty(err))
				{
					JsonAttrParser jsonAttrParser = new JsonAttrParser();
					Attr attr = jsonAttrParser.ParseString(response.RawResult);
					query.Response = attr.AsDic;
				}
				if (cbk != null)
				{
					cbk(query, err);
				}
			}, flatParams);
		}

		// Token: 0x0600301F RID: 12319 RVA: 0x000D51B8 File Offset: 0x000D33B8
		public override void Logout(ErrorDelegate cbk = null)
		{
			if (this.State == PlatformFacebook.States.LoggedOut)
			{
				if (cbk != null)
				{
					cbk(null);
				}
				return;
			}
			if (this.State != PlatformFacebook.States.LoggedIn && this.State != PlatformFacebook.States.Error)
			{
				if (cbk != null)
				{
					Error err = null;
					if (this.State == PlatformFacebook.States.LoggingIn)
					{
						err = new Error("Currently logging in.");
					}
					if (this.State == PlatformFacebook.States.LoggingOut)
					{
						err = new Error("Currently logging out.");
					}
					cbk(err);
				}
				return;
			}
			this.State = PlatformFacebook.States.LoggingOut;
			this._eventCallback = cbk;
			FB.LogOut();
			this.SessionCompletionHandler(null);
		}

		// Token: 0x170007C8 RID: 1992
		// (set) Token: 0x06003020 RID: 12320 RVA: 0x000D5250 File Offset: 0x000D3450
		public override string AppId
		{
			set
			{
				throw new Exception("Unity Facebook SDK does not have the option to set the app id programatically.");
			}
		}

		// Token: 0x06003021 RID: 12321 RVA: 0x000D525C File Offset: 0x000D345C
		private IEnumerator LoadPhotoFromUrlCorroutine(string url, FacebookPhotoDelegate cbk = null)
		{
			WWW www = new WWW(url);
			yield return www;
			if (cbk != null)
			{
				cbk(www.texture, new Error(www.error));
			}
			yield break;
		}

		// Token: 0x06003022 RID: 12322 RVA: 0x000D528C File Offset: 0x000D348C
		private void LoadPhotoFromUrl(string url, FacebookPhotoDelegate cbk = null)
		{
			this._behaviour.StartCoroutine(this.LoadPhotoFromUrlCorroutine(url, cbk));
		}

		// Token: 0x06003023 RID: 12323 RVA: 0x000D52A4 File Offset: 0x000D34A4
		public override void LoadPhoto(string userId, FacebookPhotoDelegate cbk = null)
		{
			if (this._user != null && userId == this._user.UserId && !string.IsNullOrEmpty(this._user.PhotoUrl))
			{
				this.LoadPhotoFromUrl(this._user.PhotoUrl, cbk);
			}
			if (this._friends != null)
			{
				for (int i = 0; i < this._friends.Count; i++)
				{
					FacebookUser facebookUser = this._friends[i];
					if (this._user != null && userId == facebookUser.UserId && !string.IsNullOrEmpty(facebookUser.PhotoUrl))
					{
						this.LoadPhotoFromUrl(facebookUser.PhotoUrl, cbk);
						return;
					}
				}
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("redirect", "1");
			dictionary.Add("type", "square");
			dictionary.Add("width", this.UserPhotoSize.ToString());
			dictionary.Add("height", this.UserPhotoSize.ToString());
			FB.API(userId + "/picture", HttpMethod.GET, delegate(IGraphResult response)
			{
				if (cbk != null)
				{
					cbk(response.Texture, new Error(response.Error));
				}
			}, dictionary);
		}

		// Token: 0x06003024 RID: 12324 RVA: 0x000D53FC File Offset: 0x000D35FC
		private void CreateLoginSessionUID()
		{
			this._loginSessionUID = SocialEventTracker.CreateLoginSessionUID();
		}

		// Token: 0x06003025 RID: 12325 RVA: 0x000D540C File Offset: 0x000D360C
		private void ClearLoginSessionUID()
		{
			this._loginSessionUID = string.Empty;
		}

		// Token: 0x06003026 RID: 12326 RVA: 0x000D541C File Offset: 0x000D361C
		private string GetLoginSessionUID()
		{
			return this._loginSessionUID;
		}

		// Token: 0x040021DF RID: 8671
		private PlatformFacebook.States _state = PlatformFacebook.States.LoggedOut;

		// Token: 0x040021E0 RID: 8672
		private FacebookUser _user;

		// Token: 0x040021E1 RID: 8673
		private uint _loginRetries;

		// Token: 0x040021E2 RID: 8674
		private uint _maxLoginRetries = 3U;

		// Token: 0x040021E3 RID: 8675
		private List<FacebookUser> _friends = new List<FacebookUser>();

		// Token: 0x040021E4 RID: 8676
		private List<string> _loginPermissions = new List<string>();

		// Token: 0x040021E5 RID: 8677
		private List<string> _userPermissions;

		// Token: 0x040021E6 RID: 8678
		private MonoBehaviour _behaviour;

		// Token: 0x040021E7 RID: 8679
		private string _loginSessionUID;

		// Token: 0x02000575 RID: 1397
		public enum States
		{
			// Token: 0x040021EA RID: 8682
			LoggedIn,
			// Token: 0x040021EB RID: 8683
			LoggingIn,
			// Token: 0x040021EC RID: 8684
			LoggedOut,
			// Token: 0x040021ED RID: 8685
			LoggingOut,
			// Token: 0x040021EE RID: 8686
			LoginCancelled,
			// Token: 0x040021EF RID: 8687
			Error
		}
	}
}
