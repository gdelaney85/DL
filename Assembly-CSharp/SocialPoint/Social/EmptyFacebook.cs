using System;
using System.Collections.Generic;
using SocialPoint.Base;

namespace SocialPoint.Social
{
	// Token: 0x0200056B RID: 1387
	public class EmptyFacebook : IFacebook
	{
		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06002F75 RID: 12149 RVA: 0x000D3D8C File Offset: 0x000D1F8C
		public override List<FacebookUser> Friends
		{
			get
			{
				return this._friends;
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06002F76 RID: 12150 RVA: 0x000D3D94 File Offset: 0x000D1F94
		public override FacebookUser User
		{
			get
			{
				return this._user;
			}
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06002F77 RID: 12151 RVA: 0x000D3D9C File Offset: 0x000D1F9C
		public override List<string> LoginPermissions
		{
			get
			{
				return this._loginPermissions;
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06002F78 RID: 12152 RVA: 0x000D3DA4 File Offset: 0x000D1FA4
		public override bool IsConnected
		{
			get
			{
				return this._isConnected;
			}
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x06002F79 RID: 12153 RVA: 0x000D3DAC File Offset: 0x000D1FAC
		public override bool IsConnecting
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x06002F7A RID: 12154 RVA: 0x000D3DB0 File Offset: 0x000D1FB0
		public override bool HasError
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000794 RID: 1940
		// (set) Token: 0x06002F7B RID: 12155 RVA: 0x000D3DB4 File Offset: 0x000D1FB4
		public override string AppId
		{
			set
			{
			}
		}

		// Token: 0x06002F7C RID: 12156 RVA: 0x000D3DB8 File Offset: 0x000D1FB8
		public override void SendAppRequest(FacebookAppRequest req, FacebookAppRequestDelegate callback = null)
		{
			if (callback != null)
			{
				callback(req, null);
			}
		}

		// Token: 0x06002F7D RID: 12157 RVA: 0x000D3DC8 File Offset: 0x000D1FC8
		public override void PostOnWallWithDialog(FacebookWallPost post, FacebookWallPostDelegate callback = null)
		{
			if (callback != null)
			{
				callback(post, null);
			}
		}

		// Token: 0x06002F7E RID: 12158 RVA: 0x000D3DD8 File Offset: 0x000D1FD8
		public override void AskForPermissions(List<string> permissions, FacebookPermissionsDelegate callback = null)
		{
			if (callback != null)
			{
				callback(new List<string>(), null);
			}
		}

		// Token: 0x06002F7F RID: 12159 RVA: 0x000D3DEC File Offset: 0x000D1FEC
		public override void QueryGraph(FacebookGraphQuery req, FacebookGraphQueryDelegate callback = null)
		{
			if (callback != null)
			{
				callback(req, null);
			}
		}

		// Token: 0x06002F80 RID: 12160 RVA: 0x000D3DFC File Offset: 0x000D1FFC
		public override void Login(ErrorDelegate callback = null, bool withUi = true)
		{
			this._isConnected = true;
			if (callback != null)
			{
				callback(null);
			}
			base.NotifyStateChanged();
		}

		// Token: 0x06002F81 RID: 12161 RVA: 0x000D3E18 File Offset: 0x000D2018
		public override void Logout(ErrorDelegate callback = null)
		{
			this._isConnected = false;
			if (callback != null)
			{
				callback(null);
			}
			base.NotifyStateChanged();
		}

		// Token: 0x06002F82 RID: 12162 RVA: 0x000D3E34 File Offset: 0x000D2034
		public override void LoadPhoto(string userId, FacebookPhotoDelegate callback = null)
		{
			if (callback != null)
			{
				callback(null, null);
			}
		}

		// Token: 0x06002F83 RID: 12163 RVA: 0x000D3E44 File Offset: 0x000D2044
		public override void GetLoginFriendsInfo(string path, ErrorDelegate callback = null)
		{
			if (callback != null)
			{
				callback(null);
			}
		}

		// Token: 0x040021A9 RID: 8617
		private List<FacebookUser> _friends = new List<FacebookUser>();

		// Token: 0x040021AA RID: 8618
		private FacebookUser _user = new FacebookUser(string.Empty, string.Empty, false);

		// Token: 0x040021AB RID: 8619
		private List<string> _loginPermissions = new List<string>();

		// Token: 0x040021AC RID: 8620
		private bool _isConnected;
	}
}
