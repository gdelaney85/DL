using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using DarkTonic.MasterAudio;
using SocialPoint.AppEvents;
using SocialPoint.Attributes;
using SocialPoint.Crash;
using SocialPoint.Events;
using SocialPoint.IO;
using SocialPoint.Login;
using SocialPoint.Network;
using SocialPoint.Purchase;
using SocialPoint.QualityStats;
using SocialPoint.ServerSync;
using SocialPoint.Utils;
using UnityEngine;

// Token: 0x02000D6A RID: 3434
public class ServiceLocator : MonoBehaviour
{
	// Token: 0x17000B8E RID: 2958
	// (get) Token: 0x0600670F RID: 26383 RVA: 0x001E39AC File Offset: 0x001E1BAC
	public static ServiceLocator Instance
	{
		get
		{
			return ServiceLocator._instance;
		}
	}

	// Token: 0x17000B8F RID: 2959
	// (get) Token: 0x06006710 RID: 26384 RVA: 0x001E39B4 File Offset: 0x001E1BB4
	public static bool IsValid
	{
		get
		{
			return ServiceLocator._instance != null;
		}
	}

	// Token: 0x17000B90 RID: 2960
	// (get) Token: 0x06006711 RID: 26385 RVA: 0x001E39C4 File Offset: 0x001E1BC4
	// (set) Token: 0x06006712 RID: 26386 RVA: 0x001E39CC File Offset: 0x001E1BCC
	public HttpConnectionManager HttpManager { get; private set; }

	// Token: 0x17000B91 RID: 2961
	// (get) Token: 0x06006713 RID: 26387 RVA: 0x001E39D8 File Offset: 0x001E1BD8
	// (set) Token: 0x06006714 RID: 26388 RVA: 0x001E39E0 File Offset: 0x001E1BE0
	public DLLocalizationManager LocalizationManager { get; private set; }

	// Token: 0x17000B92 RID: 2962
	// (get) Token: 0x06006715 RID: 26389 RVA: 0x001E39EC File Offset: 0x001E1BEC
	// (set) Token: 0x06006716 RID: 26390 RVA: 0x001E39F4 File Offset: 0x001E1BF4
	public IHttpClient HttpClient { get; private set; }

	// Token: 0x17000B93 RID: 2963
	// (get) Token: 0x06006717 RID: 26391 RVA: 0x001E3A00 File Offset: 0x001E1C00
	// (set) Token: 0x06006718 RID: 26392 RVA: 0x001E3A08 File Offset: 0x001E1C08
	public UserAgreementService UserAgreementService { get; private set; }

	// Token: 0x17000B94 RID: 2964
	// (get) Token: 0x06006719 RID: 26393 RVA: 0x001E3A14 File Offset: 0x001E1C14
	// (set) Token: 0x0600671A RID: 26394 RVA: 0x001E3A1C File Offset: 0x001E1C1C
	public IAttrStorage Storage { get; private set; }

	// Token: 0x17000B95 RID: 2965
	// (get) Token: 0x0600671B RID: 26395 RVA: 0x001E3A28 File Offset: 0x001E1C28
	// (set) Token: 0x0600671C RID: 26396 RVA: 0x001E3A30 File Offset: 0x001E1C30
	public IAppEvents AppEvents { get; private set; }

	// Token: 0x17000B96 RID: 2966
	// (get) Token: 0x0600671D RID: 26397 RVA: 0x001E3A3C File Offset: 0x001E1C3C
	// (set) Token: 0x0600671E RID: 26398 RVA: 0x001E3A44 File Offset: 0x001E1C44
	public BaseCrashReporter CrashReporter { get; private set; }

	// Token: 0x17000B97 RID: 2967
	// (get) Token: 0x0600671F RID: 26399 RVA: 0x001E3A50 File Offset: 0x001E1C50
	// (set) Token: 0x06006720 RID: 26400 RVA: 0x001E3A58 File Offset: 0x001E1C58
	public BreadcrumbManager Breadcrumbs { get; private set; }

