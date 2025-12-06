using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using SocialPoint.AppEvents;
using SocialPoint.Attributes;
using SocialPoint.Base;
using UnityEngine;

// Token: 0x02000AD5 RID: 2773
public class NodemapScenesController : MonoBehaviour
{
	// Token: 0x17000903 RID: 2307
	// (get) Token: 0x060051E9 RID: 20969 RVA: 0x00179CE0 File Offset: 0x00177EE0
	public static NodemapScenesController Instance
	{
		get
		{
			if (NodemapScenesController.instance == null)
			{
				NodemapScenesController.instance = UnityEngine.Object.FindObjectOfType<NodemapScenesController>();
			}
			return NodemapScenesController.instance;
		}
	}

	// Token: 0x060051EA RID: 20970 RVA: 0x00179D04 File Offset: 0x00177F04
	private ScreenController InitializeObj(string id)
	{
		GameObject gameObject = Resources.Load(id) as GameObject;
		gameObject.SetActive(false);
		gameObject = NGUITools.AddChild(base.gameObject, gameObject);
		return gameObject.GetComponent<ScreenController>();
	}

	// Token: 0x17000904 RID: 2308
	// (get) Token: 0x060051EB RID: 20971 RVA: 0x00179D38 File Offset: 0x00177F38
	public NodeMapGUIController NodeMapGUI
	{
		get
		{
			if (this._nodeMapGUI == null)
			{
				this._nodeMapGUI = (this.InitializeObj("NodeMapGUI") as NodeMapGUIController);
			}
			return this._nodeMapGUI;
		}
	}

	// Token: 0x17000905 RID: 2309
	// (get) Token: 0x060051EC RID: 20972 RVA: 0x00179D68 File Offset: 0x00177F68
	public bool MultiplayerIsValid
	{
		get
		{
			return this._multiPlayerRankingUI != null;
		}
	}

	// Token: 0x17000906 RID: 2310
	// (get) Token: 0x060051ED RID: 20973 RVA: 0x00179D78 File Offset: 0x00177F78
	public MultiplayerTournamentController MultiPlayerRankingUI
	{
		get
		{
			if (this._multiPlayerRankingUI == null)
			{
				this._multiPlayerRankingUI = (this.InitializeObj("MultiplayerTournamentUI") as MultiplayerTournamentController);
			}
			return this._multiPlayerRankingUI;
		}
	}

	// Token: 0x17000907 RID: 2311
	// (get) Token: 0x060051EE RID: 20974 RVA: 0x00179DA8 File Offset: 0x00177FA8
	public bool ShopIsValid
	{
		get
		{
			return this._shopFullScreenUI != null;
		}
	}

	// Token: 0x17000908 RID: 2312
	// (get) Token: 0x060051EF RID: 20975 RVA: 0x00179DB8 File Offset: 0x00177FB8
	public FullScreenShop ShopFullScreenUI
	{
		get
		{
			if (this._shopFullScreenUI == null)
			{
				this._shopFullScreenUI = (this.InitializeObj("FullScreenShop") as FullScreenShop);
			}
			return this._shopFullScreenUI;
		}
	}

	// Token: 0x17000909 RID: 2313
	// (get) Token: 0x060051F0 RID: 20976 RVA: 0x00179DE8 File Offset: 0x00177FE8
	public bool DragonUpgradeIsValid
	{
		get
		{
			return this._dragonUpgradeScreenUI != null;
		}
	}

	// Token: 0x1700090A RID: 2314
	// (get) Token: 0x060051F1 RID: 20977 RVA: 0x00179DF8 File Offset: 0x00177FF8
	public FullScreenDragonUpgrade DragonUpgradeScreenUI
	{
		get
		{
			if (this._dragonUpgradeScreenUI == null)
			{
				this._dragonUpgradeScreenUI = (this.InitializeObj("FullScreenDragonUpgrade") as FullScreenDragonUpgrade);
			}
			return this._dragonUpgradeScreenUI;
		}
	}

	// Token: 0x1700090B RID: 2315
	// (get) Token: 0x060051F2 RID: 20978 RVA: 0x00179E28 File Offset: 0x00178028
	public bool GachaIsValid
	{
		get
		{
			return this._gachaFullScreenUI != null;
		}
	}

	// Token: 0x1700090C RID: 2316
	// (get) Token: 0x060051F3 RID: 20979 RVA: 0x00179E38 File Offset: 0x00178038
	public PopUpEffectGacha GachaFullScreenUI
	{
		get
		{
			if (this._gachaFullScreenUI == null)
			{
				this._gachaFullScreenUI = (this.InitializeObj("FullScreenGacha") as PopUpEffectGacha);
			}
			return this._gachaFullScreenUI;
		}
	}

	// Token: 0x1700090D RID: 2317
	// (get) Token: 0x060051F4 RID: 20980 RVA: 0x00179E68 File Offset: 0x00178068
	public bool RankingIsValid
	{
		get
		{
			return this._rankingFullScreenUI != null;
		}
	}

