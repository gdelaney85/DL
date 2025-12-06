using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000D17 RID: 3351
public class PopUpEffectNoLives : ViewController
{
	// Token: 0x06006331 RID: 25393 RVA: 0x001CFDA4 File Offset: 0x001CDFA4
	public static PopUpEffectNoLives Create()
	{
		GameObject original = Resources.Load("Popups/PopupNoLives") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopUpEffectNoLives component = gameObject.GetComponent<PopUpEffectNoLives>();
		component.Init();
		UIController.Instance.RegisterBackButtonToUIController();
		ProxyPadController.Instance.PadNavigation.LoadPopUp(KScreenNavigationUI.kPopUpNoLives, true);
		return component;
	}

	// Token: 0x06006332 RID: 25394 RVA: 0x001CFDF8 File Offset: 0x001CDFF8
	private void Start()
	{
		if (UserState.Instance.GivenFacebookGift)
		{
			this._canAskFriends = true;
		}
	}

	// Token: 0x06006333 RID: 25395 RVA: 0x001CFE10 File Offset: 0x001CE010
	private void OnEnable()
	{
		this._priceForAllLives = (int)GameData.Instance.GetGlobalSettingsByKey("refill_in_gems", 1f);
		this.ShopLivesButtonText.SetKey("tid_booster_message", false, new string[]
		{
			"GetLives",
			this._priceForAllLives.ToString()
		});
		PopUpEffectNoLives.SetupFacebookLabel(this.buttonSendLiveFacebook);
		MasterAudio.PlaySoundAndForget("EFErrorMessage", 1f, null, 0f, null);
		this.facebookButton.SetActive(ServiceLocator.Instance.HttpManager.SPLogin.User.IsFacebookEnabled);
	}

	// Token: 0x06006334 RID: 25396 RVA: 0x001CFEB4 File Offset: 0x001CE0B4
	private static void SetupFacebookLabel(UILabel label)
	{
		if (label == null)
		{
			return;
		}
		if (!HttpConnectionManager.Instance.FacebookIsConnected())
		{
			label.SetKey("tid_popup_connect_facebook", false);
		}
		else
		{
			label.SetKey("tid_popup_no_lives_ask_upper", false);
		}
	}

	// Token: 0x06006335 RID: 25397 RVA: 0x001CFEFC File Offset: 0x001CE0FC
	private void Update()
	{
		this.timeForNextLive.SetText(PrototypeHelper.FormatTimeMinSecWithLetters(UserState.Instance.GetNextLifeTimeLeft()), false);
	}

	// Token: 0x06006336 RID: 25398 RVA: 0x001CFF1C File Offset: 0x001CE11C
	private IEnumerator ShowRefillLives(int lives)
	{
		for (int i = lives + 1; i <= UserState.Instance.MaxLivesToRegenerate; i++)
		{
			yield return new WaitForSeconds(0.1f);
			this.LabelHearth.SetText("x" + i, false);
		}
		GameObject particle = UnityEngine.Object.Instantiate(this.particleUnlock) as GameObject;
		particle.transform.parent = this.LabelHearth.transform;
		particle.transform.localPosition = new Vector3(0f, 0f, -50f);
		particle.transform.localScale = new Vector3(1f, 1f, 1f);
		particle.transform.localRotation = Quaternion.identity;
		particle.transform.ChangeLayerAndChildrens(this.LabelHearth.gameObject.layer);
		yield break;
	}

	// Token: 0x06006337 RID: 25399 RVA: 0x001CFF48 File Offset: 0x001CE148
	private static IEnumerator WaitAndDoAction(float seconds, Action action)
	{
		yield return new WaitForSeconds(seconds);
		action();
		yield break;
	}

