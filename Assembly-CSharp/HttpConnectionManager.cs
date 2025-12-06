using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SocialPoint.AppEvents;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.Events;
using SocialPoint.Login;
using SocialPoint.Network;
using SocialPoint.Social;
using SocialPoint.Utils;
using UnityEngine;

// Token: 0x02000D66 RID: 3430
public class HttpConnectionManager
{
	// Token: 0x06006656 RID: 26198 RVA: 0x001E06A4 File Offset: 0x001DE8A4
	public HttpConnectionManager(MonoBehaviour monoBehaviour, IHttpClient httpClient, UserAgreementService userAgreementService, IAttrStorage storage, IAppEvents appEvents, IEventTracker eventTracker)
	{
		HttpConnectionManager._instance = this;
		this._monoBehaviour = monoBehaviour;
		this._httpClient = httpClient;
		this._userAgreementService = userAgreementService;
		this._storage = storage;
		this._appEvents = appEvents;
		this._loginRetries = 0;
		this.PrepareEnvironments();
		GameObject gameObject = new GameObject("HttpConnectionManager");
		gameObject.hideFlags = HideFlags.HideAndDontSave;
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		this.SetupLogin();
		this.SetupSocial(gameObject, eventTracker);
		this.SetupProxy();
		this._sessionData = new TrackingSessionData();
		appEvents.OpenedFromSource += this.OnAppEventsSource;
	}

	// Token: 0x140000AE RID: 174
	// (add) Token: 0x06006657 RID: 26199 RVA: 0x001E0744 File Offset: 0x001DE944
	// (remove) Token: 0x06006658 RID: 26200 RVA: 0x001E0760 File Offset: 0x001DE960
	public event HttpConnectionManager.LoginResponse LoginResponseEvent;

	// Token: 0x140000AF RID: 175
	// (add) Token: 0x06006659 RID: 26201 RVA: 0x001E077C File Offset: 0x001DE97C
	// (remove) Token: 0x0600665A RID: 26202 RVA: 0x001E0798 File Offset: 0x001DE998
	public event HttpConnectionManager.LoginErrorResponse LoginErrorResponseEvent;

	// Token: 0x140000B0 RID: 176
	// (add) Token: 0x0600665B RID: 26203 RVA: 0x001E07B4 File Offset: 0x001DE9B4
	// (remove) Token: 0x0600665C RID: 26204 RVA: 0x001E07D0 File Offset: 0x001DE9D0
	public event HttpConnectionManager.NewLinkAccepted NewLinkAcceptedEvent;

	// Token: 0x140000B1 RID: 177
	// (add) Token: 0x0600665D RID: 26205 RVA: 0x001E07EC File Offset: 0x001DE9EC
	// (remove) Token: 0x0600665E RID: 26206 RVA: 0x001E0808 File Offset: 0x001DEA08
	public event HttpConnectionManager.NewLinkAccepted GameCenterLinkAcceptedEvent;

	// Token: 0x140000B2 RID: 178
	// (add) Token: 0x0600665F RID: 26207 RVA: 0x001E0824 File Offset: 0x001DEA24
	// (remove) Token: 0x06006660 RID: 26208 RVA: 0x001E0840 File Offset: 0x001DEA40
	public event HttpConnectionManager.NewLinkAccepted FacebookLinkAcceptedEvent;

	// Token: 0x140000B3 RID: 179
	// (add) Token: 0x06006661 RID: 26209 RVA: 0x001E085C File Offset: 0x001DEA5C
	// (remove) Token: 0x06006662 RID: 26210 RVA: 0x001E0878 File Offset: 0x001DEA78
	public event HttpConnectionManager.NewLinkAccepted GooglePlayLinkAcceptedEvent;

	// Token: 0x17000B7F RID: 2943
	// (get) Token: 0x06006663 RID: 26211 RVA: 0x001E0894 File Offset: 0x001DEA94
	public static HttpConnectionManager Instance
	{
		get
		{
			return HttpConnectionManager._instance;
		}
	}

	// Token: 0x17000B80 RID: 2944
	// (get) Token: 0x06006664 RID: 26212 RVA: 0x001E089C File Offset: 0x001DEA9C
	public ILink LinkFacebook
	{
		get
		{
			return this._linkFacebook;
		}
	}

	// Token: 0x17000B81 RID: 2945
	// (get) Token: 0x06006665 RID: 26213 RVA: 0x001E08A4 File Offset: 0x001DEAA4
	public SocialPointLogin SPLogin
	{
		get
		{
			return this._login;
		}
	}

	// Token: 0x17000B82 RID: 2946
	// (get) Token: 0x06006666 RID: 26214 RVA: 0x001E08AC File Offset: 0x001DEAAC
	// (set) Token: 0x06006667 RID: 26215 RVA: 0x001E08B4 File Offset: 0x001DEAB4
	public bool TroubleLogin { get; private set; }

	// Token: 0x17000B83 RID: 2947
	// (get) Token: 0x06006668 RID: 26216 RVA: 0x001E08C0 File Offset: 0x001DEAC0
	// (set) Token: 0x06006669 RID: 26217 RVA: 0x001E08C8 File Offset: 0x001DEAC8
	public bool ForceUpgradeNeeded { get; private set; }

	// Token: 0x17000B84 RID: 2948
	// (get) Token: 0x0600666A RID: 26218 RVA: 0x001E08D4 File Offset: 0x001DEAD4
	// (set) Token: 0x0600666B RID: 26219 RVA: 0x001E08DC File Offset: 0x001DEADC
	public bool CustomerSupportNeeded { get; private set; }

	// Token: 0x17000B85 RID: 2949
	// (get) Token: 0x0600666C RID: 26220 RVA: 0x001E08E8 File Offset: 0x001DEAE8
	// (set) Token: 0x0600666D RID: 26221 RVA: 0x001E08F0 File Offset: 0x001DEAF0
	public bool RecommendUpgradeNeeded { get; set; }

	// Token: 0x17000B86 RID: 2950
	// (get) Token: 0x0600666E RID: 26222 RVA: 0x001E08FC File Offset: 0x001DEAFC
	// (set) Token: 0x0600666F RID: 26223 RVA: 0x001E0904 File Offset: 0x001DEB04
	public bool MaintenanceNeeded { get; set; }

	// Token: 0x17000B87 RID: 2951
	// (get) Token: 0x06006670 RID: 26224 RVA: 0x001E0910 File Offset: 0x001DEB10
	// (set) Token: 0x06006671 RID: 26225 RVA: 0x001E0918 File Offset: 0x001DEB18
	public bool WelcomeBackPackNeeded { get; set; }

	// Token: 0x17000B88 RID: 2952
	// (get) Token: 0x06006672 RID: 26226 RVA: 0x001E0924 File Offset: 0x001DEB24
	// (set) Token: 0x06006673 RID: 26227 RVA: 0x001E092C File Offset: 0x001DEB2C
	public List<DailybonusData> DailyRewards { get; private set; }

	// Token: 0x17000B89 RID: 2953
	// (get) Token: 0x06006674 RID: 26228 RVA: 0x001E0938 File Offset: 0x001DEB38
	// (set) Token: 0x06006675 RID: 26229 RVA: 0x001E0940 File Offset: 0x001DEB40
	private TrackingSessionData _sessionData { get; set; }

	// Token: 0x17000B8A RID: 2954
	// (get) Token: 0x06006676 RID: 26230 RVA: 0x001E094C File Offset: 0x001DEB4C
	// (set) Token: 0x06006677 RID: 26231 RVA: 0x001E0954 File Offset: 0x001DEB54
	public bool LastResponseIsConnectionError { get; private set; }

	// Token: 0x06006678 RID: 26232 RVA: 0x001E0960 File Offset: 0x001DEB60
	private void SetLinkLogin(bool value)
	{
		this._isLinkLogin = value;
	}

	// Token: 0x06006679 RID: 26233 RVA: 0x001E096C File Offset: 0x001DEB6C
	private void SetupSocial(GameObject gameObject, IEventTracker eventTracker)
	{
		this.SetupFacebook(gameObject, eventTracker);
		this.SetupGameCenter(gameObject, eventTracker);
		this.SetupGooglePlay(gameObject, eventTracker);
	}

	// Token: 0x0600667A RID: 26234 RVA: 0x001E0988 File Offset: 0x001DEB88
	private void SetupProxy()
	{
		this._proxy = PlayerPrefs.GetString("pref_proxy");
		Uri proxy = GlobalAppData.DeviceInfo.NetworkInfo.Proxy;
		if (proxy != null)
		{
			this._proxy = proxy.ToString();
		}
		this._httpClient.RequestSetup += delegate(HttpRequest req)
		{
			if (req.Proxy == null && !string.IsNullOrEmpty(this._proxy))
			{
				req.Proxy = this._proxy;
			}
		};
	}

	// Token: 0x0600667B RID: 26235 RVA: 0x001E09E4 File Offset: 0x001DEBE4
	private void SetupFacebook(GameObject gameObject, IEventTracker eventTracker)
	{
		this._facebook = new PlatformFacebook(gameObject.AddComponent<MonoBehaviour>());
		this._facebook.LoginPermissions.Add("public_profile");
		this._facebook.LoginPermissions.Add("email");
		this._facebook.LoginPermissions.Add("user_friends");
		this._facebook.TrackEvent += eventTracker.TrackSystemEvent;
		this._linkFacebook = new FacebookLink(this._facebook, true);
		this._linkFacebook.AddStateChangeDelegate(new StateChangeDelegate(this.FacebookStateChangeDelegate));
	}

	// Token: 0x0600667C RID: 26236 RVA: 0x001E0A84 File Offset: 0x001DEC84
	private void SetupGameCenter(GameObject gameObject, IEventTracker eventTracker)
	{
	}

