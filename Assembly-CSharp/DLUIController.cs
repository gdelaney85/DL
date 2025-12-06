using System;
using System.Collections;
using SocialPoint.AppEvents;
using UnityEngine;

// Token: 0x02000AD4 RID: 2772
public class DLUIController : UIController
{
	// Token: 0x060051DF RID: 20959 RVA: 0x00179708 File Offset: 0x00177908
	private void Awake()
	{
		DLUIController.GUILayer1 = LayerMask.NameToLayer("UI");
		DLUIController.GUILayer2 = LayerMask.NameToLayer("GUILevel2");
		DLUIController.GUILayer3 = LayerMask.NameToLayer("GUILevel3");
		DLUIController.GUILayer4 = LayerMask.NameToLayer("GUILevel4");
		DLUIController.GUILayer5 = LayerMask.NameToLayer("GUILevel5");
		DLUIController.GUILayer6 = LayerMask.NameToLayer("GUILevel6");
		DLUIController.GUILayer7 = LayerMask.NameToLayer("GUILevel7");
		DLUIController.GUILayer8 = LayerMask.NameToLayer("GUILevel8");
		DLUIController.GUILayer9 = LayerMask.NameToLayer("GUILevel9");
		DLUIController.GUILayerScreenshot = LayerMask.NameToLayer("GUIScreenShot");
		DLUIController.GUILayer2Dynamic = LayerMask.NameToLayer("GUILevel2Dynamic");
	}

	// Token: 0x060051E0 RID: 20960 RVA: 0x001797BC File Offset: 0x001779BC
	protected override ViewController CreateViewController(POPUP_TYPE aType)
	{
		ViewController result = null;
		switch (aType)
		{
		case POPUP_TYPE.PLAY:
			result = PopUpEffectPlay.Create();
			break;
		case POPUP_TYPE.NOT_ENOUGH:
			result = PopUpEffectNotEnoughItems.Create();
			break;
		case POPUP_TYPE.EXTERNAL_PLATFORM:
			result = PopUpEffectGameCenter.Create();
			break;
		case POPUP_TYPE.EXTERNAL_PLATFORM_ALREADY_LINKED:
			result = PopUpEffectGameCenterAlreadyLinked.Create();
			break;
		case POPUP_TYPE.DOWNLOADING_LEVEL:
			result = PopUpDownloading.Create();
			break;
		case POPUP_TYPE.DOWNLOADING_LEVEL_FAILED:
			result = PopupDownloadingFailed.Create();
			break;
		case POPUP_TYPE.INFORMATION:
			result = PopUpEffectInformation.Create();
			break;
		case POPUP_TYPE.PAUSE:
			result = PopUpEffectPause.Create();
			break;
		case POPUP_TYPE.RESTART_CONFIRMATION:
			result = PopUpEffectConfirmation.Create();
			break;
		case POPUP_TYPE.NO_LIVES:
			result = PopUpEffectNoLives.Create();
			break;
		case POPUP_TYPE.NO_LIVES_WATCH_VIDEO:
			result = PopupEffectNoLivesWatchVideoAd.Create();
			break;
		case POPUP_TYPE.RATE_POPUP:
			result = PopupRateController.Create();
			break;
		case POPUP_TYPE.SETTINGS:
			result = PopUpEffectSettings.Create();
			break;
		case POPUP_TYPE.FORCE_UPGRADE:
			result = PopupForceUpgrade.Create();
			break;
		case POPUP_TYPE.INBOX_MESSAGE_CENTER:
			result = PopUpEffectInboxMessageCenter.Create();
			break;
		case POPUP_TYPE.POPUP_MORE_LIVES:
			result = PopUpEffectMoreLives.Create();
			break;
		case POPUP_TYPE.ADD_FRIENDS:
			result = PopupAddFriend.Create();
			break;
		case POPUP_TYPE.CHANGE_NAME:
			result = PopUpChangeName.Create();
			break;
		case POPUP_TYPE.DOWNLOADING_DRAGON:
			result = PopupDragonDownloading.Create();
			break;
		case POPUP_TYPE.DOWNLOADING_DRAGON_FAILED:
			result = PopupDragonDownloadingFailed.Create();
			break;
		case POPUP_TYPE.TOURNAMENT_INFO:
			result = PopupMPTournamentInfoController.Create();
			break;
		case POPUP_TYPE.UPGRADE_YOUR_DRAGON:
			result = PopupUpgradeYourDragon.Create();
			break;
		case POPUP_TYPE.NOT_ENOUGH_GOLD:
			result = PopUpEffectNotEnoughGold.Create();
			break;
		case POPUP_TYPE.GO_BUY_DRAGON:
			result = PopupGoBuyDragon.Create();
			break;
		case POPUP_TYPE.CAP_DRAGON:
			result = PopUpEffectDragonCap.Create();
			break;
		case POPUP_TYPE.FORCE_CUSTOMER_SUPPORT:
			result = PopUpEffectCustomerSupport.Create();
			break;
		case POPUP_TYPE.BACKEND_INFO:
			result = PopUpEffectCustomerSupport.Create();
			break;
		case POPUP_TYPE.POPUP_LOADING:
			result = PopupLoading.Create();
			break;
		case POPUP_TYPE.BOOST_STAT:
			result = PopupBoostStats.Create();
			break;
		case POPUP_TYPE.GACHA_REWARD_LIST:
			result = PopUpGachaRewardList.Create();
			break;
		case POPUP_TYPE.CROSS_PROMO:
			result = DLPopupCrossPromoController.Create();
			break;
		case POPUP_TYPE.FACEBOOK_GIFT:
			result = PopupFacebookGiftController.Create();
			break;
		case POPUP_TYPE.INGAME_SHOP:
			result = PopupInGameShopController.Create();
			break;
		case POPUP_TYPE.VIDEO_AD_REWARD:
			result = PopupVideoAdReward.Create();
			break;
		case POPUP_TYPE.POPUP_REVIVE:
			result = PopupRevive.Create();
			break;
		case POPUP_TYPE.DEFEAT_BOSS:
			result = PopUpEffectDefeatBoss.Create();
			break;
		case POPUP_TYPE.CLOSE_APP:
			result = PopupCloseGame.Create();
			break;
		case POPUP_TYPE.FLASH_OFFER:
			result = PopupFlashOffer.Create();
			break;
		case POPUP_TYPE.PREMIUM_EPISODES:
			result = PopUpUnlockEpisode.Create();
			break;
		case POPUP_TYPE.WELCOME_BACK_PACK:
			result = PopUpWelComeBackPack.Create();
			break;
		case POPUP_TYPE.DAILY_BONUS:
			result = PopUpDailyBonus.Create();
			break;
		case POPUP_TYPE.VIDEOAD_OFFERWALL:
			result = PopupWatchVideoAdOrOfferWall.Create();
			break;
		case POPUP_TYPE.PROGRESSIVE_INVITE:
			result = PopupProgressiveInviteController.Create();
			break;
		case POPUP_TYPE.COPPA_POPUP:
			result = PopupCoppaController.Create();
			break;
		}
		return result;
	}