	// Token: 0x17000B98 RID: 2968
	// (get) Token: 0x06006721 RID: 26401 RVA: 0x001E3A64 File Offset: 0x001E1C64
	// (set) Token: 0x06006722 RID: 26402 RVA: 0x001E3A6C File Offset: 0x001E1C6C
	public DLNotificationManager Notification { get; private set; }

	// Token: 0x17000B99 RID: 2969
	// (get) Token: 0x06006724 RID: 26404 RVA: 0x001E3A84 File Offset: 0x001E1C84
	// (set) Token: 0x06006723 RID: 26403 RVA: 0x001E3A78 File Offset: 0x001E1C78
	public CommandQueue CommandQueue { get; private set; }

	// Token: 0x17000B9A RID: 2970
	// (get) Token: 0x06006726 RID: 26406 RVA: 0x001E3A98 File Offset: 0x001E1C98
	// (set) Token: 0x06006725 RID: 26405 RVA: 0x001E3A8C File Offset: 0x001E1C8C
	public SocialPointEventTracker EventTracker { get; private set; }

	// Token: 0x17000B9B RID: 2971
	// (get) Token: 0x06006728 RID: 26408 RVA: 0x001E3AAC File Offset: 0x001E1CAC
	// (set) Token: 0x06006727 RID: 26407 RVA: 0x001E3AA0 File Offset: 0x001E1CA0
	public SocialPointPurchaseStore PurchaseStore { get; private set; }

	// Token: 0x17000B9C RID: 2972
	// (get) Token: 0x0600672A RID: 26410 RVA: 0x001E3AC0 File Offset: 0x001E1CC0
	// (set) Token: 0x06006729 RID: 26409 RVA: 0x001E3AB4 File Offset: 0x001E1CB4
	public DLCrossPromotionManager CrossPromotion { get; private set; }

	// Token: 0x17000B9D RID: 2973
	// (get) Token: 0x0600672C RID: 26412 RVA: 0x001E3AD4 File Offset: 0x001E1CD4
	// (set) Token: 0x0600672B RID: 26411 RVA: 0x001E3AC8 File Offset: 0x001E1CC8
	public DLVideoAdManager VideoAdMgr { get; private set; }

	// Token: 0x17000B9E RID: 2974
	// (get) Token: 0x0600672E RID: 26414 RVA: 0x001E3AE8 File Offset: 0x001E1CE8
	// (set) Token: 0x0600672D RID: 26413 RVA: 0x001E3ADC File Offset: 0x001E1CDC
	public SocialPictureReferenceDownload SocialPictureReference { get; private set; }

	// Token: 0x17000B9F RID: 2975
	// (get) Token: 0x06006730 RID: 26416 RVA: 0x001E3AFC File Offset: 0x001E1CFC
	// (set) Token: 0x0600672F RID: 26415 RVA: 0x001E3AF0 File Offset: 0x001E1CF0
	public SocialPointQualityStats QualityStats { get; private set; }

	// Token: 0x17000BA0 RID: 2976
	// (get) Token: 0x06006732 RID: 26418 RVA: 0x001E3B10 File Offset: 0x001E1D10
	// (set) Token: 0x06006731 RID: 26417 RVA: 0x001E3B04 File Offset: 0x001E1D04
	public BaseLoadingManager LoadingManager { get; private set; }

	// Token: 0x17000BA1 RID: 2977
	// (get) Token: 0x06006734 RID: 26420 RVA: 0x001E3B24 File Offset: 0x001E1D24
	// (set) Token: 0x06006733 RID: 26419 RVA: 0x001E3B18 File Offset: 0x001E1D18
	public InGameGUIControllersSpawner InGameGUIControllersSpawner { get; private set; }

	// Token: 0x17000BA2 RID: 2978
	// (get) Token: 0x06006736 RID: 26422 RVA: 0x001E3B38 File Offset: 0x001E1D38
	// (set) Token: 0x06006735 RID: 26421 RVA: 0x001E3B2C File Offset: 0x001E1D2C
	public bool GameLoaded { get; private set; }

