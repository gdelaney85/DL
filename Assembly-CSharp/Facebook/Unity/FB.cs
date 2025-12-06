using System;
using System.Collections.Generic;
using Facebook.Unity.Canvas;
using Facebook.Unity.Editor;
using Facebook.Unity.Mobile;
using Facebook.Unity.Mobile.Android;
using Facebook.Unity.Mobile.IOS;
using UnityEngine;

namespace Facebook.Unity
{
	// Token: 0x0200007B RID: 123
	public sealed class FB : ScriptableObject
	{
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x0001D37C File Offset: 0x0001B57C
		// (set) Token: 0x060004FC RID: 1276 RVA: 0x0001D384 File Offset: 0x0001B584
		public static string AppId { get; private set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x0001D38C File Offset: 0x0001B58C
		// (set) Token: 0x060004FE RID: 1278 RVA: 0x0001D394 File Offset: 0x0001B594
		public static string GraphApiVersion
		{
			get
			{
				return FB.graphApiVersion;
			}
			set
			{
				FB.graphApiVersion = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x0001D39C File Offset: 0x0001B59C
		public static bool IsLoggedIn
		{
			get
			{
				return FB.facebook != null && FB.FacebookImpl.LoggedIn;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x0001D3B8 File Offset: 0x0001B5B8
		public static bool IsInitialized
		{
			get
			{
				return FB.facebook != null && FB.facebook.Initialized;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x0001D3D4 File Offset: 0x0001B5D4
		// (set) Token: 0x06000502 RID: 1282 RVA: 0x0001D3F0 File Offset: 0x0001B5F0
		public static bool LimitAppEventUsage
		{
			get
			{
				return FB.facebook != null && FB.facebook.LimitEventUsage;
			}
			set
			{
				if (FB.facebook != null)
				{
					FB.facebook.LimitEventUsage = value;
				}
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x0001D408 File Offset: 0x0001B608
		// (set) Token: 0x06000504 RID: 1284 RVA: 0x0001D424 File Offset: 0x0001B624
		internal static IFacebook FacebookImpl
		{
			get
			{
				if (FB.facebook == null)
				{
					throw new NullReferenceException("Facebook object is not yet loaded.  Did you call FB.Init()?");
				}
				return FB.facebook;
			}
			set
			{
				FB.facebook = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000505 RID: 1285 RVA: 0x0001D42C File Offset: 0x0001B62C
		// (set) Token: 0x06000506 RID: 1286 RVA: 0x0001D434 File Offset: 0x0001B634
		internal static string FacebookDomain
		{
			get
			{
				return FB.facebookDomain;
			}
			set
			{
				FB.facebookDomain = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x0001D43C File Offset: 0x0001B63C
		// (set) Token: 0x06000508 RID: 1288 RVA: 0x0001D444 File Offset: 0x0001B644
		private static FB.OnDLLLoaded OnDLLLoadedDelegate { get; set; }

		// Token: 0x06000509 RID: 1289 RVA: 0x0001D44C File Offset: 0x0001B64C
		public static void Init(InitDelegate onInitComplete = null, HideUnityDelegate onHideUnity = null, string authResponse = null)
		{
			FB.Init(FacebookSettings.AppId, FacebookSettings.Cookie, FacebookSettings.Logging, FacebookSettings.Status, FacebookSettings.Xfbml, FacebookSettings.FrictionlessRequests, authResponse, "en_US", onHideUnity, onInitComplete);
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x0001D484 File Offset: 0x0001B684
		public static void Init(string appId, bool cookie = true, bool logging = true, bool status = true, bool xfbml = false, bool frictionlessRequests = true, string authResponse = null, string jsSDKLocale = "en_US", HideUnityDelegate onHideUnity = null, InitDelegate onInitComplete = null)
		{
			if (string.IsNullOrEmpty(appId))
			{
				throw new ArgumentException("appId cannot be null or empty!");
			}
			FB.AppId = appId;
			if (!FB.isInitCalled)
			{
				FB.isInitCalled = true;
				if (Constants.IsEditor)
				{
					FB.OnDLLLoadedDelegate = delegate()
					{
						((EditorFacebook)FB.facebook).Init(onHideUnity, onInitComplete);
					};
					ComponentFactory.GetComponent<EditorFacebookLoader>(ComponentFactory.IfNotExist.AddNew);
				}
				else
				{
					switch (Constants.CurrentPlatform)
					{
					case FacebookUnityPlatform.Android:
						FB.OnDLLLoadedDelegate = delegate()
						{
							((AndroidFacebook)FB.facebook).Init(appId, onHideUnity, onInitComplete);
						};
						ComponentFactory.GetComponent<AndroidFacebookLoader>(ComponentFactory.IfNotExist.AddNew);
						break;
					case FacebookUnityPlatform.IOS:
						FB.OnDLLLoadedDelegate = delegate()
						{
							((IOSFacebook)FB.facebook).Init(appId, frictionlessRequests, onHideUnity, onInitComplete);
						};
						ComponentFactory.GetComponent<IOSFacebookLoader>(ComponentFactory.IfNotExist.AddNew);
						break;
					case FacebookUnityPlatform.WebGL:
					case FacebookUnityPlatform.WebPlayer:
						FB.OnDLLLoadedDelegate = delegate()
						{
							((CanvasFacebook)FB.facebook).Init(appId, cookie, logging, status, xfbml, FacebookSettings.ChannelUrl, authResponse, frictionlessRequests, jsSDKLocale, onHideUnity, onInitComplete);
						};
						ComponentFactory.GetComponent<CanvasFacebookLoader>(ComponentFactory.IfNotExist.AddNew);
						break;
					default:
						throw new NotImplementedException("Facebook API does not yet support this platform");
					}
				}
			}
			else
			{
				FacebookLogger.Warn("FB.Init() has already been called.  You only need to call this once and only once.");
			}
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0001D5D4 File Offset: 0x0001B7D4
		public static void LogInWithPublishPermissions(IEnumerable<string> permissions = null, FacebookDelegate<ILoginResult> callback = null)
		{
			FB.FacebookImpl.LogInWithPublishPermissions(permissions, callback);
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x0001D5E4 File Offset: 0x0001B7E4
		public static void LogInWithReadPermissions(IEnumerable<string> permissions = null, FacebookDelegate<ILoginResult> callback = null)
		{
			FB.FacebookImpl.LogInWithReadPermissions(permissions, callback);
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x0001D5F4 File Offset: 0x0001B7F4
		public static void LogOut()
		{
			FB.FacebookImpl.LogOut();
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x0001D600 File Offset: 0x0001B800
		public static void AppRequest(string message, OGActionType actionType, string objectId, IEnumerable<string> to, string data = "", string title = "", FacebookDelegate<IAppRequestResult> callback = null)
		{
			FB.FacebookImpl.AppRequest(message, new OGActionType?(actionType), objectId, to, null, null, null, data, title, callback);
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x0001D634 File Offset: 0x0001B834
		public static void AppRequest(string message, OGActionType actionType, string objectId, IEnumerable<object> filters = null, IEnumerable<string> excludeIds = null, int? maxRecipients = null, string data = "", string title = "", FacebookDelegate<IAppRequestResult> callback = null)
		{
			FB.FacebookImpl.AppRequest(message, new OGActionType?(actionType), objectId, null, filters, excludeIds, maxRecipients, data, title, callback);
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x0001D660 File Offset: 0x0001B860
		public static void AppRequest(string message, IEnumerable<string> to = null, IEnumerable<object> filters = null, IEnumerable<string> excludeIds = null, int? maxRecipients = null, string data = "", string title = "", FacebookDelegate<IAppRequestResult> callback = null)
		{
			FB.FacebookImpl.AppRequest(message, null, null, to, filters, excludeIds, maxRecipients, data, title, callback);
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x0001D690 File Offset: 0x0001B890
		public static void ShareLink(Uri contentURL = null, string contentTitle = "", string contentDescription = "", Uri photoURL = null, FacebookDelegate<IShareResult> callback = null)
		{
			FB.FacebookImpl.ShareLink(contentURL, contentTitle, contentDescription, photoURL, callback);
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x0001D6A4 File Offset: 0x0001B8A4
		public static void FeedShare(string toId = "", Uri link = null, string linkName = "", string linkCaption = "", string linkDescription = "", Uri picture = null, string mediaSource = "", FacebookDelegate<IShareResult> callback = null)
		{
			FB.FacebookImpl.FeedShare(toId, link, linkName, linkCaption, linkDescription, picture, mediaSource, callback);
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x0001D6C8 File Offset: 0x0001B8C8
		public static void API(string query, HttpMethod method, FacebookDelegate<IGraphResult> callback = null, IDictionary<string, string> formData = null)
		{
			if (string.IsNullOrEmpty(query))
			{
				throw new ArgumentNullException("query", "The query param cannot be null or empty");
			}
			FB.FacebookImpl.API(query, method, formData, callback);
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x0001D6F4 File Offset: 0x0001B8F4
		public static void API(string query, HttpMethod method, FacebookDelegate<IGraphResult> callback, WWWForm formData)
		{
			if (string.IsNullOrEmpty(query))
			{
				throw new ArgumentNullException("query", "The query param cannot be null or empty");
			}
			FB.FacebookImpl.API(query, method, formData, callback);
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x0001D720 File Offset: 0x0001B920
		public static void ActivateApp()
		{
			FB.FacebookImpl.ActivateApp(FB.AppId);
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x0001D734 File Offset: 0x0001B934
		public static void GetAppLink(FacebookDelegate<IAppLinkResult> callback)
		{
			if (callback == null)
			{
				return;
			}
			FB.FacebookImpl.GetAppLink(callback);
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x0001D748 File Offset: 0x0001B948
		public static void GameGroupCreate(string name, string description, string privacy = "CLOSED", FacebookDelegate<IGroupCreateResult> callback = null)
		{
			FB.FacebookImpl.GameGroupCreate(name, description, privacy, callback);
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x0001D758 File Offset: 0x0001B958
		public static void GameGroupJoin(string id, FacebookDelegate<IGroupJoinResult> callback = null)
		{
			FB.FacebookImpl.GameGroupJoin(id, callback);
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0001D768 File Offset: 0x0001B968
		public static void LogAppEvent(string logEvent, float? valueToSum = null, Dictionary<string, object> parameters = null)
		{
			FB.FacebookImpl.AppEventsLogEvent(logEvent, valueToSum, parameters);
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x0001D778 File Offset: 0x0001B978
		public static void LogPurchase(float logPurchase, string currency = null, Dictionary<string, object> parameters = null)
		{
			if (string.IsNullOrEmpty(currency))
			{
				currency = "USD";
			}
			FB.FacebookImpl.AppEventsLogPurchase(logPurchase, currency, parameters);
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x0001D79C File Offset: 0x0001B99C
		private static void LogVersion()
		{
			if (FB.facebook != null)
			{
				FacebookLogger.Info(string.Format("Using Facebook Unity SDK v{0} with {1}", FacebookSdkVersion.Build, FB.FacebookImpl.SDKUserAgent));
			}
			else
			{
				FacebookLogger.Info(string.Format("Using Facebook Unity SDK v{0}", FacebookSdkVersion.Build));
			}
		}

		// Token: 0x040005BE RID: 1470
		private const string DefaultJSSDKLocale = "en_US";

		// Token: 0x040005BF RID: 1471
		private static IFacebook facebook;

		// Token: 0x040005C0 RID: 1472
		private static bool isInitCalled;

		// Token: 0x040005C1 RID: 1473
		private static string facebookDomain = "facebook.com";

		// Token: 0x040005C2 RID: 1474
		private static string graphApiVersion = "v2.5";

		// Token: 0x0200007C RID: 124
		public sealed class Canvas
		{
			// Token: 0x17000039 RID: 57
			// (get) Token: 0x0600051D RID: 1309 RVA: 0x0001D7F4 File Offset: 0x0001B9F4
			private static ICanvasFacebook CanvasFacebookImpl
			{
				get
				{
					ICanvasFacebook canvasFacebook = FB.FacebookImpl as ICanvasFacebook;
					if (canvasFacebook == null)
					{
						throw new InvalidOperationException("Attempt to call Canvas interface on non canvas platform");
					}
					return canvasFacebook;
				}
			}

			// Token: 0x0600051E RID: 1310 RVA: 0x0001D820 File Offset: 0x0001BA20
			public static void Pay(string product, string action = "purchaseitem", int quantity = 1, int? quantityMin = null, int? quantityMax = null, string requestId = null, string pricepointId = null, string testCurrency = null, FacebookDelegate<IPayResult> callback = null)
			{
				FB.Canvas.CanvasFacebookImpl.Pay(product, action, quantity, quantityMin, quantityMax, requestId, pricepointId, testCurrency, callback);
			}
		}

		// Token: 0x0200007D RID: 125
		public sealed class Mobile
		{
			// Token: 0x1700003A RID: 58
			// (get) Token: 0x06000520 RID: 1312 RVA: 0x0001D850 File Offset: 0x0001BA50
			// (set) Token: 0x06000521 RID: 1313 RVA: 0x0001D85C File Offset: 0x0001BA5C
			public static ShareDialogMode ShareDialogMode
			{
				get
				{
					return FB.Mobile.MobileFacebookImpl.ShareDialogMode;
				}
				set
				{
					FB.Mobile.MobileFacebookImpl.ShareDialogMode = value;
				}
			}

			// Token: 0x1700003B RID: 59
			// (get) Token: 0x06000522 RID: 1314 RVA: 0x0001D86C File Offset: 0x0001BA6C
			private static IMobileFacebook MobileFacebookImpl
			{
				get
				{
					IMobileFacebook mobileFacebook = FB.FacebookImpl as IMobileFacebook;
					if (mobileFacebook == null)
					{
						throw new InvalidOperationException("Attempt to call Mobile interface on non mobile platform");
					}
					return mobileFacebook;
				}
			}

			// Token: 0x06000523 RID: 1315 RVA: 0x0001D898 File Offset: 0x0001BA98
			public static void AppInvite(Uri appLinkUrl, Uri previewImageUrl = null, FacebookDelegate<IAppInviteResult> callback = null)
			{
				FB.Mobile.MobileFacebookImpl.AppInvite(appLinkUrl, previewImageUrl, callback);
			}

			// Token: 0x06000524 RID: 1316 RVA: 0x0001D8A8 File Offset: 0x0001BAA8
			public static void FetchDeferredAppLinkData(FacebookDelegate<IAppLinkResult> callback = null)
			{
				if (callback == null)
				{
					return;
				}
				FB.Mobile.MobileFacebookImpl.FetchDeferredAppLink(callback);
			}

			// Token: 0x06000525 RID: 1317 RVA: 0x0001D8BC File Offset: 0x0001BABC
			public static void RefreshCurrentAccessToken(FacebookDelegate<IAccessTokenRefreshResult> callback = null)
			{
				FB.Mobile.MobileFacebookImpl.RefreshCurrentAccessToken(callback);
			}
		}

		// Token: 0x0200007E RID: 126
		public sealed class Android
		{
			// Token: 0x1700003C RID: 60
			// (get) Token: 0x06000527 RID: 1319 RVA: 0x0001D8D4 File Offset: 0x0001BAD4
			public static string KeyHash
			{
				get
				{
					AndroidFacebook androidFacebook = FB.FacebookImpl as AndroidFacebook;
					return (androidFacebook == null) ? string.Empty : androidFacebook.KeyHash;
				}
			}
		}

		// Token: 0x0200007F RID: 127
		internal abstract class CompiledFacebookLoader : MonoBehaviour
		{
			// Token: 0x1700003D RID: 61
			// (get) Token: 0x06000529 RID: 1321
			protected abstract FacebookGameObject FBGameObject { get; }

			// Token: 0x0600052A RID: 1322 RVA: 0x0001D90C File Offset: 0x0001BB0C
			public void Start()
			{
				FB.facebook = this.FBGameObject.Facebook;
				FB.OnDLLLoadedDelegate();
				FB.LogVersion();
				UnityEngine.Object.Destroy(this);
			}
		}

		// Token: 0x02000DD9 RID: 3545
		// (Invoke) Token: 0x06006D22 RID: 27938
		private delegate void OnDLLLoaded();
	}
}