	// Token: 0x060051E1 RID: 20961 RVA: 0x00179A70 File Offset: 0x00177C70
	public override bool ShowSpin(string text, int timeout = 0, Action timeoutAction = null)
	{
		if (this._isWaitingToFinishAction)
		{
			return false;
		}
		base.StartCoroutine(this.OnEnableLoading(text));
		this._isWaitingToFinishAction = true;
		if (timeout != 0)
		{
			this.timeOutCoroutine = base.StartCoroutine(this.OnTimeOut(timeout, timeoutAction));
		}
		return true;
	}

	// Token: 0x060051E2 RID: 20962 RVA: 0x00179ABC File Offset: 0x00177CBC
	private IEnumerator OnTimeOut(int timeout, Action timeoutAction)
	{
		yield return new WaitForSeconds((float)timeout);
		if (timeoutAction != null)
		{
			timeoutAction();
		}
		yield break;
	}

	// Token: 0x060051E3 RID: 20963 RVA: 0x00179AEC File Offset: 0x00177CEC
	private IEnumerator OnEnableLoading(string text)
	{
		this._spin = (UnityEngine.Object.Instantiate(Resources.Load("PanelSpin"), Vector3.zero, Quaternion.identity) as GameObject);
		this._spin.transform.GetChild(0).GetComponentInChildren<UILabel>().SetKey(text, false);
		yield return null;
		yield break;
	}

	// Token: 0x060051E4 RID: 20964 RVA: 0x00179B18 File Offset: 0x00177D18
	public override void HideSpin()
	{
		this._isWaitingToFinishAction = false;
		if (!this._spin)
		{
			return;
		}
		if (this.timeOutCoroutine != null)
		{
			base.StopCoroutine(this.timeOutCoroutine);
			this.timeOutCoroutine = null;
		}
		UnityEngine.Object.Destroy(this._spin);
		this._spin = null;
	}

	// Token: 0x060051E5 RID: 20965 RVA: 0x00179B70 File Offset: 0x00177D70
	public override void CloseCurrentScreenController()
	{
		if (TutorialManager.Instance != null && !TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL))
		{
			if (this._createdViews.Count > 0)
			{
				if (this._createdViews.ContainsKey(this._viewStack.Count))
				{
					ViewController viewController = this._createdViews[this._viewStack.Count];
					if (viewController != null && viewController.CanBeClosed())
					{
						viewController.OnClose();
					}
				}
			}
			else if (this._currentScreenController != null)
			{
				if (this._currentScreenController.CanBeClosed())
				{
					this._currentScreenController.OnBack();
				}
			}
			else if (GameData.Instance.GameMode == GAMEMODE.NONE)
			{
				base.LockBackButton();
				ServiceLocator.Instance.AppEvents.QuitGame();
			}
		}
	}

	// Token: 0x060051E6 RID: 20966 RVA: 0x00179C58 File Offset: 0x00177E58
	public override void CheckPopupPriorities(Action callback)
	{
		if (base.IsTopViewController(POPUP_TYPE.DAILY_BONUS))
		{
			ViewController viewController = this._createdViews[this._createdViews.Count];
			if (viewController != null)
			{
				viewController.ThrowTutorialOnClose = callback;
				return;
			}
		}
		if (callback != null)
		{
			callback();
		}
	}

	// Token: 0x0400426F RID: 17007
	public static int GUILayer1;

	// Token: 0x04004270 RID: 17008
	public static int GUILayer2;

	// Token: 0x04004271 RID: 17009
	public static int GUILayer3;

	// Token: 0x04004272 RID: 17010
	public static int GUILayer4;

	// Token: 0x04004273 RID: 17011
	public static int GUILayer5;

	// Token: 0x04004274 RID: 17012
	public static int GUILayer6;

	// Token: 0x04004275 RID: 17013
	public static int GUILayer7;

	// Token: 0x04004276 RID: 17014
	public static int GUILayer8;

	// Token: 0x04004277 RID: 17015
	public static int GUILayer9;

	// Token: 0x04004278 RID: 17016
	public static int GUILayer2Dynamic;

	// Token: 0x04004279 RID: 17017
	public static int GUILayerScreenshot;

	// Token: 0x0400427A RID: 17018
	private GameObject _spin;

	// Token: 0x0400427B RID: 17019
	private bool _isWaitingToFinishAction;

	// Token: 0x0400427C RID: 17020
	private Coroutine timeOutCoroutine;
}