	// Token: 0x17000BA3 RID: 2979
	// (get) Token: 0x06006738 RID: 26424 RVA: 0x001E3B4C File Offset: 0x001E1D4C
	// (set) Token: 0x06006737 RID: 26423 RVA: 0x001E3B40 File Offset: 0x001E1D40
	public bool FirstTimeLoadedLobby { get; set; }

	// Token: 0x06006739 RID: 26425 RVA: 0x001E3B54 File Offset: 0x001E1D54
	public void ForceInit()
	{
		this._loaded = true;
		if (ServiceLocator._instance == null)
		{
			ServiceLocator._instance = this;
		}
		this.InitBasicComponents();
		this.InitBaseLoadingManager();
		this.InitCommandQueue();
		this.InitPurchaseStore();
		this.InitLocalizationManager();
		this.IniNotificationManager();
		this.InitCrossPromo();
		this.InitQualityStats();
		this.InitSocialPicture();
		this.InitAdManager();
		this.InitBaseLoadingManager();
		this.InitInGameGUIControllersSpawner();
		ServiceLocator.FinishLoadingComponents();
	}

	// Token: 0x0600673A RID: 26426 RVA: 0x001E3BCC File Offset: 0x001E1DCC
	private void InitBasicComponents()
	{
		ServiceLocator.InitRandomUtils();
		ServiceLocator.InitPathManager();
		this.InitAttrStorage();
		this.InitAppEvents();
		this.InitCurl();
		this.InitCrashReporter();
		this.InitEventTracker();
		this.InitHttpConnectionManager();
	}

	// Token: 0x0600673B RID: 26427 RVA: 0x001E3C08 File Offset: 0x001E1E08
	private static void InitRandomUtils()
	{
		RandomUtils.Init(GlobalAppData.DeviceUid);
	}

	// Token: 0x0600673C RID: 26428 RVA: 0x001E3C14 File Offset: 0x001E1E14
	private static void InitPathManager()
	{
		PathsManager.Init();
	}

	// Token: 0x0600673D RID: 26429 RVA: 0x001E3C1C File Offset: 0x001E1E1C
	private void InitAttrStorage()
	{
		this.Storage = new TransitionAttrStorage(new PlayerPrefsAttrStorage(), new PersistentAttrStorage(GlobalAppData.DeviceUid, string.Empty));
	}

	// Token: 0x0600673E RID: 26430 RVA: 0x001E3C40 File Offset: 0x001E1E40
	private void InitCurl()
	{
		this.HttpClient = new CurlHttpClient(this)
		{
			AppEvents = this.AppEvents,
			Config = "dragonland"
		};
		this.HttpClient = new QualityStatsHttpClient(this.HttpClient);
	}

	// Token: 0x0600673F RID: 26431 RVA: 0x001E3C84 File Offset: 0x001E1E84
	private void InitLocalizationManager()
	{
		this.LocalizationManager = new DLLocalizationManager(this.HttpClient, GlobalAppData.DeviceInfo.AppInfo);
		this.LocalizationManager.Location.ProjectId = "dl";
		this.LocalizationManager.Location.EnvironmentId = "prod";
		this.LocalizationManager.Location.SecretKey = "gXL7QbkcD428bW5V";
		this.LocalizationManager.InitializeCurrentLanguage();
		this.LocalizationManager.Load();
		this.LocalizationManager.SetSupportedLanguagesNameList();
	}

	// Token: 0x06006740 RID: 26432 RVA: 0x001E3D0C File Offset: 0x001E1F0C
	private void InitAppEvents()
	{
		this.AppEvents = new SocialPointAppEvents(null);
		this.AppEvents.RegisterGameWasLoaded(0, new Action(this.OnGameWasLoaded));
		this.AppEvents.RegisterWillGoBackground(25, new Action(this.OnAppWillGoBackground));
		this.AppEvents.WasOnBackground += this.OnWasOnBackground;
	}