	// Token: 0x0600667D RID: 26237 RVA: 0x001E0A88 File Offset: 0x001DEC88
	private void SetupGooglePlay(GameObject gameObject, IEventTracker eventTracker)
	{
		this._googlePlay = gameObject.AddComponent<UnityGoogle>();
		this._googlePlay.TrackEvent += eventTracker.TrackSystemEvent;
		this._linkGooglePlay = new GooglePlayLink(this._googlePlay, true);
		this._linkGooglePlay.AddStateChangeDelegate(new StateChangeDelegate(this.GooglePlayStateChangeDelegate));
	}

	// Token: 0x0600667E RID: 26238 RVA: 0x001E0AE4 File Offset: 0x001DECE4
	private void PrepareEnvironments()
	{
		this._environments = new List<string>();
		this._environments.Add("https://dla.socialpointgames.com/AdEb4yQ84J/api/v3/");
		if (PlayerPrefs.HasKey("pref_environment_sps_v2"))
		{
			this.SetupBaseUrl(PlayerPrefs.GetString("pref_environment_sps_v2"));
		}
		else
		{
			this.SetupBaseUrl(this._environments[0]);
		}
	}

	// Token: 0x0600667F RID: 26239 RVA: 0x001E0B44 File Offset: 0x001DED44
	public void RegisterToLoginNewUserEvent(LoginNewUserDelegate eventToRegister)
	{
		this._login.NewUserEvent += eventToRegister;
	}

	// Token: 0x06006680 RID: 26240 RVA: 0x001E0B54 File Offset: 0x001DED54
	public void UnRegisterToLoginNewUserEvent(LoginNewUserDelegate eventToUnRegister)
	{
		this._login.NewUserEvent -= eventToUnRegister;
	}

	// Token: 0x06006681 RID: 26241 RVA: 0x001E0B64 File Offset: 0x001DED64
	private void SetupBaseUrl(string url)
	{
		PlayerPrefs.SetString("pref_environment_sps_v2", url);
		this._baseUrl = url;
	}

	// Token: 0x06006682 RID: 26242 RVA: 0x001E0B78 File Offset: 0x001DED78
	private string GetQueryUrl()
	{
		return this._login.GetUrl("query");
	}

	// Token: 0x06006683 RID: 26243 RVA: 0x001E0B8C File Offset: 0x001DED8C
	private void SetupQueryRequest(HttpRequest req)
	{
		this._login.SetupSessionParameter(req);
	}

	// Token: 0x06006684 RID: 26244 RVA: 0x001E0B9C File Offset: 0x001DED9C
	private void SetupLogin()
	{
		this._login = new SocialPointLogin(this._httpClient, this._userAgreementService, this._baseUrl);
		this._login.Timeout = 120f;
		this._login.DeviceInfo = GlobalAppData.DeviceInfo;
		this._login.Storage = this._storage;
		this._login.ForceLoadUserId();
		this._login.NewUserEvent += this.OnNewUserEvent;
		this._login.UpdateUserEvent += this.OnUpdateUserEvent;
		this._login.NewLinkBeforeFriendsEvent += this.OnNewLinkEvent;
		this._login.NewLinkAfterFriendsEvent += this.OnNewLinkEventAfterFriends;
		this._login.ConfirmLinkEvent += this.OnConfirmLinkEvent;
		this._login.ErrorEvent += this.OnLoginError;
		this._loginProcessing = false;
		this.TroubleLogin = false;
		this._userAgreementService.Init(this._login, this._appEvents, this._httpClient, GlobalAppData.DeviceInfo);
		this._userAgreementService.ShowPopupCallback = new Action<bool>(HttpConnectionManager.UserAgreementShowPopup);
	}

	// Token: 0x06006685 RID: 26245 RVA: 0x001E0CD4 File Offset: 0x001DEED4
	private static void UserAgreementShowPopup(bool isPopupSkippable)
	{
		PopupCoppaController popupCoppaController = (PopupCoppaController)UIController.Instance.Push(POPUP_TYPE.COPPA_POPUP, true);
		popupCoppaController.setSkippable(isPopupSkippable);
	}

	// Token: 0x06006686 RID: 26246 RVA: 0x001E0CFC File Offset: 0x001DEEFC
	public string GetEnvironment()
	{
		return this._baseUrl;
	}

	// Token: 0x06006687 RID: 26247 RVA: 0x001E0D04 File Offset: 0x001DEF04
	public List<string> GetEnvironments()
	{
		return this._environments;
	}

	// Token: 0x06006688 RID: 26248 RVA: 0x001E0D0C File Offset: 0x001DEF0C
	private void OnAppEventsSource(AppSource src)
	{
		if (this.SetAppSource(src))
		{
			ServiceLocator.Instance.RestartApp();
		}
	}

	// Token: 0x06006689 RID: 26249 RVA: 0x001E0D24 File Offset: 0x001DEF24
	private bool SetAppSource(AppSource src)
	{
		return false;
	}

	// Token: 0x0600668A RID: 26250 RVA: 0x001E0D28 File Offset: 0x001DEF28
	public void Login()
	{
		if (!this._loginProcessing && this._loginRequired)
		{
			if (this._appEvents.Source != null)
			{
				this.SetAppSource(this._appEvents.Source);
			}
			this._login.Login(new ErrorDelegate(this.OnLoginResponse), LinkFilter.Auto);
			this._loginProcessing = true;
		}
	}

	// Token: 0x0600668B RID: 26251 RVA: 0x001E0D8C File Offset: 0x001DEF8C
	public void AdminNewUser()
	{
		this._login.ClearUserId();
		this._login.ForceLoadUserId();
		this.ExpireSession();
	}

	// Token: 0x0600668C RID: 26252 RVA: 0x001E0DAC File Offset: 0x001DEFAC
	public void AdminClearUser()
	{
		this._login.ClearUserId();
		this._login.ClearClientToken();
	}

	// Token: 0x0600668D RID: 26253 RVA: 0x001E0DC4 File Offset: 0x001DEFC4
	public void SendInboxMessagesQuery(Action<string> callback)
	{
		this._queryInboxCallback = callback;
		string text = this.GetQueryUrl() + "/get_requests?receiverId={receiverId}";
		text = text.Replace("{receiverId}", this.UserId.ToString("G"));
		text = text.Replace("{sessionId}", this._sessionData.SessionId);
		HttpRequest httpRequest = new HttpRequest(text, HttpRequest.MethodType.GET);
		this.SetupQueryRequest(httpRequest);
		this._httpClient.Send(httpRequest, new HttpResponseDelegate(this.OnInboxMessageResponse));
	}

	// Token: 0x0600668E RID: 26254 RVA: 0x001E0E48 File Offset: 0x001DF048
	private void OnInboxMessageResponse(HttpResponse response)
	{
		this.ValidateResponse(response);
		if (!response.HasError)
		{
			try
			{
				if (this._queryInboxCallback != null)
				{
					this._queryInboxCallback(Encoding.UTF8.GetString(response.Body));
				}
			}
			catch (Exception e)
			{
				HttpConnectionManager.CatchException(e);
			}
		}
	}

	// Token: 0x0600668F RID: 26255 RVA: 0x001E0EBC File Offset: 0x001DF0BC
	public int GetServerDeltaTimestamp()
	{
		return this._sessionData.DeltaServerTimestamp;
	}

	// Token: 0x17000B8B RID: 2955
	// (get) Token: 0x06006690 RID: 26256 RVA: 0x001E0ECC File Offset: 0x001DF0CC
	public bool IsLoggedIn
	{
		get
		{
			return this._sessionData.IsValidSession;
		}
	}

	// Token: 0x17000B8C RID: 2956
	// (get) Token: 0x06006691 RID: 26257 RVA: 0x001E0EDC File Offset: 0x001DF0DC
	public ulong UserId
	{
		get
		{
			return this._login.UserId;
		}
	}

	// Token: 0x06006692 RID: 26258 RVA: 0x001E0EEC File Offset: 0x001DF0EC
	public ulong GetUserId()
	{
		return this.UserId;
	}

	// Token: 0x17000B8D RID: 2957
	// (get) Token: 0x06006693 RID: 26259 RVA: 0x001E0EF4 File Offset: 0x001DF0F4
	public string SessionID
	{
		get
		{
			return this._sessionData.SessionId;
		}
	}

	// Token: 0x06006694 RID: 26260 RVA: 0x001E0F04 File Offset: 0x001DF104
	private void OnLinkSocials()
	{
		this.OnLinkAndroid();
	}

	// Token: 0x06006695 RID: 26261 RVA: 0x001E0F0C File Offset: 0x001DF10C
	private void OnLinkIOS()
	{
		if (this._linkGameCenter != null)
		{
			this._login.AddLink(this._linkGameCenter, LinkMode.Auto);
		}
		if (this._linkFacebook != null)
		{
			string externalId = null;
			if (PlayerPrefs.HasKey(HttpConnectionManager.CreateLinkIDKey(FacebookLink.LinkName)))
			{
				externalId = PlayerPrefs.GetString(HttpConnectionManager.CreateLinkIDKey(FacebookLink.LinkName));
			}
			bool flag = this._login.User.HasExactLink(FacebookLink.LinkName, externalId);
			this._linkFacebook.SetSilent(flag);
			this._login.AddLink(this._linkFacebook, (!flag) ? LinkMode.Manual : LinkMode.Auto);
		}
		if (this._linkGameCenter != null)
		{
			this._login.LoginLink(this._linkGameCenter, null, LinkFilter.Auto);
		}
	}

