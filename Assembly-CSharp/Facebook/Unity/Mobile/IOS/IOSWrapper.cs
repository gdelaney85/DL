using System;

namespace Facebook.Unity.Mobile.IOS
{
	// Token: 0x0200009A RID: 154
	internal class IOSWrapper : IIOSWrapper
	{
		// Token: 0x06000619 RID: 1561 RVA: 0x0001F0B8 File Offset: 0x0001D2B8
		public void Init(string appId, bool frictionlessRequests, string urlSuffix, string unityUserAgentSuffix)
		{
			IOSWrapper.IOSInit(appId, frictionlessRequests, urlSuffix, unityUserAgentSuffix);
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x0001F0C4 File Offset: 0x0001D2C4
		public void LogInWithReadPermissions(int requestId, string scope)
		{
			IOSWrapper.IOSLogInWithReadPermissions(requestId, scope);
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x0001F0D0 File Offset: 0x0001D2D0
		public void LogInWithPublishPermissions(int requestId, string scope)
		{
			IOSWrapper.IOSLogInWithPublishPermissions(requestId, scope);
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x0001F0DC File Offset: 0x0001D2DC
		public void LogOut()
		{
			IOSWrapper.IOSLogOut();
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x0001F0E4 File Offset: 0x0001D2E4
		public void SetShareDialogMode(int mode)
		{
			IOSWrapper.IOSSetShareDialogMode(mode);
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x0001F0EC File Offset: 0x0001D2EC
		public void ShareLink(int requestId, string contentURL, string contentTitle, string contentDescription, string photoURL)
		{
			IOSWrapper.IOSShareLink(requestId, contentURL, contentTitle, contentDescription, photoURL);
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x0001F0FC File Offset: 0x0001D2FC
		public void FeedShare(int requestId, string toId, string link, string linkName, string linkCaption, string linkDescription, string picture, string mediaSource)
		{
			IOSWrapper.IOSFeedShare(requestId, toId, link, linkName, linkCaption, linkDescription, picture, mediaSource);
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x0001F11C File Offset: 0x0001D31C
		public void AppRequest(int requestId, string message, string actionType, string objectId, string[] to = null, int toLength = 0, string filters = "", string[] excludeIds = null, int excludeIdsLength = 0, bool hasMaxRecipients = false, int maxRecipients = 0, string data = "", string title = "")
		{
			IOSWrapper.IOSAppRequest(requestId, message, actionType, objectId, to, toLength, filters, excludeIds, excludeIdsLength, hasMaxRecipients, maxRecipients, data, title);
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x0001F148 File Offset: 0x0001D348
		public void AppInvite(int requestId, string appLinkUrl, string previewImageUrl)
		{
			IOSWrapper.IOSAppInvite(requestId, appLinkUrl, previewImageUrl);
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x0001F154 File Offset: 0x0001D354
		public void CreateGameGroup(int requestId, string name, string description, string privacy)
		{
			IOSWrapper.IOSCreateGameGroup(requestId, name, description, privacy);
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x0001F160 File Offset: 0x0001D360
		public void JoinGameGroup(int requestId, string groupId)
		{
			IOSWrapper.IOSJoinGameGroup(requestId, groupId);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0001F16C File Offset: 0x0001D36C
		public void FBSettingsActivateApp(string appId)
		{
			IOSWrapper.IOSFBSettingsActivateApp(appId);
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x0001F174 File Offset: 0x0001D374
		public void LogAppEvent(string logEvent, double valueToSum, int numParams, string[] paramKeys, string[] paramVals)
		{
			IOSWrapper.IOSFBAppEventsLogEvent(logEvent, valueToSum, numParams, paramKeys, paramVals);
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x0001F184 File Offset: 0x0001D384
		public void LogPurchaseAppEvent(double logPurchase, string currency, int numParams, string[] paramKeys, string[] paramVals)
		{
			IOSWrapper.IOSFBAppEventsLogPurchase(logPurchase, currency, numParams, paramKeys, paramVals);
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x0001F194 File Offset: 0x0001D394
		public void FBAppEventsSetLimitEventUsage(bool limitEventUsage)
		{
			IOSWrapper.IOSFBAppEventsSetLimitEventUsage(limitEventUsage);
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x0001F19C File Offset: 0x0001D39C
		public void GetAppLink(int requestId)
		{
			IOSWrapper.IOSGetAppLink(requestId);
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x0001F1A4 File Offset: 0x0001D3A4
		public string FBSdkVersion()
		{
			return IOSWrapper.IOSFBSdkVersion();
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x0001F1AC File Offset: 0x0001D3AC
		public void FetchDeferredAppLink(int requestId)
		{
			IOSWrapper.IOSFetchDeferredAppLink(requestId);
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x0001F1B4 File Offset: 0x0001D3B4
		public void RefreshCurrentAccessToken(int requestId)
		{
			IOSWrapper.IOSRefreshCurrentAccessToken(requestId);
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x0001F1BC File Offset: 0x0001D3BC
		private static void IOSInit(string appId, bool frictionlessRequests, string urlSuffix, string unityUserAgentSuffix)
		{
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x0001F1C0 File Offset: 0x0001D3C0
		private static void IOSLogInWithReadPermissions(int requestId, string scope)
		{
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x0001F1C4 File Offset: 0x0001D3C4
		private static void IOSLogInWithPublishPermissions(int requestId, string scope)
		{
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x0001F1C8 File Offset: 0x0001D3C8
		private static void IOSLogOut()
		{
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x0001F1CC File Offset: 0x0001D3CC
		private static void IOSSetShareDialogMode(int mode)
		{
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x0001F1D0 File Offset: 0x0001D3D0
		private static void IOSShareLink(int requestId, string contentURL, string contentTitle, string contentDescription, string photoURL)
		{
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x0001F1D4 File Offset: 0x0001D3D4
		private static void IOSFeedShare(int requestId, string toId, string link, string linkName, string linkCaption, string linkDescription, string picture, string mediaSource)
		{
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x0001F1D8 File Offset: 0x0001D3D8
		private static void IOSAppRequest(int requestId, string message, string actionType, string objectId, string[] to = null, int toLength = 0, string filters = "", string[] excludeIds = null, int excludeIdsLength = 0, bool hasMaxRecipients = false, int maxRecipients = 0, string data = "", string title = "")
		{
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x0001F1DC File Offset: 0x0001D3DC
		private static void IOSAppInvite(int requestId, string appLinkUrl, string previewImageUrl)
		{
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0001F1E0 File Offset: 0x0001D3E0
		private static void IOSCreateGameGroup(int requestId, string name, string description, string privacy)
		{
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0001F1E4 File Offset: 0x0001D3E4
		private static void IOSJoinGameGroup(int requestId, string groupId)
		{
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0001F1E8 File Offset: 0x0001D3E8
		private static void IOSFBSettingsActivateApp(string appId)
		{
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0001F1EC File Offset: 0x0001D3EC
		private static void IOSFBAppEventsLogEvent(string logEvent, double valueToSum, int numParams, string[] paramKeys, string[] paramVals)
		{
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x0001F1F0 File Offset: 0x0001D3F0
		private static void IOSFBAppEventsLogPurchase(double logPurchase, string currency, int numParams, string[] paramKeys, string[] paramVals)
		{
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x0001F1F4 File Offset: 0x0001D3F4
		private static void IOSFBAppEventsSetLimitEventUsage(bool limitEventUsage)
		{
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x0001F1F8 File Offset: 0x0001D3F8
		private static void IOSGetAppLink(int requestId)
		{
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x0001F1FC File Offset: 0x0001D3FC
		private static string IOSFBSdkVersion()
		{
			return "NONE";
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0001F204 File Offset: 0x0001D404
		private static void IOSFetchDeferredAppLink(int requestId)
		{
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x0001F208 File Offset: 0x0001D408
		private static void IOSRefreshCurrentAccessToken(int requestId)
		{
		}
	}
}