	// Token: 0x06006741 RID: 26433 RVA: 0x001E3D70 File Offset: 0x001E1F70
	private void InitHttpConnectionManager()
	{
		this.UserAgreementService = new UserAgreementService();
		this.HttpManager = new HttpConnectionManager(this, this.HttpClient, this.UserAgreementService, this.Storage, this.AppEvents, this.EventTracker);
		this.HttpManager.NewLinkAcceptedEvent += this.OnNewLinkAccepted;
		this.HttpManager.RegisterToLoginNewUserEvent(new LoginNewUserDelegate(this.OnLoginNewUserDelegate));
		this.HttpManager.SPLogin.TrackEvent = new TrackEventDelegate(this.EventTracker.TrackSystemEvent);
		this.CrashReporter.RequestSetup = new BaseCrashReporter.RequestSetupDelegate(this.HttpManager.SPLogin.SetupHttpRequest);
		this.CrashReporter.GetUserId = (() => this.HttpManager.SPLogin.UserId);
		this.EventTracker.RequestSetup = new SocialPointEventTracker.RequestSetupDelegate(this.HttpManager.SPLogin.SetupHttpRequest);
		EventTrackerHelper.GenerateLoginStepSessionUID();
		EventTrackerHelper.LoginStep("1000");
	}

	// Token: 0x06006742 RID: 26434 RVA: 0x001E3E6C File Offset: 0x001E206C
	private void InitCommandQueue()
	{
		this.CommandQueue = new CommandQueue(this, this.HttpClient);
		this.CommandQueue.CommandError += CommandHelper.OnCommandQueueCommandError;
		this.CommandQueue.GeneralError += CommandHelper.OnCommandQueueGeneralError;
		this.CommandQueue.ResponseReceive += CommandHelper.OnCommandQueueResponseReceive;
		this.CommandQueue.ResponseAttrReceive += CommandHelper.OnCommandQueueResponseAttrReceive;
		this.CommandQueue.SyncChange += CommandHelper.OnCommandQueueSyncChange;
		this.CommandQueue.RequestSetup = new CommandQueue.RequestSetupDelegate(this.HttpManager.SPLogin.SetupHttpRequest);
		this.CommandQueue.AutoSyncEnabled = false;
		this.CommandQueue.AppEvents = this.AppEvents;
		this.CommandQueue.TrackEvent = new CommandQueue.TrackEventDelegate(this.EventTracker.TrackSystemEvent);
		this.EventTracker.CommandQueue = this.CommandQueue;
	}

	// Token: 0x06006743 RID: 26435 RVA: 0x001E3F6C File Offset: 0x001E216C
	private void InitEventTracker()
	{
		this.EventTracker = new SocialPointEventTracker(this, false);
		this.EventTracker.HttpClient = this.HttpClient;
		this.EventTracker.DeviceInfo = GlobalAppData.DeviceInfo;
		this.EventTracker.AppEvents = this.AppEvents;
		this.EventTracker.Start();
		this.CrashReporter.TrackEvent = new BaseCrashReporter.TrackEventDelegate(this.EventTracker.TrackSystemEvent);
	}

	// Token: 0x06006744 RID: 26436 RVA: 0x001E3FE0 File Offset: 0x001E21E0
	private void InitPurchaseStore()
	{
		this.PurchaseStore = new SocialPointPurchaseStore(this.HttpClient, this.CommandQueue);
		this.PurchaseStore.PurchaseCompleted = new PurchaseCompletedDelegate(InAppPurchaseHelper.OnPurchaseCompleted);
		this.PurchaseStore.ProductsUpdated += InAppPurchaseHelper.OnPurchaseStoreProductsUpdated;
		this.PurchaseStore.PurchaseUpdated += InAppPurchaseHelper.OnPurchaseUpdated;
		this.PurchaseStore.RequestSetup = new SocialPointPurchaseStore.RequestSetupDelegate(this.HttpManager.SPLogin.SetupHttpRequest);
		this.PurchaseStore.GetUserId = new GetUserIdDelegate(this.HttpManager.GetUserId);
		this.PurchaseStore.TrackEvent = new SocialPointPurchaseStore.TrackEventDelegate(this.EventTracker.TrackSystemEvent);
	}