	// Token: 0x1700090E RID: 2318
	// (get) Token: 0x060051F5 RID: 20981 RVA: 0x00179E78 File Offset: 0x00178078
	public FullScreenRanking RankingFullScreenUI
	{
		get
		{
			if (this._rankingFullScreenUI == null)
			{
				this._rankingFullScreenUI = (this.InitializeObj("FullScreenRanking") as FullScreenRanking);
			}
			return this._rankingFullScreenUI;
		}
	}

	// Token: 0x1700090F RID: 2319
	// (get) Token: 0x060051F6 RID: 20982 RVA: 0x00179EA8 File Offset: 0x001780A8
	// (set) Token: 0x060051F7 RID: 20983 RVA: 0x00179EB0 File Offset: 0x001780B0
	public bool AutoShownPopup
	{
		get
		{
			return this._autoShownPopup;
		}
		private set
		{
			this._autoShownPopup = value;
		}
	}

	// Token: 0x060051F8 RID: 20984 RVA: 0x00179EBC File Offset: 0x001780BC
	private void Awake()
	{
		EventTrackerHelper.LoginStep("1005");
		EventTrackerHelper.ClearLoginStepSessionUID();
		RenderData.ProcessConfigQualitySettings();
	}

	// Token: 0x060051F9 RID: 20985 RVA: 0x00179ED4 File Offset: 0x001780D4
	private bool PriorityPopup_CrossPromo_CanShow(NodemapScenesController.OnEvent onEvent)
	{
		return ServiceLocator.Instance.CrossPromotion.CanOpenPopup();
	}

	// Token: 0x060051FA RID: 20986 RVA: 0x00179EE8 File Offset: 0x001780E8
	private void PriorityPopup_CrossPromo_DoShow()
	{
		ServiceLocator.Instance.CrossPromotion.StartCrossPromo();
	}

	// Token: 0x060051FB RID: 20987 RVA: 0x00179EFC File Offset: 0x001780FC
	private bool PriorityPopup_Rate_CanShow(NodemapScenesController.OnEvent onEvent)
	{
		return SharedDataDragon.Instance.CanRateApp();
	}