	// Token: 0x06006696 RID: 26262 RVA: 0x001E0FC8 File Offset: 0x001DF1C8
	private void OnLinkAndroid()
	{
		bool flag = false;
		if (this._linkGooglePlay != null)
		{
			string externalId = null;
			if (PlayerPrefs.HasKey(HttpConnectionManager.CreateLinkIDKey(GooglePlayLink.LinkName)))
			{
				externalId = PlayerPrefs.GetString(HttpConnectionManager.CreateLinkIDKey(GooglePlayLink.LinkName));
			}
			flag = this._login.User.HasExactLink(GooglePlayLink.LinkName, externalId);
			this._linkGooglePlay.SetSilent(flag);
			this._login.AddLink(this._linkGooglePlay, LinkMode.Auto);
		}
		bool flag2 = false;
		if (this._linkFacebook != null)
		{
			string externalId2 = null;
			if (PlayerPrefs.HasKey(HttpConnectionManager.CreateLinkIDKey(FacebookLink.LinkName)))
			{
				externalId2 = PlayerPrefs.GetString(HttpConnectionManager.CreateLinkIDKey(FacebookLink.LinkName));
			}
			flag2 = this._login.User.HasExactLink(FacebookLink.LinkName, externalId2);
			this._linkFacebook.SetSilent(flag2);
			this._login.AddLink(this._linkFacebook, (!flag2) ? LinkMode.Manual : LinkMode.Auto);
		}
		if (this._linkGooglePlay != null && flag)
		{
			this._login.LoginLink(this._linkGooglePlay, null, LinkFilter.Auto);
		}
		else if (flag2)
		{
			this._login.LoginLink(this._linkFacebook, null, LinkFilter.Auto);
		}
	}

