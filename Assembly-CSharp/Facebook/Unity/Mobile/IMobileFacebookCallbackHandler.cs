using System;

namespace Facebook.Unity.Mobile
{
	// Token: 0x02000092 RID: 146
	internal interface IMobileFacebookCallbackHandler : IFacebookCallbackHandler
	{
		// Token: 0x060005DE RID: 1502
		void OnAppInviteComplete(string message);

		// Token: 0x060005DF RID: 1503
		void OnFetchDeferredAppLinkComplete(string message);

		// Token: 0x060005E0 RID: 1504
		void OnRefreshCurrentAccessTokenComplete(string message);
	}
}
