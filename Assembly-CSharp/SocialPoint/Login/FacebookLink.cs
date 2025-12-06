using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.Social;
using SocialPoint.Utils;
using UnityEngine;

namespace SocialPoint.Login
{
	// Token: 0x02000513 RID: 1299
	public class FacebookLink : ILink
	{
		// Token: 0x06002B46 RID: 11078 RVA: 0x000C6A40 File Offset: 0x000C4C40
		public FacebookLink(MonoBehaviour behaviour, bool loginWithUi = true)
		{
			this._loginWithUi = loginWithUi;
			this._facebook = new PlatformFacebook(behaviour);
			this.Init();
		}

		// Token: 0x06002B47 RID: 11079 RVA: 0x000C6A64 File Offset: 0x000C4C64
		public FacebookLink(IFacebook facebook, bool loginWithUi = true)
		{
			this._loginWithUi = loginWithUi;
			this._facebook = facebook;
			this.Init();
		}

		// Token: 0x14000046 RID: 70
		// (add) Token: 0x06002B49 RID: 11081 RVA: 0x000C6A8C File Offset: 0x000C4C8C
		// (remove) Token: 0x06002B4A RID: 11082 RVA: 0x000C6AA8 File Offset: 0x000C4CA8
		private event StateChangeDelegate _eventStateChange;

		// Token: 0x06002B4B RID: 11083 RVA: 0x000C6AC4 File Offset: 0x000C4CC4
		private void Init()
		{
			this._facebook.StateChangeEvent += this.OnStateChanged;
		}

