using System;

namespace Facebook.Unity.Mobile
{
	// Token: 0x0200009C RID: 156
	internal abstract class MobileFacebookGameObject : FacebookGameObject, IFacebookCallbackHandler, IMobileFacebookCallbackHandler
	{
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x0001F3EC File Offset: 0x0001D5EC
		private IMobileFacebookImplementation MobileFacebook
		{
			get
			{
				return (IMobileFacebookImplementation)base.Facebook;
			}
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x0001F3FC File Offset: 0x0001D5FC
		public void OnAppInviteComplete(string message)
		{
			this.MobileFacebook.OnAppInviteComplete(message);
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x0001F40C File Offset: 0x0001D60C
		public void OnFetchDeferredAppLinkComplete(string message)
		{
			this.MobileFacebook.OnFetchDeferredAppLinkComplete(message);
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x0001F41C File Offset: 0x0001D61C
		public void OnRefreshCurrentAccessTokenComplete(string message)
		{
			this.MobileFacebook.OnRefreshCurrentAccessTokenComplete(message);
		}
	}
}
