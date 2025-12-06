using System;

namespace Facebook.Unity.Mobile
{
	// Token: 0x02000091 RID: 145
	internal interface IMobileFacebook : IFacebook
	{
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060005D9 RID: 1497
		// (set) Token: 0x060005DA RID: 1498
		ShareDialogMode ShareDialogMode { get; set; }

		// Token: 0x060005DB RID: 1499
		void AppInvite(Uri appLinkUrl, Uri previewImageUrl, FacebookDelegate<IAppInviteResult> callback);

		// Token: 0x060005DC RID: 1500
		void FetchDeferredAppLink(FacebookDelegate<IAppLinkResult> callback);

		// Token: 0x060005DD RID: 1501
		void RefreshCurrentAccessToken(FacebookDelegate<IAccessTokenRefreshResult> callback);
	}
}
