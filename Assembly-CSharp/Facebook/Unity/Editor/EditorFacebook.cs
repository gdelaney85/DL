using System;
using System.Collections.Generic;
using Facebook.MiniJSON;
using Facebook.Unity.Canvas;
using Facebook.Unity.Editor.Dialogs;
using Facebook.Unity.Mobile;

namespace Facebook.Unity.Editor
{
	// Token: 0x0200009F RID: 159
	internal class EditorFacebook : FacebookBase, ICanvasFacebook, ICanvasFacebookCallbackHandler, ICanvasFacebookImplementation, IFacebook, IFacebookCallbackHandler, IMobileFacebook, IMobileFacebookCallbackHandler, IMobileFacebookImplementation
	{
		// Token: 0x06000658 RID: 1624 RVA: 0x0001F42C File Offset: 0x0001D62C
		public EditorFacebook() : base(new CallbackManager())
		{
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x0001F43C File Offset: 0x0001D63C
		// (set) Token: 0x0600065A RID: 1626 RVA: 0x0001F444 File Offset: 0x0001D644
		public override bool LimitEventUsage { get; set; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x0001F450 File Offset: 0x0001D650
		// (set) Token: 0x0600065C RID: 1628 RVA: 0x0001F458 File Offset: 0x0001D658
		public ShareDialogMode ShareDialogMode { get; set; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x0001F464 File Offset: 0x0001D664
		public override string SDKName
		{
			get
			{
				return "FBUnityEditorSDK";
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x0001F46C File Offset: 0x0001D66C
		public override string SDKVersion
		{
			get
			{
				return FacebookSdkVersion.Build;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600065F RID: 1631 RVA: 0x0001F474 File Offset: 0x0001D674
		private IFacebookCallbackHandler EditorGameObject
		{
			get
			{
				return ComponentFactory.GetComponent<EditorFacebookGameObject>(ComponentFactory.IfNotExist.AddNew);
			}
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x0001F47C File Offset: 0x0001D67C
		public override void Init(HideUnityDelegate hideUnityDelegate, InitDelegate onInitComplete)
		{
			FacebookLogger.Warn("You are using the facebook SDK in the Unity Editor. Behavior may not be the same as when used on iOS, Android, or Web.");
			base.Init(hideUnityDelegate, onInitComplete);
			this.EditorGameObject.OnInitComplete(string.Empty);
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x0001F4AC File Offset: 0x0001D6AC
		public override void LogInWithReadPermissions(IEnumerable<string> permissions, FacebookDelegate<ILoginResult> callback)
		{
			this.LogInWithPublishPermissions(permissions, callback);
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x0001F4B8 File Offset: 0x0001D6B8
		public override void LogInWithPublishPermissions(IEnumerable<string> permissions, FacebookDelegate<ILoginResult> callback)
		{
			MockLoginDialog component = ComponentFactory.GetComponent<MockLoginDialog>(ComponentFactory.IfNotExist.AddNew);
			component.Callback = new EditorFacebookMockDialog.OnComplete(this.EditorGameObject.OnLoginComplete);
			component.CallbackID = base.CallbackManager.AddFacebookDelegate<ILoginResult>(callback);
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x0001F4F8 File Offset: 0x0001D6F8
		public override void AppRequest(string message, OGActionType? actionType, string objectId, IEnumerable<string> to, IEnumerable<object> filters, IEnumerable<string> excludeIds, int? maxRecipients, string data, string title, FacebookDelegate<IAppRequestResult> callback)
		{
			this.ShowEmptyMockDialog<IAppRequestResult>(new EditorFacebookMockDialog.OnComplete(this.OnAppRequestsComplete), callback, "Mock App Request");
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x0001F514 File Offset: 0x0001D714
		public override void ShareLink(Uri contentURL, string contentTitle, string contentDescription, Uri photoURL, FacebookDelegate<IShareResult> callback)
		{
			this.ShowMockShareDialog("ShareLink", callback);
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x0001F524 File Offset: 0x0001D724
		public override void FeedShare(string toId, Uri link, string linkName, string linkCaption, string linkDescription, Uri picture, string mediaSource, FacebookDelegate<IShareResult> callback)
		{
			this.ShowMockShareDialog("FeedShare", callback);
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x0001F534 File Offset: 0x0001D734
		public override void GameGroupCreate(string name, string description, string privacy, FacebookDelegate<IGroupCreateResult> callback)
		{
			this.ShowEmptyMockDialog<IGroupCreateResult>(new EditorFacebookMockDialog.OnComplete(this.OnGroupCreateComplete), callback, "Mock Group Create");
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x0001F550 File Offset: 0x0001D750
		public override void GameGroupJoin(string id, FacebookDelegate<IGroupJoinResult> callback)
		{
			this.ShowEmptyMockDialog<IGroupJoinResult>(new EditorFacebookMockDialog.OnComplete(this.OnGroupJoinComplete), callback, "Mock Group Join");
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x0001F56C File Offset: 0x0001D76C
		public override void ActivateApp(string appId)
		{
			FacebookLogger.Info("This only needs to be called for iOS or Android.");
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x0001F578 File Offset: 0x0001D778
		public override void GetAppLink(FacebookDelegate<IAppLinkResult> callback)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["url"] = "mockurl://testing.url";
			dictionary["callback_id"] = base.CallbackManager.AddFacebookDelegate<IAppLinkResult>(callback);
			this.OnGetAppLinkComplete(Json.Serialize(dictionary));
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x0001F5C0 File Offset: 0x0001D7C0
		public override void AppEventsLogEvent(string logEvent, float? valueToSum, Dictionary<string, object> parameters)
		{
			FacebookLogger.Log("Pew! Pretending to send this off.  Doesn't actually work in the editor");
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x0001F5CC File Offset: 0x0001D7CC
		public override void AppEventsLogPurchase(float logPurchase, string currency, Dictionary<string, object> parameters)
		{
			FacebookLogger.Log("Pew! Pretending to send this off.  Doesn't actually work in the editor");
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x0001F5D8 File Offset: 0x0001D7D8
		public void AppInvite(Uri appLinkUrl, Uri previewImageUrl, FacebookDelegate<IAppInviteResult> callback)
		{
			this.ShowEmptyMockDialog<IAppInviteResult>(new EditorFacebookMockDialog.OnComplete(this.OnAppInviteComplete), callback, "Mock App Invite");
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x0001F5F4 File Offset: 0x0001D7F4
		public void FetchDeferredAppLink(FacebookDelegate<IAppLinkResult> callback)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["url"] = "mockurl://testing.url";
			dictionary["ref"] = "mock ref";
			dictionary["extras"] = new Dictionary<string, object>
			{
				{
					"mock extra key",
					"mock extra value"
				}
			};
			dictionary["target_url"] = "mocktargeturl://mocktarget.url";
			dictionary["callback_id"] = base.CallbackManager.AddFacebookDelegate<IAppLinkResult>(callback);
			this.OnFetchDeferredAppLinkComplete(Json.Serialize(dictionary));
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x0001F67C File Offset: 0x0001D87C
		public void Pay(string product, string action, int quantity, int? quantityMin, int? quantityMax, string requestId, string pricepointId, string testCurrency, FacebookDelegate<IPayResult> callback)
		{
			this.ShowEmptyMockDialog<IPayResult>(new EditorFacebookMockDialog.OnComplete(this.OnPayComplete), callback, "Mock Pay Dialog");
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x0001F698 File Offset: 0x0001D898
		public void RefreshCurrentAccessToken(FacebookDelegate<IAccessTokenRefreshResult> callback)
		{
			if (callback == null)
			{
				return;
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{
					"callback_id",
					base.CallbackManager.AddFacebookDelegate<IAccessTokenRefreshResult>(callback)
				}
			};
			if (AccessToken.CurrentAccessToken == null)
			{
				dictionary["error"] = "No current access token";
			}
			else
			{
				IDictionary<string, object> source = (IDictionary<string, object>)Json.Deserialize(AccessToken.CurrentAccessToken.ToJson());
				dictionary.AddAllKVPFrom(source);
			}
			this.OnRefreshCurrentAccessTokenComplete(dictionary.ToJson());
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x0001F714 File Offset: 0x0001D914
		public override void OnAppRequestsComplete(string message)
		{
			AppRequestResult result = new AppRequestResult(message);
			base.CallbackManager.OnFacebookResponse(result);
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x0001F734 File Offset: 0x0001D934
		public override void OnGetAppLinkComplete(string message)
		{
			AppLinkResult result = new AppLinkResult(message);
			base.CallbackManager.OnFacebookResponse(result);
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x0001F754 File Offset: 0x0001D954
		public override void OnGroupCreateComplete(string message)
		{
			GroupCreateResult result = new GroupCreateResult(message);
			base.CallbackManager.OnFacebookResponse(result);
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x0001F774 File Offset: 0x0001D974
		public override void OnGroupJoinComplete(string message)
		{
			GroupJoinResult result = new GroupJoinResult(message);
			base.CallbackManager.OnFacebookResponse(result);
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x0001F794 File Offset: 0x0001D994
		public override void OnLoginComplete(string message)
		{
			LoginResult result = new LoginResult(message);
			base.OnAuthResponse(result);
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x0001F7B0 File Offset: 0x0001D9B0
		public override void OnShareLinkComplete(string message)
		{
			ShareResult result = new ShareResult(message);
			base.CallbackManager.OnFacebookResponse(result);
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x0001F7D0 File Offset: 0x0001D9D0
		public void OnAppInviteComplete(string message)
		{
			AppInviteResult result = new AppInviteResult(message);
			base.CallbackManager.OnFacebookResponse(result);
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x0001F7F0 File Offset: 0x0001D9F0
		public void OnFetchDeferredAppLinkComplete(string message)
		{
			AppLinkResult result = new AppLinkResult(message);
			base.CallbackManager.OnFacebookResponse(result);
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x0001F810 File Offset: 0x0001DA10
		public void OnPayComplete(string message)
		{
			PayResult result = new PayResult(message);
			base.CallbackManager.OnFacebookResponse(result);
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x0001F830 File Offset: 0x0001DA30
		public void OnRefreshCurrentAccessTokenComplete(string message)
		{
			AccessTokenRefreshResult result = new AccessTokenRefreshResult(message);
			base.CallbackManager.OnFacebookResponse(result);
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x0001F850 File Offset: 0x0001DA50
		public void OnFacebookAuthResponseChange(string message)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x0001F858 File Offset: 0x0001DA58
		public void OnUrlResponse(string message)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x0001F860 File Offset: 0x0001DA60
		private void ShowEmptyMockDialog<T>(EditorFacebookMockDialog.OnComplete callback, FacebookDelegate<T> userCallback, string title) where T : IResult
		{
			EmptyMockDialog component = ComponentFactory.GetComponent<EmptyMockDialog>(ComponentFactory.IfNotExist.AddNew);
			component.Callback = callback;
			component.CallbackID = base.CallbackManager.AddFacebookDelegate<T>(userCallback);
			component.EmptyDialogTitle = title;
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x0001F894 File Offset: 0x0001DA94
		private void ShowMockShareDialog(string subTitle, FacebookDelegate<IShareResult> userCallback)
		{
			MockShareDialog component = ComponentFactory.GetComponent<MockShareDialog>(ComponentFactory.IfNotExist.AddNew);
			component.SubTitle = subTitle;
			component.Callback = new EditorFacebookMockDialog.OnComplete(this.EditorGameObject.OnShareLinkComplete);
			component.CallbackID = base.CallbackManager.AddFacebookDelegate<IShareResult>(userCallback);
		}

		// Token: 0x040005FF RID: 1535
		private const string WarningMessage = "You are using the facebook SDK in the Unity Editor. Behavior may not be the same as when used on iOS, Android, or Web.";

		// Token: 0x04000600 RID: 1536
		private const string AccessTokenKey = "com.facebook.unity.editor.accesstoken";
	}
}
