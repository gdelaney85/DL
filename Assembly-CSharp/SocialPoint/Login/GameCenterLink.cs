using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.Social;

namespace SocialPoint.Login
{
	// Token: 0x02000514 RID: 1300
	public class GameCenterLink : ILink
	{
		// Token: 0x06002B5D RID: 11101 RVA: 0x000C6F74 File Offset: 0x000C5174
		public GameCenterLink()
		{
			this._gameCenter = new UnityGameCenter(true);
			this.Init();
		}

		// Token: 0x06002B5E RID: 11102 RVA: 0x000C6F90 File Offset: 0x000C5190
		public GameCenterLink(IGameCenter gameCenter)
		{
			this._gameCenter = gameCenter;
			this.Init();
		}

		// Token: 0x14000047 RID: 71
		// (add) Token: 0x06002B60 RID: 11104 RVA: 0x000C6FB4 File Offset: 0x000C51B4
		// (remove) Token: 0x06002B61 RID: 11105 RVA: 0x000C6FD0 File Offset: 0x000C51D0
		private event StateChangeDelegate _eventStateChange;

		// Token: 0x06002B62 RID: 11106 RVA: 0x000C6FEC File Offset: 0x000C51EC
		private void Init()
		{
			this._gameCenter.StateChangeEvent += this.OnStateChanged;
		}

		// Token: 0x06002B63 RID: 11107 RVA: 0x000C7008 File Offset: 0x000C5208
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

		// Token: 0x06002B64 RID: 11108 RVA: 0x000C7080 File Offset: 0x000C5280
		private GameCenterUser GetGameCenterUser(User user)
		{
			List<string> externalIds = user.GetExternalIds(GameCenterLink.LinkName);
			if (externalIds.Contains(this._gameCenter.User.UserId))
			{
				return this._gameCenter.User;
			}
			foreach (GameCenterUser gameCenterUser in this._gameCenter.Friends)
			{
				if (externalIds.Contains(gameCenterUser.UserId))
				{
					return gameCenterUser;
				}
			}
			return null;
		}

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x06002B65 RID: 11109 RVA: 0x000C7100 File Offset: 0x000C5300
		public override string Name
		{
			get
			{
				return GameCenterLink.LinkName;
			}
		}

		// Token: 0x06002B66 RID: 11110 RVA: 0x000C7108 File Offset: 0x000C5308
		public override void OnNewLocalUser(LocalUser user)
		{
			base.OnNewLocalUser(user);
		}

		// Token: 0x06002B67 RID: 11111 RVA: 0x000C7114 File Offset: 0x000C5314
		public override void AddStateChangeDelegate(StateChangeDelegate cbk)
		{
			this._eventStateChange = (StateChangeDelegate)Delegate.Combine(this._eventStateChange, cbk);
		}

		// Token: 0x06002B68 RID: 11112 RVA: 0x000C7130 File Offset: 0x000C5330
		private void OnStateChanged()
		{
			if (this._eventStateChange != null && this._gameCenter != null && !this._gameCenter.IsConnecting)
			{
				if (this._gameCenter.IsConnected)
				{
					this._eventStateChange(LinkState.Connected);
				}
				else
				{
					this._eventStateChange(LinkState.Disconnected);
				}
			}
		}

		// Token: 0x06002B69 RID: 11113 RVA: 0x000C7190 File Offset: 0x000C5390
		public override void Login(ErrorDelegate cbk)
		{
			this._gameCenter.Login(delegate(Error err)
			{
				this.OnLogin(err, cbk);
			});
		}

		// Token: 0x06002B6A RID: 11114 RVA: 0x000C71C8 File Offset: 0x000C53C8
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

		// Token: 0x06002B6B RID: 11115 RVA: 0x000C71F8 File Offset: 0x000C53F8
		public override void NotifyAppRequestRecipients(AppRequest req, ErrorDelegate cbk)
		{
			if (cbk != null)
			{
				cbk(null);
			}
		}

