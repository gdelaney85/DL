using System;
using UnityEngine;

// Token: 0x02000D19 RID: 3353
public class PopUpEffectNotEnoughItems : ViewController
{
	// Token: 0x17000B46 RID: 2886
	// (get) Token: 0x0600635D RID: 25437 RVA: 0x001D0BF4 File Offset: 0x001CEDF4
	// (set) Token: 0x0600635E RID: 25438 RVA: 0x001D0BFC File Offset: 0x001CEDFC
	public OfferData.TransactionType Trigger { get; set; }

	// Token: 0x17000B47 RID: 2887
	// (get) Token: 0x0600635F RID: 25439 RVA: 0x001D0C08 File Offset: 0x001CEE08
	// (set) Token: 0x06006360 RID: 25440 RVA: 0x001D0C10 File Offset: 0x001CEE10
	public int ResourcesMissing { get; set; }

	// Token: 0x06006361 RID: 25441 RVA: 0x001D0C1C File Offset: 0x001CEE1C
	public static PopUpEffectNotEnoughItems Create()
	{
		GameObject original = Resources.Load("Popups/PopupNotEnough") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopUpEffectNotEnoughItems component = gameObject.GetComponent<PopUpEffectNotEnoughItems>();
		component.Init();
		ProxyPadController.Instance.PadNavigation.LoadPopUp(KScreenNavigationUI.kPopUpNotEnoughItem, true);
		return component;
	}

	// Token: 0x06006362 RID: 25442 RVA: 0x001D0C64 File Offset: 0x001CEE64
	public override void Init()
	{
		base.Init();
		this.ShopIcon.SetActive(!GameData.Instance.IsGemsIAPOfferActive());
		this.ShopIconWithBadge.SetActive(GameData.Instance.IsGemsIAPOfferActive());
		int asInt = GameData.Instance.GetGlobalGachaByKey("level_to_unlock_free_gacha", "0").AsInt;
		this._levelCompleteGifts = GameData.Instance.GetAnyLevelById(GAMEMODE.EPISODE, asInt);
		VideoAdsData videoAdsData = GameData.Instance.GetVideoAdsData();
		if (videoAdsData != null)
		{
			int minLevelIdResourceRequired = videoAdsData.MinLevelIdResourceRequired;
			this._levelCompleteVideos = GameData.Instance.GetAnyLevelById(GAMEMODE.EPISODE, minLevelIdResourceRequired);
		}
		this._isOfferWallActivated = GameData.Instance.IsOfferWallEnabled();
		this._gameModeUserState = UserState.Instance.GetGameModeUserState(GAMEMODE.MICRO_SERIES);
		this.ShowGachaButton();
		this.ShowVideoButton();
		this.ShowFastButton();
		this.ShowShopBadge();
	}

	// Token: 0x06006363 RID: 25443 RVA: 0x001D0D34 File Offset: 0x001CEF34
	private void ShowShopBadge()
	{
		this.ShopIcon.SetActive(!GameData.Instance.IsGemsIAPOfferActive());
		this.ShopIconWithBadge.SetActive(GameData.Instance.IsGemsIAPOfferActive());
	}

	// Token: 0x06006364 RID: 25444 RVA: 0x001D0D70 File Offset: 0x001CEF70
	private void ShowGachaButton()
	{
		if (UserState.Instance.FreeGachaIsUnlocked)
		{
			if (UserState.Instance.FreeGachaAvailable)
			{
				this.ButtonGiftOn.SetActive(true);
				this.ButtonGiftOff.SetActive(false);
			}
			else
			{
				this.ButtonGiftOn.SetActive(false);
				this.ButtonGiftOff.SetActive(true);
				this.LabelGiftOff.SetKey("tid_gatcha_cooldown_free__gift", false, new string[]
				{
					PrototypeHelper.FormatTimeHourMinSec(UserState.Instance.FreeGachaAvailableTimeLeft)
				});
			}
		}
		else
		{
			this.ButtonGiftOn.SetActive(false);
			this.ButtonGiftOff.SetActive(true);
			this.LabelGiftOff.SetKey("tid_popup_not_enought_complete", false, new string[]
			{
				this._levelCompleteGifts.lvlworld.ToString(),
				this._levelCompleteGifts.NodeId.ToString()
			});
		}
	}