	// Token: 0x06006745 RID: 26437 RVA: 0x001E40A4 File Offset: 0x001E22A4
	private void InitCrashReporter()
	{
		this.Breadcrumbs = new BreadcrumbManager();
		this.CrashReporter = new SocialPointCrashReporter(this, this.HttpClient, GlobalAppData.DeviceInfo, this.Breadcrumbs);
		this.CrashReporter.AppEvents = this.AppEvents;
		this.CrashReporter.ErrorLogActive = false;
	}

	// Token: 0x06006746 RID: 26438 RVA: 0x001E40F8 File Offset: 0x001E22F8
	private void InitBaseLoadingManager()
	{
		this.LoadingManager = base.gameObject.AddComponent<BaseLoadingManager>();
		this.LoadingManager.Breadcrumbs = this.Breadcrumbs;
	}

	// Token: 0x06006747 RID: 26439 RVA: 0x001E4128 File Offset: 0x001E2328
	private void InitInGameGUIControllersSpawner()
	{
		this.InGameGUIControllersSpawner = (UnityEngine.Object.Instantiate(Resources.Load("InGameGUIControllersSpawner")) as GameObject).GetComponent<InGameGUIControllersSpawner>();
		this.InGameGUIControllersSpawner.transform.SetParent(base.transform);
	}

	// Token: 0x06006748 RID: 26440 RVA: 0x001E416C File Offset: 0x001E236C
	private void InitCrossPromo()
	{
		this.CrossPromotion = new DLCrossPromotionManager(this, this.AppEvents, this.EventTracker);
		this.HttpManager.SPLogin.HttpRequestEvent += this.CrossPromotion.OnLoginHttpRequest;
		this.HttpManager.SPLogin.Language = this.LocalizationManager.CurrentLanguage;
		this.HttpManager.SPLogin.NewGenericDataEvent += this.CrossPromotion.ParseCrossPromo;
	}

	// Token: 0x06006749 RID: 26441 RVA: 0x001E41F0 File Offset: 0x001E23F0
	private void InitSocialPicture()
	{
		this.SocialPictureReference = new SocialPictureReferenceDownload();
	}

	// Token: 0x0600674A RID: 26442 RVA: 0x001E4200 File Offset: 0x001E2400
	private void InitAdManager()
	{
		this.VideoAdMgr = base.gameObject.AddComponent<DLVideoAdManager>();
	}

	// Token: 0x0600674B RID: 26443 RVA: 0x001E4214 File Offset: 0x001E2414
	private void Login()
	{
		EventTrackerHelper.LoginStep("1002");
		this.HttpManager.Login();
	}

	// Token: 0x0600674C RID: 26444 RVA: 0x001E422C File Offset: 0x001E242C
	private void SwitchToLoginScene()
	{
		GC.Collect();
		this.LoadingManager.LoadLevel("LoginScene");
	}

	// Token: 0x0600674D RID: 26445 RVA: 0x001E4244 File Offset: 0x001E2444
	private static void FinishLoadingComponents()
	{
		EventTrackerHelper.LoginStep("1001");
	}

	// Token: 0x0600674E RID: 26446 RVA: 0x001E4250 File Offset: 0x001E2450
	private static void InitControlInput()
	{
		UnityEngine.Object.Instantiate(Resources.Load("InputControlManager"));
	}

	// Token: 0x0600674F RID: 26447 RVA: 0x001E4264 File Offset: 0x001E2464
	private void Awake()
	{
		ServiceLocator.InitControlInput();
		MasterAudio.Instance.disableLogging = true;
	}

	// Token: 0x06006750 RID: 26448 RVA: 0x001E4278 File Offset: 0x001E2478
	private void InitQualityStats()
	{
		this.QualityStats = new SocialPointQualityStats(GlobalAppData.DeviceInfo, this.AppEvents);
		this.QualityStats.TrackEvent = new SocialPointQualityStats.TrackEventDelegate(this.EventTracker.TrackSystemEvent);
		QualityStatsHttpClient qualityStatsHttpClient = this.HttpClient as QualityStatsHttpClient;
		if (qualityStatsHttpClient != null)
		{
			this.QualityStats.AddQualityStatsHttpClient(qualityStatsHttpClient);
		}
	}

