using System;
using System.Globalization;
using UnityEngine;

namespace Facebook.Unity
{
	// Token: 0x0200007A RID: 122
	internal static class Constants
	{
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x0001D1DC File Offset: 0x0001B3DC
		public static Uri GraphUrl
		{
			get
			{
				string uriString = string.Format(CultureInfo.InvariantCulture, "https://graph.{0}/{1}/", new object[]
				{
					FB.FacebookDomain,
					FB.GraphApiVersion
				});
				return new Uri(uriString);
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060004EF RID: 1263 RVA: 0x0001D218 File Offset: 0x0001B418
		public static string GraphApiUserAgent
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[]
				{
					FB.FacebookImpl.SDKUserAgent,
					Constants.UnitySDKUserAgent
				});
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x0001D250 File Offset: 0x0001B450
		public static bool IsMobile
		{
			get
			{
				return Constants.CurrentPlatform == FacebookUnityPlatform.Android || Constants.CurrentPlatform == FacebookUnityPlatform.IOS;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x0001D268 File Offset: 0x0001B468
		public static bool IsEditor
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x0001D26C File Offset: 0x0001B46C
		public static bool IsWeb
		{
			get
			{
				return Constants.CurrentPlatform == FacebookUnityPlatform.WebGL || Constants.CurrentPlatform == FacebookUnityPlatform.WebPlayer;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x0001D284 File Offset: 0x0001B484
		public static string UnitySDKUserAgentSuffixLegacy
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "Unity.{0}", new object[]
				{
					FacebookSdkVersion.Build
				});
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x0001D2A4 File Offset: 0x0001B4A4
		public static string UnitySDKUserAgent
		{
			get
			{
				return Utilities.GetUserAgent("FBUnitySDK", FacebookSdkVersion.Build);
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x0001D2B8 File Offset: 0x0001B4B8
		public static bool DebugMode
		{
			get
			{
				return Debug.isDebugBuild;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x0001D2C0 File Offset: 0x0001B4C0
		// (set) Token: 0x060004F7 RID: 1271 RVA: 0x0001D2F8 File Offset: 0x0001B4F8
		public static FacebookUnityPlatform CurrentPlatform
		{
			get
			{
				if (Constants.currentPlatform == null)
				{
					Constants.currentPlatform = new FacebookUnityPlatform?(Constants.GetCurrentPlatform());
				}
				return Constants.currentPlatform.Value;
			}
			set
			{
				Constants.currentPlatform = new FacebookUnityPlatform?(value);
			}
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0001D308 File Offset: 0x0001B508
		private static FacebookUnityPlatform GetCurrentPlatform()
		{
			RuntimePlatform platform = Application.platform;
			switch (platform)
			{
			case RuntimePlatform.OSXWebPlayer:
			case RuntimePlatform.WindowsWebPlayer:
				return FacebookUnityPlatform.WebPlayer;
			default:
				if (platform == RuntimePlatform.Android)
				{
					return FacebookUnityPlatform.Android;
				}
				if (platform != RuntimePlatform.WebGLPlayer)
				{
					return FacebookUnityPlatform.Unknown;
				}
				return FacebookUnityPlatform.WebGL;
			case RuntimePlatform.IPhonePlayer:
				return FacebookUnityPlatform.IOS;
			}
		}

		// Token: 0x040005AA RID: 1450
		public const string CallbackIdKey = "callback_id";

		// Token: 0x040005AB RID: 1451
		public const string AccessTokenKey = "access_token";

		// Token: 0x040005AC RID: 1452
		public const string UrlKey = "url";

		// Token: 0x040005AD RID: 1453
		public const string RefKey = "ref";

		// Token: 0x040005AE RID: 1454
		public const string ExtrasKey = "extras";

		// Token: 0x040005AF RID: 1455
		public const string TargetUrlKey = "target_url";

		// Token: 0x040005B0 RID: 1456
		public const string CancelledKey = "cancelled";

		// Token: 0x040005B1 RID: 1457
		public const string ErrorKey = "error";

		// Token: 0x040005B2 RID: 1458
		public const string OnPayCompleteMethodName = "OnPayComplete";

		// Token: 0x040005B3 RID: 1459
		public const string OnShareCompleteMethodName = "OnShareLinkComplete";

		// Token: 0x040005B4 RID: 1460
		public const string OnAppRequestsCompleteMethodName = "OnAppRequestsComplete";

		// Token: 0x040005B5 RID: 1461
		public const string OnGroupCreateCompleteMethodName = "OnGroupCreateComplete";

		// Token: 0x040005B6 RID: 1462
		public const string OnGroupJoinCompleteMethodName = "OnJoinGroupComplete";

		// Token: 0x040005B7 RID: 1463
		public const string GraphApiVersion = "v2.5";

		// Token: 0x040005B8 RID: 1464
		public const string GraphUrlFormat = "https://graph.{0}/{1}/";

		// Token: 0x040005B9 RID: 1465
		public const string UserLikesPermission = "user_likes";

		// Token: 0x040005BA RID: 1466
		public const string EmailPermission = "email";

		// Token: 0x040005BB RID: 1467
		public const string PublishActionsPermission = "publish_actions";

		// Token: 0x040005BC RID: 1468
		public const string PublishPagesPermission = "publish_pages";

		// Token: 0x040005BD RID: 1469
		private static FacebookUnityPlatform? currentPlatform;
	}
}
