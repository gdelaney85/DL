using System;

namespace Facebook.Unity.Mobile.IOS
{
	// Token: 0x02000094 RID: 148
	internal interface IIOSWrapper
	{
		// Token: 0x060005E1 RID: 1505
		void Init(string appId, bool frictionlessRequests, string urlSuffix, string unityUserAgentSuffix);

		// Token: 0x060005E2 RID: 1506
		void LogInWithReadPermissions(int requestId, string scope);

		// Token: 0x060005E3 RID: 1507
		void LogInWithPublishPermissions(int requestId, string scope);

		// Token: 0x060005E4 RID: 1508
		void LogOut();

		// Token: 0x060005E5 RID: 1509
		void SetShareDialogMode(int mode);

		// Token: 0x060005E6 RID: 1510
		void ShareLink(int requestId, string contentURL, string contentTitle, string contentDescription, string photoURL);

		// Token: 0x060005E7 RID: 1511
		void FeedShare(int requestId, string toId, string link, string linkName, string linkCaption, string linkDescription, string picture, string mediaSource);

		// Token: 0x060005E8 RID: 1512
		void AppRequest(int requestId, string message, string actionType, string objectId, string[] to = null, int toLength = 0, string filters = "", string[] excludeIds = null, int excludeIdsLength = 0, bool hasMaxRecipients = false, int maxRecipients = 0, string data = "", string title = "");

		// Token: 0x060005E9 RID: 1513
		void AppInvite(int requestId, string appLinkUrl, string previewImageUrl);

		// Token: 0x060005EA RID: 1514
		void CreateGameGroup(int requestId, string name, string description, string privacy);

		// Token: 0x060005EB RID: 1515
		void JoinGameGroup(int requestId, string groupId);

		// Token: 0x060005EC RID: 1516
		void FBSettingsActivateApp(string appId);

		// Token: 0x060005ED RID: 1517
		void LogAppEvent(string logEvent, double valueToSum, int numParams, string[] paramKeys, string[] paramVals);

		// Token: 0x060005EE RID: 1518
		void LogPurchaseAppEvent(double logPurchase, string currency, int numParams, string[] paramKeys, string[] paramVals);

		// Token: 0x060005EF RID: 1519
		void FBAppEventsSetLimitEventUsage(bool limitEventUsage);

		// Token: 0x060005F0 RID: 1520
		void GetAppLink(int requestId);

		// Token: 0x060005F1 RID: 1521
		void RefreshCurrentAccessToken(int requestId);

		// Token: 0x060005F2 RID: 1522
		string FBSdkVersion();

		// Token: 0x060005F3 RID: 1523
		void FetchDeferredAppLink(int requestId);
	}
}
