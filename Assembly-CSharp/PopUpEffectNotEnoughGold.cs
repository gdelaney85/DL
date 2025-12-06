using System;
using UnityEngine;

// Token: 0x02000D18 RID: 3352
public class PopUpEffectNotEnoughGold : ViewController
{
	// Token: 0x17000B44 RID: 2884
	// (get) Token: 0x06006348 RID: 25416 RVA: 0x001D0574 File Offset: 0x001CE774
	// (set) Token: 0x06006349 RID: 25417 RVA: 0x001D057C File Offset: 0x001CE77C
	public OfferData.TransactionType Trigger { get; set; }

	// Token: 0x17000B45 RID: 2885
	// (get) Token: 0x0600634A RID: 25418 RVA: 0x001D0588 File Offset: 0x001CE788
	// (set) Token: 0x0600634B RID: 25419 RVA: 0x001D0590 File Offset: 0x001CE790
	public int ResourcesMissing { get; set; }

	// Token: 0x0600634C RID: 25420 RVA: 0x001D059C File Offset: 0x001CE79C
	public static PopUpEffectNotEnoughGold Create()
	{
		GameObject original = Resources.Load("Popups/PopupNotEnoughGold") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopUpEffectNotEnoughGold component = gameObject.GetComponent<PopUpEffectNotEnoughGold>();
		component.Init();
		ProxyPadController.Instance.PadNavigation.LoadPopUp(KScreenNavigationUI.kPopUpNoCoins, true);
		return component;
	}

	// Token: 0x0600634D RID: 25421 RVA: 0x001D05E4 File Offset: 0x001CE7E4
	public override void Init()
	{
		base.Init();
		int asInt = GameData.Instance.GetGlobalGachaByKey("level_to_unlock_free_gacha", "0").AsInt;
		this._levelCompleteGifts = GameData.Instance.GetAnyLevelById(GAMEMODE.EPISODE, asInt);
		VideoAdsData videoAdsData = GameData.Instance.GetVideoAdsData();
		if (videoAdsData != null)
		{
			int minLevelIdResourceRequired = videoAdsData.MinLevelIdResourceRequired;
			this._levelCompleteVideos = GameData.Instance.GetAnyLevelById(GAMEMODE.EPISODE, minLevelIdResourceRequired);
		}
		this._gameModeUserState = UserState.Instance.GetGameModeUserState(GAMEMODE.MICRO_SERIES);
		this.ShowGachaButton();
		this.ShowVideoButton();
		this.ShowFastButton();
		this.ShowShopBadge();
	}

	// Token: 0x0600634E RID: 25422 RVA: 0x001D0678 File Offset: 0x001CE878
	private void ShowShopBadge()
	{
		this.ShopIcon.SetActive(!GameData.Instance.IsGoldIAPOfferActive());
		this.ShopIconWithBadge.SetActive(GameData.Instance.IsGoldIAPOfferActive());
	}

	// Token: 0x0600634F RID: 25423 RVA: 0x001D06B4 File Offset: 0x001CE8B4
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

	// Token: 0x06006350 RID: 25424 RVA: 0x001D07A0 File Offset: 0x001CE9A0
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

