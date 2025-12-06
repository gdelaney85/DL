using System;

namespace Facebook.Unity.Example
{
	// Token: 0x02000060 RID: 96
	internal class AccessTokenMenu : MenuBase
	{
		// Token: 0x06000469 RID: 1129 RVA: 0x0001B004 File Offset: 0x00019204
		protected override void GetGui()
		{
			if (base.Button("Refresh Access Token"))
			{
				FB.Mobile.RefreshCurrentAccessToken(new FacebookDelegate<IAccessTokenRefreshResult>(base.HandleResult));
			}
		}
	}
}
