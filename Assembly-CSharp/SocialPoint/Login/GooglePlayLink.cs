using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.Social;

namespace SocialPoint.Login
{
	// Token: 0x02000515 RID: 1301
	public class GooglePlayLink : ILink
	{
		// Token: 0x06002B74 RID: 11124 RVA: 0x000C7508 File Offset: 0x000C5708
		public GooglePlayLink(bool silent)
		{
			this._googlePlay = new UnityGoogle();
			this._loginSilent = silent;
			this.Init();
		}

		// Token: 0x06002B75 RID: 11125 RVA: 0x000C7528 File Offset: 0x000C5728
		public GooglePlayLink(IGoogle googlePlay, bool silent)
		{
			this._googlePlay = googlePlay;
			this._loginSilent = silent;
			this.Init();
		}

		// Token: 0x14000048 RID: 72
		// (add) Token: 0x06002B77 RID: 11127 RVA: 0x000C7550 File Offset: 0x000C5750
		// (remove) Token: 0x06002B78 RID: 11128 RVA: 0x000C756C File Offset: 0x000C576C
		private event StateChangeDelegate _eventStateChange;

		// Token: 0x06002B79 RID: 11129 RVA: 0x000C7588 File Offset: 0x000C5788
		private void Init()
		{
			this._googlePlay.StateChangeEvent += this.OnStateChanged;
		}

		// Token: 0x06002B7A RID: 11130 RVA: 0x000C75A4 File Offset: 0x000C57A4
		private void GetUserIdsFromLinkData(Attr linkData, ref List<string> userIds)
		{
			if (linkData.AttrType == AttrType.VALUE)
			{
				userIds.Add(linkData.AsValue.ToString());
			}
			else if (linkData.AttrType == AttrType.LIST)
			{
				userIds.AddRange(linkData.AsList.ToList<string>());
			}
			else if (linkData.AttrType == AttrType.DICTIONARY)
			{
				this.GetUserIdsFromLinkData(linkData.AsDic.Get(this.Name), ref userIds);
			}
		}

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x06002B7B RID: 11131 RVA: 0x000C761C File Offset: 0x000C581C
		public override string Name
		{
			get
			{
				return GooglePlayLink.LinkName;
			}
		}

		// Token: 0x06002B7C RID: 11132 RVA: 0x000C7624 File Offset: 0x000C5824
		public override void OnNewLocalUser(LocalUser user)
		{
			base.OnNewLocalUser(user);
		}

		// Token: 0x06002B7D RID: 11133 RVA: 0x000C7630 File Offset: 0x000C5830
		public override void AddStateChangeDelegate(StateChangeDelegate cbk)
		{
			this._eventStateChange = (StateChangeDelegate)Delegate.Combine(this._eventStateChange, cbk);
		}

		// Token: 0x06002B7E RID: 11134 RVA: 0x000C764C File Offset: 0x000C584C
		private void OnStateChanged()
		{
			if (this._eventStateChange != null && this._googlePlay != null)
			{
				if (this._googlePlay.IsConnected)
				{
					this._eventStateChange(LinkState.Connected);
				}
				else
				{
					this._eventStateChange(LinkState.Disconnected);
				}
			}
		}

		// Token: 0x06002B7F RID: 11135 RVA: 0x000C769C File Offset: 0x000C589C
		public override void Login(ErrorDelegate cbk)
		{
			this._googlePlay.Login(this._loginSilent, delegate(Error err)
			{
				this.OnLogin(err, cbk);
			});
		}

		// Token: 0x06002B80 RID: 11136 RVA: 0x000C76DC File Offset: 0x000C58DC
		private void OnLogin(Error err, ErrorDelegate cbk)
		{
			if (!Error.IsNullOrEmpty(err) && err.Code == IGameCenter.ErrorLoginCancelled)
			{
				err = null;
			}
			if (cbk != null)
			{
				cbk(err);
			}
		}

		// Token: 0x06002B81 RID: 11137 RVA: 0x000C770C File Offset: 0x000C590C
		public override void NotifyAppRequestRecipients(AppRequest req, ErrorDelegate cbk)
		{
			if (cbk != null)
			{
				cbk(null);
			}
		}

		// Token: 0x06002B82 RID: 11138 RVA: 0x000C771C File Offset: 0x000C591C
		public override void UpdateUser(User user)
		{
			if (this._googlePlay.IsConnected && this._googlePlay.User != null)
			{
				GoogleUser googlePlayUser = this.GetGooglePlayUser(user);
				if (googlePlayUser != null)
				{
					user.AddName(googlePlayUser.Name, string.Empty);
				}
			}
		}

		// Token: 0x06002B83 RID: 11139 RVA: 0x000C7768 File Offset: 0x000C5968
		public override void UpdateLocalUser(LocalUser user)
		{
			if (this._googlePlay.IsConnected && this._googlePlay.User != null)
			{
				user.AddLink(this._googlePlay.User.UserId, this.Name);
				user.AddName(this._googlePlay.User.Name, this.Name);
			}
		}

		// Token: 0x06002B84 RID: 11140 RVA: 0x000C77D0 File Offset: 0x000C59D0
		public override AttrDic GetLinkData()
		{
			GoogleUser user = this._googlePlay.User;
			AttrDic attrDic = new AttrDic(null);
			string accessToken = this._googlePlay.GetAccessToken();
			attrDic.SetValue("gp_external_id", user.UserId);
			attrDic.SetValue("gp_user_name", user.Name);
			attrDic.SetValue("gp_access_token", accessToken);
			return attrDic;
		}

		// Token: 0x06002B85 RID: 11141 RVA: 0x000C7830 File Offset: 0x000C5A30
		public override void GetFriendsData(ref List<UserMapping> mappings)
		{
			foreach (GoogleUser googleUser in this._googlePlay.Friends)
			{
				mappings.Add(new UserMapping(googleUser.UserId, this.Name));
			}
		}

		// Token: 0x06002B86 RID: 11142 RVA: 0x000C7880 File Offset: 0x000C5A80
		public override void UpdateUserPhoto(User user, uint photoSize, ErrorDelegate cbk)
		{
		}

		// Token: 0x06002B87 RID: 11143 RVA: 0x000C7884 File Offset: 0x000C5A84
		public override bool IsFriend(User user)
		{
			return false;
		}

		// Token: 0x06002B88 RID: 11144 RVA: 0x000C7888 File Offset: 0x000C5A88
		public override void Logout()
		{
		}

		// Token: 0x06002B89 RID: 11145 RVA: 0x000C788C File Offset: 0x000C5A8C
		private GoogleUser GetGooglePlayUser(User user)
		{
			List<string> externalIds = user.GetExternalIds(GooglePlayLink.LinkName);
			if (externalIds.Contains(this._googlePlay.User.UserId))
			{
				return this._googlePlay.User;
			}
			foreach (GoogleUser googleUser in this._googlePlay.Friends)
			{
				if (externalIds.Contains(googleUser.UserId))
				{
					return googleUser;
				}
			}
			return null;
		}

		// Token: 0x06002B8A RID: 11146 RVA: 0x000C790C File Offset: 0x000C5B0C
		public override void SetSilent(bool silent)
		{
			this._loginSilent = silent;
		}

		// Token: 0x04001ED5 RID: 7893
		private IGoogle _googlePlay;

		// Token: 0x04001ED6 RID: 7894
		public static readonly string LinkName = "gp";

		// Token: 0x04001ED7 RID: 7895
		public bool _loginSilent;
	}
}