	// Token: 0x06006351 RID: 25425 RVA: 0x001D08A0 File Offset: 0x001CEAA0
	private void ShowVideoButton()
	{
		if (ServiceLocator.Instance.VideoAdMgr.IsEnabled() && ServiceLocator.Instance.VideoAdMgr.ShowVideoAdRewardAccesors)
		{
			if (ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardResourceAvaliable())
			{
				this.ButtonVideoOn.SetActive(true);
				this.ButtonVideoOff.SetActive(false);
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

	// Token: 0x06006352 RID: 25426 RVA: 0x001D09AC File Offset: 0x001CEBAC
	public void OpenShop()
	{
		EventTrackerHelper.NoMoreGoldPopupClose("Store", this.Trigger.ToString(), this.ResourcesMissing);
		NodemapScenesController.Instance.commonElementsObj.OpenShopGold();
		UIController.Instance.PopUntil(POPUP_TYPE.BASE);
	}

	// Token: 0x06006353 RID: 25427 RVA: 0x001D09F4 File Offset: 0x001CEBF4
	public void OpenGacha()
	{
		EventTrackerHelper.NoMoreGoldPopupClose("Gacha", this.Trigger.ToString(), this.ResourcesMissing);
		NodemapScenesController.Instance.commonElementsObj.OpenGachaMain("not_enough_gold_popup");
	}

	// Token: 0x06006354 RID: 25428 RVA: 0x001D0A38 File Offset: 0x001CEC38
	public void OpenFastTrack()
	{
		EventTrackerHelper.NoMoreGoldPopupClose("QuickPlay", this.Trigger.ToString(), this.ResourcesMissing);
		NodemapScenesController.Instance.OpenMode(GAMEMODE.MICRO_SERIES, this.ButtonFastOn.transform);
	}

	// Token: 0x06006355 RID: 25429 RVA: 0x001D0A7C File Offset: 0x001CEC7C
	public void OnVideoAdPressed()
	{
		if (ServiceLocator.Instance.VideoAdMgr.IsRewardedVideoAvailable())
		{
			this.ShowVideoAd();
		}
		else
		{
			this.ShowPrepareVideoAd();
		}
	}

	// Token: 0x06006356 RID: 25430 RVA: 0x001D0AB0 File Offset: 0x001CECB0
	private void ShowVideoAd()
	{
		ServiceLocator.Instance.VideoAdMgr.ShowRewardedVideoResource("NodemapIcon");
		EventTrackerHelper.NoMoreGoldPopupClose("VideoAds", this.Trigger.ToString(), this.ResourcesMissing);
		this.OnClose();
	}

	// Token: 0x06006357 RID: 25431 RVA: 0x001D0AF8 File Offset: 0x001CECF8
	private void ShowPrepareVideoAd()
	{
		this.UnlockElement(false);
		ServiceLocator.Instance.VideoAdMgr.RequestRewardedVideo();
		ServiceLocator.Instance.VideoAdMgr.RegisterOnAdAvailable(new Action(this.ShowVideoAd));
	}

	// Token: 0x06006358 RID: 25432 RVA: 0x001D0B38 File Offset: 0x001CED38
	private void UnlockElement(bool enabled)
	{
		base.updateColliders(enabled, this.ButtonVideoOn.transform);
		this.VideoAdsLoadingObj.SetActive(!enabled);
	}

	// Token: 0x06006359 RID: 25433 RVA: 0x001D0B5C File Offset: 0x001CED5C
	public void OnPressCloseButton()
	{
		EventTrackerHelper.NoMoreGoldPopupClose("Close_popup", this.Trigger.ToString(), this.ResourcesMissing);
		this.OnClose();
	}

	// Token: 0x0600635A RID: 25434 RVA: 0x001D0B90 File Offset: 0x001CED90
	public override void OnClose()
	{
		ServiceLocator.Instance.VideoAdMgr.UnregisterOnAdAvailable(new Action(this.ShowVideoAd));
		ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
		base.OnClose();
	}

	// Token: 0x0600635B RID: 25435 RVA: 0x001D0BD0 File Offset: 0x001CEDD0
	private void LateUpdate()
	{
		this.ShowGachaButton();
		this.ShowVideoButton();
		this.ShowFastButton();
		this.ShowShopBadge();
	}

	// Token: 0x040054D8 RID: 21720
	public GameObject ButtonVideoOn;

	// Token: 0x040054D9 RID: 21721
	public GameObject ButtonVideoOff;

	// Token: 0x040054DA RID: 21722
	public GameObject ButtonGiftOn;

	// Token: 0x040054DB RID: 21723
	public GameObject ButtonGiftOff;

	// Token: 0x040054DC RID: 21724
	public GameObject ButtonFastOn;

	// Token: 0x040054DD RID: 21725
	public GameObject ButtonFastOff;

	// Token: 0x040054DE RID: 21726
	public GameObject VideoAdsLoadingObj;

	// Token: 0x040054DF RID: 21727
	public UILabel LabelVideoOff;

	// Token: 0x040054E0 RID: 21728
	public UILabel LabelGiftOff;

	// Token: 0x040054E1 RID: 21729
	public UILabel LabelFastOff;

	// Token: 0x040054E2 RID: 21730
	public GameObject ShopIcon;

	// Token: 0x040054E3 RID: 21731
	public GameObject ShopIconWithBadge;

	// Token: 0x040054E4 RID: 21732
	private LevelData _levelCompleteGifts;

	// Token: 0x040054E5 RID: 21733
	private LevelData _levelCompleteVideos;

	// Token: 0x040054E6 RID: 21734
	private GameModeUserState _gameModeUserState;
}
