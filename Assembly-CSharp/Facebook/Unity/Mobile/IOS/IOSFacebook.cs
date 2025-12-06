using System;
using System.Collections.Generic;
using System.Linq;

namespace Facebook.Unity.Mobile.IOS
{
	// Token: 0x02000095 RID: 149
	internal class IOSFacebook : MobileFacebook
	{
		// Token: 0x060005F4 RID: 1524 RVA: 0x0001E9F0 File Offset: 0x0001CBF0
		public IOSFacebook() : this(new IOSWrapper(), new CallbackManager())
		{
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0001EA04 File Offset: 0x0001CC04
		public IOSFacebook(IIOSWrapper iosWrapper, CallbackManager callbackManager) : base(callbackManager)
		{
			this.iosWrapper = iosWrapper;
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x0001EA14 File Offset: 0x0001CC14
		// (set) Token: 0x060005F7 RID: 1527 RVA: 0x0001EA1C File Offset: 0x0001CC1C
		public override bool LimitEventUsage
		{
			get
			{
				return this.limitEventUsage;
			}
			set
			{
				this.limitEventUsage = value;
				this.iosWrapper.FBAppEventsSetLimitEventUsage(value);
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x0001EA34 File Offset: 0x0001CC34
		public override string SDKName
		{
			get
			{
				return "FBiOSSDK";
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x0001EA3C File Offset: 0x0001CC3C
		public override string SDKVersion
		{
			get
			{
				return this.iosWrapper.FBSdkVersion();
			}
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x0001EA4C File Offset: 0x0001CC4C
		public void Init(string appId, bool frictionlessRequests, HideUnityDelegate hideUnityDelegate, InitDelegate onInitComplete)
		{
			base.Init(hideUnityDelegate, onInitComplete);
			this.iosWrapper.Init(appId, frictionlessRequests, FacebookSettings.IosURLSuffix, Constants.UnitySDKUserAgentSuffixLegacy);
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x0001EA7C File Offset: 0x0001CC7C
		public override void LogInWithReadPermissions(IEnumerable<string> permissions, FacebookDelegate<ILoginResult> callback)
		{
			this.iosWrapper.LogInWithReadPermissions(this.AddCallback<ILoginResult>(callback), permissions.ToCommaSeparateList());
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x0001EA98 File Offset: 0x0001CC98
		public override void LogInWithPublishPermissions(IEnumerable<string> permissions, FacebookDelegate<ILoginResult> callback)
		{
			this.iosWrapper.LogInWithPublishPermissions(this.AddCallback<ILoginResult>(callback), permissions.ToCommaSeparateList());
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0001EAB4 File Offset: 0x0001CCB4
		public override void LogOut()
		{
			base.LogOut();
			this.iosWrapper.LogOut();
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0001EAC8 File Offset: 0x0001CCC8
		public override void AppRequest(string message, OGActionType? actionType, string objectId, IEnumerable<string> to, IEnumerable<object> filters, IEnumerable<string> excludeIds, int? maxRecipients, string data, string title, FacebookDelegate<IAppRequestResult> callback)
		{
			base.ValidateAppRequestArgs(message, actionType, objectId, to, filters, excludeIds, maxRecipients, data, title, callback);
			string text = null;
			if (filters != null && filters.Any<object>())
			{
				text = (filters.First<object>() as string);
			}
			this.iosWrapper.AppRequest(this.AddCallback<IAppRequestResult>(callback), message, (actionType == null) ? string.Empty : actionType.ToString(), (objectId == null) ? string.Empty : objectId, (to == null) ? null : to.ToArray<string>(), (to == null) ? 0 : to.Count<string>(), (text == null) ? string.Empty : text, (excludeIds == null) ? null : excludeIds.ToArray<string>(), (excludeIds == null) ? 0 : excludeIds.Count<string>(), maxRecipients != null, (maxRecipients == null) ? 0 : maxRecipients.Value, data, title);
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0001EBD8 File Offset: 0x0001CDD8
		public override void AppInvite(Uri appLinkUrl, Uri previewImageUrl, FacebookDelegate<IAppInviteResult> callback)
		{
			string appLinkUrl2 = string.Empty;
			string previewImageUrl2 = string.Empty;
			if (appLinkUrl != null && !string.IsNullOrEmpty(appLinkUrl.AbsoluteUri))
			{
				appLinkUrl2 = appLinkUrl.AbsoluteUri;
			}
			if (previewImageUrl != null && !string.IsNullOrEmpty(previewImageUrl.AbsoluteUri))
			{
				previewImageUrl2 = previewImageUrl.AbsoluteUri;
			}
			this.iosWrapper.AppInvite(this.AddCallback<IAppInviteResult>(callback), appLinkUrl2, previewImageUrl2);
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0001EC4C File Offset: 0x0001CE4C
		public override void ShareLink(Uri contentURL, string contentTitle, string contentDescription, Uri photoURL, FacebookDelegate<IShareResult> callback)
		{
			this.iosWrapper.ShareLink(this.AddCallback<IShareResult>(callback), contentURL.AbsoluteUrlOrEmptyString(), contentTitle, contentDescription, photoURL.AbsoluteUrlOrEmptyString());
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0001EC7C File Offset: 0x0001CE7C
		public override void FeedShare(string toId, Uri link, string linkName, string linkCaption, string linkDescription, Uri picture, string mediaSource, FacebookDelegate<IShareResult> callback)
		{
			string link2 = (!(link != null)) ? string.Empty : link.ToString();
			string picture2 = (!(picture != null)) ? string.Empty : picture.ToString();
			this.iosWrapper.FeedShare(this.AddCallback<IShareResult>(callback), toId, link2, linkName, linkCaption, linkDescription, picture2, mediaSource);
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x0001ECE4 File Offset: 0x0001CEE4
		public override void GameGroupCreate(string name, string description, string privacy, FacebookDelegate<IGroupCreateResult> callback)
		{
			this.iosWrapper.CreateGameGroup(this.AddCallback<IGroupCreateResult>(callback), name, description, privacy);
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0001ECFC File Offset: 0x0001CEFC
		public override void GameGroupJoin(string id, FacebookDelegate<IGroupJoinResult> callback)
		{
			this.iosWrapper.JoinGameGroup(Convert.ToInt32(base.CallbackManager.AddFacebookDelegate<IGroupJoinResult>(callback)), id);
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x0001ED28 File Offset: 0x0001CF28
		public override void AppEventsLogEvent(string logEvent, float? valueToSum, Dictionary<string, object> parameters)
		{
			IOSFacebook.NativeDict nativeDict = IOSFacebook.MarshallDict(parameters);
			if (valueToSum != null)
			{
				this.iosWrapper.LogAppEvent(logEvent, (double)valueToSum.Value, nativeDict.NumEntries, nativeDict.Keys, nativeDict.Values);
			}
			else
			{
				this.iosWrapper.LogAppEvent(logEvent, 0.0, nativeDict.NumEntries, nativeDict.Keys, nativeDict.Values);
			}
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0001ED9C File Offset: 0x0001CF9C
		public override void AppEventsLogPurchase(float logPurchase, string currency, Dictionary<string, object> parameters)
		{
			IOSFacebook.NativeDict nativeDict = IOSFacebook.MarshallDict(parameters);
			this.iosWrapper.LogPurchaseAppEvent((double)logPurchase, currency, nativeDict.NumEntries, nativeDict.Keys, nativeDict.Values);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x0001EDD0 File Offset: 0x0001CFD0
		public override void ActivateApp(string appId)
		{
			this.iosWrapper.FBSettingsActivateApp(appId);
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0001EDE0 File Offset: 0x0001CFE0
		public override void FetchDeferredAppLink(FacebookDelegate<IAppLinkResult> callback)
		{
			this.iosWrapper.FetchDeferredAppLink(this.AddCallback<IAppLinkResult>(callback));
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x0001EDF4 File Offset: 0x0001CFF4
		public override void GetAppLink(FacebookDelegate<IAppLinkResult> callback)
		{
			this.iosWrapper.GetAppLink(Convert.ToInt32(base.CallbackManager.AddFacebookDelegate<IAppLinkResult>(callback)));
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x0001EE14 File Offset: 0x0001D014
		public override void RefreshCurrentAccessToken(FacebookDelegate<IAccessTokenRefreshResult> callback)
		{
			this.iosWrapper.RefreshCurrentAccessToken(Convert.ToInt32(base.CallbackManager.AddFacebookDelegate<IAccessTokenRefreshResult>(callback)));
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x0001EE34 File Offset: 0x0001D034
		protected override void SetShareDialogMode(ShareDialogMode mode)
		{
			this.iosWrapper.SetShareDialogMode((int)mode);
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x0001EE44 File Offset: 0x0001D044
		private static IOSFacebook.NativeDict MarshallDict(Dictionary<string, object> dict)
		{
			IOSFacebook.NativeDict nativeDict = new IOSFacebook.NativeDict();
			if (dict != null && dict.Count > 0)
			{
				nativeDict.Keys = new string[dict.Count];
				nativeDict.Values = new string[dict.Count];
				nativeDict.NumEntries = 0;
				foreach (KeyValuePair<string, object> keyValuePair in dict)
				{
					nativeDict.Keys[nativeDict.NumEntries] = keyValuePair.Key;
					nativeDict.Values[nativeDict.NumEntries] = keyValuePair.Value.ToString();
					nativeDict.NumEntries++;
				}
			}
			return nativeDict;
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x0001EF1C File Offset: 0x0001D11C
		private static IOSFacebook.NativeDict MarshallDict(Dictionary<string, string> dict)
		{
			IOSFacebook.NativeDict nativeDict = new IOSFacebook.NativeDict();
			if (dict != null && dict.Count > 0)
			{
				nativeDict.Keys = new string[dict.Count];
				nativeDict.Values = new string[dict.Count];
				nativeDict.NumEntries = 0;
				foreach (KeyValuePair<string, string> keyValuePair in dict)
				{
					nativeDict.Keys[nativeDict.NumEntries] = keyValuePair.Key;
					nativeDict.Values[nativeDict.NumEntries] = keyValuePair.Value;
					nativeDict.NumEntries++;
				}
			}
			return nativeDict;
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x0001EFF0 File Offset: 0x0001D1F0
		private int AddCallback<T>(FacebookDelegate<T> callback) where T : IResult
		{
			string value = base.CallbackManager.AddFacebookDelegate<T>(callback);
			return Convert.ToInt32(value);
		}

		// Token: 0x040005EB RID: 1515
		private const string CancelledResponse = "{\"cancelled\":true}";

		// Token: 0x040005EC RID: 1516
		private bool limitEventUsage;

		// Token: 0x040005ED RID: 1517
		private IIOSWrapper iosWrapper;

		// Token: 0x02000096 RID: 150
		public enum FBInsightsFlushBehavior
		{
			// Token: 0x040005EF RID: 1519
			FBInsightsFlushBehaviorAuto,
			// Token: 0x040005F0 RID: 1520
			FBInsightsFlushBehaviorExplicitOnly
		}

		// Token: 0x02000097 RID: 151
		private class NativeDict
		{
			// Token: 0x0600060E RID: 1550 RVA: 0x0001F010 File Offset: 0x0001D210
			public NativeDict()
			{
				this.NumEntries = 0;
				this.Keys = null;
				this.Values = null;
			}

			// Token: 0x17000069 RID: 105
			// (get) Token: 0x0600060F RID: 1551 RVA: 0x0001F038 File Offset: 0x0001D238
			// (set) Token: 0x06000610 RID: 1552 RVA: 0x0001F040 File Offset: 0x0001D240
			public int NumEntries { get; set; }

			// Token: 0x1700006A RID: 106
			// (get) Token: 0x06000611 RID: 1553 RVA: 0x0001F04C File Offset: 0x0001D24C
			// (set) Token: 0x06000612 RID: 1554 RVA: 0x0001F054 File Offset: 0x0001D254
			public string[] Keys { get; set; }

			// Token: 0x1700006B RID: 107
			// (get) Token: 0x06000613 RID: 1555 RVA: 0x0001F060 File Offset: 0x0001D260
			// (set) Token: 0x06000614 RID: 1556 RVA: 0x0001F068 File Offset: 0x0001D268
			public string[] Values { get; set; }
		}
	}
}