		// Token: 0x06002B6C RID: 11116 RVA: 0x000C7208 File Offset: 0x000C5408
		public override void UpdateUser(User user)
		{
			GameCenterUser gameCenterUser = this.GetGameCenterUser(user);
			if (gameCenterUser != null)
			{
				user.AddName(gameCenterUser.Alias, string.Empty);
			}
		}

		// Token: 0x06002B6D RID: 11117 RVA: 0x000C723C File Offset: 0x000C543C
		public override void UpdateLocalUser(LocalUser user)
		{
			if (this._gameCenter.IsConnected && this._gameCenter.User != null)
			{
				user.AddLink(this._gameCenter.User.UserId, this.Name);
				user.AddName(this._gameCenter.User.Alias, this.Name);
			}
		}

		// Token: 0x06002B6E RID: 11118 RVA: 0x000C72A8 File Offset: 0x000C54A8
		public override AttrDic GetLinkData()
		{
			GameCenterUser user = this._gameCenter.User;
			AttrDic attrDic = new AttrDic(null);
			attrDic.SetValue("gc_external_id", user.UserId);
			attrDic.SetValue("alias", user.Alias);
			string val = "unknown";
			switch (user.Age)
			{
			case GameCenterUser.AgeGroup.Unknown:
				val = "unknown";
				break;
			case GameCenterUser.AgeGroup.Underage:
				val = "underage";
				break;
			case GameCenterUser.AgeGroup.Adult:
				val = "adult";
				break;
			}
			attrDic.SetValue("ageGroup", val);
			GameCenterUserVerification verification = user.Verification;
			if (!string.IsNullOrEmpty(verification.Url))
			{
				attrDic.SetValue("gc_verification_url", verification.Url);
				attrDic.SetValue("gc_verification_signature", verification.Signature.ToString());
				attrDic.SetValue("gc_verification_salt", verification.Salt.ToString());
				attrDic.SetValue("gc_verification_time", verification.Time.ToString());
			}
			else
			{
				attrDic.SetValue("gc_verification_url", string.Empty);
				attrDic.SetValue("gc_verification_signature", string.Empty);
				attrDic.SetValue("gc_verification_salt", string.Empty);
				attrDic.SetValue("gc_verification_time", string.Empty);
			}
			return attrDic;
		}

		// Token: 0x06002B6F RID: 11119 RVA: 0x000C73FC File Offset: 0x000C55FC
		public override void GetFriendsData(ref List<UserMapping> mappings)
		{
			foreach (GameCenterUser gameCenterUser in this._gameCenter.Friends)
			{
				mappings.Add(new UserMapping(gameCenterUser.UserId, this.Name));
			}
		}

		// Token: 0x06002B70 RID: 11120 RVA: 0x000C744C File Offset: 0x000C564C
		public override void UpdateUserPhoto(User user, uint photoSize, ErrorDelegate cbk)
		{
			List<string> externalIds = user.GetExternalIds(GameCenterLink.LinkName);
			if (externalIds.Count > 0 && !string.IsNullOrEmpty(externalIds[0]))
			{
				string linkName = this.Name;
				this._gameCenter.LoadPhoto(externalIds[0], photoSize, delegate(string path, Error err)
				{
					if (Error.IsNullOrEmpty(err))
					{
						user.AddPhotoPath(path, linkName);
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

		// Token: 0x06002B71 RID: 11121 RVA: 0x000C74F0 File Offset: 0x000C56F0
		public override bool IsFriend(User user)
		{
			return this.GetGameCenterUser(user) != null;
		}

		// Token: 0x06002B72 RID: 11122 RVA: 0x000C7500 File Offset: 0x000C5700
		public override void Logout()
		{
		}

		// Token: 0x06002B73 RID: 11123 RVA: 0x000C7504 File Offset: 0x000C5704
		public override void SetSilent(bool silent)
		{
		}

		// Token: 0x04001ED2 RID: 7890
		private IGameCenter _gameCenter;

		// Token: 0x04001ED3 RID: 7891
		public static readonly string LinkName = "gc";
	}
}
