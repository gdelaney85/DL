using System;
using System.Collections.Generic;
using UnityEngine;

namespace Facebook.Unity
{
	// Token: 0x02000086 RID: 134
	internal interface IFacebook
	{
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000580 RID: 1408
		bool LoggedIn { get; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000581 RID: 1409
		// (set) Token: 0x06000582 RID: 1410
		bool LimitEventUsage { get; set; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000583 RID: 1411
		string SDKName { get; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000584 RID: 1412
		string SDKVersion { get; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000585 RID: 1413
		string SDKUserAgent { get; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000586 RID: 1414
		bool Initialized { get; }

		// Token: 0x06000587 RID: 1415
		void LogInWithPublishPermissions(IEnumerable<string> permissions, FacebookDelegate<ILoginResult> callback);

		// Token: 0x06000588 RID: 1416
		void LogInWithReadPermissions(IEnumerable<string> permissions, FacebookDelegate<ILoginResult> callback);

		// Token: 0x06000589 RID: 1417
		void LogOut();

		// Token: 0x0600058A RID: 1418
		[Obsolete]
		void AppRequest(string message, IEnumerable<string> to, IEnumerable<object> filters, IEnumerable<string> excludeIds, int? maxRecipients, string data, string title, FacebookDelegate<IAppRequestResult> callback);

		// Token: 0x0600058B RID: 1419
		void AppRequest(string message, OGActionType? actionType, string objectId, IEnumerable<string> to, IEnumerable<object> filters, IEnumerable<string> excludeIds, int? maxRecipients, string data, string title, FacebookDelegate<IAppRequestResult> callback);

		// Token: 0x0600058C RID: 1420
		void ShareLink(Uri contentURL, string contentTitle, string contentDescription, Uri photoURL, FacebookDelegate<IShareResult> callback);

		// Token: 0x0600058D RID: 1421
		void FeedShare(string toId, Uri link, string linkName, string linkCaption, string linkDescription, Uri picture, string mediaSource, FacebookDelegate<IShareResult> callback);

		// Token: 0x0600058E RID: 1422
		void GameGroupCreate(string name, string description, string privacy, FacebookDelegate<IGroupCreateResult> callback);

		// Token: 0x0600058F RID: 1423
		void GameGroupJoin(string id, FacebookDelegate<IGroupJoinResult> callback);

		// Token: 0x06000590 RID: 1424
		void API(string query, HttpMethod method, IDictionary<string, string> formData, FacebookDelegate<IGraphResult> callback);

		// Token: 0x06000591 RID: 1425
		void API(string query, HttpMethod method, WWWForm formData, FacebookDelegate<IGraphResult> callback);

		// Token: 0x06000592 RID: 1426
		void ActivateApp(string appId = null);

		// Token: 0x06000593 RID: 1427
		void GetAppLink(FacebookDelegate<IAppLinkResult> callback);

		// Token: 0x06000594 RID: 1428
		void AppEventsLogEvent(string logEvent, float? valueToSum, Dictionary<string, object> parameters);

		// Token: 0x06000595 RID: 1429
		void AppEventsLogPurchase(float logPurchase, string currency, Dictionary<string, object> parameters);
	}
}
