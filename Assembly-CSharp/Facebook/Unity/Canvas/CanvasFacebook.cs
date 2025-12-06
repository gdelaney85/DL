using System;
using System.Collections.Generic;
using System.Globalization;
using Facebook.MiniJSON;

namespace Facebook.Unity.Canvas
{
	// Token: 0x0200006E RID: 110
	internal sealed class CanvasFacebook : FacebookBase, ICanvasFacebook, ICanvasFacebookCallbackHandler, ICanvasFacebookImplementation, IFacebook, IFacebookCallbackHandler
	{
		// Token: 0x060004A1 RID: 1185 RVA: 0x0001C5C8 File Offset: 0x0001A7C8
		public CanvasFacebook() : this(new CanvasJSWrapper(), new CallbackManager())
		{
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x0001C5DC File Offset: 0x0001A7DC
		public CanvasFacebook(ICanvasJSWrapper canvasJSWrapper, CallbackManager callbackManager) : base(callbackManager)
		{
			this.canvasJSWrapper = canvasJSWrapper;
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x0001C5EC File Offset: 0x0001A7EC
		// (set) Token: 0x060004A4 RID: 1188 RVA: 0x0001C5F4 File Offset: 0x0001A7F4
		public override bool LimitEventUsage { get; set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x0001C600 File Offset: 0x0001A800
		public override string SDKName
		{
			get
			{
				return "FBJSSDK";
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x0001C608 File Offset: 0x0001A808
		public override string SDKVersion
		{
			get
			{
				return this.canvasJSWrapper.GetSDKVersion();
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x0001C618 File Offset: 0x0001A818
		public override string SDKUserAgent
		{
			get
			{
				FacebookUnityPlatform currentPlatform = Constants.CurrentPlatform;
				string productName;
				if (currentPlatform != FacebookUnityPlatform.WebGL && currentPlatform != FacebookUnityPlatform.WebPlayer)
				{
					FacebookLogger.Warn("Currently running on uknown web platform");
					productName = "FBUnityWebUnknown";
				}
				else
				{
					productName = string.Format(CultureInfo.InvariantCulture, "FBUnity{0}", new object[]
					{
						Constants.CurrentPlatform.ToString()
					});
				}
				return string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[]
				{
					base.SDKUserAgent,
					Utilities.GetUserAgent(productName, FacebookSdkVersion.Build)
				});
			}
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x0001C6AC File Offset: 0x0001A8AC
		public void Init(string appId, bool cookie, bool logging, bool status, bool xfbml, string channelUrl, string authResponse, bool frictionlessRequests, string jsSDKLocale, HideUnityDelegate hideUnityDelegate, InitDelegate onInitComplete)
		{
			if (this.canvasJSWrapper.IntegrationMethodJs == null)
			{
				throw new Exception("Cannot initialize facebook javascript");
			}
			base.Init(hideUnityDelegate, onInitComplete);
			this.canvasJSWrapper.ExternalEval(this.canvasJSWrapper.IntegrationMethodJs);
			this.appId = appId;
			bool flag = true;
			MethodArguments methodArguments = new MethodArguments();
			methodArguments.AddString("appId", appId);
			methodArguments.AddPrimative<bool>("cookie", cookie);
			methodArguments.AddPrimative<bool>("logging", logging);
			methodArguments.AddPrimative<bool>("status", status);
			methodArguments.AddPrimative<bool>("xfbml", xfbml);
			methodArguments.AddString("channelUrl", channelUrl);
			methodArguments.AddString("authResponse", authResponse);
			methodArguments.AddPrimative<bool>("frictionlessRequests", frictionlessRequests);
			methodArguments.AddString("version", FB.GraphApiVersion);
			this.canvasJSWrapper.ExternalCall("FBUnity.init", new object[]
			{
				(!flag) ? 0 : 1,
				"https://connect.facebook.net",
				jsSDKLocale,
				(!Constants.DebugMode) ? 0 : 1,
				methodArguments.ToJsonString(),
				(!status) ? 0 : 1
			});
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0001C7E8 File Offset: 0x0001A9E8
		public override void LogInWithPublishPermissions(IEnumerable<string> permissions, FacebookDelegate<ILoginResult> callback)
		{
			this.canvasJSWrapper.DisableFullScreen();
			this.canvasJSWrapper.ExternalCall("FBUnity.login", new object[]
			{
				permissions,
				base.CallbackManager.AddFacebookDelegate<ILoginResult>(callback)
			});
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x0001C82C File Offset: 0x0001AA2C
		public override void LogInWithReadPermissions(IEnumerable<string> permissions, FacebookDelegate<ILoginResult> callback)
		{
			this.canvasJSWrapper.DisableFullScreen();
			this.canvasJSWrapper.ExternalCall("FBUnity.login", new object[]
			{
				permissions,
				base.CallbackManager.AddFacebookDelegate<ILoginResult>(callback)
			});
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x0001C870 File Offset: 0x0001AA70
		public override void LogOut()
		{
			base.LogOut();
			this.canvasJSWrapper.ExternalCall("FBUnity.logout", new object[0]);
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x0001C890 File Offset: 0x0001AA90
		public override void AppRequest(string message, OGActionType? actionType, string objectId, IEnumerable<string> to, IEnumerable<object> filters, IEnumerable<string> excludeIds, int? maxRecipients, string data, string title, FacebookDelegate<IAppRequestResult> callback)
		{
			base.ValidateAppRequestArgs(message, actionType, objectId, to, filters, excludeIds, maxRecipients, data, title, callback);
			MethodArguments methodArguments = new MethodArguments();
			methodArguments.AddString("message", message);
			methodArguments.AddCommaSeparatedList("to", to);
			methodArguments.AddString("action_type", (actionType == null) ? null : actionType.ToString());
			methodArguments.AddString("object_id", objectId);
			methodArguments.AddList<object>("filters", filters);
			methodArguments.AddList<string>("exclude_ids", excludeIds);
			methodArguments.AddNullablePrimitive<int>("max_recipients", maxRecipients);
			methodArguments.AddString("data", data);
			methodArguments.AddString("title", title);
			new CanvasFacebook.CanvasUIMethodCall<IAppRequestResult>(this, "apprequests", "OnAppRequestsComplete")
			{
				Callback = callback
			}.Call(methodArguments);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x0001C964 File Offset: 0x0001AB64
		public override void ActivateApp(string appId)
		{
			this.canvasJSWrapper.ExternalCall("FBUnity.activateApp", new object[0]);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0001C97C File Offset: 0x0001AB7C
		public override void ShareLink(Uri contentURL, string contentTitle, string contentDescription, Uri photoURL, FacebookDelegate<IShareResult> callback)
		{
			MethodArguments methodArguments = new MethodArguments();
			methodArguments.AddUri("link", contentURL);
			methodArguments.AddString("name", contentTitle);
			methodArguments.AddString("description", contentDescription);
			methodArguments.AddUri("picture", photoURL);
			new CanvasFacebook.CanvasUIMethodCall<IShareResult>(this, "feed", "OnShareLinkComplete")
			{
				Callback = callback
			}.Call(methodArguments);
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x0001C9E0 File Offset: 0x0001ABE0
		public override void FeedShare(string toId, Uri link, string linkName, string linkCaption, string linkDescription, Uri picture, string mediaSource, FacebookDelegate<IShareResult> callback)
		{
			MethodArguments methodArguments = new MethodArguments();
			methodArguments.AddString("to", toId);
			methodArguments.AddUri("link", link);
			methodArguments.AddString("name", linkName);
			methodArguments.AddString("caption", linkCaption);
			methodArguments.AddString("description", linkDescription);
			methodArguments.AddUri("picture", picture);
			methodArguments.AddString("source", mediaSource);
			new CanvasFacebook.CanvasUIMethodCall<IShareResult>(this, "feed", "OnShareLinkComplete")
			{
				Callback = callback
			}.Call(methodArguments);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x0001CA6C File Offset: 0x0001AC6C
		public void Pay(string product, string action, int quantity, int? quantityMin, int? quantityMax, string requestId, string pricepointId, string testCurrency, FacebookDelegate<IPayResult> callback)
		{
			MethodArguments methodArguments = new MethodArguments();
			methodArguments.AddString("product", product);
			methodArguments.AddString("action", action);
			methodArguments.AddPrimative<int>("quantity", quantity);
			methodArguments.AddNullablePrimitive<int>("quantity_min", quantityMin);
			methodArguments.AddNullablePrimitive<int>("quantity_max", quantityMax);
			methodArguments.AddString("request_id", requestId);
			methodArguments.AddString("pricepoint_id", pricepointId);
			methodArguments.AddString("test_currency", testCurrency);
			new CanvasFacebook.CanvasUIMethodCall<IPayResult>(this, "pay", "OnPayComplete")
			{
				Callback = callback
			}.Call(methodArguments);
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x0001CB04 File Offset: 0x0001AD04
		public override void GameGroupCreate(string name, string description, string privacy, FacebookDelegate<IGroupCreateResult> callback)
		{
			MethodArguments methodArguments = new MethodArguments();
			methodArguments.AddString("name", name);
			methodArguments.AddString("description", description);
			methodArguments.AddString("privacy", privacy);
			methodArguments.AddString("display", "async");
			new CanvasFacebook.CanvasUIMethodCall<IGroupCreateResult>(this, "game_group_create", "OnGroupCreateComplete")
			{
				Callback = callback
			}.Call(methodArguments);
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x0001CB6C File Offset: 0x0001AD6C
		public override void GameGroupJoin(string id, FacebookDelegate<IGroupJoinResult> callback)
		{
			MethodArguments methodArguments = new MethodArguments();
			methodArguments.AddString("id", id);
			methodArguments.AddString("display", "async");
			new CanvasFacebook.CanvasUIMethodCall<IGroupJoinResult>(this, "game_group_join", "OnJoinGroupComplete")
			{
				Callback = callback
			}.Call(methodArguments);
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x0001CBBC File Offset: 0x0001ADBC
		public override void GetAppLink(FacebookDelegate<IAppLinkResult> callback)
		{
			Dictionary<string, object> obj = new Dictionary<string, object>
			{
				{
					"url",
					this.appLinkUrl
				}
			};
			callback(new AppLinkResult(Json.Serialize(obj)));
			this.appLinkUrl = string.Empty;
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0001CC00 File Offset: 0x0001AE00
		public override void AppEventsLogEvent(string logEvent, float? valueToSum, Dictionary<string, object> parameters)
		{
			this.canvasJSWrapper.ExternalCall("FBUnity.logAppEvent", new object[]
			{
				logEvent,
				valueToSum,
				Json.Serialize(parameters)
			});
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x0001CC3C File Offset: 0x0001AE3C
		public override void AppEventsLogPurchase(float logPurchase, string currency, Dictionary<string, object> parameters)
		{
			this.canvasJSWrapper.ExternalCall("FBUnity.logPurchase", new object[]
			{
				logPurchase,
				currency,
				Json.Serialize(parameters)
			});
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0001CC78 File Offset: 0x0001AE78
		public override void OnLoginComplete(string responseJsonData)
		{
			string response = CanvasFacebook.FormatAuthResponse(responseJsonData);
			base.OnAuthResponse(new LoginResult(response));
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x0001CC98 File Offset: 0x0001AE98
		public override void OnGetAppLinkComplete(string message)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x0001CCA0 File Offset: 0x0001AEA0
		public void OnFacebookAuthResponseChange(string responseJsonData)
		{
			string response = CanvasFacebook.FormatAuthResponse(responseJsonData);
			LoginResult loginResult = new LoginResult(response);
			AccessToken.CurrentAccessToken = loginResult.AccessToken;
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x0001CCC8 File Offset: 0x0001AEC8
		public void OnPayComplete(string responseJsonData)
		{
			string result = CanvasFacebook.FormatResult(responseJsonData);
			PayResult result2 = new PayResult(result);
			base.CallbackManager.OnFacebookResponse(result2);
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0001CCF0 File Offset: 0x0001AEF0
		public override void OnAppRequestsComplete(string responseJsonData)
		{
			string result = CanvasFacebook.FormatResult(responseJsonData);
			AppRequestResult result2 = new AppRequestResult(result);
			base.CallbackManager.OnFacebookResponse(result2);
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0001CD18 File Offset: 0x0001AF18
		public override void OnShareLinkComplete(string responseJsonData)
		{
			string result = CanvasFacebook.FormatResult(responseJsonData);
			ShareResult result2 = new ShareResult(result);
			base.CallbackManager.OnFacebookResponse(result2);
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x0001CD40 File Offset: 0x0001AF40
		public override void OnGroupCreateComplete(string responseJsonData)
		{
			string result = CanvasFacebook.FormatResult(responseJsonData);
			GroupCreateResult result2 = new GroupCreateResult(result);
			base.CallbackManager.OnFacebookResponse(result2);
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0001CD68 File Offset: 0x0001AF68
		public override void OnGroupJoinComplete(string responseJsonData)
		{
			string result = CanvasFacebook.FormatResult(responseJsonData);
			GroupJoinResult result2 = new GroupJoinResult(result);
			base.CallbackManager.OnFacebookResponse(result2);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0001CD90 File Offset: 0x0001AF90
		public void OnUrlResponse(string url)
		{
			this.appLinkUrl = url;
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0001CD9C File Offset: 0x0001AF9C
		private static string FormatAuthResponse(string result)
		{
			if (string.IsNullOrEmpty(result))
			{
				return result;
			}
			IDictionary<string, object> formattedResponseDictionary = CanvasFacebook.GetFormattedResponseDictionary(result);
			IDictionary<string, object> dictionary;
			if (formattedResponseDictionary.TryGetValue("authResponse", out dictionary))
			{
				formattedResponseDictionary.Remove("authResponse");
				foreach (KeyValuePair<string, object> keyValuePair in dictionary)
				{
					formattedResponseDictionary[keyValuePair.Key] = keyValuePair.Value;
				}
			}
			return Json.Serialize(formattedResponseDictionary);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0001CE40 File Offset: 0x0001B040
		private static string FormatResult(string result)
		{
			if (string.IsNullOrEmpty(result))
			{
				return result;
			}
			return Json.Serialize(CanvasFacebook.GetFormattedResponseDictionary(result));
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x0001CE5C File Offset: 0x0001B05C
		private static IDictionary<string, object> GetFormattedResponseDictionary(string result)
		{
			IDictionary<string, object> dictionary = (IDictionary<string, object>)Json.Deserialize(result);
			IDictionary<string, object> dictionary2;
			if (dictionary.TryGetValue("response", out dictionary2))
			{
				object value;
				if (dictionary.TryGetValue("callback_id", out value))
				{
					dictionary2["callback_id"] = value;
				}
				return dictionary2;
			}
			return dictionary;
		}

		// Token: 0x04000594 RID: 1428
		internal const string MethodAppRequests = "apprequests";

		// Token: 0x04000595 RID: 1429
		internal const string MethodFeed = "feed";

		// Token: 0x04000596 RID: 1430
		internal const string MethodPay = "pay";

		// Token: 0x04000597 RID: 1431
		internal const string MethodGameGroupCreate = "game_group_create";

		// Token: 0x04000598 RID: 1432
		internal const string MethodGameGroupJoin = "game_group_join";

		// Token: 0x04000599 RID: 1433
		internal const string CancelledResponse = "{\"cancelled\":true}";

		// Token: 0x0400059A RID: 1434
		internal const string FacebookConnectURL = "https://connect.facebook.net";

		// Token: 0x0400059B RID: 1435
		private const string AuthResponseKey = "authResponse";

		// Token: 0x0400059C RID: 1436
		private const string ResponseKey = "response";

		// Token: 0x0400059D RID: 1437
		private string appId;

		// Token: 0x0400059E RID: 1438
		private string appLinkUrl;

		// Token: 0x0400059F RID: 1439
		private ICanvasJSWrapper canvasJSWrapper;

		// Token: 0x0200006F RID: 111
		private class CanvasUIMethodCall<T> : MethodCall<T> where T : IResult
		{
			// Token: 0x060004C2 RID: 1218 RVA: 0x0001CEA8 File Offset: 0x0001B0A8
			public CanvasUIMethodCall(CanvasFacebook canvasImpl, string methodName, string callbackMethod) : base(canvasImpl, methodName)
			{
				this.canvasImpl = canvasImpl;
				this.callbackMethod = callbackMethod;
			}

			// Token: 0x060004C3 RID: 1219 RVA: 0x0001CEC0 File Offset: 0x0001B0C0
			public override void Call(MethodArguments args)
			{
				this.UI(base.MethodName, args, base.Callback);
			}

			// Token: 0x060004C4 RID: 1220 RVA: 0x0001CEE0 File Offset: 0x0001B0E0
			private void UI(string method, MethodArguments args, FacebookDelegate<T> callback = null)
			{
				this.canvasImpl.canvasJSWrapper.DisableFullScreen();
				MethodArguments methodArguments = new MethodArguments(args);
				methodArguments.AddString("app_id", this.canvasImpl.appId);
				methodArguments.AddString("method", method);
				string text = this.canvasImpl.CallbackManager.AddFacebookDelegate<T>(callback);
				this.canvasImpl.canvasJSWrapper.ExternalCall("FBUnity.ui", new object[]
				{
					methodArguments.ToJsonString(),
					text,
					this.callbackMethod
				});
			}

			// Token: 0x040005A1 RID: 1441
			private CanvasFacebook canvasImpl;

			// Token: 0x040005A2 RID: 1442
			private string callbackMethod;
		}
	}
}
