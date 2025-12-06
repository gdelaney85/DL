using System;

namespace Facebook.Unity
{
	// Token: 0x02000087 RID: 135
	internal interface IFacebookCallbackHandler
	{
		// Token: 0x06000596 RID: 1430
		void OnInitComplete(string message);

		// Token: 0x06000597 RID: 1431
		void OnLoginComplete(string message);

		// Token: 0x06000598 RID: 1432
		void OnLogoutComplete(string message);

		// Token: 0x06000599 RID: 1433
		void OnGetAppLinkComplete(string message);

		// Token: 0x0600059A RID: 1434
		void OnGroupCreateComplete(string message);

		// Token: 0x0600059B RID: 1435
		void OnGroupJoinComplete(string message);

		// Token: 0x0600059C RID: 1436
		void OnAppRequestsComplete(string message);

		// Token: 0x0600059D RID: 1437
		void OnShareLinkComplete(string message);
	}
}
