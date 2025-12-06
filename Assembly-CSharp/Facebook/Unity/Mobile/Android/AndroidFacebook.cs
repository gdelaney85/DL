using System;
using System.Collections.Generic;
using System.Linq;

namespace Facebook.Unity.Mobile.Android
{
	// Token: 0x0200008B RID: 139
	internal sealed class AndroidFacebook : MobileFacebook
	{
		// Token: 0x060005B4 RID: 1460 RVA: 0x0001E374 File Offset: 0x0001C574
		public AndroidFacebook() : this(new FBJavaClass(), new CallbackManager())
		{
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x0001E388 File Offset: 0x0001C588
		public AndroidFacebook(IAndroidJavaClass facebookJavaClass, CallbackManager callbackManager) : base(callbackManager)
		{
			this.KeyHash = string.Empty;
			this.facebookJava = facebookJavaClass;
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060005B6 RID: 1462 RVA: 0x0001E3A4 File Offset: 0x0001C5A4
		// (set) Token: 0x060005B7 RID: 1463 RVA: 0x0001E3AC File Offset: 0x0001C5AC
		public string KeyHash { get; private set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060005B8 RID: 1464 RVA: 0x0001E3B8 File Offset: 0x0001C5B8
		// (set) Token: 0x060005B9 RID: 1465 RVA: 0x0001E3C0 File Offset: 0x0001C5C0
		public override bool LimitEventUsage
		{
			get
			{
				return this.limitEventUsage;
			}
			set
			{
				this.limitEventUsage = value;
				this.CallFB("SetLimitEventUsage", value.ToString());
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x0001E3DC File Offset: 0x0001C5DC
		public override string SDKName
		{
			get
			{
				return "FBAndroidSDK";
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x0001E3E4 File Offset: 0x0001C5E4
		public override string SDKVersion
		{
			get
			{
				return this.facebookJava.CallStatic<string>("GetSdkVersion");
			}
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x0001E3F8 File Offset: 0x0001C5F8
		public void Init(string appId, HideUnityDelegate hideUnityDelegate, InitDelegate onInitComplete)
		{
			this.CallFB("SetUserAgentSuffix", string.Format("Unity.{0}", Constants.UnitySDKUserAgentSuffixLegacy));
			base.Init(hideUnityDelegate, onInitComplete);
			MethodArguments methodArguments = new MethodArguments();
			methodArguments.AddString("appId", appId);
			AndroidFacebook.JavaMethodCall<IResult> javaMethodCall = new AndroidFacebook.JavaMethodCall<IResult>(this, "Init");
			javaMethodCall.Call(methodArguments);
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0001E44C File Offset: 0x0001C64C
		public override void LogInWithReadPermissions(IEnumerable<string> permissions, FacebookDelegate<ILoginResult> callback)
		{
			MethodArguments methodArguments = new MethodArguments();
			methodArguments.AddCommaSeparatedList("scope", permissions);
			new AndroidFacebook.JavaMethodCall<ILoginResult>(this, "LoginWithReadPermissions")
			{
				Callback = callback
			}.Call(methodArguments);
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x0001E488 File Offset: 0x0001C688
		public override void LogInWithPublishPermissions(IEnumerable<string> permissions, FacebookDelegate<ILoginResult> callback)
		{
			MethodArguments methodArguments = new MethodArguments();
			methodArguments.AddCommaSeparatedList("scope", permissions);
			new AndroidFacebook.JavaMethodCall<ILoginResult>(this, "LoginWithPublishPermissions")
			{
				Callback = callback
			}.Call(methodArguments);
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x0001E4C4 File Offset: 0x0001C6C4
		public override void LogOut()
		{
			AndroidFacebook.JavaMethodCall<IResult> javaMethodCall = new AndroidFacebook.JavaMethodCall<IResult>(this, "Logout");
			javaMethodCall.Call(null);
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x0001E4E4 File Offset: 0x0001C6E4
		public override void AppRequest(string message, OGActionType? actionType, string objectId, IEnumerable<string> to, IEnumerable<object> filters, IEnumerable<string> excludeIds, int? maxRecipients, string data, string title, FacebookDelegate<IAppRequestResult> callback)
		{
			base.ValidateAppRequestArgs(message, actionType, objectId, to, filters, excludeIds, maxRecipients, data, title, callback);
			MethodArguments methodArguments = new MethodArguments();
			methodArguments.AddString("message", message);
			methodArguments.AddNullablePrimitive<OGActionType>("action_type", actionType);
			methodArguments.AddString("object_id", objectId);
			methodArguments.AddCommaSeparatedList("to", to);
			if (filters != null && filters.Any<object>())
			{
				string text = filters.First<object>() as string;
				if (text != null)
				{
					methodArguments.AddString("filters", text);
				}
			}
			methodArguments.AddNullablePrimitive<int>("max_recipients", maxRecipients);
			methodArguments.AddString("data", data);
			methodArguments.AddString("title", title);
			new AndroidFacebook.JavaMethodCall<IAppRequestResult>(this, "AppRequest")
			{
				Callback = callback
			}.Call(methodArguments);
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0001E5B4 File Offset: 0x0001C7B4
		public override void AppInvite(Uri appLinkUrl, Uri previewImageUrl, FacebookDelegate<IAppInviteResult> callback)
		{
			MethodArguments methodArguments = new MethodArguments();
			methodArguments.AddUri("appLinkUrl", appLinkUrl);
			methodArguments.AddUri("previewImageUrl", previewImageUrl);
			new AndroidFacebook.JavaMethodCall<IAppInviteResult>(this, "AppInvite")
			{
				Callback = callback
			}.Call(methodArguments);
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0001E5FC File Offset: 0x0001C7FC
		public override void ShareLink(Uri contentURL, string contentTitle, string contentDescription, Uri photoURL, FacebookDelegate<IShareResult> callback)
		{
			MethodArguments methodArguments = new MethodArguments();
			methodArguments.AddUri("content_url", contentURL);
			methodArguments.AddString("content_title", contentTitle);
			methodArguments.AddString("content_description", contentDescription);
			methodArguments.AddUri("photo_url", photoURL);
			new AndroidFacebook.JavaMethodCall<IShareResult>(this, "ShareLink")
			{
				Callback = callback
			}.Call(methodArguments);
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0001E65C File Offset: 0x0001C85C
		public override void FeedShare(string toId, Uri link, string linkName, string linkCaption, string linkDescription, Uri picture, string mediaSource, FacebookDelegate<IShareResult> callback)
		{
			MethodArguments methodArguments = new MethodArguments();
			methodArguments.AddString("toId", toId);
			methodArguments.AddUri("link", link);
			methodArguments.AddString("linkName", linkName);
			methodArguments.AddString("linkCaption", linkCaption);
			methodArguments.AddString("linkDescription", linkDescription);
			methodArguments.AddUri("picture", picture);
			methodArguments.AddString("mediaSource", mediaSource);
			new AndroidFacebook.JavaMethodCall<IShareResult>(this, "FeedShare")
			{
				Callback = callback
			}.Call(methodArguments);
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0001E6E4 File Offset: 0x0001C8E4
		public override void GameGroupCreate(string name, string description, string privacy, FacebookDelegate<IGroupCreateResult> callback)
		{
			MethodArguments methodArguments = new MethodArguments();
			methodArguments.AddString("name", name);
			methodArguments.AddString("description", description);
			methodArguments.AddString("privacy", privacy);
			new AndroidFacebook.JavaMethodCall<IGroupCreateResult>(this, "GameGroupCreate")
			{
				Callback = callback
			}.Call(methodArguments);
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x0001E738 File Offset: 0x0001C938
		public override void GameGroupJoin(string id, FacebookDelegate<IGroupJoinResult> callback)
		{
			MethodArguments methodArguments = new MethodArguments();
			methodArguments.AddString("id", id);
			new AndroidFacebook.JavaMethodCall<IGroupJoinResult>(this, "GameGroupJoin")
			{
				Callback = callback
			}.Call(methodArguments);
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x0001E774 File Offset: 0x0001C974
		public override void GetAppLink(FacebookDelegate<IAppLinkResult> callback)
		{
			new AndroidFacebook.JavaMethodCall<IAppLinkResult>(this, "GetAppLink")
			{
				Callback = callback
			}.Call(null);
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0001E79C File Offset: 0x0001C99C
		public override void AppEventsLogEvent(string logEvent, float? valueToSum, Dictionary<string, object> parameters)
		{
			MethodArguments methodArguments = new MethodArguments();
			methodArguments.AddString("logEvent", logEvent);
			methodArguments.AddNullablePrimitive<float>("valueToSum", valueToSum);
			methodArguments.AddDictionary("parameters", parameters);
			AndroidFacebook.JavaMethodCall<IResult> javaMethodCall = new AndroidFacebook.JavaMethodCall<IResult>(this, "LogAppEvent");
			javaMethodCall.Call(methodArguments);
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x0001E7E8 File Offset: 0x0001C9E8
		public override void AppEventsLogPurchase(float logPurchase, string currency, Dictionary<string, object> parameters)
		{
			MethodArguments methodArguments = new MethodArguments();
			methodArguments.AddPrimative<float>("logPurchase", logPurchase);
			methodArguments.AddString("currency", currency);
			methodArguments.AddDictionary("parameters", parameters);
			AndroidFacebook.JavaMethodCall<IResult> javaMethodCall = new AndroidFacebook.JavaMethodCall<IResult>(this, "LogAppEvent");
			javaMethodCall.Call(methodArguments);
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x0001E834 File Offset: 0x0001CA34
		public override void ActivateApp(string appId)
		{
			MethodArguments methodArguments = new MethodArguments();
			methodArguments.AddString("app_id", appId);
			AndroidFacebook.JavaMethodCall<IResult> javaMethodCall = new AndroidFacebook.JavaMethodCall<IResult>(this, "ActivateApp");
			javaMethodCall.Call(methodArguments);
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x0001E868 File Offset: 0x0001CA68
		public override void FetchDeferredAppLink(FacebookDelegate<IAppLinkResult> callback)
		{
			MethodArguments args = new MethodArguments();
			new AndroidFacebook.JavaMethodCall<IAppLinkResult>(this, "FetchDeferredAppLinkData")
			{
				Callback = callback
			}.Call(args);
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x0001E898 File Offset: 0x0001CA98
		public override void RefreshCurrentAccessToken(FacebookDelegate<IAccessTokenRefreshResult> callback)
		{
			new AndroidFacebook.JavaMethodCall<IAccessTokenRefreshResult>(this, "RefreshCurrentAccessToken")
			{
				Callback = callback
			}.Call(null);
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x0001E8C0 File Offset: 0x0001CAC0
		protected override void SetShareDialogMode(ShareDialogMode mode)
		{
			this.CallFB("SetShareDialogMode", mode.ToString());
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x0001E8D8 File Offset: 0x0001CAD8
		private void CallFB(string method, string args)
		{
			this.facebookJava.CallStatic(method, new object[]
			{
				args
			});
		}

		// Token: 0x040005E4 RID: 1508
		public const string LoginPermissionsKey = "scope";

		// Token: 0x040005E5 RID: 1509
		private bool limitEventUsage;

		// Token: 0x040005E6 RID: 1510
		private IAndroidJavaClass facebookJava;

		// Token: 0x0200008C RID: 140
		private class JavaMethodCall<T> : MethodCall<T> where T : IResult
		{
			// Token: 0x060005CE RID: 1486 RVA: 0x0001E8F0 File Offset: 0x0001CAF0
			public JavaMethodCall(AndroidFacebook androidImpl, string methodName) : base(androidImpl, methodName)
			{
				this.androidImpl = androidImpl;
			}

			// Token: 0x060005CF RID: 1487 RVA: 0x0001E904 File Offset: 0x0001CB04
			public override void Call(MethodArguments args = null)
			{
				MethodArguments methodArguments;
				if (args == null)
				{
					methodArguments = new MethodArguments();
				}
				else
				{
					methodArguments = new MethodArguments(args);
				}
				if (base.Callback != null)
				{
					methodArguments.AddString("callback_id", this.androidImpl.CallbackManager.AddFacebookDelegate<T>(base.Callback));
				}
				this.androidImpl.CallFB(base.MethodName, methodArguments.ToJsonString());
			}

			// Token: 0x040005E8 RID: 1512
			private AndroidFacebook androidImpl;
		}
	}
}