	// Token: 0x06006751 RID: 26449 RVA: 0x001E42D8 File Offset: 0x001E24D8
	private void Start()
	{
		if (this._loaded)
		{
			return;
		}
		if (ServiceLocator._instance == null)
		{
			ServiceLocator._instance = this;
		}
		base.StartCoroutine(this.OnDispatchLoadingCallbacks(new List<Action>
		{
			new Action(this.InitBasicComponents),
			new Action(this.InitBaseLoadingManager),
			new Action(this.InitCommandQueue),
			new Action(this.InitPurchaseStore),
			new Action(this.InitLocalizationManager),
			new Action(this.IniNotificationManager),
			new Action(this.InitCrossPromo),
			new Action(this.InitQualityStats),
			new Action(this.InitSocialPicture),
			new Action(this.InitAdManager),
			new Action(this.InitInGameGUIControllersSpawner),
			new Action(ServiceLocator.FinishLoadingComponents),
			new Action(this.Login),
			new Action(this.SwitchToLoginScene)
		}));
		PrototypeHelper.AddPerformanceInfo();
	}

	// Token: 0x06006752 RID: 26450 RVA: 0x001E441C File Offset: 0x001E261C
	private void IniNotificationManager()
	{
		this.Notification = new DLNotificationManager(this, this.AppEvents, this.CommandQueue);
	}

	// Token: 0x06006753 RID: 26451 RVA: 0x001E4444 File Offset: 0x001E2644
	public void OnDispatchGameWasLoaded(Action act)
	{
		base.StartCoroutine(this.OnDispatchGameWasLoadedCoroutine(act));
	}

	// Token: 0x06006754 RID: 26452 RVA: 0x001E4454 File Offset: 0x001E2654
	private IEnumerator OnDispatchGameWasLoadedCoroutine(Action act)
	{
		yield return null;
		act();
		yield break;
	}

	// Token: 0x06006755 RID: 26453 RVA: 0x001E4478 File Offset: 0x001E2678
	private IEnumerator OnDispatchLoadingCallbacks(List<Action> callbacks)
	{
		foreach (Action callback in callbacks)
		{
			if (callback != null)
			{
				callback();
			}
			yield return null;
		}
		yield break;
	}

	// Token: 0x06006756 RID: 26454 RVA: 0x001E449C File Offset: 0x001E269C
	private void OnGameWasLoaded()
	{
		EventTrackerHelper.LoginStep("1003");
		this.InitializeBackendConfig();
		this.InitializeStore();
		this.InitRemoteNotifications();
		this.InitBackButton();
		this.FirstTimeLoadedLobby = true;
		base.StartCoroutine(this.OnDispatchLoadingCallbacks(new List<Action>
		{
			new Action(UserState.Instance.LoadDragonReference),
			new Action(this.InitializeVideoAdManager)
		}));
		if (this.HttpManager.IsLoggedIn && this.Breadcrumbs != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.Breadcrumbs.Log(stringBuilder.AppendFormat("UserID: {0}", this.HttpManager.UserId).ToString());
			stringBuilder.Length = 0;
			this.Breadcrumbs.Log(stringBuilder.AppendFormat("SessionID: {0}", this.HttpManager.SessionID).ToString());
		}
		this.GameLoaded = true;
	}

	// Token: 0x06006757 RID: 26455 RVA: 0x001E4590 File Offset: 0x001E2790
	private void OnAppWillGoBackground()
	{
		this._goToBackgroundTS = TimeUtils.Timestamp;
	}

	// Token: 0x06006758 RID: 26456 RVA: 0x001E45A0 File Offset: 0x001E27A0
	private void OnWasOnBackground()
	{
		if (!this.GameLoaded)
		{
			return;
		}
		if (!this._goToBackgroundTSRestart)
		{
			return;
		}
		if (this._goToBackgroundTS > TimeUtils.Timestamp || this._goToBackgroundTS + this._goToBackgroundTSOffset < TimeUtils.Timestamp)
		{
			this.RestartApp();
		}
	}