	// Token: 0x06006365 RID: 25445 RVA: 0x001D0E5C File Offset: 0x001CF05C
	private void ShowVideoButton()
	{
		if (this._isOfferWallActivated)
		{
			this.ButtonVideoOn.SetActive(true);
			this.ButtonVideoOff.SetActive(false);
			this.LabelVideo.SetKey("tid_popup_wall_offer_title", false);
			this.LabelVideoOn.SetKey("tid_videoadcard_offerwall_button", false);
			return;
		}
		if (ServiceLocator.Instance.VideoAdMgr.IsEnabled() && ServiceLocator.Instance.VideoAdMgr.ShowVideoAdRewardAccesors)
		{
			if (ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardResourceAvaliable())
			{
				this.ButtonVideoOn.SetActive(true);
				this.ButtonVideoOff.SetActive(false);
				this.LabelVideo.SetKey("tid_nodemap_videoads", false);
				this.LabelVideoOn.SetKey("tid_nodemap_videoads", false);
			}
			else
			{
				this.ButtonVideoOn.SetActive(false);
				this.ButtonVideoOff.SetActive(true);
				this.LabelVideoOff.SetKey("tid_gatcha_cooldown_free__gift", false, new string[]
				{
					PrototypeHelper.FormatTimeHourMinSec(ServiceLocator.Instance.VideoAdMgr.VideoAdRewardResourceTimeLeft())
				});
			}
		}
		else
		{
			this.ButtonVideoOn.SetActive(false);
			this.ButtonVideoOff.SetActive(true);
			this.LabelVideoOff.SetKey("tid_popup_not_enought_complete", false, new string[]
			{
				this._levelCompleteVideos.lvlworld.ToString(),
				this._levelCompleteVideos.NodeId.ToString()
			});
		}
	}

	// Token: 0x06006366 RID: 25446 RVA: 0x001D0FD0 File Offset: 0x001CF1D0
	private void ShowFastButton()
	{
		if (this._gameModeUserState.IsUnlocked && UserState.Instance.Lives > 0)
		{
			this.ButtonFastOn.SetActive(true);
			this.ButtonFastOff.SetActive(false);
		}
		else
		{
			this.ButtonFastOn.SetActive(false);
			this.ButtonFastOff.SetActive(true);
			if (!this._gameModeUserState.IsUnlocked)
			{
				this.LabelFastOff.SetKey("tid_popup_not_enought_complete", false, new string[]
				{
					this._levelCompleteVideos.lvlworld.ToString(),
					this._levelCompleteVideos.NodeId.ToString()
				});
			}
			else
			{
				this.LabelFastOff.SetKey("tid_initScreen_title_MP_MICRO_SERIES", false, new string[]
				{
					this._levelCompleteVideos.lvlworld.ToString(),
					this._levelCompleteVideos.NodeId.ToString()
				});
			}
		}
	}

	// Token: 0x06006367 RID: 25447 RVA: 0x001D10D0 File Offset: 0x001CF2D0
	public void OpenShop()
	{
		EventTrackerHelper.NoMoreGemsPopupClose("Store", this.Trigger.ToString(), this.ResourcesMissing);
		NodemapScenesController.Instance.commonElementsObj.OpenShopGems();
		UIController.Instance.PopUntil(POPUP_TYPE.BASE);
	}

	// Token: 0x06006368 RID: 25448 RVA: 0x001D1118 File Offset: 0x001CF318
	public void OpenGacha()
	{
		EventTrackerHelper.NoMoreGemsPopupClose("Gacha", this.Trigger.ToString(), this.ResourcesMissing);
		NodemapScenesController.Instance.commonElementsObj.OpenGachaMain("not_enough_gems_popup");
	}

	// Token: 0x06006369 RID: 25449 RVA: 0x001D115C File Offset: 0x001CF35C
	public void OpenFastTrack()
	{
		EventTrackerHelper.NoMoreGemsPopupClose("QuickPlay", this.Trigger.ToString(), this.ResourcesMissing);
		NodemapScenesController.Instance.OpenMode(GAMEMODE.MICRO_SERIES, this.ButtonFastOn.transform);
	}

