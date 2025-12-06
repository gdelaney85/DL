using System;
using SocialPoint.Base;
using SocialPoint.Network;

namespace SocialPoint.Login
{
	// Token: 0x02000519 RID: 1305
	public interface ILogin : IDisposable
	{
		// Token: 0x14000049 RID: 73
		// (add) Token: 0x06002B99 RID: 11161
		// (remove) Token: 0x06002B9A RID: 11162
		event LoginHttpRequestDelegate HttpRequestEvent;

		// Token: 0x1400004A RID: 74
		// (add) Token: 0x06002B9B RID: 11163
		// (remove) Token: 0x06002B9C RID: 11164
		event LoginNewUserDelegate NewUserEvent;

		// Token: 0x1400004B RID: 75
		// (add) Token: 0x06002B9D RID: 11165
		// (remove) Token: 0x06002B9E RID: 11166
		event LoginUpdateUserDelegate UpdateUserEvent;

		// Token: 0x1400004C RID: 76
		// (add) Token: 0x06002B9F RID: 11167
		// (remove) Token: 0x06002BA0 RID: 11168
		event NewGenericDataDelegate NewGenericDataEvent;

		// Token: 0x1400004D RID: 77
		// (add) Token: 0x06002BA1 RID: 11169
		// (remove) Token: 0x06002BA2 RID: 11170
		event LoginNewLinkDelegate NewLinkBeforeFriendsEvent;

		// Token: 0x1400004E RID: 78
		// (add) Token: 0x06002BA3 RID: 11171
		// (remove) Token: 0x06002BA4 RID: 11172
		event LoginNewLinkDelegate NewLinkAfterFriendsEvent;

		// Token: 0x1400004F RID: 79
		// (add) Token: 0x06002BA5 RID: 11173
		// (remove) Token: 0x06002BA6 RID: 11174
		event LoginConfirmLinkDelegate ConfirmLinkEvent;

		// Token: 0x14000050 RID: 80
		// (add) Token: 0x06002BA7 RID: 11175
		// (remove) Token: 0x06002BA8 RID: 11176
		event LoginErrorDelegate ErrorEvent;

		// Token: 0x14000051 RID: 81
		// (add) Token: 0x06002BA9 RID: 11177
		// (remove) Token: 0x06002BAA RID: 11178
		event RestartDelegate RestartEvent;

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x06002BAB RID: 11179
		// (set) Token: 0x06002BAC RID: 11180
		ulong UserId { get; set; }

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x06002BAD RID: 11181
		string SessionId { get; }

		// Token: 0x06002BAE RID: 11182
		void SetupHttpRequest(HttpRequest req, string uri);

		// Token: 0x06002BAF RID: 11183
		void Login(ErrorDelegate cbk = null, LinkFilter filter = LinkFilter.Auto);
	}
}
