using System;
using UnityEngine;

// Token: 0x02000D16 RID: 3350
public class PopUpEffectMoreLives : ViewController
{
	// Token: 0x0600631E RID: 25374 RVA: 0x001CF834 File Offset: 0x001CDA34
	public static PopUpEffectMoreLives Create()
	{
		GameObject original = Resources.Load("Popups/PopupMoreLives") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopUpEffectMoreLives component = gameObject.GetComponent<PopUpEffectMoreLives>();
		component.Init();
		return component;
	}

	// Token: 0x0600631F RID: 25375 RVA: 0x001CF868 File Offset: 0x001CDA68
	private void Start()
	{
		if (UserState.Instance.GivenFacebookGift)
		{
			this._canAskFriends = true;
		}
	}

	// Token: 0x06006320 RID: 25376 RVA: 0x001CF880 File Offset: 0x001CDA80
	private void OnEnable()
	{
		PopUpEffectMoreLives.SetupFacebookLabel(this.buttonSendLiveFacebook);
		this.facebookButton.SetActive(ServiceLocator.Instance.HttpManager.SPLogin.User.IsFacebookEnabled);
	}

	// Token: 0x06006321 RID: 25377 RVA: 0x001CF8BC File Offset: 0x001CDABC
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

	// Token: 0x06006322 RID: 25378 RVA: 0x001CF904 File Offset: 0x001CDB04
	private void Update()
	{
		this.LabelHearth.SetText("x" + UserState.Instance.Lives, false);
	}

	// Token: 0x06006323 RID: 25379 RVA: 0x001CF92C File Offset: 0x001CDB2C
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
				EventTrackerHelper.LinkExternalPlatform("more_lives_popup", "facebook");
				HttpConnectionManager.Instance.FacebookLogin(new Action(this.onOpenFacebookPopUpSuccessLogin), true, null, null);
			}
		}
	}

	// Token: 0x06006324 RID: 25380 RVA: 0x001CF9E4 File Offset: 0x001CDBE4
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

	// Token: 0x06006325 RID: 25381 RVA: 0x001CFA24 File Offset: 0x001CDC24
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

	// Token: 0x06006326 RID: 25382 RVA: 0x001CFAA4 File Offset: 0x001CDCA4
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

	// Token: 0x06006327 RID: 25383 RVA: 0x001CFAD8 File Offset: 0x001CDCD8
	private void ShowVideoAd()
	{
		ServiceLocator.Instance.VideoAdMgr.ShowRewardedVideoLive("LivesPlus");
		this.OnClose();
	}

	// Token: 0x06006328 RID: 25384 RVA: 0x001CFAF4 File Offset: 0x001CDCF4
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

	// Token: 0x06006329 RID: 25385 RVA: 0x001CFB58 File Offset: 0x001CDD58
	private void OnSuccessSend()
	{
		this.CreateParticle("tid_particle_request_sent");
		UIController.Instance.HideTopBlockScreen();
		UIController.Instance.HideSpin();
		this.OnClose();
	}

	// Token: 0x0600632A RID: 25386 RVA: 0x001CFB8C File Offset: 0x001CDD8C
	private void OnCancelSend()
	{
		this.CreateParticle("tid_facebook_popup_cancel");
		UIController.Instance.HideTopBlockScreen();
		UIController.Instance.HideSpin();
		this.OnClose();
	}

	// Token: 0x0600632B RID: 25387 RVA: 0x001CFBC0 File Offset: 0x001CDDC0
	private void OnLoginError()
	{
		this.CreateParticle("tid_login_fb_canceled");
		UIController.Instance.HideTopBlockScreen();
		UIController.Instance.HideSpin();
	}

	// Token: 0x0600632C RID: 25388 RVA: 0x001CFBE4 File Offset: 0x001CDDE4
	private void OnLoginSuccess()
	{
		this.addMoreLives.Initialize();
		this.CreateParticle("tid_login_fb_success");
		UIController.Instance.HideTopBlockScreen();
		UIController.Instance.HideSpin();
	}

	// Token: 0x0600632D RID: 25389 RVA: 0x001CFC1C File Offset: 0x001CDE1C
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

	// Token: 0x0600632E RID: 25390 RVA: 0x001CFCA0 File Offset: 0x001CDEA0
	public override void OnClose()
	{
		HttpConnectionManager.Instance.UnregisterSocialEvent(new Action(this.OnSuccessSend), new Action(this.OnCancelSend));
		ServiceLocator.Instance.VideoAdMgr.UnregisterOnAdAvailable(new Action(this.ShowVideoAd));
		base.OnClose();
	}

	// Token: 0x0600632F RID: 25391 RVA: 0x001CFCF0 File Offset: 0x001CDEF0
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

	// Token: 0x040054C4 RID: 21700
	public UILabel LabelHearth;

	// Token: 0x040054C5 RID: 21701
	public UILabel buttonSendLiveFacebook;

	// Token: 0x040054C6 RID: 21702
	public UIButton watchVideo;

	// Token: 0x040054C7 RID: 21703
	public GameObject loadingSprite;

	// Token: 0x040054C8 RID: 21704
	public AddMoreLivesController addMoreLives;

	// Token: 0x040054C9 RID: 21705
	private bool _canAskFriends;

	// Token: 0x040054CA RID: 21706
	public GameObject facebookButton;
}
