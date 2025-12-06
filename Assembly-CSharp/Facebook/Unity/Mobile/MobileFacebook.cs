using System;
using System.Collections.Generic;
using Facebook.MiniJSON;

namespace Facebook.Unity.Mobile
{
	// Token: 0x0200009B RID: 155
	internal abstract class MobileFacebook : FacebookBase, IFacebook, IFacebookCallbackHandler, IMobileFacebook, IMobileFacebookCallbackHandler, IMobileFacebookImplementation
	{
		// Token: 0x0600063F RID: 1599 RVA: 0x0001F20C File Offset: 0x0001D40C
		protected MobileFacebook(CallbackManager callbackManager) : base(callbackManager)
		{
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x0001F218 File Offset: 0x0001D418
		// (set) Token: 0x06000641 RID: 1601 RVA: 0x0001F220 File Offset: 0x0001D420
		public ShareDialogMode ShareDialogMode
		{
			get
			{
				return this.shareDialogMode;
			}
			set
			{
				this.shareDialogMode = value;
				this.SetShareDialogMode(this.shareDialogMode);
			}
		}

		// Token: 0x06000642 RID: 1602
		public abstract void AppInvite(Uri appLinkUrl, Uri previewImageUrl, FacebookDelegate<IAppInviteResult> callback);

		// Token: 0x06000643 RID: 1603
		public abstract void FetchDeferredAppLink(FacebookDelegate<IAppLinkResult> callback);

		// Token: 0x06000644 RID: 1604
		public abstract void RefreshCurrentAccessToken(FacebookDelegate<IAccessTokenRefreshResult> callback);

		// Token: 0x06000645 RID: 1605 RVA: 0x0001F238 File Offset: 0x0001D438
		public override void OnLoginComplete(string message)
		{
			LoginResult result = new LoginResult(message);
			base.OnAuthResponse(result);
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0001F254 File Offset: 0x0001D454
		public override void OnGetAppLinkComplete(string message)
		{
			AppLinkResult result = new AppLinkResult(message);
			base.CallbackManager.OnFacebookResponse(result);
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x0001F274 File Offset: 0x0001D474
		public override void OnGroupCreateComplete(string message)
		{
			GroupCreateResult result = new GroupCreateResult(message);
			base.CallbackManager.OnFacebookResponse(result);
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x0001F294 File Offset: 0x0001D494
		public override void OnGroupJoinComplete(string message)
		{
			GroupJoinResult result = new GroupJoinResult(message);
			base.CallbackManager.OnFacebookResponse(result);
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0001F2B4 File Offset: 0x0001D4B4
		public override void OnAppRequestsComplete(string message)
		{
			AppRequestResult result = new AppRequestResult(message);
			base.CallbackManager.OnFacebookResponse(result);
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0001F2D4 File Offset: 0x0001D4D4
		public void OnAppInviteComplete(string message)
		{
			AppInviteResult result = new AppInviteResult(message);
			base.CallbackManager.OnFacebookResponse(result);
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x0001F2F4 File Offset: 0x0001D4F4
		public void OnFetchDeferredAppLinkComplete(string message)
		{
			AppLinkResult result = new AppLinkResult(message);
			base.CallbackManager.OnFacebookResponse(result);
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0001F314 File Offset: 0x0001D514
		public override void OnShareLinkComplete(string message)
		{
			ShareResult result = new ShareResult(message);
			base.CallbackManager.OnFacebookResponse(result);
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x0001F334 File Offset: 0x0001D534
		public void OnRefreshCurrentAccessTokenComplete(string message)
		{
			AccessTokenRefreshResult accessTokenRefreshResult = new AccessTokenRefreshResult(message);
			if (accessTokenRefreshResult.AccessToken != null)
			{
				AccessToken.CurrentAccessToken = accessTokenRefreshResult.AccessToken;
			}
			base.CallbackManager.OnFacebookResponse(accessTokenRefreshResult);
		}

		// Token: 0x0600064E RID: 1614
		protected abstract void SetShareDialogMode(ShareDialogMode mode);

		// Token: 0x0600064F RID: 1615 RVA: 0x0001F36C File Offset: 0x0001D56C
		private static IDictionary<string, object> DeserializeMessage(string message)
		{
			return (Dictionary<string, object>)Json.Deserialize(message);
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0001F37C File Offset: 0x0001D57C
		private static string SerializeDictionary(IDictionary<string, object> dict)
		{
			return Json.Serialize(dict);
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x0001F384 File Offset: 0x0001D584
		private static bool TryGetCallbackId(IDictionary<string, object> result, out string callbackId)
		{
			callbackId = null;
			object obj;
			if (result.TryGetValue("callback_id", out obj))
			{
				callbackId = (obj as string);
				return true;
			}
			return false;
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x0001F3B4 File Offset: 0x0001D5B4
		private static bool TryGetError(IDictionary<string, object> result, out string errorMessage)
		{
			errorMessage = null;
			object obj;
			if (result.TryGetValue("error", out obj))
			{
				errorMessage = (obj as string);
				return true;
			}
			return false;
		}

		// Token: 0x040005F4 RID: 1524
		private const string CallbackIdKey = "callback_id";

		// Token: 0x040005F5 RID: 1525
		private ShareDialogMode shareDialogMode;
	}
}
