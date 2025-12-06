using System;
using SocialPoint.AppEvents;
using SocialPoint.Attributes;
using SocialPoint.Hardware;
using SocialPoint.Network;

namespace SocialPoint.Login
{
	// Token: 0x02000521 RID: 1313
	public class UserAgreementService
	{
		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x06002C95 RID: 11413 RVA: 0x000CB898 File Offset: 0x000C9A98
		public bool CanShowPopup
		{
			get
			{
				return this._shouldDisplayPopup;
			}
		}

		// Token: 0x06002C96 RID: 11414 RVA: 0x000CB8A0 File Offset: 0x000C9AA0
		public void Init(SocialPointLogin login, IAppEvents appEvents, IHttpClient httpClient, IDeviceInfo deviceInfo)
		{
			this._login = login;
			this._appEvents = appEvents;
			this._httpClient = httpClient;
			this._deviceInfo = deviceInfo;
		}

		// Token: 0x06002C97 RID: 11415 RVA: 0x000CB8C0 File Offset: 0x000C9AC0
		public void LoadUserData(Attr data)
		{
			if (data.AttrType != AttrType.DICTIONARY)
			{
				return;
			}
			AttrDic asDic = data.AsDic;
			AttrDic asDic2 = asDic.Get("legal_agreement").AsDic;
			this._shouldDisplayPopup = asDic2.GetValue("display").ToBool();
			this._isPopupSkippable = asDic2.GetValue("skippable").ToBool();
			if (this._shouldDisplayPopup)
			{
				this._appEvents.RegisterGameWasLoaded(0, new Action(this.OnGameLoaded));
				this._appEvents.RegisterMainTutorialFinished(0, new Action(this.onMainTutorialFinished));
			}
		}

		// Token: 0x06002C98 RID: 11416 RVA: 0x000CB95C File Offset: 0x000C9B5C
		public void AcceptUserAgreement(int age, Action<bool> callback)
		{
			string url = this._login.GetUrl("/legal/agreement");
			HttpRequest httpRequest = new HttpRequest(url, HttpRequest.MethodType.POST);
			httpRequest.AddParam("age", age.ToString());
			httpRequest.AddParam("user_id", this._login.UserId.ToString());
			httpRequest.AddParam("country", this._deviceInfo.AppInfo.Country);
			httpRequest.AddParam("session_id", this._login.User.SessionId);
			this._httpClient.Send(httpRequest, delegate(HttpResponse response)
			{
				if (callback != null)
				{
					bool obj = this.OnResponse(response);
					callback(obj);
				}
			});
		}

		// Token: 0x06002C99 RID: 11417 RVA: 0x000CBA18 File Offset: 0x000C9C18
		private bool OnResponse(HttpResponse resp)
		{
			if (!resp.HasError)
			{
				JsonAttrParser jsonAttrParser = new JsonAttrParser();
				AttrDic asDic = jsonAttrParser.Parse(resp.Body).AsDic;
				this._login.User.setGDPRDataDic(asDic);
				this._shouldDisplayPopup = false;
				this._appEvents.UnregisterGameWasLoaded(new Action(this.OnGameLoaded));
				this._appEvents.UnregisterMainTutorialFinished(new Action(this.onMainTutorialFinished));
				return true;
			}
			return false;
		}

		// Token: 0x06002C9A RID: 11418 RVA: 0x000CBA94 File Offset: 0x000C9C94
		public void ShowPriorityPopup()
		{
			this.ShowPopup();
		}

		// Token: 0x06002C9B RID: 11419 RVA: 0x000CBA9C File Offset: 0x000C9C9C
		private void OnGameLoaded()
		{
		}

		// Token: 0x06002C9C RID: 11420 RVA: 0x000CBAA0 File Offset: 0x000C9CA0
		private void onMainTutorialFinished()
		{
		}

		// Token: 0x06002C9D RID: 11421 RVA: 0x000CBAA4 File Offset: 0x000C9CA4
		private void ShowPopup()
		{
			this.ShowPopupCallback(this._isPopupSkippable);
		}

		// Token: 0x04001F92 RID: 8082
		private const string kApiUri = "/legal/agreement";

		// Token: 0x04001F93 RID: 8083
		private const string kApiParamAge = "age";

		// Token: 0x04001F94 RID: 8084
		private const string kApiParamUserId = "user_id";

		// Token: 0x04001F95 RID: 8085
		private const string kApiParamCountry = "country";

		// Token: 0x04001F96 RID: 8086
		private const string kApiParamSessionId = "session_id";

		// Token: 0x04001F97 RID: 8087
		private const string kAttrKeyData = "legal_agreement";

		// Token: 0x04001F98 RID: 8088
		private const string kAttrKeyDisplay = "display";

		// Token: 0x04001F99 RID: 8089
		private const string kAttrKeySkippable = "skippable";

		// Token: 0x04001F9A RID: 8090
		private bool _shouldDisplayPopup;

		// Token: 0x04001F9B RID: 8091
		private bool _isPopupSkippable;

		// Token: 0x04001F9C RID: 8092
		private IAppEvents _appEvents;

		// Token: 0x04001F9D RID: 8093
		private IHttpClient _httpClient;

		// Token: 0x04001F9E RID: 8094
		private SocialPointLogin _login;

		// Token: 0x04001F9F RID: 8095
		private IDeviceInfo _deviceInfo;

		// Token: 0x04001FA0 RID: 8096
		public Action<bool> ShowPopupCallback;
	}
}
