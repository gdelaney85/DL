using System;
using SocialPoint.Base;
using SocialPoint.Network;

namespace SocialPoint.Login
{
	// Token: 0x02000512 RID: 1298
	public class EmptyLogin : IDisposable, ILogin
	{
		// Token: 0x06002B2D RID: 11053 RVA: 0x000C67E0 File Offset: 0x000C49E0
		public EmptyLogin(string baseUri = null)
		{
			this._baseUri = baseUri;
		}

		// Token: 0x1400003D RID: 61
		// (add) Token: 0x06002B2E RID: 11054 RVA: 0x000C67F0 File Offset: 0x000C49F0
		// (remove) Token: 0x06002B2F RID: 11055 RVA: 0x000C680C File Offset: 0x000C4A0C
		public event LoginHttpRequestDelegate HttpRequestEvent;

		// Token: 0x1400003E RID: 62
		// (add) Token: 0x06002B30 RID: 11056 RVA: 0x000C6828 File Offset: 0x000C4A28
		// (remove) Token: 0x06002B31 RID: 11057 RVA: 0x000C6844 File Offset: 0x000C4A44
		public event LoginNewUserDelegate NewUserEvent;

		// Token: 0x1400003F RID: 63
		// (add) Token: 0x06002B32 RID: 11058 RVA: 0x000C6860 File Offset: 0x000C4A60
		// (remove) Token: 0x06002B33 RID: 11059 RVA: 0x000C687C File Offset: 0x000C4A7C
		public event LoginUpdateUserDelegate UpdateUserEvent;

		// Token: 0x14000040 RID: 64
		// (add) Token: 0x06002B34 RID: 11060 RVA: 0x000C6898 File Offset: 0x000C4A98
		// (remove) Token: 0x06002B35 RID: 11061 RVA: 0x000C68B4 File Offset: 0x000C4AB4
		public event NewGenericDataDelegate NewGenericDataEvent;

		// Token: 0x14000041 RID: 65
		// (add) Token: 0x06002B36 RID: 11062 RVA: 0x000C68D0 File Offset: 0x000C4AD0
		// (remove) Token: 0x06002B37 RID: 11063 RVA: 0x000C68EC File Offset: 0x000C4AEC
		public event LoginNewLinkDelegate NewLinkBeforeFriendsEvent;

		// Token: 0x14000042 RID: 66
		// (add) Token: 0x06002B38 RID: 11064 RVA: 0x000C6908 File Offset: 0x000C4B08
		// (remove) Token: 0x06002B39 RID: 11065 RVA: 0x000C6924 File Offset: 0x000C4B24
		public event LoginNewLinkDelegate NewLinkAfterFriendsEvent;

		// Token: 0x14000043 RID: 67
		// (add) Token: 0x06002B3A RID: 11066 RVA: 0x000C6940 File Offset: 0x000C4B40
		// (remove) Token: 0x06002B3B RID: 11067 RVA: 0x000C695C File Offset: 0x000C4B5C
		public event LoginConfirmLinkDelegate ConfirmLinkEvent;

		// Token: 0x14000044 RID: 68
		// (add) Token: 0x06002B3C RID: 11068 RVA: 0x000C6978 File Offset: 0x000C4B78
		// (remove) Token: 0x06002B3D RID: 11069 RVA: 0x000C6994 File Offset: 0x000C4B94
		public event LoginErrorDelegate ErrorEvent;

		// Token: 0x14000045 RID: 69
		// (add) Token: 0x06002B3E RID: 11070 RVA: 0x000C69B0 File Offset: 0x000C4BB0
		// (remove) Token: 0x06002B3F RID: 11071 RVA: 0x000C69CC File Offset: 0x000C4BCC
		public event RestartDelegate RestartEvent;

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x06002B40 RID: 11072 RVA: 0x000C69E8 File Offset: 0x000C4BE8
		// (set) Token: 0x06002B41 RID: 11073 RVA: 0x000C69F0 File Offset: 0x000C4BF0
		public ulong UserId { get; set; }

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x06002B42 RID: 11074 RVA: 0x000C69FC File Offset: 0x000C4BFC
		public string SessionId
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06002B43 RID: 11075 RVA: 0x000C6A00 File Offset: 0x000C4C00
		public void Dispose()
		{
		}

		// Token: 0x06002B44 RID: 11076 RVA: 0x000C6A04 File Offset: 0x000C4C04
		public void SetupHttpRequest(HttpRequest req, string uri)
		{
			if (this._baseUri != null)
			{
				req.Url = new Uri(new Uri(this._baseUri), uri);
			}
			else
			{
				req.Url = new Uri(uri);
			}
		}

		// Token: 0x06002B45 RID: 11077 RVA: 0x000C6A3C File Offset: 0x000C4C3C
		public void Login(ErrorDelegate cbk = null, LinkFilter filter = LinkFilter.Auto)
		{
		}

		// Token: 0x04001EC3 RID: 7875
		private string _baseUri;
	}
}
