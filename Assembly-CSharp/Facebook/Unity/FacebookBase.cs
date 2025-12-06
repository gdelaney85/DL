using System;
using System.Collections.Generic;
using UnityEngine;

namespace Facebook.Unity
{
	// Token: 0x02000080 RID: 128
	internal abstract class FacebookBase : IFacebook, IFacebookCallbackHandler, IFacebookImplementation
	{
		// Token: 0x0600052B RID: 1323 RVA: 0x0001D940 File Offset: 0x0001BB40
		protected FacebookBase(CallbackManager callbackManager)
		{
			this.CallbackManager = callbackManager;
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600052C RID: 1324
		// (set) Token: 0x0600052D RID: 1325
		public abstract bool LimitEventUsage { get; set; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600052E RID: 1326
		public abstract string SDKName { get; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600052F RID: 1327
		public abstract string SDKVersion { get; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x0001D950 File Offset: 0x0001BB50
		public virtual string SDKUserAgent
		{
			get
			{
				return Utilities.GetUserAgent(this.SDKName, this.SDKVersion);
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x0001D964 File Offset: 0x0001BB64
		public bool LoggedIn
		{
			get
			{
				return AccessToken.CurrentAccessToken != null;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x0001D974 File Offset: 0x0001BB74
		// (set) Token: 0x06000533 RID: 1331 RVA: 0x0001D97C File Offset: 0x0001BB7C
		public bool Initialized { get; private set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x0001D988 File Offset: 0x0001BB88
		// (set) Token: 0x06000535 RID: 1333 RVA: 0x0001D990 File Offset: 0x0001BB90
		private protected CallbackManager CallbackManager { protected get; private set; }

		// Token: 0x06000536 RID: 1334 RVA: 0x0001D99C File Offset: 0x0001BB9C
		public virtual void Init(HideUnityDelegate hideUnityDelegate, InitDelegate onInitComplete)
		{
			this.onHideUnityDelegate = hideUnityDelegate;
			this.onInitCompleteDelegate = onInitComplete;
		}

		// Token: 0x06000537 RID: 1335
		public abstract void LogInWithPublishPermissions(IEnumerable<string> scope, FacebookDelegate<ILoginResult> callback);

		// Token: 0x06000538 RID: 1336
		public abstract void LogInWithReadPermissions(IEnumerable<string> scope, FacebookDelegate<ILoginResult> callback);

		// Token: 0x06000539 RID: 1337 RVA: 0x0001D9AC File Offset: 0x0001BBAC
		public virtual void LogOut()
		{
			AccessToken.CurrentAccessToken = null;
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0001D9B4 File Offset: 0x0001BBB4
		public void AppRequest(string message, IEnumerable<string> to = null, IEnumerable<object> filters = null, IEnumerable<string> excludeIds = null, int? maxRecipients = null, string data = "", string title = "", FacebookDelegate<IAppRequestResult> callback = null)
		{
			this.AppRequest(message, null, null, to, filters, excludeIds, maxRecipients, data, title, callback);
		}

		// Token: 0x0600053B RID: 1339
		public abstract void AppRequest(string message, OGActionType? actionType, string objectId, IEnumerable<string> to, IEnumerable<object> filters, IEnumerable<string> excludeIds, int? maxRecipients, string data, string title, FacebookDelegate<IAppRequestResult> callback);

		// Token: 0x0600053C RID: 1340
		public abstract void ShareLink(Uri contentURL, string contentTitle, string contentDescription, Uri photoURL, FacebookDelegate<IShareResult> callback);

		// Token: 0x0600053D RID: 1341
		public abstract void FeedShare(string toId, Uri link, string linkName, string linkCaption, string linkDescription, Uri picture, string mediaSource, FacebookDelegate<IShareResult> callback);

		// Token: 0x0600053E RID: 1342 RVA: 0x0001D9E0 File Offset: 0x0001BBE0
		public void API(string query, HttpMethod method, IDictionary<string, string> formData, FacebookDelegate<IGraphResult> callback)
		{
			IDictionary<string, string> dictionary2;
			if (formData != null)
			{
				IDictionary<string, string> dictionary = this.CopyByValue(formData);
				dictionary2 = dictionary;
			}
			else
			{
				dictionary2 = new Dictionary<string, string>();
			}
			IDictionary<string, string> dictionary3 = dictionary2;
			if (!dictionary3.ContainsKey("access_token") && !query.Contains("access_token="))
			{
				dictionary3["access_token"] = ((!FB.IsLoggedIn) ? string.Empty : AccessToken.CurrentAccessToken.TokenString);
			}
			AsyncRequestString.Request(this.GetGraphUrl(query), method, dictionary3, callback);
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x0001DA60 File Offset: 0x0001BC60
		public void API(string query, HttpMethod method, WWWForm formData, FacebookDelegate<IGraphResult> callback)
		{
			if (formData == null)
			{
				formData = new WWWForm();
			}
			string value = (AccessToken.CurrentAccessToken == null) ? string.Empty : AccessToken.CurrentAccessToken.TokenString;
			formData.AddField("access_token", value);
			AsyncRequestString.Request(this.GetGraphUrl(query), method, formData, callback);
		}

		// Token: 0x06000540 RID: 1344
		public abstract void GameGroupCreate(string name, string description, string privacy, FacebookDelegate<IGroupCreateResult> callback);

		// Token: 0x06000541 RID: 1345
		public abstract void GameGroupJoin(string id, FacebookDelegate<IGroupJoinResult> callback);

		// Token: 0x06000542 RID: 1346
		public abstract void ActivateApp(string appId = null);

		// Token: 0x06000543 RID: 1347
		public abstract void GetAppLink(FacebookDelegate<IAppLinkResult> callback);

		// Token: 0x06000544 RID: 1348
		public abstract void AppEventsLogEvent(string logEvent, float? valueToSum, Dictionary<string, object> parameters);

		// Token: 0x06000545 RID: 1349
		public abstract void AppEventsLogPurchase(float logPurchase, string currency, Dictionary<string, object> parameters);

		// Token: 0x06000546 RID: 1350 RVA: 0x0001DAB8 File Offset: 0x0001BCB8
		public virtual void OnHideUnity(bool isGameShown)
		{
			if (this.onHideUnityDelegate != null)
			{
				this.onHideUnityDelegate(isGameShown);
			}
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x0001DAD4 File Offset: 0x0001BCD4
		public virtual void OnInitComplete(string message)
		{
			this.Initialized = true;
			this.OnLoginComplete(message);
			if (this.onInitCompleteDelegate != null)
			{
				this.onInitCompleteDelegate();
			}
		}

		// Token: 0x06000548 RID: 1352
		public abstract void OnLoginComplete(string message);

		// Token: 0x06000549 RID: 1353 RVA: 0x0001DB08 File Offset: 0x0001BD08
		public void OnLogoutComplete(string message)
		{
			AccessToken.CurrentAccessToken = null;
		}

		// Token: 0x0600054A RID: 1354
		public abstract void OnGetAppLinkComplete(string message);

		// Token: 0x0600054B RID: 1355
		public abstract void OnGroupCreateComplete(string message);

		// Token: 0x0600054C RID: 1356
		public abstract void OnGroupJoinComplete(string message);

		// Token: 0x0600054D RID: 1357
		public abstract void OnAppRequestsComplete(string message);

		// Token: 0x0600054E RID: 1358
		public abstract void OnShareLinkComplete(string message);

		// Token: 0x0600054F RID: 1359 RVA: 0x0001DB10 File Offset: 0x0001BD10
		protected void ValidateAppRequestArgs(string message, OGActionType? actionType, string objectId, IEnumerable<string> to = null, IEnumerable<object> filters = null, IEnumerable<string> excludeIds = null, int? maxRecipients = null, string data = "", string title = "", FacebookDelegate<IAppRequestResult> callback = null)
		{
			if (string.IsNullOrEmpty(message))
			{
				throw new ArgumentNullException("message", "message cannot be null or empty!");
			}
			if (!string.IsNullOrEmpty(objectId) && !(actionType == OGActionType.ASKFOR) && !(actionType == OGActionType.SEND))
			{
				throw new ArgumentNullException("objectId", "Object ID must be set if and only if action type is SEND or ASKFOR");
			}
			if (actionType == null && !string.IsNullOrEmpty(objectId))
			{
				throw new ArgumentNullException("actionType", "You cannot provide an objectId without an actionType");
			}
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x0001DBB0 File Offset: 0x0001BDB0
		protected void OnAuthResponse(LoginResult result)
		{
			if (result.AccessToken != null)
			{
				AccessToken.CurrentAccessToken = result.AccessToken;
			}
			this.CallbackManager.OnFacebookResponse(result);
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x0001DBE0 File Offset: 0x0001BDE0
		private IDictionary<string, string> CopyByValue(IDictionary<string, string> data)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(data.Count);
			foreach (KeyValuePair<string, string> keyValuePair in data)
			{
				dictionary[keyValuePair.Key] = ((keyValuePair.Value == null) ? null : new string(keyValuePair.Value.ToCharArray()));
			}
			return dictionary;
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0001DC74 File Offset: 0x0001BE74
		private Uri GetGraphUrl(string query)
		{
			if (!string.IsNullOrEmpty(query) && query.StartsWith("/"))
			{
				query = query.Substring(1);
			}
			return new Uri(Constants.GraphUrl, query);
		}

		// Token: 0x040005C5 RID: 1477
		private InitDelegate onInitCompleteDelegate;

		// Token: 0x040005C6 RID: 1478
		private HideUnityDelegate onHideUnityDelegate;
	}
}