	// Token: 0x0600636A RID: 25450 RVA: 0x001D11A0 File Offset: 0x001CF3A0
	public void OnVideoAdPressed()
	{
		if (this._isOfferWallActivated)
		{
			PopupWatchVideoAdOrOfferWall popupWatchVideoAdOrOfferWall = (PopupWatchVideoAdOrOfferWall)UIController.Instance.Push(POPUP_TYPE.VIDEOAD_OFFERWALL, true);
			popupWatchVideoAdOrOfferWall.Source = "not_enough_gems_popup";
			EventTrackerHelper.NoMoreGemsPopupClose("FreeGems", this.Trigger.ToString(), this.ResourcesMissing);
			return;
		}
		if (ServiceLocator.Instance.VideoAdMgr.IsRewardedVideoAvailable())
		{
			this.ShowVideoAd();
		}
		else
		{
			this.ShowPrepareVideoAd();
		}
	}

	// Token: 0x0600636B RID: 25451 RVA: 0x001D121C File Offset: 0x001CF41C
	private void ShowVideoAd()
	{
		ServiceLocator.Instance.VideoAdMgr.ShowRewardedVideoResource("NodemapIcon");
		EventTrackerHelper.NoMoreGemsPopupClose("VideoAds", this.Trigger.ToString(), this.ResourcesMissing);
		this.OnClose();
	}

	// Token: 0x0600636C RID: 25452 RVA: 0x001D1264 File Offset: 0x001CF464
	private void ShowPrepareVideoAd()
	{
		this.UnlockElement(false);
		ServiceLocator.Instance.VideoAdMgr.RequestRewardedVideo();
		ServiceLocator.Instance.VideoAdMgr.RegisterOnAdAvailable(new Action(this.ShowVideoAd));
	}

	// Token: 0x0600636D RID: 25453 RVA: 0x001D12A4 File Offset: 0x001CF4A4
	private void UnlockElement(bool enabled)
	{
		base.updateColliders(enabled, this.ButtonVideoOn.transform);
		this.VideoAdsLoadingObj.SetActive(!enabled);
	}

	// Token: 0x0600636E RID: 25454 RVA: 0x001D12C8 File Offset: 0x001CF4C8
	public void OnPressCloseButton()
	{
		EventTrackerHelper.NoMoreGemsPopupClose("Close_popup", this.Trigger.ToString(), this.ResourcesMissing);
		this.OnClose();
	}

	// Token: 0x0600636F RID: 25455 RVA: 0x001D12FC File Offset: 0x001CF4FC
	public override void OnClose()
	{
		ServiceLocator.Instance.VideoAdMgr.UnregisterOnAdAvailable(new Action(this.ShowVideoAd));
		ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
		base.OnClose();
	}

	// Token: 0x06006370 RID: 25456 RVA: 0x001D133C File Offset: 0x001CF53C
	private void LateUpdate()
	{
		this.ShowGachaButton();
		this.ShowVideoButton();
		this.ShowFastButton();
		this.ShowShopBadge();
	}

	// Token: 0x040054E9 RID: 21737
	public GameObject ButtonVideoOn;

	// Token: 0x040054EA RID: 21738
	public GameObject ButtonVideoOff;

	// Token: 0x040054EB RID: 21739
	public GameObject ButtonGiftOn;

	// Token: 0x040054EC RID: 21740
	public GameObject ButtonGiftOff;

	// Token: 0x040054ED RID: 21741
	public GameObject ButtonFastOn;

	// Token: 0x040054EE RID: 21742
	public GameObject ButtonFastOff;

	// Token: 0x040054EF RID: 21743
	public GameObject VideoAdsLoadingObj;

	// Token: 0x040054F0 RID: 21744
	public UILabel LabelVideo;

	// Token: 0x040054F1 RID: 21745
	public UILabel LabelVideoOn;

	// Token: 0x040054F2 RID: 21746
	public UILabel LabelVideoOff;

	// Token: 0x040054F3 RID: 21747
	public UILabel LabelGiftOff;

	// Token: 0x040054F4 RID: 21748
	public UILabel LabelFastOff;

	// Token: 0x040054F5 RID: 21749
	public GameObject ShopIcon;

	// Token: 0x040054F6 RID: 21750
	public GameObject ShopIconWithBadge;

	// Token: 0x040054F7 RID: 21751
	private LevelData _levelCompleteGifts;

	// Token: 0x040054F8 RID: 21752
	private LevelData _levelCompleteVideos;

	// Token: 0x040054F9 RID: 21753
	private GameModeUserState _gameModeUserState;

	// Token: 0x040054FA RID: 21754
	private bool _isOfferWallActivated;
}