	// Token: 0x060051FC RID: 20988 RVA: 0x00179F08 File Offset: 0x00178108
	private void PriorityPopup_Rate_DoShow()
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowRatePopup();
	}

	// Token: 0x060051FD RID: 20989 RVA: 0x00179F1C File Offset: 0x0017811C
	private bool PriorityPopup_FacebookGift_CanShow(NodemapScenesController.OnEvent onEvent)
	{
		bool flag = SharedDataDragon.Instance.CanRecommendFacebookConnect();
		bool flag2 = GameData.Instance.GameMode != GAMEMODE.EPISODE || (onEvent != null && onEvent.getType() == NodemapScenesController.OnEvent.Type.AfterPlayLose);
		return flag && flag2 && UserState.Instance.HasNoLives;
	}

	// Token: 0x060051FE RID: 20990 RVA: 0x00179F74 File Offset: 0x00178174
	private void PriorityPopup_FacebookGift_DoShow()
	{
		UserState.Instance.ShowFacebookGift(PopupFacebookGiftController.Mode.Recommendation);
	}

	// Token: 0x060051FF RID: 20991 RVA: 0x00179F84 File Offset: 0x00178184
	private bool PriorityPopup_Coppa_CanShow(NodemapScenesController.OnEvent onEvent)
	{
		bool flag = this.IsFirstSessionTutorial();
		return ServiceLocator.Instance.UserAgreementService.CanShowPopup && !flag;
	}

	// Token: 0x06005200 RID: 20992 RVA: 0x00179FB4 File Offset: 0x001781B4
	private void PriorityPopup_Coppa_DoShow()
	{
		ServiceLocator.Instance.UserAgreementService.ShowPriorityPopup();
	}

	// Token: 0x06005201 RID: 20993 RVA: 0x00179FC8 File Offset: 0x001781C8
	private void Start()
	{
		if (this.PriorityPopups == null)
		{
			this.PriorityPopups = new List<NodemapScenesController.PopupShowData>();
			this.PriorityPopups.Add(new NodemapScenesController.PopupShowData(POPUP_TYPE.CROSS_PROMO, new NodemapScenesController.PopupShowData.CanShowDelegate(this.PriorityPopup_CrossPromo_CanShow), new NodemapScenesController.PopupShowData.DoShowDelegate(this.PriorityPopup_CrossPromo_DoShow)));
			this.PriorityPopups.Add(new NodemapScenesController.PopupShowData(POPUP_TYPE.RATE_POPUP, new NodemapScenesController.PopupShowData.CanShowDelegate(this.PriorityPopup_Rate_CanShow), new NodemapScenesController.PopupShowData.DoShowDelegate(this.PriorityPopup_Rate_DoShow)));
			this.PriorityPopups.Add(new NodemapScenesController.PopupShowData(POPUP_TYPE.FACEBOOK_GIFT, new NodemapScenesController.PopupShowData.CanShowDelegate(this.PriorityPopup_FacebookGift_CanShow), new NodemapScenesController.PopupShowData.DoShowDelegate(this.PriorityPopup_FacebookGift_DoShow)));
			this.PriorityPopups.Add(new NodemapScenesController.PopupShowData(POPUP_TYPE.COPPA_POPUP, new NodemapScenesController.PopupShowData.CanShowDelegate(this.PriorityPopup_Coppa_CanShow), new NodemapScenesController.PopupShowData.DoShowDelegate(this.PriorityPopup_Coppa_DoShow)));
		}
		if (!this.NodeMapGUI.gameObject.activeSelf)
		{
		}
		if (!TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL))
		{
			UIController.Instance.HideTopBlockScreen();
		}
		if (UserState.Instance.FirstSession && NodeMapHelper.IsFirstSessionEpisodes() && !this.IsFirstSessionTutorial())
		{
			this._canOpenPopups = false;
			string asString = GameData.Instance.GetGlobalByKey("first_session_tutorial", "0").AsString;
			GameData.Instance.GameMode = GAMEMODE.EPISODE;
			GameData.Instance.CurrentEpisodeId = asString;
			this.OpenCampaign(GameData.Instance.GameMode, asString);
		}
		else if (ServiceLocator.Instance.FirstTimeLoadedLobby && GameData.Instance.GameMode == GAMEMODE.NONE && ServiceLocator.Instance.HttpManager.DailyRewards.Count > 0 && !TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL))
		{
			this._canOpenPopups = false;
			UIController.Instance.Push(POPUP_TYPE.DAILY_BONUS, true);
			this.OpenMode(GameData.Instance.GameMode, null);
		}
		else if (ServiceLocator.Instance.FirstTimeLoadedLobby && GameData.Instance.GameMode == GAMEMODE.NONE && GameData.Instance.GetGlobalGachaByKey("autoopen_free_gacha", "0").AsBool && UserState.Instance.FreeGachaIsUnlocked && UserState.Instance.FreeGachaAvailable)
		{
			this._canOpenPopups = false;
			this.OpenGachaScene("auto");
		}
		else if (GameData.Instance.GameMode == GAMEMODE.EPISODE && !string.IsNullOrEmpty(GameData.Instance.CurrentEpisodeId))
		{
			this.OpenCampaign(GameData.Instance.GameMode, GameData.Instance.CurrentEpisodeId);
		}
		else if (GameData.Instance.GameMode == GAMEMODE.MULTIPLAYER)
		{
			this.OpenMultiplayer(GameData.Instance.GameMode);
		}
		else
		{
			if (this.IsFirstSessionTutorial())
			{
				UIController.Instance.ShowTopBlockScreen();
			}
			this.OpenMode(GameData.Instance.GameMode, null);
		}
		if (SharedDataDragon.Instance.ShouldOpenShop && (GameData.Instance.GameMode != GAMEMODE.EPISODE || string.IsNullOrEmpty(GameData.Instance.CurrentEpisodeId)))
		{
			SharedDataDragon.Instance.ShouldOpenShop = false;
			this.OpenShop();
		}
		this.SendTournamentFinishedCommand(false, false, null, null);
		if (InboxMessageCenter.Instance != null)
		{
			InboxMessageCenter.Instance.ForceGetMessagesFromServer();
		}
		RenderData.ApplySettings(GameData.Instance.GetRenderSettings(), "Menu");
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.UI);
		NodemapScenesController.PopupShowData popupShowData = this.CanShowPopup(NodemapScenesController.pendingEvent);
		if (popupShowData != null)
		{
			popupShowData.doShow();
			this.AutoShownPopup = true;
		}
		NodemapScenesController.pendingEvent = null;
		if (ScreenShotController.IsValid)
		{
			ScreenShotController.Instance.Clear();
		}
		this.EnableMusic();
		ServiceLocator.Instance.FirstTimeLoadedLobby = false;
		InboxMessageCenter.Instance.CanShowNotifications = true;
	}

	// Token: 0x06005202 RID: 20994 RVA: 0x0017A38C File Offset: 0x0017858C
	public bool TryShowPopup(POPUP_TYPE popupType, NodemapScenesController.OnEvent onEvent)
	{
		if (!this._canOpenPopups)
		{
			return false;
		}
		for (int i = 0; i < this.PriorityPopups.Count; i++)
		{
			NodemapScenesController.PopupShowData popupShowData = this.PriorityPopups[i];
			if (popupShowData.popupType == popupType && popupShowData.canShow(onEvent))
			{
				popupShowData.doShow();
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005203 RID: 20995 RVA: 0x0017A3FC File Offset: 0x001785FC
	public NodemapScenesController.PopupShowData CanShowPopup(NodemapScenesController.OnEvent onEvent = null)
	{
		if (!this._canOpenPopups)
		{
			return null;
		}
		for (int i = 0; i < this.PriorityPopups.Count; i++)
		{
			NodemapScenesController.PopupShowData popupShowData = this.PriorityPopups[i];
			if (popupShowData.canShow(onEvent))
			{
				return popupShowData;
			}
		}
		return null;
	}

	// Token: 0x06005204 RID: 20996 RVA: 0x0017A454 File Offset: 0x00178654
	private void EnableMusic()
	{
		MasterAudio.StopAllPlaylists();
		MasterAudio.FadePlaylistToVolume(1f, 0.2f);
		MasterAudio.StartPlaylist("NodeMapPlaylist");
	}

	// Token: 0x06005205 RID: 20997 RVA: 0x0017A474 File Offset: 0x00178674
	public void SendTournamentFinishedCommand(bool join, bool send, Action<Error, AttrDic> okAction, Action errorAction)
	{
		if (UserState.Instance.MultiplayerIsUnlocked())
		{
			CommandHelper.SendTournamentFinished(HttpConnectionManager.Instance.UserId, join, send, UserState.Instance.CurrentDragonID, UserState.Instance.GetCurrentSelectedSkin(), UserState.Instance.GetDragonLevel(UserState.Instance.CurrentDragonID), okAction, errorAction);
		}
	}

	// Token: 0x06005206 RID: 20998 RVA: 0x0017A4CC File Offset: 0x001786CC
	private bool IsFirstSessionTutorial()
	{
		int num = 1;
		return UserState.Instance.ExistTutorial(GameData.Instance.GetTutorialConfigData(TutorialManager.Tutorials.FIRST_SESSION).IdRootTutorial) && UserState.Instance.FirstSession && num == UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial", "0").Value);
	}

	// Token: 0x06005207 RID: 20999 RVA: 0x0017A534 File Offset: 0x00178734
	public void DestroyGachaScene()
	{
		if (this.Gachascene != null)
		{
			UnityEngine.Object.Destroy(this.Gachascene.rootGO);
			this.Gachascene.rootGO = null;
			UnityEngine.Object.Destroy(this.Gachascene);
			this.Gachascene = null;
			LightmapSettings.lightmaps = new LightmapData[0];
			Resources.UnloadUnusedAssets();
			ServiceLocator.Instance.LoadingManager.LoadLevelBc("Init Screen");
			ServiceLocator.Instance.LoadingManager.LoadedLevelBc("Init Screen");
		}
	}

	// Token: 0x06005208 RID: 21000 RVA: 0x0017A5BC File Offset: 0x001787BC
	public void EnterNodemap(string id)
	{
		GameData.Instance.SelectLevelContainerForCurrentGameMode(id);
		CampaignPhaseData campaign = GameData.Instance.GetCampaign(id);
		string imageName = DownloadManager.Instance.GetDefinititionImage(campaign.Image);
		string imageBundle = DownloadManager.Instance.AddBundleSuffix(imageName);
		TextureReferenceController.Instance.DownloadTexture(imageName, delegate
		{
			if (DownloadManager.Instance.IsAssetCached(imageBundle))
			{
				this.ShowLoading(true);
			}
			else
			{
				PopUpDownloading popUpDownloading = UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_LEVEL, true) as PopUpDownloading;
				popUpDownloading.SetAssetDownloaded(imageName);
			}
		}, delegate
		{
			this.EnterNodemap();
			ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(id);
			this.ShowLoading(false);
		});
	}

	// Token: 0x06005209 RID: 21001 RVA: 0x0017A654 File Offset: 0x00178854
	private void EnterNodemap()
	{
		this.staticCamera.gameObject.SetActive(false);
		this.dynamicCamera.gameObject.SetActive(true);
		this.uiHistory.Push(TYPE_UI_SCREEN.NODEMAP);
		NodemapScenesController.currentScreen = TYPE_UI_SCREEN.NODEMAP;
		this.commonElementsObj.SetElementsGivenType();
		UIController.Instance.PushScreen(this.NodeMapGUI);
		if (!TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL))
		{
			if (SharedDataDragon.Instance.ShouldOpenDragonUpgradeFromInGame)
			{
				SharedDataDragon.Instance.ShouldOpenDragonUpgradeFromInGame = false;
				this.OpenUpgradeDragonFromInGame();
			}
			if (SharedDataDragon.Instance.ShouldOpenShop)
			{
				SharedDataDragon.Instance.ShouldOpenShop = false;
				this.OpenShopFromInGame();
			}
		}
	}

	// Token: 0x0600520A RID: 21002 RVA: 0x0017A700 File Offset: 0x00178900
	private TYPE_UI_SCREEN GetScreen(GAMEMODE mode)
	{
		TYPE_UI_SCREEN result;
		if (mode != GAMEMODE.EPISODE)
		{
			if (mode != GAMEMODE.MULTIPLAYER)
			{
				if (mode != GAMEMODE.RANKING)
				{
					result = TYPE_UI_SCREEN.LOBBY;
				}
				else
				{
					result = TYPE_UI_SCREEN.RANKING;
				}
			}
			else
			{
				result = TYPE_UI_SCREEN.MULTIPLAYER;
			}
		}
		else
		{
			result = TYPE_UI_SCREEN.EPISODE;
		}
		return result;
	}

	// Token: 0x0600520B RID: 21003 RVA: 0x0017A74C File Offset: 0x0017894C
	public void SetScreenGivenType(TYPE_UI_SCREEN aType, TYPE_UI_SCREEN previousType)
	{
		this.staticCamera.gameObject.SetActive(aType != TYPE_UI_SCREEN.NODEMAP);
		this.dynamicCamera.gameObject.SetActive(aType == TYPE_UI_SCREEN.NODEMAP);
		this.commonElementsObj.gameObject.SetActive(true);
		this.commonElementsObj.SetElementsGivenType();
		switch (aType)
		{
		case TYPE_UI_SCREEN.LOBBY:
			GameData.Instance.GameMode = GAMEMODE.NONE;
			UIController.Instance.PushScreen(this.InitScreenUI);
			this.SetMode(GameData.Instance.GameMode);
			break;
		case TYPE_UI_SCREEN.SHOP:
			UIController.Instance.PushScreen(this.ShopFullScreenUI);
			break;
		case TYPE_UI_SCREEN.EPISODE:
		case TYPE_UI_SCREEN.PLAY_SET:
		case TYPE_UI_SCREEN.LEGENDARY:
			UIController.Instance.PushScreen(this.InitScreenUI);
			this.SetMode(GameData.Instance.GameMode);
			break;
		case TYPE_UI_SCREEN.MULTIPLAYER:
		case TYPE_UI_SCREEN.MP_TOURNAMENT:
			UIController.Instance.PushScreen(this.MultiPlayerRankingUI);
			break;
		case TYPE_UI_SCREEN.NODEMAP:
			UIController.Instance.PushScreen(this.NodeMapGUI);
			break;
		case TYPE_UI_SCREEN.UPGRADE_DRAGON:
			UIController.Instance.PushScreen(this.DragonUpgradeScreenUI);
			break;
		case TYPE_UI_SCREEN.GACHA_MAIN:
			UIController.Instance.PushScreen(this.GachaFullScreenUI);
			break;
		case TYPE_UI_SCREEN.RANKING:
			EventTrackerHelper.OpenRanking();
			UIController.Instance.PushScreen(this.RankingFullScreenUI);
			break;
		}
	}

	// Token: 0x0600520C RID: 21004 RVA: 0x0017A8B4 File Offset: 0x00178AB4
	private IEnumerator StartMicroSeries(Transform finalHeartPosition)
	{
		if (GameData.Instance.GetGlobalMicroSeriesByKey("need_heart_to_play").AsBool)
		{
			if (UserState.Instance.HasNoLives)
			{
				UIController.Instance.HideTopBlockScreen();
				SharedDataDragon.Instance.nodeMapPopUpController.clickNoMoreLives(null);
			}
			else
			{
				UserState.Instance.LifeLost("QuickPlay");
				if (!GameData.Instance.HeartSpentOnFail)
				{
					this.commonElementsObj.StartLoseHeartAnimation(finalHeartPosition, null);
					yield return new WaitForSeconds(1f);
				}
				UIController.Instance.HideTopBlockScreen();
				ServiceLocator.Instance.LoadingManager.LoadLevel("GUIMicroSeriesScene");
			}
		}
		else
		{
			UIController.Instance.HideTopBlockScreen();
			ServiceLocator.Instance.LoadingManager.LoadLevel("GUIMicroSeriesScene");
		}
		yield break;
	}

	// Token: 0x0600520D RID: 21005 RVA: 0x0017A8E0 File Offset: 0x00178AE0
	public void OnBack(Action callback = null)
	{
		if (this.commonElementsObj != null && this.commonElementsObj.settings != null && this.commonElementsObj.settings.isActive)
		{
			this.commonElementsObj.settings.Toogle(false, callback);
		}
		else if (NodemapScenesController.currentScreen != TYPE_UI_SCREEN.LOBBY)
		{
			NodemapScenesController.Instance.RetrieveFromBack(callback);
		}
		else
		{
			UIController.Instance.LockBackButton();
			ServiceLocator.Instance.AppEvents.QuitGame();
		}
	}

	// Token: 0x0600520E RID: 21006 RVA: 0x0017A974 File Offset: 0x00178B74
	public void RetrieveFromBack(Action callback)
	{
		if (this.uiHistory.Count == 0)
		{
			return;
		}
		TYPE_UI_SCREEN type_UI_SCREEN = this.uiHistory.Pop();
		TYPE_UI_SCREEN type_UI_SCREEN2 = type_UI_SCREEN;
		if (type_UI_SCREEN2 == TYPE_UI_SCREEN.GACHA_MAIN)
		{
			NodemapScenesController.Instance.DestroyGachaScene();
		}
		if (this.uiHistory.Count == 0)
		{
			this.uiHistory.Push(TYPE_UI_SCREEN.LOBBY);
		}
		TYPE_UI_SCREEN type_UI_SCREEN3 = this.uiHistory.Peek();
		NodemapScenesController.currentScreen = type_UI_SCREEN3;
		this.SetScreenGivenType(type_UI_SCREEN3, type_UI_SCREEN);
		if (callback != null)
		{
			callback();
		}
		else if (SharedDataDragon.Instance.OpenPopupPlayOnBack && type_UI_SCREEN3 == TYPE_UI_SCREEN.NODEMAP)
		{
			SharedDataDragon.Instance.OpenPopupPlayOnBack = false;
			UIController.Instance.Push(POPUP_TYPE.PLAY, true);
		}
	}

	// Token: 0x0600520F RID: 21007 RVA: 0x0017AA34 File Offset: 0x00178C34
	public static void GoBackAndClaimProgressiveInvite()
	{
		GameData.Instance.ProgressiveInviteManager.PendingToClaimCardNodes = true;
		NodemapScenesController.Instance.GoBackLobby(true, null);
	}

	// Token: 0x06005210 RID: 21008 RVA: 0x0017AA54 File Offset: 0x00178C54
	public void GoBackLobby(bool reload = false, Action callback = null)
	{
		if (NodemapScenesController.currentScreen != TYPE_UI_SCREEN.LOBBY)
		{
			this.OnBack(delegate
			{
				this.GoBackLobby(false, callback);
			});
		}
		else
		{
			if (reload)
			{
				this.InitScreenUI.ReloadInitScreen();
			}
			if (callback != null)
			{
				callback();
			}
		}
	}

	// Token: 0x06005211 RID: 21009 RVA: 0x0017AAC0 File Offset: 0x00178CC0
	public void SetMode(GAMEMODE mode)
	{
		if (mode == GAMEMODE.NONE || mode == GAMEMODE.EPISODE || mode == GAMEMODE.MULTIPLAYER)
		{
			this.InitScreenUI.SetContentGivenType(this.GetScreen(mode));
		}
	}

	// Token: 0x06005212 RID: 21010 RVA: 0x0017AB08 File Offset: 0x00178D08
	public void OpenMode(GAMEMODE mode, Transform finalHeartPosition = null)
	{
		TYPE_UI_SCREEN screen = this.GetScreen(mode);
		TYPE_UI_SCREEN previousType = TYPE_UI_SCREEN.LOBBY;
		if (mode == GAMEMODE.MICRO_SERIES)
		{
			if (UserState.Instance.GetTimeToResetMicroSerie() <= 0)
			{
				UserState.Instance.RefreshMicroSerieData(false);
			}
			SharedDataDragon.Instance.OpenPopupPlayOnBack = false;
			ProxyPadController.Instance.PadNavigation.DisableFocus();
			ServiceLocator.Instance.SocialPictureReference.ClearTextures();
			base.StartCoroutine(this.StartMicroSeries(finalHeartPosition));
			return;
		}
		if (mode == GAMEMODE.CROSS_PROMO)
		{
			ServiceLocator.Instance.CrossPromotion.CreatePopupCrossPromo();
			return;
		}
		if (mode == GAMEMODE.FACEBOOK)
		{
			EventTrackerHelper.LinkExternalPlatform("lobby_screen", "facebook");
			ServiceLocator.Instance.HttpManager.FacebookLogin(null, true, null, null);
			return;
		}
		if (mode == GAMEMODE.FLASH_OFFER)
		{
			this.ShowLoading(true);
			GameData.Instance.OfferManager.BuyOffer();
			return;
		}
		if (mode == GAMEMODE.SHOP_OFFER_GEMS)
		{
			this.commonElementsObj.OpenShopGems();
			return;
		}
		if (mode == GAMEMODE.SHOP_OFFER_GOLD)
		{
			this.commonElementsObj.OpenShopGold();
			return;
		}
		if (mode == GAMEMODE.RANKING)
		{
			if (GameData.Instance.RankingDeactivated())
			{
				SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.DeactivateRanking);
				return;
			}
		}
		else if (mode == GAMEMODE.MULTIPLAYER && GameData.Instance.MultiplayerDeactivated())
		{
			SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.DeactivateMultiplayer);
			return;
		}
		if (NodemapScenesController.currentScreen != screen)
		{
			if (this.uiHistory.Count > 0)
			{
				previousType = this.uiHistory.Peek();
			}
			this.uiHistory.Push(screen);
		}
		NodemapScenesController.currentScreen = screen;
		GameData.Instance.GameMode = mode;
		this.SetScreenGivenType(screen, previousType);
	}

	// Token: 0x06005213 RID: 21011 RVA: 0x0017ACA8 File Offset: 0x00178EA8
	public void OpenCampaign(GAMEMODE mode, string campaignID)
	{
		this.commonElementsObj.SetElementsGivenType();
		TYPE_UI_SCREEN screen = this.GetScreen(mode);
		this.uiHistory.Push(TYPE_UI_SCREEN.LOBBY);
		this.uiHistory.Push(screen);
		this.EnterNodemap(campaignID);
	}

	// Token: 0x06005214 RID: 21012 RVA: 0x0017ACE8 File Offset: 0x00178EE8
	public void OpenMultiplayer(GAMEMODE mode)
	{
		TYPE_UI_SCREEN screen = this.GetScreen(mode);
		TYPE_UI_SCREEN previousType = TYPE_UI_SCREEN.LOBBY;
		this.uiHistory.Push(TYPE_UI_SCREEN.LOBBY);
		this.uiHistory.Push(screen);
		NodemapScenesController.currentScreen = screen;
		GameData.Instance.GameMode = mode;
		this.SetScreenGivenType(screen, previousType);
	}

	// Token: 0x06005215 RID: 21013 RVA: 0x0017AD30 File Offset: 0x00178F30
	public void OpenShop()
	{
		EventTrackerHelper.OpenShop("icon_tap", string.Empty);
		TYPE_UI_SCREEN type_UI_SCREEN = TYPE_UI_SCREEN.SHOP;
		if (NodemapScenesController.currentScreen != type_UI_SCREEN)
		{
			this.uiHistory.Push(type_UI_SCREEN);
		}
		NodemapScenesController.currentScreen = type_UI_SCREEN;
		this.SetScreenGivenType(type_UI_SCREEN, TYPE_UI_SCREEN.LOBBY);
	}

	// Token: 0x06005216 RID: 21014 RVA: 0x0017AD74 File Offset: 0x00178F74
	public void OpenGachaScene(string from)
	{
		this.OpenGachaFrom = from;
		UIController.Instance.ShowTopBlockScreen();
		base.StartCoroutine(this.LoadGachaScene());
	}

	// Token: 0x06005217 RID: 21015 RVA: 0x0017AD94 File Offset: 0x00178F94
	private IEnumerator LoadGachaScene()
	{
		ServiceLocator.Instance.LoadingManager.LoadLevelBc("gatcha_scene_02");
		ResourceRequest rR = Resources.LoadAsync("GATCHA");
		while (!rR.isDone)
		{
			yield return null;
		}
		UnityEngine.Object.Instantiate(rR.asset);
		yield break;
	}

	// Token: 0x06005218 RID: 21016 RVA: 0x0017ADA8 File Offset: 0x00178FA8
	public void LoadGachaUI()
	{
		UIController.Instance.PopUntil(POPUP_TYPE.BASE);
		TYPE_UI_SCREEN type_UI_SCREEN = TYPE_UI_SCREEN.GACHA_MAIN;
		if (NodemapScenesController.currentScreen != type_UI_SCREEN)
		{
			this.uiHistory.Push(type_UI_SCREEN);
		}
		NodemapScenesController.currentScreen = type_UI_SCREEN;
		this.SetScreenGivenType(type_UI_SCREEN, TYPE_UI_SCREEN.LOBBY);
	}

	// Token: 0x06005219 RID: 21017 RVA: 0x0017ADE8 File Offset: 0x00178FE8
	public void OpenUpgradeDragonFromInGame()
	{
		TYPE_UI_SCREEN type_UI_SCREEN = TYPE_UI_SCREEN.UPGRADE_DRAGON;
		if (NodemapScenesController.currentScreen != type_UI_SCREEN)
		{
			this.uiHistory.Push(type_UI_SCREEN);
		}
		NodemapScenesController.currentScreen = type_UI_SCREEN;
		this.SetScreenGivenType(type_UI_SCREEN, TYPE_UI_SCREEN.LOBBY);
	}

	// Token: 0x0600521A RID: 21018 RVA: 0x0017AE1C File Offset: 0x0017901C
	public void OpenShopFromInGame()
	{
		TYPE_UI_SCREEN type_UI_SCREEN = TYPE_UI_SCREEN.SHOP;
		if (NodemapScenesController.currentScreen != type_UI_SCREEN)
		{
			this.uiHistory.Push(type_UI_SCREEN);
		}
		NodemapScenesController.currentScreen = type_UI_SCREEN;
		this.SetScreenGivenType(type_UI_SCREEN, TYPE_UI_SCREEN.LOBBY);
	}

	// Token: 0x0600521B RID: 21019 RVA: 0x0017AE50 File Offset: 0x00179050
	private void OnDestroy()
	{
		if (TextureReferenceController.IsValid)
		{
			TextureReferenceController.Instance.RemoveCallbacks();
		}
	}

	// Token: 0x0600521C RID: 21020 RVA: 0x0017AE68 File Offset: 0x00179068
	public void OpenUpgradeDragon()
	{
		TYPE_UI_SCREEN type_UI_SCREEN = TYPE_UI_SCREEN.UPGRADE_DRAGON;
		if (NodemapScenesController.currentScreen != type_UI_SCREEN)
		{
			this.uiHistory.Push(type_UI_SCREEN);
		}
		NodemapScenesController.currentScreen = type_UI_SCREEN;
		this.SetScreenGivenType(type_UI_SCREEN, TYPE_UI_SCREEN.LOBBY);
	}

	// Token: 0x0600521D RID: 21021 RVA: 0x0017AE9C File Offset: 0x0017909C
	public void GiftButtonClick()
	{
	}

	// Token: 0x0600521E RID: 21022 RVA: 0x0017AEA0 File Offset: 0x001790A0
	public void GiftEffectFinish()
	{
	}

	// Token: 0x0600521F RID: 21023 RVA: 0x0017AEA4 File Offset: 0x001790A4
	public void ShowTopBar(bool show)
	{
		this.commonElementsObj.ShowTopBar(show, true, true, true, true);
	}

	// Token: 0x06005220 RID: 21024 RVA: 0x0017AEB8 File Offset: 0x001790B8
	public void ShowLoading(bool enable)
	{
		if (this.Loading != null)
		{
			this.Loading.SetActive(enable);
		}
	}

	// Token: 0x0400427D RID: 17021
	private const string renderSettingsProfile = "Menu";

	// Token: 0x0400427E RID: 17022
	private const string firstEpisodeIdKey = "first_session_tutorial";

	// Token: 0x0400427F RID: 17023
	private static NodemapScenesController instance;

	// Token: 0x04004280 RID: 17024
	public InitScreenUIController InitScreenUI;

	// Token: 0x04004281 RID: 17025
	public NodeMapGUIController _nodeMapGUI;

	// Token: 0x04004282 RID: 17026
	private MultiplayerTournamentController _multiPlayerRankingUI;

	// Token: 0x04004283 RID: 17027
	private FullScreenShop _shopFullScreenUI;

	// Token: 0x04004284 RID: 17028
	private FullScreenDragonUpgrade _dragonUpgradeScreenUI;

	// Token: 0x04004285 RID: 17029
	private PopUpEffectGacha _gachaFullScreenUI;

	// Token: 0x04004286 RID: 17030
	private FullScreenRanking _rankingFullScreenUI;

	// Token: 0x04004287 RID: 17031
	[HideInInspector]
	public GachaScene Gachascene;

	// Token: 0x04004288 RID: 17032
	public Camera staticCamera;

	// Token: 0x04004289 RID: 17033
	public Camera dynamicCamera;

	// Token: 0x0400428A RID: 17034
	private Stack<TYPE_UI_SCREEN> uiHistory = new Stack<TYPE_UI_SCREEN>();

	// Token: 0x0400428B RID: 17035
	public static TYPE_UI_SCREEN currentScreen = TYPE_UI_SCREEN.COUNT;

	// Token: 0x0400428C RID: 17036
	public GameObject Loading;

	// Token: 0x0400428D RID: 17037
	public InitCommonUIElementsController commonElementsObj;

	// Token: 0x0400428E RID: 17038
	private List<NodemapScenesController.PopupShowData> PriorityPopups;

	// Token: 0x0400428F RID: 17039
	public string OpenGachaFrom = string.Empty;

	// Token: 0x04004290 RID: 17040
	private bool _canOpenPopups = true;

	// Token: 0x04004291 RID: 17041
	public static NodemapScenesController.OnEvent pendingEvent;

	// Token: 0x04004292 RID: 17042
	private bool _autoShownPopup;

	// Token: 0x02000AD6 RID: 2774
	public class PopupShowData
	{
		// Token: 0x06005221 RID: 21025 RVA: 0x0017AED8 File Offset: 0x001790D8
		public PopupShowData(POPUP_TYPE popupType, NodemapScenesController.PopupShowData.CanShowDelegate canShow, NodemapScenesController.PopupShowData.DoShowDelegate doShow)
		{
			this.popupType = popupType;
			this.canShow = canShow;
			this.doShow = doShow;
		}

		// Token: 0x04004293 RID: 17043
		public NodemapScenesController.PopupShowData.CanShowDelegate canShow;

		// Token: 0x04004294 RID: 17044
		public NodemapScenesController.PopupShowData.DoShowDelegate doShow;

		// Token: 0x04004295 RID: 17045
		public POPUP_TYPE popupType;

		// Token: 0x02000E90 RID: 3728
		// (Invoke) Token: 0x06006FFE RID: 28670
		public delegate bool CanShowDelegate(NodemapScenesController.OnEvent onEvent);

		// Token: 0x02000E91 RID: 3729
		// (Invoke) Token: 0x06007002 RID: 28674
		public delegate void DoShowDelegate();
	}

	// Token: 0x02000AD7 RID: 2775
	public class OnEvent
	{
		// Token: 0x06005222 RID: 21026 RVA: 0x0017AEF8 File Offset: 0x001790F8
		public OnEvent(NodemapScenesController.OnEvent.Type t)
		{
			this._type = t;
		}

		// Token: 0x06005223 RID: 21027 RVA: 0x0017AF08 File Offset: 0x00179108
		public NodemapScenesController.OnEvent.Type getType()
		{
			return this._type;
		}

		// Token: 0x04004296 RID: 17046
		private NodemapScenesController.OnEvent.Type _type;

		// Token: 0x02000AD8 RID: 2776
		public enum Type
		{
			// Token: 0x04004298 RID: 17048
			AfterPlayWin,
			// Token: 0x04004299 RID: 17049
			AfterPlayLose
		}
	}
}