	// Token: 0x06006697 RID: 26263 RVA: 0x001E10F4 File Offset: 0x001DF2F4
	private void OnLoginResponse(Error err)
	{
		if (!Error.IsNullOrEmpty(err) || this.ForceUpgradeNeeded)
		{
			return;
		}
		this._loginProcessing = false;
		this._loginRetries = 0;
		if (this.LoginResponseEvent != null)
		{
			this.LoginResponseEvent();
		}
		this.TroubleLogin = false;
		this.RecommendUpgradeNeeded = (this._login.GenericData.Upgrade.Type == UpgradeType.Suggested);
		this.MaintenanceNeeded = (this._login.GenericData.Maintenance != null);
		this.WelcomeBackPackNeeded = !string.IsNullOrEmpty(this._login.GenericData.LastConnection);
		if (this.MaintenanceNeeded)
		{
			SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.ServerMaitenance);
		}
		else if (this.RecommendUpgradeNeeded)
		{
			PopupForceUpgrade popupForceUpgrade = (PopupForceUpgrade)UIController.Instance.Push(POPUP_TYPE.FORCE_UPGRADE, true);
			if (popupForceUpgrade != null)
			{
				popupForceUpgrade.SetUpgrade(false, this.UserId.ToString(), null);
			}
		}
		else if (this.WelcomeBackPackNeeded)
		{
			UIController.Instance.Push(POPUP_TYPE.WELCOME_BACK_PACK, true);
		}
	}

	// Token: 0x06006698 RID: 26264 RVA: 0x001E121C File Offset: 0x001DF41C
	public bool ShouldNotShowPopup()
	{
		return !this.MaintenanceNeeded && !this.RecommendUpgradeNeeded && !this.WelcomeBackPackNeeded;
	}

	// Token: 0x06006699 RID: 26265 RVA: 0x001E124C File Offset: 0x001DF44C
	public void RefreshFriends()
	{
		if (this._facebook.IsConnected)
		{
			this._facebook.GetLoginFriendsInfo("/me/friends", null);
			CommandHelper.RefreshMultiplayerFriends(this.UserId, this._facebook.User.AccessToken);
		}
	}

	// Token: 0x0600669A RID: 26266 RVA: 0x001E1298 File Offset: 0x001DF498
	private void FacebookStateChangeDelegate(LinkState state)
	{
		if (state == LinkState.Connected)
		{
			PlayerPrefs.SetString(HttpConnectionManager.CreateLinkIDKey(FacebookLink.LinkName), this._facebook.User.UserId);
		}
		else
		{
			PlayerPrefs.DeleteKey(HttpConnectionManager.CreateLinkIDKey(FacebookLink.LinkName));
		}
		PlayerPrefs.Save();
	}

	// Token: 0x0600669B RID: 26267 RVA: 0x001E12E4 File Offset: 0x001DF4E4
	private void OnLoginError(ErrorType error, string msg, Attr data)
	{
		switch (error)
		{
		case ErrorType.LoginMaxRetries:
		case ErrorType.Login:
		case ErrorType.UserParse:
		case ErrorType.Connection:
		case ErrorType.UsersParse:
		case ErrorType.Users:
			this.RetryLogin();
			break;
		case ErrorType.ForceUpgrade:
			this.ForceUpgrade(data);
			break;
		case ErrorType.InvalidPrivilegeToken:
			this._login.PrivilegeToken = null;
			this._login.ImpersonatedUserId = 0UL;
			this.RetryLogin();
			break;
		case ErrorType.AlreadyLinked:
			ExternalPlatformPopupManager.Instance.ShowPopupExternalPlatformAlreadyLinkedAccount();
			break;
		case ErrorType.MaintenanceMode:
			SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.ServerMaitenance);
			break;
		case ErrorType.InvalidSecurityToken:
			if (this._login.ImpersonatedUserId != 0UL)
			{
				this._login.ImpersonatedUserId = 0UL;
				this.RetryLogin();
			}
			else
			{
				this.ForceOpenCustomerSupport(data);
			}
			break;
		}
	}

	// Token: 0x0600669C RID: 26268 RVA: 0x001E13F0 File Offset: 0x001DF5F0
	private void RetryLogin()
	{
		if (this._loginRetries < 5)
		{
			this._monoBehaviour.StartCoroutine(this.WaitAndLogin(30f));
		}
		this.LoginFailed();
	}

	// Token: 0x0600669D RID: 26269 RVA: 0x001E141C File Offset: 0x001DF61C
	private void ForceUpgrade(Attr data)
	{
		this.ForceUpgradeNeeded = true;
		this.TroubleLogin = false;
		this._loginRequired = false;
		GlobalAppData.LoadStoreURL(this._login.GenericData.StoreUrl);
		if (this.LoginErrorResponseEvent != null)
		{
			this.LoginErrorResponseEvent(data);
		}
	}

	// Token: 0x0600669E RID: 26270 RVA: 0x001E146C File Offset: 0x001DF66C
	private void ForceOpenCustomerSupport(Attr data)
	{
		this.CustomerSupportNeeded = true;
		this.TroubleLogin = false;
		this._loginRequired = false;
		if (this.LoginErrorResponseEvent != null)
		{
			this.LoginErrorResponseEvent(data);
		}
	}

	// Token: 0x0600669F RID: 26271 RVA: 0x001E14A8 File Offset: 0x001DF6A8
	private void OnNewUserEvent(Attr attr)
	{
		this.ProcessUserEvent(attr.AsDic);
	}

	// Token: 0x060066A0 RID: 26272 RVA: 0x001E14B8 File Offset: 0x001DF6B8
	private void OnUpdateUserEvent(Attr attr)
	{
		this.ProcessUserEvent(attr.AsDic);
	}

	// Token: 0x060066A1 RID: 26273 RVA: 0x001E14C8 File Offset: 0x001DF6C8
	public static string CreateLinkNameKey(string linkName)
	{
		return linkName + "_name";
	}

	// Token: 0x060066A2 RID: 26274 RVA: 0x001E14D8 File Offset: 0x001DF6D8
	public static string CreateLinkIDKey(string linkName)
	{
		return linkName + "_id";
	}

	// Token: 0x060066A3 RID: 26275 RVA: 0x001E14E8 File Offset: 0x001DF6E8
	private void OnNewLinkEvent(ILink link)
	{
		if (link != null && link.Equals(this._linkGameCenter) && this._gameCenter != null)
		{
			PlayerPrefs.SetString(HttpConnectionManager.CreateLinkNameKey(link.Name), this._gameCenter.User.Alias);
			PlayerPrefs.SetString(HttpConnectionManager.CreateLinkIDKey(link.Name), this._gameCenter.User.UserId);
			if (!this._isLinkLogin)
			{
				HttpConnectionManager.UpdateNameIfRequired(this._gameCenter.User.Alias);
			}
			if (this.GameCenterLinkAcceptedEvent != null)
			{
				this.GameCenterLinkAcceptedEvent();
			}
		}
		if (link != null && link.Equals(this._linkGooglePlay) && this._googlePlay != null)
		{
			PlayerPrefs.SetString(HttpConnectionManager.CreateLinkNameKey(GooglePlayLink.LinkName), this._googlePlay.User.Name);
			PlayerPrefs.SetString(HttpConnectionManager.CreateLinkIDKey(GooglePlayLink.LinkName), this._googlePlay.User.UserId);
			PlayerPrefs.Save();
			if (!this._isLinkLogin)
			{
				HttpConnectionManager.UpdateNameIfRequired(this._googlePlay.User.Name);
			}
			if (this.GooglePlayLinkAcceptedEvent != null)
			{
				this.GooglePlayLinkAcceptedEvent();
			}
		}
		if (link != null && link.Equals(this._linkFacebook) && this._facebook != null && this.FacebookLinkAcceptedEvent != null)
		{
			this.FacebookLinkAcceptedEvent();
		}
	}

	// Token: 0x060066A4 RID: 26276 RVA: 0x001E1660 File Offset: 0x001DF860
	private static void UpdateNameIfRequired(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return;
		}
		if (string.IsNullOrEmpty(UserState.Instance.UserName))
		{
			CommandHelper.SendSetUserNameCommand(name, null, true);
			UserState.Instance.UserName = name;
		}
	}

	// Token: 0x060066A5 RID: 26277 RVA: 0x001E16A0 File Offset: 0x001DF8A0
	private void OnNewLinkEventAfterFriends(ILink link)
	{
		if (link != null && link.Equals(this._linkGameCenter) && this._gameCenter != null)
		{
			this.SendSocialFriendsQueryGameCenter();
		}
		if (link != null && link.Equals(this._linkGooglePlay) && this._googlePlay != null)
		{
			this.SendSocialFriendsQueryGooglePlay();
		}
		if (link != null && link.Equals(this._linkFacebook) && this._facebook != null && this._facebook.IsConnected)
		{
			this.SendSocialFriendsQueryFacebook();
		}
	}

	// Token: 0x060066A6 RID: 26278 RVA: 0x001E1738 File Offset: 0x001DF938
	private void OnConfirmLinkEvent(ILink link, LinkConfirmType type, Attr data, LoginConfirmBackLinkDelegate cbk)
	{
		if (this._linkGameCenter != null && this._linkGameCenter.Equals(link))
		{
			ExternalPlatformPopupManager.Instance.ExternalPlarformLinkResult += this.OnUserExternalPlatformResponse;
			ExternalPlatformPopupManager.Instance.ShowPopupExternalPlatform(type);
			this.confirmLinkDelegate = cbk;
		}
		else if (this._linkGooglePlay != null && this._linkGooglePlay.Equals(link))
		{
			ExternalPlatformPopupManager.Instance.ExternalPlarformLinkResult += this.OnUserExternalPlatformResponse;
			ExternalPlatformPopupManager.Instance.ShowPopupExternalPlatform(type);
			this.confirmLinkDelegate = cbk;
		}
		else if (cbk != null)
		{
			cbk(LinkConfirmDecision.Cancel);
		}
	}

	// Token: 0x060066A7 RID: 26279 RVA: 0x001E17E8 File Offset: 0x001DF9E8
	private void OnUserExternalPlatformResponse(object sender, ExternalPlatromConfirmLinkResult externalPlatformResult)
	{
		ExternalPlatformPopupManager.Instance.ExternalPlarformLinkResult -= this.OnUserExternalPlatformResponse;
		if (this.confirmLinkDelegate != null)
		{
			this.SetLinkLogin(externalPlatformResult.LinkExternalAccount);
			if (externalPlatformResult.LinkExternalAccount && this.NewLinkAcceptedEvent != null)
			{
				this.NewLinkAcceptedEvent();
			}
			this.confirmLinkDelegate((!externalPlatformResult.LinkExternalAccount) ? LinkConfirmDecision.Cancel : LinkConfirmDecision.Change);
		}
	}

	// Token: 0x060066A8 RID: 26280 RVA: 0x001E1860 File Offset: 0x001DFA60
	private void ValidateResponse(HttpResponse response)
	{
		this.LastResponseIsConnectionError = response.HasConnectionError;
	}

	// Token: 0x060066A9 RID: 26281 RVA: 0x001E1870 File Offset: 0x001DFA70
	public void ResetUrl(string url)
	{
	}

	// Token: 0x060066AA RID: 26282 RVA: 0x001E1874 File Offset: 0x001DFA74
	public void Reset()
	{
		this.SetLinkLogin(false);
		this._sessionData.Expire();
		if (this._linkFacebook != null)
		{
			this._login.RemoveLink(this._linkFacebook);
		}
		if (this._linkGameCenter != null)
		{
			this._login.RemoveLink(this._linkGameCenter);
		}
		if (this._linkGooglePlay != null)
		{
			this._login.RemoveLink(this._linkGooglePlay);
		}
	}

	// Token: 0x060066AB RID: 26283 RVA: 0x001E18EC File Offset: 0x001DFAEC
	public int GetTimeStamp()
	{
		return TimeEx.GetTimeStamp() + this._sessionData.DeltaServerTimestamp;
	}

	// Token: 0x060066AC RID: 26284 RVA: 0x001E1900 File Offset: 0x001DFB00
	private static void NotifyUserLoginFailed()
	{
		GUIStart guistart = UnityEngine.Object.FindObjectOfType<GUIStart>();
		if (guistart != null)
		{
			guistart.ShowUnableToStartPopup();
		}
	}

	// Token: 0x060066AD RID: 26285 RVA: 0x001E1928 File Offset: 0x001DFB28
	private void LoginFailed()
	{
		this._loginProcessing = false;
		this.TroubleLogin = true;
		HttpConnectionManager.NotifyUserLoginFailed();
	}

	// Token: 0x060066AE RID: 26286 RVA: 0x001E1940 File Offset: 0x001DFB40
	private void ProcessUserEvent(AttrDic attrDic)
	{
		try
		{
			GlobalAppData.LoadStoreURL(this._login.GenericData.StoreUrl);
			this.ProcessSessionJson(attrDic["login_data"].AsDic);
			this.ProcessGameDataJson(attrDic["game_data"].AsDic["config"], this._login.GenericData);
			HttpConnectionManager.ProcessUserJson(attrDic["game_data"].AsDic["user"].AsDic);
			HttpConnectionManager.ProcessUserInbox(attrDic["inbox"]);
			this.ProcessUserDataJson(attrDic["user_data"].AsDic);
			if (this._isLinkLogin)
			{
				ServiceLocator.Instance.LoadInitScreen(true);
			}
		}
		catch (Exception ex)
		{
			this._login.NotifyError(ErrorType.UserParse, new Error(ex.ToString()), new AttrDic(null));
			Debug.LogException(ex);
			this._sessionData.Expire();
		}
		ServiceLocator.Instance.OnDispatchGameWasLoaded(delegate
		{
			this.OnLinkSocials();
			this._appEvents.TriggerGameWasLoaded();
		});
		this.SetLinkLogin(false);
	}

	// Token: 0x060066AF RID: 26287 RVA: 0x001E1A78 File Offset: 0x001DFC78
	private void ProcessUserDataJson(AttrDic node)
	{
		this._login.SetSession(node["session_count"].AsValue.ToInt());
		this.ParseDailyBonus(node["daily_bonus"].AsList);
		this.ParseShopOffer(node);
	}

	// Token: 0x060066B0 RID: 26288 RVA: 0x001E1AC4 File Offset: 0x001DFCC4
	private void ParseDailyBonus(AttrList nodeList)
	{
		this.DailyRewards = new List<DailybonusData>();
		for (int i = 0; i < nodeList.Count; i++)
		{
			string uuid = string.Empty;
			bool processed = false;
			ResourceData reward = null;
			AttrDic asDic = nodeList[i].AsDic;
			if (asDic.ContainsKey("uuid"))
			{
				uuid = asDic.GetValue("uuid").ToString();
			}
			if (asDic.ContainsKey("processed"))
			{
				processed = asDic.GetValue("processed").ToBool();
			}
			if (asDic.ContainsKey("reward"))
			{
				reward = new ResourceData(asDic.Get("reward").AsDic);
			}
			this.DailyRewards.Add(new DailybonusData(uuid, processed, reward, i + 1));
		}
		if (this.DailyRewards.Count > 0)
		{
			int num = 0;
			DailybonusData dailybonusData = this.DailyRewards.Find((DailybonusData x) => !x.Processed);
			if (dailybonusData != null)
			{
				num = this.DailyRewards.IndexOf(dailybonusData);
			}
			this.DailyRewards[num].IsCurrent = true;
			if (num < this.DailyRewards.Count - 1)
			{
				this.DailyRewards[num + 1].IsNext = true;
			}
		}
	}

	// Token: 0x060066B1 RID: 26289 RVA: 0x001E1C20 File Offset: 0x001DFE20
	private void ParseShopOffer(AttrDic node)
	{
		GameData.Instance.ShopIAPManager.Init(node);
	}

	// Token: 0x060066B2 RID: 26290 RVA: 0x001E1C34 File Offset: 0x001DFE34
	private void ProcessSessionJson(AttrDic node)
	{
		this._sessionData.StartSession(node["session_id"].AsValue.ToString(), node["ts"].AsValue.ToInt(), node["expire"].AsValue.ToInt());
	}

	// Token: 0x060066B3 RID: 26291 RVA: 0x001E1C8C File Offset: 0x001DFE8C
	private static void ProcessUserJson(AttrDic node)
	{
		UserState.Load(node);
	}

	// Token: 0x060066B4 RID: 26292 RVA: 0x001E1C94 File Offset: 0x001DFE94
	private static void ProcessUserInbox(Attr node)
	{
		if (GameData.IsValid)
		{
			GameData.Instance.GetMessageData().LoadInboxMessageData(node.AsList);
		}
	}

	// Token: 0x060066B5 RID: 26293 RVA: 0x001E1CC0 File Offset: 0x001DFEC0
	private static void ProcessTournamentJson(string nodeInfo)
	{
		UserState.LoadTournamentInfo(nodeInfo);
	}

	// Token: 0x060066B6 RID: 26294 RVA: 0x001E1CC8 File Offset: 0x001DFEC8
	private void ProcessGameDataJson(Attr node, LoginGenericData loginData)
	{
		GameData.Load(node, false, loginData);
	}

	// Token: 0x060066B7 RID: 26295 RVA: 0x001E1CD4 File Offset: 0x001DFED4
	public bool GameCenterIsConnected()
	{
		return this._gameCenter != null && this._gameCenter.IsConnected;
	}

	// Token: 0x060066B8 RID: 26296 RVA: 0x001E1CF0 File Offset: 0x001DFEF0
	public string GameCenterUser()
	{
		return (!this.GameCenterIsConnected()) ? string.Empty : this._gameCenter.User.UserId;
	}

	// Token: 0x060066B9 RID: 26297 RVA: 0x001E1D18 File Offset: 0x001DFF18
	public string GameCenterLinkUser()
	{
		if (this._login != null && this._login.User != null)
		{
			return this._login.User.GetExternalId(GameCenterLink.LinkName);
		}
		return "NULL";
	}

	// Token: 0x060066BA RID: 26298 RVA: 0x001E1D64 File Offset: 0x001DFF64
	public List<GameCenterUser> GetGameCenterFriends()
	{
		return this._gameCenter.Friends;
	}

	// Token: 0x060066BB RID: 26299 RVA: 0x001E1D74 File Offset: 0x001DFF74
	public GoogleUser GetGoogleFriendById(string socialId)
	{
		foreach (GoogleUser googleUser in this._googlePlay.Friends)
		{
			if (googleUser.UserId == socialId)
			{
				return googleUser;
			}
		}
		return null;
	}

	// Token: 0x060066BC RID: 26300 RVA: 0x001E1DF4 File Offset: 0x001DFFF4
	public Texture2D GetGoogleFriendPhoto(string socialId)
	{
		return (!this.GooglePlayIsConnected()) ? null : this._googlePlay.GetUserPhoto(socialId);
	}

	// Token: 0x060066BD RID: 26301 RVA: 0x001E1E14 File Offset: 0x001E0014
	public void DoAchievement(string id, double percent, GameCenterAchievementDelegate callback = null)
	{
		if (this.GameCenterIsConnected())
		{
			GameCenterAchievement achievement = new GameCenterAchievement(id, percent);
			this._gameCenter.UpdateAchievement(achievement, callback);
		}
	}

	// Token: 0x060066BE RID: 26302 RVA: 0x001E1E44 File Offset: 0x001E0044
	public void ResetAchievement()
	{
		if (this.GameCenterIsConnected())
		{
			this._gameCenter.ResetAchievements(null);
		}
	}

	// Token: 0x060066BF RID: 26303 RVA: 0x001E1E60 File Offset: 0x001E0060
	public bool GooglePlayIsConnected()
	{
		return this._googlePlay != null && this._googlePlay.IsConnected;
	}

	// Token: 0x060066C0 RID: 26304 RVA: 0x001E1E7C File Offset: 0x001E007C
	public string GooglePlayUser()
	{
		return (!this.GooglePlayIsConnected()) ? string.Empty : this._googlePlay.User.UserId;
	}

	// Token: 0x060066C1 RID: 26305 RVA: 0x001E1EA4 File Offset: 0x001E00A4
	public string GooglePlayLinkUser()
	{
		if (this._login != null && this._login.User != null)
		{
			return this._login.User.GetExternalId(GooglePlayLink.LinkName);
		}
		return "NULL";
	}

	// Token: 0x060066C2 RID: 26306 RVA: 0x001E1EF0 File Offset: 0x001E00F0
	public void DoAchievementGooglePlay(string id, double percent, GoogleAchievementDelegate callback = null)
	{
		if (this.GooglePlayIsConnected())
		{
			GoogleAchievement achievement = new GoogleAchievement(id, 1);
			this._googlePlay.UpdateAchievement(achievement, callback);
		}
	}

	// Token: 0x060066C3 RID: 26307 RVA: 0x001E1F20 File Offset: 0x001E0120
	public void ShowAchievements()
	{
		if (this.GooglePlayIsConnected())
		{
			this._googlePlay.ShowAchievementsUI();
		}
	}

	// Token: 0x060066C4 RID: 26308 RVA: 0x001E1F38 File Offset: 0x001E0138
	public bool LoginGooglePlay()
	{
		if (this.GooglePlayIsConnected())
		{
			this._googlePlay.Logout(null);
		}
		else if (this._googlePlay != null && this._linkGooglePlay != null)
		{
			this._linkGooglePlay.SetSilent(false);
			this._linkGooglePlay.Login(null);
		}
		return this.GooglePlayIsConnected();
	}

	// Token: 0x060066C5 RID: 26309 RVA: 0x001E1F98 File Offset: 0x001E0198
	private void GooglePlayStateChangeDelegate(LinkState state)
	{
		if (state == LinkState.Connected)
		{
			PlayerPrefs.SetString(HttpConnectionManager.CreateLinkIDKey(GooglePlayLink.LinkName), this._googlePlay.User.UserId);
		}
		else
		{
			PlayerPrefs.DeleteKey(HttpConnectionManager.CreateLinkIDKey(GooglePlayLink.LinkName));
		}
	}

	// Token: 0x060066C6 RID: 26310 RVA: 0x001E1FE0 File Offset: 0x001E01E0
	public void FacebookLogin(Action callback, bool withUI = true, Action callbackBeforeGiveReward = null, Action callbackFail = null)
	{
		if (!this._login.User.IsFacebookEnabled)
		{
			if (callback != null)
			{
				callback();
			}
			return;
		}
		this._facebook.Login(delegate(Error err)
		{
			if (!Error.IsNullOrEmpty(err))
			{
				if (callbackFail != null)
				{
					callbackFail();
				}
			}
			else
			{
				if (callbackBeforeGiveReward != null)
				{
					callbackBeforeGiveReward();
				}
				UserState.Instance.GiveFacebookGift();
			}
			if (callback != null)
			{
				callback();
			}
		}, withUI);
	}

	// Token: 0x060066C7 RID: 26311 RVA: 0x001E2050 File Offset: 0x001E0250
	public void FacebookLogout()
	{
		if (this._facebook.IsConnected)
		{
			this._facebook.Logout(new ErrorDelegate(this.FacebookLogoutResponse));
		}
	}

	// Token: 0x060066C8 RID: 26312 RVA: 0x001E207C File Offset: 0x001E027C
	public bool FacebookIsConnected()
	{
		return this._facebook != null && this._facebook.IsConnected;
	}

	// Token: 0x060066C9 RID: 26313 RVA: 0x001E2098 File Offset: 0x001E0298
	public string FacebookUser()
	{
		return (!this.FacebookIsConnected()) ? string.Empty : this._facebook.User.UserId;
	}

	// Token: 0x060066CA RID: 26314 RVA: 0x001E20C0 File Offset: 0x001E02C0
	public string FacebookLinkUser()
	{
		if (this._login != null && this._login.User != null)
		{
			return this._login.User.GetExternalId(FacebookLink.LinkName);
		}
		return "NULL";
	}

	// Token: 0x060066CB RID: 26315 RVA: 0x001E210C File Offset: 0x001E030C
	public string GetExternalIDGivenProvider(string provider)
	{
		string result = string.Empty;
		switch (provider)
		{
		case "fb":
			if (this.FacebookIsConnected())
			{
				result = this._facebook.User.UserId;
			}
			break;
		case "gp":
			if (this.GooglePlayIsConnected())
			{
				result = this._googlePlay.User.UserId;
			}
			break;
		case "gc":
			if (this.GameCenterIsConnected())
			{
				result = this._gameCenter.User.UserId;
			}
			break;
		}
		return result;
	}

	// Token: 0x060066CC RID: 26316 RVA: 0x001E21F0 File Offset: 0x001E03F0
	public void FacebookLogoutResponse(Error err)
	{
		if (!Error.IsNullOrEmpty(err))
		{
			return;
		}
		PlayerPrefs.DeleteKey(HttpConnectionManager.CreateLinkIDKey(FacebookLink.LinkName));
	}

	// Token: 0x060066CD RID: 26317 RVA: 0x001E2210 File Offset: 0x001E0410
	public void UnregisterSocialEvent(Action callback, Action callbackError)
	{
		if (this._callbackSocialEvent != null)
		{
			this._callbackSocialEvent = (Action)Delegate.Remove(this._callbackSocialEvent, callback);
		}
		if (this._callbackSocialEventError != null)
		{
			this._callbackSocialEventError = (Action)Delegate.Remove(this._callbackSocialEventError, callbackError);
		}
	}

	// Token: 0x060066CE RID: 26318 RVA: 0x001E2264 File Offset: 0x001E0464
	private bool ProcessDataFacebook(string title, string message, Action callback, Action callbackError, FacebookAppRequestDelegate callbackResponseFacebook, List<string> to, List<object> filters)
	{
		if (!this._facebook.IsConnected)
		{
			return false;
		}
		FacebookAppRequest facebookAppRequest = new FacebookAppRequest();
		if (callback != null)
		{
			this._callbackSocialEvent = (Action)Delegate.Combine(this._callbackSocialEvent, callback);
		}
		if (callbackError != null)
		{
			this._callbackSocialEventError = (Action)Delegate.Combine(this._callbackSocialEventError, callbackError);
		}
		facebookAppRequest.Message = message;
		facebookAppRequest.Title = title;
		if (filters != null && filters.Count > 0)
		{
			facebookAppRequest.Filters = filters;
		}
		if (to != null && to.Count > 0)
		{
			facebookAppRequest.To = to;
		}
		this._facebook.SendAppRequest(facebookAppRequest, callbackResponseFacebook);
		return true;
	}

	// Token: 0x060066CF RID: 26319 RVA: 0x001E231C File Offset: 0x001E051C
	private bool ProcessResponse(FacebookAppRequest appReq, Error err, AttrList friendsSelectedBackend, bool skipIfExistBackendIds = false)
	{
		List<string> processed = appReq.Processed;
		int num = 0;
		while (friendsSelectedBackend != null && num < processed.Count)
		{
			string friendBackendID = UserState.Instance.getFriendBackendID(processed[num]);
			if (!string.IsNullOrEmpty(friendBackendID))
			{
				friendsSelectedBackend.Add(new AttrString(friendBackendID));
			}
			num++;
		}
		if (!Error.IsNullOrEmpty(err))
		{
			if (this._callbackSocialEventError != null)
			{
				this._callbackSocialEventError();
				this._callbackSocialEvent = null;
				this._callbackSocialEventError = null;
			}
			return false;
		}
		return (friendsSelectedBackend != null && friendsSelectedBackend.Count > 0) || skipIfExistBackendIds;
	}

	// Token: 0x060066D0 RID: 26320 RVA: 0x001E23CC File Offset: 0x001E05CC
	private void ProcessSuccessPetition()
	{
		if (this._callbackSocialEvent != null)
		{
			this._callbackSocialEvent();
			this._callbackSocialEvent = null;
		}
		this._callbackSocialEventError = null;
	}

	// Token: 0x060066D1 RID: 26321 RVA: 0x001E2400 File Offset: 0x001E0600
	public bool OpenPopUpFacebookAskLives(Action callback, Action callbackError)
	{
		List<object> list = new List<object>();
		if (UserState.Instance.getFriends(true) != null)
		{
			list.Add("app_users");
		}
		string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_social_layer_fb_request_ask_lives_title", null);
		string word2 = ServiceLocator.Instance.LocalizationManager.GetWord("tid_social_layer_fb_request_ask_lives_message", null);
		return this.ProcessDataFacebook(word, word2, callback, callbackError, new FacebookAppRequestDelegate(this.FacebookAskLiveDirectResponse), null, list);
	}

	// Token: 0x060066D2 RID: 26322 RVA: 0x001E2474 File Offset: 0x001E0674
	public void FacebookAskLiveDirectResponse(FacebookAppRequest appReq, Error err)
	{
		AttrList attrList = new AttrList(null);
		if (this.ProcessResponse(appReq, err, attrList, true) || attrList.Count > 0)
		{
			List<long> list = new List<long>();
			for (int i = 0; i < attrList.Count; i++)
			{
				list.Add(long.Parse(attrList[i].AsValue.ToString()));
			}
			CommandHelper.AskForLifeCommand(list, this.UserId);
		}
		this.ProcessSuccessPetition();
	}

	// Token: 0x060066D3 RID: 26323 RVA: 0x001E24F0 File Offset: 0x001E06F0
	public bool FacebookSendLives(List<string> usersId, Action callback, Action callbackError)
	{
		string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_social_layer_fb_request_send_lives_title", null);
		string word2 = ServiceLocator.Instance.LocalizationManager.GetWord("tid_social_layer_fb_request_send_lives_message", null);
		return this.ProcessDataFacebook(word, word2, callback, callbackError, new FacebookAppRequestDelegate(this.FacebookSendLiveResponse), usersId, null);
	}

	// Token: 0x060066D4 RID: 26324 RVA: 0x001E2544 File Offset: 0x001E0744
	public void FacebookSendLiveResponse(FacebookAppRequest appReq, Error err)
	{
		AttrList friendsSelectedBackend = new AttrList(null);
		this.ProcessResponse(appReq, err, friendsSelectedBackend, false);
		this.ProcessSuccessPetition();
	}

	// Token: 0x060066D5 RID: 26325 RVA: 0x001E256C File Offset: 0x001E076C
	public bool FacebookInvite(Action callback, Action callbackError)
	{
		List<object> list = new List<object>();
		if (UserState.Instance.getFriends(true) != null)
		{
			list.Add("app_non_users");
		}
		string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_social_layer_fb_request_send_invite_title", null);
		string word2 = ServiceLocator.Instance.LocalizationManager.GetWord("tid_social_layer_fb_request_send_invite_message", null);
		return this.ProcessDataFacebook(word, word2, callback, callbackError, new FacebookAppRequestDelegate(this.FacebookInviteFriendsResponse), null, list);
	}

	// Token: 0x060066D6 RID: 26326 RVA: 0x001E25E0 File Offset: 0x001E07E0
	public void FacebookInviteFriendsResponse(FacebookAppRequest appReq, Error err)
	{
		AttrList friendsSelectedBackend = null;
		GameData.Instance.AmountInvitesDone = appReq.Processed.Count;
		if (appReq.Processed.Count > 0)
		{
			CommandHelper.SendProgressiveInviteCommand(appReq.Processed);
		}
		this.ProcessResponse(appReq, err, friendsSelectedBackend, false);
		this.ProcessSuccessPetition();
	}

	// Token: 0x060066D7 RID: 26327 RVA: 0x001E2634 File Offset: 0x001E0834
	public void FacebookAskEnergyResponse(FacebookAppRequest appReq, Error err)
	{
		AttrList friendsSelectedBackend = null;
		this.ProcessResponse(appReq, err, friendsSelectedBackend, false);
		this.ProcessSuccessPetition();
	}

	// Token: 0x060066D8 RID: 26328 RVA: 0x001E2654 File Offset: 0x001E0854
	public void UpdateCoinsScore(long score)
	{
		this.UpdateScore("dragon_land_leaderboard", score);
	}

	// Token: 0x060066D9 RID: 26329 RVA: 0x001E2664 File Offset: 0x001E0864
	public void UpdateScore(string leaderboard, long score)
	{
		if (this._gameCenter != null)
		{
			GameCenterScore score2 = new GameCenterScore(leaderboard, score);
			this._gameCenter.UpdateScore(score2, null);
		}
	}

	// Token: 0x060066DA RID: 26330 RVA: 0x001E2694 File Offset: 0x001E0894
	public string GetGameCenterName()
	{
		return (this._gameCenter == null) ? null : this._gameCenter.User.DisplayName;
	}

	// Token: 0x060066DB RID: 26331 RVA: 0x001E26B8 File Offset: 0x001E08B8
	public void GetGameCenterPhoto(string userId, uint photoSize, GameCenterPhotoDelegate cbk)
	{
		if (this._gameCenter != null)
		{
			this._gameCenter.LoadPhoto(userId, photoSize, cbk);
		}
	}

	// Token: 0x060066DC RID: 26332 RVA: 0x001E26D4 File Offset: 0x001E08D4
	public void EnableProxy(string proxyAddress)
	{
		PlayerPrefs.SetString("pref_proxy", proxyAddress);
		this.SetProxy(proxyAddress);
	}

	// Token: 0x060066DD RID: 26333 RVA: 0x001E26E8 File Offset: 0x001E08E8
	public void ClearProxy()
	{
		PlayerPrefs.DeleteKey("pref_proxy");
		this.SetProxy(null);
	}

	// Token: 0x060066DE RID: 26334 RVA: 0x001E26FC File Offset: 0x001E08FC
	public string GetCurrentProxy()
	{
		return PlayerPrefs.GetString("pref_proxy");
	}

	// Token: 0x060066DF RID: 26335 RVA: 0x001E2708 File Offset: 0x001E0908
	private void SetProxy(string proxyAddress)
	{
		this._proxy = proxyAddress;
	}

	// Token: 0x060066E0 RID: 26336 RVA: 0x001E2714 File Offset: 0x001E0914
	public string GetUserName()
	{
		if (!string.IsNullOrEmpty(UserState.Instance.UserName))
		{
			return UserState.Instance.UserName;
		}
		if (this._gameCenter != null && this._gameCenter.IsConnected && !string.IsNullOrEmpty(this._gameCenter.User.Alias))
		{
			HttpConnectionManager.UpdateNameIfRequired(this._gameCenter.User.Alias);
		}
		if (this._googlePlay != null && this._googlePlay.IsConnected && !string.IsNullOrEmpty(this._googlePlay.User.Name))
		{
			HttpConnectionManager.UpdateNameIfRequired(this._googlePlay.User.Name);
		}
		if (!string.IsNullOrEmpty(UserState.Instance.UserName))
		{
			return UserState.Instance.UserName;
		}
		return "User_" + this.UserId;
	}

	// Token: 0x060066E1 RID: 26337 RVA: 0x001E2808 File Offset: 0x001E0A08
	public void SendIsUsernameAvailabelQuery(string name, Action<bool, List<string>> callback)
	{
		this._usernameCallback = callback;
		string text = this.GetQueryUrl() + "/is_username_available?username={username}";
		text = text.Replace("{username}", name);
		HttpRequest httpRequest = new HttpRequest(text, HttpRequest.MethodType.GET);
		this.SetupQueryRequest(httpRequest);
		this._httpClient.Send(httpRequest, new HttpResponseDelegate(this.OnUsernameAvailableResponse));
	}

	// Token: 0x060066E2 RID: 26338 RVA: 0x001E2864 File Offset: 0x001E0A64
	private void OnUsernameAvailableResponse(HttpResponse response)
	{
		this.ValidateResponse(response);
		if (!response.HasError)
		{
			try
			{
				AttrDic asDic = new JsonAttrParser().Parse(response.Body).AsDic;
				bool arg = asDic["available"].AsValue.ToBool();
				List<string> list = new List<string>();
				if (asDic.ContainsKey("suggestions"))
				{
					AttrList asList = asDic["suggestions"].AsList;
					foreach (Attr attr in asList)
					{
						list.Add(attr.ToString());
					}
				}
				if (this._usernameCallback != null)
				{
					this._usernameCallback(arg, list);
				}
			}
			catch (Exception e)
			{
				HttpConnectionManager.CatchException(e);
			}
		}
	}

	// Token: 0x060066E3 RID: 26339 RVA: 0x001E2978 File Offset: 0x001E0B78
	public void SendSocialFriendsQueryFacebook()
	{
		string text = this.GetQueryUrl() + "/friends?userId={userId}&provider={provider}&ids={ids}";
		text = text.Replace("{userId}", this.UserId.ToString("G"));
		text = text.Replace("{provider}", "fb");
		text = text.Replace("{ids}", this.GetFacebookFriendList());
		HttpRequest httpRequest = new HttpRequest(text, HttpRequest.MethodType.GET);
		this.SetupQueryRequest(httpRequest);
		this._httpClient.Send(httpRequest, new HttpResponseDelegate(this.OnSocialFriendsResponseFacebook));
	}

	// Token: 0x060066E4 RID: 26340 RVA: 0x001E2A00 File Offset: 0x001E0C00
	private string GetFacebookFriendList()
	{
		string text = string.Empty;
		if (!this.FacebookIsConnected() || this._facebook.Friends == null)
		{
			return text;
		}
		int num = 0;
		int num2 = (int)GameData.Instance.GetGlobalSettingsByKey("max_send_social_fb", 100f);
		foreach (FacebookUser facebookUser in this._facebook.Friends)
		{
			if (facebookUser != null && num < num2)
			{
				text = text + facebookUser.UserId + ",";
			}
			num++;
		}
		if (text.Length > 0)
		{
			text = text.TrimEnd(new char[]
			{
				','
			});
		}
		return text;
	}

	// Token: 0x060066E5 RID: 26341 RVA: 0x001E2AEC File Offset: 0x001E0CEC
	private void SendSocialFriendsQueryGameCenter()
	{
		string text = this.GetQueryUrl() + "/friends?userId={userId}&provider={provider}&ids={ids}";
		text = text.Replace("{userId}", this.UserId.ToString("G"));
		text = text.Replace("{provider}", "gc");
		text = text.Replace("{ids}", this.GetGameCenterFriendList());
		HttpRequest httpRequest = new HttpRequest(text, HttpRequest.MethodType.GET);
		this.SetupQueryRequest(httpRequest);
		this._httpClient.Send(httpRequest, new HttpResponseDelegate(this.OnSocialFriendsResponseGameCenter));
	}

	// Token: 0x060066E6 RID: 26342 RVA: 0x001E2B74 File Offset: 0x001E0D74
	private string GetGameCenterFriendList()
	{
		string text = string.Empty;
		if (!this.GameCenterIsConnected() || this._gameCenter.Friends == null)
		{
			return text;
		}
		int num = 0;
		int num2 = (int)GameData.Instance.GetGlobalSettingsByKey("max_send_social_gc", 100f);
		foreach (GameCenterUser gameCenterUser in this._gameCenter.Friends)
		{
			if (gameCenterUser != null && num < num2)
			{
				text = text + gameCenterUser.UserId + ",";
			}
			num++;
		}
		if (text.Length > 0)
		{
			text = text.TrimEnd(new char[]
			{
				','
			});
		}
		return text;
	}

	// Token: 0x060066E7 RID: 26343 RVA: 0x001E2C60 File Offset: 0x001E0E60
	private void SendSocialFriendsQueryGooglePlay()
	{
		string text = this.GetQueryUrl() + "/friends?userId={userId}&provider={provider}&ids={ids}";
		text = text.Replace("{userId}", this.UserId.ToString("G"));
		text = text.Replace("{provider}", "gp");
		text = text.Replace("{ids}", this.GetGooglePlayFriendList());
		HttpRequest httpRequest = new HttpRequest(text, HttpRequest.MethodType.GET);
		this.SetupQueryRequest(httpRequest);
		this._httpClient.Send(httpRequest, new HttpResponseDelegate(this.OnSocialFriendsResponseGooglePlay));
	}

	// Token: 0x060066E8 RID: 26344 RVA: 0x001E2CE8 File Offset: 0x001E0EE8
	private string GetGooglePlayFriendList()
	{
		string text = string.Empty;
		if (!this.GooglePlayIsConnected() || this._googlePlay.Friends == null)
		{
			return text;
		}
		int num = 0;
		int num2 = (int)GameData.Instance.GetGlobalSettingsByKey("max_send_social_gp", 100f);
		foreach (GoogleUser googleUser in this._googlePlay.Friends)
		{
			if (googleUser != null && num < num2)
			{
				text = text + googleUser.UserId + ",";
			}
			num++;
		}
		if (text.Length > 0)
		{
			text = text.TrimEnd(new char[]
			{
				','
			});
		}
		return text;
	}

	// Token: 0x060066E9 RID: 26345 RVA: 0x001E2DCC File Offset: 0x001E0FCC
	private string GetNameFromFacebookID(string facebookID)
	{
		for (int i = 0; i < this._facebook.Friends.Count; i++)
		{
			if (this._facebook.Friends[i].UserId == facebookID)
			{
				return this._facebook.Friends[i].Name;
			}
		}
		return "FacebookUnknown";
	}

	// Token: 0x060066EA RID: 26346 RVA: 0x001E2E38 File Offset: 0x001E1038
	private string GetNameFromGameCenterId(string gameCenterId)
	{
		for (int i = 0; i < this._gameCenter.Friends.Count; i++)
		{
			if (this._gameCenter.Friends[i].UserId == gameCenterId)
			{
				return this._gameCenter.Friends[i].Alias;
			}
		}
		return "GameCenterUnkown";
	}

	// Token: 0x060066EB RID: 26347 RVA: 0x001E2EA4 File Offset: 0x001E10A4
	private string GetNameFromGooglePlayId(string googlePlayId)
	{
		for (int i = 0; i < this._googlePlay.Friends.Count; i++)
		{
			if (this._googlePlay.Friends[i].UserId == googlePlayId)
			{
				return this._googlePlay.Friends[i].Name;
			}
		}
		return "GooglePlayUnkown";
	}

	// Token: 0x060066EC RID: 26348 RVA: 0x001E2F10 File Offset: 0x001E1110
	private void LoadFacebookFriends(AttrDic dic)
	{
		List<string> list = dic.Keys.ToList<string>();
		UserState.Instance.ClearFriendsByPlatform(UserState.SocialPlatform.FACEBOOK);
		for (int i = 0; i < list.Count; i++)
		{
			AttrDic asDic = dic[list[i]].AsDic;
			string text = list[i];
			string backendId = asDic["id"].AsValue.ToString();
			int currentNode = asDic["_maxLevelReached"].AsValue.ToInt();
			int maxScore = asDic["_microSeriesMaxCoins"].AsValue.ToInt();
			string nameFromFacebookID = this.GetNameFromFacebookID(text);
			UserState.Instance.AddSocialFriend(text, backendId, nameFromFacebookID, currentNode, maxScore, UserState.SocialPlatform.FACEBOOK);
		}
	}

	// Token: 0x060066ED RID: 26349 RVA: 0x001E2FC8 File Offset: 0x001E11C8
	private void OnSocialFriendsResponseFacebook(HttpResponse response)
	{
		this.ValidateResponse(response);
		if (!response.HasError)
		{
			try
			{
				AttrDic asDic = new JsonAttrParser().Parse(response.Body).AsDic;
				if (asDic.Count > 0)
				{
					this.LoadFacebookFriends(asDic);
				}
			}
			catch (Exception e)
			{
				HttpConnectionManager.CatchException(e);
			}
		}
	}

	// Token: 0x060066EE RID: 26350 RVA: 0x001E3040 File Offset: 0x001E1240
	private void LoadGameCenterFriends(AttrDic dic)
	{
		List<string> list = dic.Keys.ToList<string>();
		UserState.Instance.ClearFriendsByPlatform(UserState.SocialPlatform.GAME_CENTER);
		for (int i = 0; i < list.Count; i++)
		{
			AttrDic asDic = dic[list[i]].AsDic;
			string text = list[i];
			string backendId = asDic["id"].AsValue.ToString();
			int currentNode = asDic["_maxLevelReached"].AsValue.ToInt();
			int maxScore = asDic["_microSeriesMaxCoins"].AsValue.ToInt();
			string nameFromGameCenterId = this.GetNameFromGameCenterId(text);
			UserState.Instance.AddSocialFriend(text, backendId, nameFromGameCenterId, currentNode, maxScore, UserState.SocialPlatform.GAME_CENTER);
		}
	}

	// Token: 0x060066EF RID: 26351 RVA: 0x001E30F8 File Offset: 0x001E12F8
	private void LoadGooglePlayFriends(AttrDic dic)
	{
		List<string> list = dic.Keys.ToList<string>();
		UserState.Instance.ClearFriendsByPlatform(UserState.SocialPlatform.GOOGLE_PLAY);
		for (int i = 0; i < list.Count; i++)
		{
			AttrDic asDic = dic[list[i]].AsDic;
			string text = list[i];
			string backendId = asDic["id"].AsValue.ToString();
			int currentNode = asDic["_maxLevelReached"].AsValue.ToInt();
			int maxScore = asDic["_microSeriesMaxCoins"].AsValue.ToInt();
			string nameFromGooglePlayId = this.GetNameFromGooglePlayId(text);
			UserState.Instance.AddSocialFriend(text, backendId, nameFromGooglePlayId, currentNode, maxScore, UserState.SocialPlatform.GOOGLE_PLAY);
		}
	}

	// Token: 0x060066F0 RID: 26352 RVA: 0x001E31B0 File Offset: 0x001E13B0
	private void OnSocialFriendsResponseGameCenter(HttpResponse response)
	{
		this.ValidateResponse(response);
		if (!response.HasError)
		{
			try
			{
				AttrDic asDic = new JsonAttrParser().Parse(response.Body).AsDic;
				if (asDic.Count > 0)
				{
					this.LoadGameCenterFriends(asDic);
				}
			}
			catch (Exception e)
			{
				HttpConnectionManager.CatchException(e);
			}
		}
	}

	// Token: 0x060066F1 RID: 26353 RVA: 0x001E3228 File Offset: 0x001E1428
	private void OnSocialFriendsResponseGooglePlay(HttpResponse response)
	{
		this.ValidateResponse(response);
		if (!response.HasError)
		{
			try
			{
				AttrDic asDic = new JsonAttrParser().Parse(response.Body).AsDic;
				if (asDic.Count > 0)
				{
					this.LoadGooglePlayFriends(asDic);
				}
			}
			catch (Exception e)
			{
				HttpConnectionManager.CatchException(e);
			}
		}
	}

	// Token: 0x060066F2 RID: 26354 RVA: 0x001E32A0 File Offset: 0x001E14A0
	public void SendGetTournamentInfo(Action callback, Action callbackError, float timeout = 60f)
	{
		string text = this.GetQueryUrl() + "/current_tournament_info?user_id={userId}";
		text = text.Replace("{userId}", this.UserId.ToString("G"));
		HttpRequest httpRequest = new HttpRequest(text, HttpRequest.MethodType.GET);
		httpRequest.ActivityTimeout = timeout;
		this.SetupQueryRequest(httpRequest);
		this._httpClient.Send(httpRequest, delegate(HttpResponse response)
		{
			this.OnGetTournamentInfoResponse(response, callback, callbackError);
		});
	}

	// Token: 0x060066F3 RID: 26355 RVA: 0x001E3328 File Offset: 0x001E1528
	private void OnGetTournamentInfoResponse(HttpResponse response, Action callback, Action callbackError)
	{
		this.ValidateResponse(response);
		if (!response.HasError)
		{
			try
			{
				HttpConnectionManager.ProcessTournamentJson(Encoding.UTF8.GetString(response.Body));
				if (callback != null)
				{
					callback();
				}
			}
			catch (Exception e)
			{
				HttpConnectionManager.CatchException(e);
				if (callbackError != null)
				{
					callbackError();
				}
			}
		}
		else if (callbackError != null)
		{
			callbackError();
		}
	}

	// Token: 0x060066F4 RID: 26356 RVA: 0x001E33B4 File Offset: 0x001E15B4
	public void SendGetAllTournaments(Action callback)
	{
		string text = this.GetQueryUrl() + "/all_tournament_info?user_id={userId}";
		text = text.Replace("{userId}", this.UserId.ToString("G"));
		HttpRequest httpRequest = new HttpRequest(text, HttpRequest.MethodType.GET);
		this.SetupQueryRequest(httpRequest);
		this._httpClient.Send(httpRequest, delegate(HttpResponse response)
		{
			this.OnGetAllTournamentResponse(response);
			if (callback != null)
			{
				callback();
			}
		});
	}

	// Token: 0x060066F5 RID: 26357 RVA: 0x001E3430 File Offset: 0x001E1630
	private void OnGetAllTournamentResponse(HttpResponse response)
	{
		this.ValidateResponse(response);
		if (!response.HasError)
		{
			GameData.Instance.GetRankingData().LoadMPRankingData(Encoding.UTF8.GetString(response.Body));
		}
	}

	// Token: 0x060066F6 RID: 26358 RVA: 0x001E3470 File Offset: 0x001E1670
	public void SendGetSocialRanking(Action callback)
	{
		GameData.Instance.GetRankingData().LoadStoredFastTrackData();
		string text = this.GetQueryUrl() + "/social_leaderboards?user_id={userId}&fb_friends={fbFriends}&gc_friends={gcFriends}&gp_friends={gpFriends}";
		text = text.Replace("{userId}", this.UserId.ToString("G"));
		text = text.Replace("{fbFriends}", this.GetFacebookFriendList());
		text = text.Replace("{gcFriends}", this.GetGameCenterFriendList());
		text = text.Replace("{gpFriends}", this.GetGooglePlayFriendList());
		HttpRequest httpRequest = new HttpRequest(text, HttpRequest.MethodType.GET);
		this.SetupQueryRequest(httpRequest);
		this._httpClient.Send(httpRequest, delegate(HttpResponse response)
		{
			this.OnGetSocialRankingResponse(response);
			if (callback != null)
			{
				callback();
			}
		});
	}

	// Token: 0x060066F7 RID: 26359 RVA: 0x001E3530 File Offset: 0x001E1730
	private void OnGetSocialRankingResponse(HttpResponse response)
	{
		this.ValidateResponse(response);
		if (!response.HasError)
		{
			UserState.LoadSingleTournamentInfo(Encoding.UTF8.GetString(response.Body));
			GameData.Instance.GetRankingData().LoadSocialRanking(Encoding.UTF8.GetString(response.Body));
		}
	}

	// Token: 0x060066F8 RID: 26360 RVA: 0x001E3584 File Offset: 0x001E1784
	public bool IsSocialLogged()
	{
		return this._facebook.IsConnected || (this._gameCenter != null && this._gameCenter.IsConnected) || (this._googlePlay != null && this._googlePlay.IsConnected);
	}

	// Token: 0x060066F9 RID: 26361 RVA: 0x001E35D8 File Offset: 0x001E17D8
	public void ExpireSession()
	{
		this._sessionData.Expire();
		this.Login();
	}

	// Token: 0x060066FA RID: 26362 RVA: 0x001E35EC File Offset: 0x001E17EC
	private static void CatchException(Exception e)
	{
		Debug.LogException(e);
	}

	// Token: 0x060066FB RID: 26363 RVA: 0x001E35F4 File Offset: 0x001E17F4
	private IEnumerator WaitAndLogin(float seconds)
	{
		this._loginRetries++;
		yield return this._monoBehaviour.StartCoroutine(CoroutineUtils.WaitForRealSeconds(seconds));
		if (!this.IsLoggedIn)
		{
			this.Login();
		}
		yield break;
	}

	// Token: 0x040058AE RID: 22702
	private const string loginDataKey = "login_data";

	// Token: 0x040058AF RID: 22703
	private const string gameDataKey = "game_data";

	// Token: 0x040058B0 RID: 22704
	private const string userDataKey = "user";

	// Token: 0x040058B1 RID: 22705
	private const string configDataKey = "config";

	// Token: 0x040058B2 RID: 22706
	private const string inboxDataKey = "inbox";

	// Token: 0x040058B3 RID: 22707
	private const string userDDataKey = "user_data";

	// Token: 0x040058B4 RID: 22708
	private const string sessionIdKey = "session_id";

	// Token: 0x040058B5 RID: 22709
	private const string sessionCountKey = "session_count";

	// Token: 0x040058B6 RID: 22710
	private const string dailyBonusuuidKey = "uuid";

	// Token: 0x040058B7 RID: 22711
	private const string dailyBonusProcessedKey = "processed";

	// Token: 0x040058B8 RID: 22712
	private const string dailyBonusRewardKey = "reward";

	// Token: 0x040058B9 RID: 22713
	private const string dailyBonusKey = "daily_bonus";

	// Token: 0x040058BA RID: 22714
	private const string tournamentKey = "tournament";

	// Token: 0x040058BB RID: 22715
	private const string timeStampKey = "ts";

	// Token: 0x040058BC RID: 22716
	private const string sessionTimeExpireKey = "expire";

	// Token: 0x040058BD RID: 22717
	private const string leaderboardStars = "dragon_land_leaderboard";

	// Token: 0x040058BE RID: 22718
	private const string environmentPrefKey = "pref_environment_sps_v2";

	// Token: 0x040058BF RID: 22719
	private const string proxyPrefKey = "pref_proxy";

	// Token: 0x040058C0 RID: 22720
	private const float _loginRetryTimer = 30f;

	// Token: 0x040058C1 RID: 22721
	private const int _loginRetryMax = 5;

	// Token: 0x040058C2 RID: 22722
	private static HttpConnectionManager _instance;

	// Token: 0x040058C3 RID: 22723
	private MonoBehaviour _monoBehaviour;

	// Token: 0x040058C4 RID: 22724
	private SocialPointLogin _login;

	// Token: 0x040058C5 RID: 22725
	private IHttpClient _httpClient;

	// Token: 0x040058C6 RID: 22726
	private UserAgreementService _userAgreementService;

	// Token: 0x040058C7 RID: 22727
	private IAttrStorage _storage;

	// Token: 0x040058C8 RID: 22728
	private IFacebook _facebook;

	// Token: 0x040058C9 RID: 22729
	private IAppEvents _appEvents;

	// Token: 0x040058CA RID: 22730
	private ILink _linkGameCenter;

	// Token: 0x040058CB RID: 22731
	private IGameCenter _gameCenter;

	// Token: 0x040058CC RID: 22732
	private ILink _linkGooglePlay;

	// Token: 0x040058CD RID: 22733
	private IGoogle _googlePlay;

	// Token: 0x040058CE RID: 22734
	private bool _loginProcessing;

	// Token: 0x040058CF RID: 22735
	private bool _loginRequired = true;

	// Token: 0x040058D0 RID: 22736
	private bool _isLinkLogin;

	// Token: 0x040058D1 RID: 22737
	private ILink _linkFacebook;

	// Token: 0x040058D2 RID: 22738
	private int _loginRetries;

	// Token: 0x040058D3 RID: 22739
	private LoginConfirmBackLinkDelegate confirmLinkDelegate;

	// Token: 0x040058D4 RID: 22740
	private string _baseUrl;

	// Token: 0x040058D5 RID: 22741
	private List<string> _environments;

	// Token: 0x040058D6 RID: 22742
	private string _proxy;

	// Token: 0x040058D7 RID: 22743
	private Action<string> _queryInboxCallback;

	// Token: 0x040058D8 RID: 22744
	private Action _callbackSocialEvent;

	// Token: 0x040058D9 RID: 22745
	private Action _callbackSocialEventError;

	// Token: 0x040058DA RID: 22746
	private Action<bool, List<string>> _usernameCallback;

	// Token: 0x02000EA6 RID: 3750
	// (Invoke) Token: 0x06007056 RID: 28758
	public delegate void LoginResponse();

	// Token: 0x02000EA7 RID: 3751
	// (Invoke) Token: 0x0600705A RID: 28762
	public delegate void LoginErrorResponse(Attr data);

	// Token: 0x02000EA8 RID: 3752
	// (Invoke) Token: 0x0600705E RID: 28766
	public delegate void NewLinkAccepted();
}
