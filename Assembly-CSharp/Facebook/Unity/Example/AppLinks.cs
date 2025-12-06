using System;

namespace Facebook.Unity.Example
{
	// Token: 0x02000063 RID: 99
	internal class AppLinks : MenuBase
	{
		// Token: 0x0600046F RID: 1135 RVA: 0x0001B1A8 File Offset: 0x000193A8
		protected override void GetGui()
		{
			if (base.Button("Get App Link"))
			{
				FB.GetAppLink(new FacebookDelegate<IAppLinkResult>(base.HandleResult));
			}
			if (Constants.IsMobile && base.Button("Fetch Deferred App Link"))
			{
				FB.Mobile.FetchDeferredAppLinkData(new FacebookDelegate<IAppLinkResult>(base.HandleResult));
			}
		}
	}
}