	// Token: 0x06006759 RID: 26457 RVA: 0x001E45F4 File Offset: 0x001E27F4
	private void InitBackButton()
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToUIController();
		}
	}

	// Token: 0x0600675A RID: 26458 RVA: 0x001E4610 File Offset: 0x001E2810
	private void InitializeStore()
	{
		this.PurchaseStore.SetUseAppReceipt(GameData.Instance.GetGlobalBackendByKey("use_app_receipt", "0").AsBool);
		if (!this.PurchaseStore.HasProductsLoaded)
		{
			this.PurchaseStore.LoadProducts(GameData.Instance.GetIAPIds());
		}
	}

	// Token: 0x0600675B RID: 26459 RVA: 0x001E4668 File Offset: 0x001E2868
	private void InitializeBackendConfig()
	{
		this.CommandQueue.SetConfigValues(GameData.Instance.GetGlobalBackendByKey("commands_interval", this.CommandQueue.SendInterval.ToString()).AsInt, GameData.Instance.GetGlobalBackendByKey("commands_request_timeout", this.CommandQueue.Timeout.ToString()).AsFloat);
		this.EventTracker.SetConfigValues(GameData.Instance.GetGlobalBackendByKey("tracks_interval", this.EventTracker.SendInterval.ToString()).AsInt, GameData.Instance.GetGlobalBackendByKey("tracks_request_timeout", this.EventTracker.Timeout.ToString()).AsFloat);
		EventTrackerHelper.SetPrefLoginStepSendUrgent(GameData.Instance.GetGlobalBackendByKey("send_login_step_as_urgent", "true").AsString);
		this._goToBackgroundTSOffset = GameData.Instance.GetGlobalBackendByKey("background_session_timeout", "86400").AsLong;
		this._goToBackgroundTSRestart = GameData.Instance.GetGlobalBackendByKey("background_session_timeout_enabled", "false").AsBool;
	}

	// Token: 0x0600675C RID: 26460 RVA: 0x001E4778 File Offset: 0x001E2978
	private void InitializeVideoAdManager()
	{
		if (this.VideoAdMgr.IsSDKLoaded)
		{
			return;
		}
		this.VideoAdMgr.Init(false, false, GameData.Instance.GetVideoAdsData().Enable, "39905", this.HttpManager.SPLogin.UserId.ToString(), "c4bd0e1948fb8f1f2d8df2e6b8723fda");
		UserState.LifeLostEvent += this.VideoAdMgr.UserStateLifeLost;
	}

	// Token: 0x0600675D RID: 26461 RVA: 0x001E47EC File Offset: 0x001E29EC
	private void InitRemoteNotifications()
	{
		this.Notification.RegisterForRemote();
	}

	// Token: 0x0600675E RID: 26462 RVA: 0x001E47FC File Offset: 0x001E29FC
	public void OnLoginNewUserDelegate(Attr data)
	{
		if (this.HttpManager.SPLogin.GenericData != null)
		{
			PlayerPrefs.SetString("user_importance", this.HttpManager.SPLogin.GenericData.UserImportance);
		}
	}

	// Token: 0x0600675F RID: 26463 RVA: 0x001E4840 File Offset: 0x001E2A40
	private void OnNewLinkAccepted()
	{
		this.OnLinkCommandQueue();
		this.OnLinkAnalytics();
	}

	// Token: 0x06006760 RID: 26464 RVA: 0x001E4850 File Offset: 0x001E2A50
	private void OnLinkCommandQueue()
	{
		this.CommandQueue.Send(null);
		this.CommandQueue.Reset();
		this.CommandQueue.Stop();
	}

	// Token: 0x06006761 RID: 26465 RVA: 0x001E4880 File Offset: 0x001E2A80
	private void OnLinkAnalytics()
	{
		this.EventTracker.Send();
		this.EventTracker.Reset();
		this.EventTracker.Stop();
	}

	// Token: 0x06006762 RID: 26466 RVA: 0x001E48B0 File Offset: 0x001E2AB0
	public void AllowSync(bool enable)
	{
		UserState.SyncEnabled = enable;
	}

	// Token: 0x06006763 RID: 26467 RVA: 0x001E48B8 File Offset: 0x001E2AB8
	private void OnDestroy()
	{
		this.StopLocalizationManager();
		this.HttpManager.UnRegisterToLoginNewUserEvent(new LoginNewUserDelegate(this.OnLoginNewUserDelegate));
	}

	// Token: 0x06006764 RID: 26468 RVA: 0x001E48D8 File Offset: 0x001E2AD8
	private void StopLocalizationManager()
	{
		if (this.LocalizationManager != null)
		{
			this.LocalizationManager.Dispose();
			this.LocalizationManager = null;
		}
	}

	// Token: 0x06006765 RID: 26469 RVA: 0x001E4904 File Offset: 0x001E2B04
	public void OnCommandError(PopUpEffectInformation.TypeInformation info = PopUpEffectInformation.TypeInformation.NoConnectionToServer)
	{
		this.CommandErrorFlag = true;
		TutorialManager.Instance.CancelTutorial();
		ExternalPlatformPopupManager.Instance.CommandErrorResult += this.OnPressOkCommandResponse;
		this.CommandQueue.Stop();
		this.EventTracker.Stop();
		ExternalPlatformPopupManager.Instance.ShowPopUpConnection(info);
	}

	// Token: 0x06006766 RID: 26470 RVA: 0x001E495C File Offset: 0x001E2B5C
	private void OnPressOkCommandResponse(object sender, CommandErrorResult commandResult)
	{
		ExternalPlatformPopupManager.Instance.CommandErrorResult -= this.OnPressOkCommandResponse;
		this.RestartApp();
	}

	// Token: 0x06006767 RID: 26471 RVA: 0x001E497C File Offset: 0x001E2B7C
	public void RestartApp()
	{
		if (!this.GameLoaded)
		{
			return;
		}
		TutorialManager.Instance.CancelTutorial();
		this.CommandQueue.Stop();
		this.CommandQueue.Reset();
		this.EventTracker.Stop();
		this.EventTracker.Reset();
		this.HttpManager.Reset();
		this.CrossPromotion.OnGameWillRestart();
		this.HttpManager.Login();
		this.Reset();
		this.LoadingManager.LoadLevel("LoginScene");
		this.CommandErrorFlag = false;
		this.GameLoaded = false;
	}

	// Token: 0x06006768 RID: 26472 RVA: 0x001E4A10 File Offset: 0x001E2C10
	public void Reset()
	{
		GameData.Instance.GameMode = GAMEMODE.NONE;
		SharedDataDragon.Instance.Reset();
		Time.timeScale = 1f;
	}

	// Token: 0x06006769 RID: 26473 RVA: 0x001E4A34 File Offset: 0x001E2C34
	public void LoadInitScreen(bool reset = false)
	{
		if (!this.GameLoaded)
		{
			return;
		}
		if (reset)
		{
			this.Reset();
		}
		if (GameData.IsCampaignMode(GameData.Instance.GameMode))
		{
			CampaignPhaseData currentCampaign = GameData.Instance.GetCurrentCampaign();
			if (currentCampaign != null)
			{
				TextureReferenceController.Instance.DownloadTexture(DownloadManager.Instance.GetDefinititionImage(currentCampaign.Image), null, null);
			}
		}
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToUIController();
		}
		this.LoadingManager.LoadLevel("InitScreen");
	}

	// Token: 0x040058F6 RID: 22774
	public static string PlayerPrefVersionKey = "ActualVersionTimestamp";

	// Token: 0x040058F7 RID: 22775
	private static ServiceLocator _instance;

	// Token: 0x040058F8 RID: 22776
	public bool CommandErrorFlag;

	// Token: 0x040058F9 RID: 22777
	private bool _loaded;

	// Token: 0x040058FA RID: 22778
	private bool _goToBackgroundTSRestart;

	// Token: 0x040058FB RID: 22779
	private long _goToBackgroundTS;

	// Token: 0x040058FC RID: 22780
	private long _goToBackgroundTSOffset;
}