	// Token: 0x06006338 RID: 25400 RVA: 0x001CFF78 File Offset: 0x001CE178
	public void onclickButton()
	{
		if (UserState.Instance.Gems >= this._priceForAllLives)
		{
			base.SetActiveButtons(false, null);
			int lives = UserState.Instance.Lives;
			base.StartCoroutine(this.ShowRefillLives(lives));
			UserState.Instance.GetFullLives(this._priceForAllLives, "PopupOpen", "NotEnoughLifes");
			MasterAudio.PlaySoundAndForget("EFBuyGems", 1f, null, 0f, null);
			base.StartCoroutine(PopUpEffectNoLives.WaitAndDoAction(2.5f, delegate
			{
				this.OnClose();
			}));
		}
		else if (GameData.Instance.OfferManager.CheckNeedShowOffer(OfferData.TransactionType.LIVES_POPUP))
		{
			UIController.Instance.Push(POPUP_TYPE.FLASH_OFFER, true);
			PopupFlashOffer.Instance.GemsMissing = this._priceForAllLives - UserState.Instance.Gems;
			PopupFlashOffer.Instance.Trigger = OfferData.TransactionType.LIVES_POPUP;
		}
		else if (NodemapScenesController.Instance == null && InAppPurchaseHelper.IAPLoaded())
		{
			UIController.Instance.Push(POPUP_TYPE.INGAME_SHOP, true);
		}
		else
		{
			NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_GEMS, OfferData.TransactionType.LIVES_POPUP, this._priceForAllLives);
		}
	}

	// Token: 0x06006339 RID: 25401 RVA: 0x001D00A8 File Offset: 0x001CE2A8
	public void OnOpenFacebook()
	{
		bool facebookIsConnected = HttpConnectionManager.Instance.FacebookIsConnected();
		string text = (!facebookIsConnected) ? "tid_fb_facebook_login" : "tid_fb_asking_lives";
		if (UIController.Instance.ShowSpin(text, GameData.Instance.GetGlobalByKey("facebook_block_timeout", "0").AsInt, delegate
		{
			if (facebookIsConnected)
			{
				this.OnCancelSend();
			}
			else
			{
				this.OnLoginError();
			}
		}))
		{
			if (facebookIsConnected)
			{
				this.OnOpenFacebookPopUp();
			}
			else
			{
				EventTrackerHelper.LinkExternalPlatform("not_enough_lives_popup", "facebook");
				HttpConnectionManager.Instance.FacebookLogin(new Action(this.onOpenFacebookPopUpSuccessLogin), true, null, null);
			}
		}
	}

	// Token: 0x0600633A RID: 25402 RVA: 0x001D0160 File Offset: 0x001CE360
	private void onOpenFacebookPopUpSuccessLogin()
	{
		if (this == null)
		{
			return;
		}
		if (HttpConnectionManager.Instance.FacebookIsConnected())
		{
			this.OnLoginSuccess();
			this.OnOpenFacebookPopUp();
		}
		else
		{
			this.OnLoginError();
		}
	}

	// Token: 0x0600633B RID: 25403 RVA: 0x001D01A0 File Offset: 0x001CE3A0
	private void OnOpenFacebookPopUp()
	{
		if (HttpConnectionManager.Instance.FacebookIsConnected())
		{
			this.buttonSendLiveFacebook.SetKey("tid_popup_no_lives_ask_upper", false);
		}
		if (this._canAskFriends)
		{
			UIController.Instance.ShowTopBlockScreen();
			HttpConnectionManager.Instance.OpenPopUpFacebookAskLives(new Action(this.OnSuccessSend), new Action(this.OnCancelSend));
		}
		else if (UserState.Instance.GivenFacebookGift)
		{
			this._canAskFriends = true;
		}
	}

	// Token: 0x0600633C RID: 25404 RVA: 0x001D0220 File Offset: 0x001CE420
	public void OnOpenVideoAd()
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

	// Token: 0x0600633D RID: 25405 RVA: 0x001D0254 File Offset: 0x001CE454
	private void ShowVideoAd()
	{
		ServiceLocator.Instance.VideoAdMgr.ShowRewardedVideoLive("LivesPlus");
		this.OnClose();
	}

	// Token: 0x0600633E RID: 25406 RVA: 0x001D0270 File Offset: 0x001CE470
	private void ShowPrepareVideoAd()
	{
		if (this.loadingSprite != null)
		{
			this.loadingSprite.SetActive(true);
		}
		if (this.watchVideo != null)
		{
			this.watchVideo.isEnabled = false;
		}
		ServiceLocator.Instance.VideoAdMgr.RegisterOnAdAvailable(new Action(this.ShowVideoAd));
	}

	// Token: 0x0600633F RID: 25407 RVA: 0x001D02D4 File Offset: 0x001CE4D4
	private void OnSuccessSend()
	{
		this.CreateParticle("tid_particle_request_sent");
		UIController.Instance.HideTopBlockScreen();
		UIController.Instance.HideSpin();
		this.OnClose();
	}

	// Token: 0x06006340 RID: 25408 RVA: 0x001D0308 File Offset: 0x001CE508
	private void OnCancelSend()
	{
		this.CreateParticle("tid_facebook_popup_cancel");
		UIController.Instance.HideTopBlockScreen();
		UIController.Instance.HideSpin();
		this.OnClose();
	}

	// Token: 0x06006341 RID: 25409 RVA: 0x001D033C File Offset: 0x001CE53C
	private void OnLoginSuccess()
	{
		this.addMoreLives.Initialize();
		this.CreateParticle("tid_login_fb_success");
		UIController.Instance.HideTopBlockScreen();
		UIController.Instance.HideSpin();
	}

	// Token: 0x06006342 RID: 25410 RVA: 0x001D0374 File Offset: 0x001CE574
	private void OnLoginError()
	{
		this.CreateParticle("tid_login_fb_canceled");
		UIController.Instance.HideTopBlockScreen();
		UIController.Instance.HideSpin();
	}

	// Token: 0x06006343 RID: 25411 RVA: 0x001D0398 File Offset: 0x001CE598
	private void CreateParticle(string text)
	{
		if (this == null)
		{
			return;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("PanelParticleText"), base.transform.position, Quaternion.identity) as GameObject;
		if (gameObject != null && gameObject.transform.childCount > 0)
		{
			UILabel componentInChildren = gameObject.transform.GetChild(0).GetComponentInChildren<UILabel>();
			if (componentInChildren)
			{
				componentInChildren.SetKey(text, false);
			}
		}
	}

	// Token: 0x06006344 RID: 25412 RVA: 0x001D041C File Offset: 0x001CE61C
	public override void OnClose()
	{
		UIController.Instance.UnLockBackButton();
		UIController.Instance.HideTopBlockScreen();
		UIController.Instance.HideSpin();
		if (this.BackButtonAction != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(this.BackButtonAction, true);
		}
		HttpConnectionManager.Instance.UnregisterSocialEvent(new Action(this.OnSuccessSend), new Action(this.OnCancelSend));
		ServiceLocator.Instance.VideoAdMgr.UnregisterOnAdAvailable(new Action(this.ShowVideoAd));
		ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
		base.OnClose();
	}

	// Token: 0x06006345 RID: 25413 RVA: 0x001D04B8 File Offset: 0x001CE6B8
	public void ShowVideoAddMessage()
	{
		if (ServiceLocator.Instance.VideoAdMgr.IsEnabled())
		{
			VideoAdsData videoAdsData = GameData.Instance.GetVideoAdsData();
			if (!UserState.Instance.LevelHasBeenCompleted(videoAdsData.MinLevelIdLivesRequired))
			{
				SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.VideoAdLevelNotCompleted);
			}
			else if (UserState.Instance.Lives >= videoAdsData.MinLiveRequired)
			{
				SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.VideoAdLevelMaxHearts);
			}
			else
			{
				SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.VideoAdNotAvailable);
			}
		}
		else
		{
			SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.VideoAdNotAvailable);
		}
	}

	// Token: 0x040054CB RID: 21707
	public UIButton buttonGetLives;

	// Token: 0x040054CC RID: 21708
	public UILabel timeForNextLive;

	// Token: 0x040054CD RID: 21709
	public UILabel ShopLivesButtonText;

	// Token: 0x040054CE RID: 21710
	public UILabel LabelHearth;

	// Token: 0x040054CF RID: 21711
	public UnityEngine.Object particleUnlock;

	// Token: 0x040054D0 RID: 21712
	public UILabel buttonSendLiveFacebook;

	// Token: 0x040054D1 RID: 21713
	public UIButton watchVideo;

	// Token: 0x040054D2 RID: 21714
	public GameObject loadingSprite;

	// Token: 0x040054D3 RID: 21715
	public AddMoreLivesController addMoreLives;

	// Token: 0x040054D4 RID: 21716
	public Action BackButtonAction;

	// Token: 0x040054D5 RID: 21717
	public GameObject facebookButton;

	// Token: 0x040054D6 RID: 21718
	private bool _canAskFriends;

	// Token: 0x040054D7 RID: 21719
	private int _priceForAllLives;
}