		// Token: 0x06002B4C RID: 11084 RVA: 0x000C6AE0 File Offset: 0x000C4CE0
		private FacebookUser GetFacebookUser(User user)
		{
			List<string> externalIds = user.GetExternalIds(FacebookLink.LinkName);
			if (this._facebook.User != null && externalIds.Contains(this._facebook.User.UserId))
			{
				return this._facebook.User;
			}
			foreach (FacebookUser facebookUser in this._facebook.Friends)
			{
				if (externalIds.Contains(facebookUser.UserId))
				{
					return facebookUser;
				}
			}
			return null;
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x06002B4D RID: 11085 RVA: 0x000C6B74 File Offset: 0x000C4D74
		public override string Name
		{
			get
			{
				return FacebookLink.LinkName;
			}
		}

		// Token: 0x06002B4E RID: 11086 RVA: 0x000C6B7C File Offset: 0x000C4D7C
		public override void OnNewLocalUser(LocalUser user)
		{
			base.OnNewLocalUser(user);
		}

		// Token: 0x06002B4F RID: 11087 RVA: 0x000C6B88 File Offset: 0x000C4D88
		public override void AddStateChangeDelegate(StateChangeDelegate cbk)
		{
			this._eventStateChange = (StateChangeDelegate)Delegate.Combine(this._eventStateChange, cbk);
		}

		// Token: 0x06002B50 RID: 11088 RVA: 0x000C6BA4 File Offset: 0x000C4DA4
		private void OnStateChanged()
		{
			if (this._eventStateChange != null && this._facebook != null && !this._facebook.IsConnecting)
			{
				if (this._facebook.IsConnected)
				{
					this._eventStateChange(LinkState.Connected);
				}
				else
				{
					this._eventStateChange(LinkState.Disconnected);
				}
			}
		}

		// Token: 0x06002B51 RID: 11089 RVA: 0x000C6C04 File Offset: 0x000C4E04
		public override void Login(ErrorDelegate cbk)
		{
			this._facebook.Login(delegate(Error err)
			{
				this.OnLogin(err, cbk);
			}, this._loginWithUi);
		}

		// Token: 0x06002B52 RID: 11090 RVA: 0x000C6C44 File Offset: 0x000C4E44
		private void OnLogin(Error err, ErrorDelegate cbk)
		{
			if (!Error.IsNullOrEmpty(err) && err.Code == IFacebook.ErrorLoginNeedsUI)
			{
				err = null;
			}
			if (cbk != null)
			{
				cbk(err);
			}
		}

		// Token: 0x06002B53 RID: 11091 RVA: 0x000C6C74 File Offset: 0x000C4E74
		public void Logout(ErrorDelegate cbk)
		{
			this._facebook.Logout(delegate(Error err)
			{
				if (cbk != null)
				{
					cbk(err);
				}
			});
		}

		// Token: 0x06002B54 RID: 11092 RVA: 0x000C6CA8 File Offset: 0x000C4EA8
		public override void NotifyAppRequestRecipients(AppRequest req, ErrorDelegate cbk)
		{
			FacebookAppRequest facebookAppRequest = new FacebookAppRequest(req.Description);
			facebookAppRequest.FrictionLess = true;
			facebookAppRequest.Title = req.Title;
			List<string> list = new List<string>();
			foreach (User user in req.Recipients)
			{
				list.AddRange(user.GetExternalIds(FacebookLink.LinkName));
			}
			if (list.Count > 0)
			{
				facebookAppRequest.To = list;
				this._facebook.SendAppRequest(facebookAppRequest, delegate(FacebookAppRequest appReq, Error err)
				{
					cbk(err);
				});
			}
			else if (cbk != null)
			{
				cbk(null);
			}
		}

		// Token: 0x06002B55 RID: 11093 RVA: 0x000C6D64 File Offset: 0x000C4F64
		public override void UpdateUser(User user)
		{
			FacebookUser facebookUser = this.GetFacebookUser(user);
			if (facebookUser != null)
			{
				user.AddName(facebookUser.Name, string.Empty);
			}
		}

		// Token: 0x06002B56 RID: 11094 RVA: 0x000C6D98 File Offset: 0x000C4F98
		public override void UpdateLocalUser(LocalUser user)
		{
			if (this._facebook.IsConnected && this._facebook.User != null)
			{
				user.AddLink(this._facebook.User.UserId, this.Name);
				user.AddName(this._facebook.User.Name, this.Name);
			}
		}

		// Token: 0x06002B57 RID: 11095 RVA: 0x000C6E04 File Offset: 0x000C5004
		public override AttrDic GetLinkData()
		{
			FacebookUser user = this._facebook.User;
			AttrDic attrDic = new AttrDic(null);
			attrDic.SetValue("external_id", user.UserId);
			attrDic.SetValue("fb_access_token", user.AccessToken);
			return attrDic;
		}

		// Token: 0x06002B58 RID: 11096 RVA: 0x000C6E4C File Offset: 0x000C504C
		public override void GetFriendsData(ref List<UserMapping> mappings)
		{
			foreach (FacebookUser facebookUser in this._facebook.Friends)
			{
				mappings.Add(new UserMapping(facebookUser.UserId, this.Name));
			}
		}

		// Token: 0x06002B59 RID: 11097 RVA: 0x000C6E9C File Offset: 0x000C509C
		public override void UpdateUserPhoto(User user, uint photoSize, ErrorDelegate cbk)
		{
			List<string> externalIds = user.GetExternalIds(FacebookLink.LinkName);
			if (externalIds.Count > 0 && externalIds[0].Length > 0)
			{
				string linkName = this.Name;
				this._facebook.LoadPhoto(externalIds[0], delegate(Texture2D texture, Error err)
				{
					if (Error.IsNullOrEmpty(err))
					{
						string text = string.Concat(new object[]
						{
							Application.temporaryCachePath,
							"/SPLoginFacebook/",
							user.Id,
							"_",
							photoSize.ToString(),
							".png"
						});
						err = ImageUtils.SaveTextureToFile(texture, text);
						if (Error.IsNullOrEmpty(err))
						{
							user.AddPhotoPath(text, linkName);
						}
					}
					if (cbk != null)
					{
						cbk(err);
					}
				});
			}
			else if (cbk != null)
			{
				cbk(null);
			}
		}

		// Token: 0x06002B5A RID: 11098 RVA: 0x000C6F48 File Offset: 0x000C5148
		public override bool IsFriend(User user)
		{
			return this.GetFacebookUser(user) != null;
		}

		// Token: 0x06002B5B RID: 11099 RVA: 0x000C6F58 File Offset: 0x000C5158
		public override void Logout()
		{
			this._facebook.Logout(null);
		}

		// Token: 0x06002B5C RID: 11100 RVA: 0x000C6F68 File Offset: 0x000C5168
		public override void SetSilent(bool silent)
		{
			this._loginWithUi = !silent;
		}

		// Token: 0x04001ECE RID: 7886
		private IFacebook _facebook;

		// Token: 0x04001ECF RID: 7887
		private bool _loginWithUi;

		// Token: 0x04001ED0 RID: 7888
		public static readonly string LinkName = "fb";
	}
}
