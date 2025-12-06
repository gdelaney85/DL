using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using SocialPoint.Login;
using UnityEngine;

// Token: 0x02000952 RID: 2386
public class DebugShowPopups : IDebugPanel
{
	// Token: 0x06004558 RID: 17752 RVA: 0x0012E550 File Offset: 0x0012C750
	public DebugShowPopups(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x06004559 RID: 17753 RVA: 0x0012E55C File Offset: 0x0012C75C
	public override void OnEnable()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Customer support Popup", Color.white, new IDebugPanel.Function(this.PushCustommerSupport), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Rate Popup", Color.white, new IDebugPanel.Function(this.PushPopupRate), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Upgrade Popup", Color.white, new IDebugPanel.Function(this.PushPopupUpgrade), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("ForceUpgrade Popup", Color.white, new IDebugPanel.Function(this.PushPopupForceUpgrade), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("No Connection Popup", Color.white, new IDebugPanel.Function(this.PushNoConnection), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("No Connection Multiplayer Popup", Color.white, new IDebugPanel.Function(this.PushNoConnectionMultiplayer), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("No Connection To Server Popup", Color.white, new IDebugPanel.Function(this.PushNoConnectionToServer), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("No Connection Clock Change Popup", Color.white, new IDebugPanel.Function(this.PushNoConnectionClockChange), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Multiplayer Room Is Full Popup", Color.white, new IDebugPanel.Function(this.PushMultiplayerRoomIsFull), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Multiplayer Master Has Disconnected Popup", Color.white, new IDebugPanel.Function(this.PushMultiplayerMasterHasDisconnected), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Tournament Finished Popup", Color.white, new IDebugPanel.Function(this.PushTournamentFinished), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Shop Failed Popup", Color.white, new IDebugPanel.Function(this.PushShopFailed), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Server Maitenance Popup", Color.white, new IDebugPanel.Function(this.PushServerMaitenance), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Not Enough Disk Space Popup", Color.white, new IDebugPanel.Function(this.PushNotEnoughDiskSpace), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("No Connection VideoAd Popup", Color.white, new IDebugPanel.Function(this.PushNoConnectionVideoAd), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("RankingCampaign Popup", Color.white, new IDebugPanel.Function(this.PushRankingCampaign), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Deactivate Multiplayer Popup", Color.white, new IDebugPanel.Function(this.PushDeactivateMultiplayer), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Deactivate Ranking Popup", Color.white, new IDebugPanel.Function(this.PushDeactivateRanking), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Video Ad Shop Info Popup", Color.white, new IDebugPanel.Function(this.PushVideoAdInfo), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Customer Support Failed Popup", Color.white, new IDebugPanel.Function(this.PushCustomerSupportFailed), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("GC/GPS 1", Color.white, new IDebugPanel.Function(this.PushServices1), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("GC/GPS 2", Color.white, new IDebugPanel.Function(this.PushServices2), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("GC/GPS 3", Color.white, new IDebugPanel.Function(this.PushServices3), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("GC/GPS Already Linked", Color.white, new IDebugPanel.Function(this.PushServices4), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Android close game", Color.white, new IDebugPanel.Function(this.PushAndroidClose), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Downloading dragon", Color.white, new IDebugPanel.Function(this.PushDownloadingDragon), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Downloading dragon failed", Color.white, new IDebugPanel.Function(this.PushDownloadingDragonFailed), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Downloading level", Color.white, new IDebugPanel.Function(this.PushDownloadingLevel), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Downloading level failed", Color.white, new IDebugPanel.Function(this.PushDownloadingDLevelFailed), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("No Lives Watch VideoAd", Color.white, new IDebugPanel.Function(this.PushNoLivesWatchVideoAd), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("No Level to watch videos", Color.white, new IDebugPanel.Function(this.PushNoLevelVideoAd), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Too much lives to watch videos", Color.white, new IDebugPanel.Function(this.PushTooLivesVideoAd), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Videos not available", Color.white, new IDebugPanel.Function(this.PushNotAvailableVideoAd), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Welcome Back popup", Color.white, new IDebugPanel.Function(this.PushWelcomeBack), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("VideoAdOfferWall popup", Color.white, new IDebugPanel.Function(this.PushVideoAdOfferWall), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Daily Bonus popup", Color.white, new IDebugPanel.Function(this.PushDailyBonus), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Close Top popup", Color.white, new IDebugPanel.Function(this.CloseTopPopup), 0));
	}

	// Token: 0x0600455A RID: 17754 RVA: 0x0012EB18 File Offset: 0x0012CD18
	public override void OnDestroy()
	{
	}

	// Token: 0x0600455B RID: 17755 RVA: 0x0012EB1C File Offset: 0x0012CD1C
	public override void Start()
	{
	}

	// Token: 0x0600455C RID: 17756 RVA: 0x0012EB20 File Offset: 0x0012CD20
	public override void OnDisable()
	{
	}

	// Token: 0x0600455D RID: 17757 RVA: 0x0012EB24 File Offset: 0x0012CD24
	public override void Update()
	{
	}

	// Token: 0x0600455E RID: 17758 RVA: 0x0012EB28 File Offset: 0x0012CD28
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x0600455F RID: 17759 RVA: 0x0012EB48 File Offset: 0x0012CD48
	private void PushServices1(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowPlatformServicePopup(LinkConfirmType.LinkedToLinked);
	}

	// Token: 0x06004560 RID: 17760 RVA: 0x0012EB5C File Offset: 0x0012CD5C
	private void PushServices2(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowPlatformServicePopup(LinkConfirmType.LinkedToLoose);
	}

	// Token: 0x06004561 RID: 17761 RVA: 0x0012EB70 File Offset: 0x0012CD70
	private void PushServices3(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowPlatformServicePopup(LinkConfirmType.LooseToLinked);
	}

	// Token: 0x06004562 RID: 17762 RVA: 0x0012EB84 File Offset: 0x0012CD84
	private void PushServices4(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowPopupExternalPlatformAlreadyLinkedAccount();
	}

	// Token: 0x06004563 RID: 17763 RVA: 0x0012EB98 File Offset: 0x0012CD98
	private void PushAndroidClose(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UIController.Instance.Push(POPUP_TYPE.CLOSE_APP, true);
	}

	// Token: 0x06004564 RID: 17764 RVA: 0x0012EBA8 File Offset: 0x0012CDA8
	private void PushDownloadingDragon(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_DRAGON, true);
	}

	// Token: 0x06004565 RID: 17765 RVA: 0x0012EBB8 File Offset: 0x0012CDB8
	private void PushDownloadingDragonFailed(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_DRAGON_FAILED, true);
	}

	// Token: 0x06004566 RID: 17766 RVA: 0x0012EBC8 File Offset: 0x0012CDC8
	private void PushDownloadingLevel(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_LEVEL, true);
	}

	// Token: 0x06004567 RID: 17767 RVA: 0x0012EBD8 File Offset: 0x0012CDD8
	private void PushDownloadingDLevelFailed(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_LEVEL_FAILED, true);
	}

	// Token: 0x06004568 RID: 17768 RVA: 0x0012EBE8 File Offset: 0x0012CDE8
	private void PushNoConnection(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.NoConnection);
	}

	// Token: 0x06004569 RID: 17769 RVA: 0x0012EBFC File Offset: 0x0012CDFC
	private void PushNoConnectionMultiplayer(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.NoConnectionMultiplayer);
	}

	// Token: 0x0600456A RID: 17770 RVA: 0x0012EC10 File Offset: 0x0012CE10
	private void PushNoConnectionToServer(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.NoConnectionToServer);
	}

	// Token: 0x0600456B RID: 17771 RVA: 0x0012EC24 File Offset: 0x0012CE24
	private void PushCustomerSupportFailed(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.CustomerSupportFailed);
	}

	// Token: 0x0600456C RID: 17772 RVA: 0x0012EC38 File Offset: 0x0012CE38
	private void PushNoConnectionClockChange(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.NoConnectionClockChange);
	}

	// Token: 0x0600456D RID: 17773 RVA: 0x0012EC4C File Offset: 0x0012CE4C
	private void PushMultiplayerRoomIsFull(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.MultiplayerRoomIsFull);
	}

	// Token: 0x0600456E RID: 17774 RVA: 0x0012EC60 File Offset: 0x0012CE60
	private void PushMultiplayerMasterHasDisconnected(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.MultiplayerMasterHasDisconnected);
	}

	// Token: 0x0600456F RID: 17775 RVA: 0x0012EC74 File Offset: 0x0012CE74
	private void PushTournamentFinished(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.TournamentFinished);
	}

	// Token: 0x06004570 RID: 17776 RVA: 0x0012EC88 File Offset: 0x0012CE88
	private void PushShopFailed(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.ShopFailed);
	}

	// Token: 0x06004571 RID: 17777 RVA: 0x0012EC9C File Offset: 0x0012CE9C
	private void PushServerMaitenance(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.ServerMaitenance);
	}

	// Token: 0x06004572 RID: 17778 RVA: 0x0012ECB0 File Offset: 0x0012CEB0
	private void PushNotEnoughDiskSpace(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.NotEnoughDiskSpace);
	}

	// Token: 0x06004573 RID: 17779 RVA: 0x0012ECC4 File Offset: 0x0012CEC4
	private void PushNoConnectionVideoAd(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.NoConnectionVideoAd);
	}

	// Token: 0x06004574 RID: 17780 RVA: 0x0012ECD8 File Offset: 0x0012CED8
	private void PushRankingCampaign(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.RankingCampaign);
	}

	// Token: 0x06004575 RID: 17781 RVA: 0x0012ECEC File Offset: 0x0012CEEC
	private void PushDeactivateMultiplayer(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.DeactivateMultiplayer);
	}

	// Token: 0x06004576 RID: 17782 RVA: 0x0012ED00 File Offset: 0x0012CF00
	private void PushDeactivateRanking(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.DeactivateRanking);
	}

	// Token: 0x06004577 RID: 17783 RVA: 0x0012ED14 File Offset: 0x0012CF14
	private void PushVideoAdInfo(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.VideoAdShopInfo);
	}

	// Token: 0x06004578 RID: 17784 RVA: 0x0012ED28 File Offset: 0x0012CF28
	private void PushCustommerSupport(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (UIController.Instance != null)
		{
			PopUpEffectCustomerSupport popUpEffectCustomerSupport = (PopUpEffectCustomerSupport)UIController.Instance.Push(POPUP_TYPE.FORCE_CUSTOMER_SUPPORT, true);
			if (popUpEffectCustomerSupport != null)
			{
				popUpEffectCustomerSupport.SetInfo(HttpConnectionManager.Instance.UserId.ToString(), false);
			}
		}
	}

	// Token: 0x06004579 RID: 17785 RVA: 0x0012ED80 File Offset: 0x0012CF80
	private void PushPopupRate(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		PopupRateController popupRateController = (PopupRateController)UIController.Instance.Push(POPUP_TYPE.RATE_POPUP, true);
		popupRateController.SetMode(PopupRateController.Mode.Normal);
	}

	// Token: 0x0600457A RID: 17786 RVA: 0x0012EDA8 File Offset: 0x0012CFA8
	private void PushPopupForceUpgrade(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (UIController.Instance != null)
		{
			PopupForceUpgrade popupForceUpgrade = (PopupForceUpgrade)UIController.Instance.Push(POPUP_TYPE.FORCE_UPGRADE, true);
			if (popupForceUpgrade != null)
			{
				AttrDic attrDic = new AttrDic(null);
				attrDic.SetValue("c", 5);
				AttrDic attrDic2 = new AttrDic(null);
				attrDic2.Set("reward", attrDic);
				AttrDic attrDic3 = new AttrDic(null);
				attrDic3.Set("user_data", attrDic2);
				popupForceUpgrade.SetUpgrade(true, HttpConnectionManager.Instance.UserId.ToString(), attrDic3);
			}
		}
	}

	// Token: 0x0600457B RID: 17787 RVA: 0x0012EE3C File Offset: 0x0012D03C
	private void PushPopupUpgrade(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (UIController.Instance != null)
		{
			PopupForceUpgrade popupForceUpgrade = (PopupForceUpgrade)UIController.Instance.Push(POPUP_TYPE.FORCE_UPGRADE, true);
			if (popupForceUpgrade != null)
			{
				popupForceUpgrade.SetUpgrade(false, HttpConnectionManager.Instance.UserId.ToString(), null);
			}
		}
	}

	// Token: 0x0600457C RID: 17788 RVA: 0x0012EE94 File Offset: 0x0012D094
	private void PushNoLivesWatchVideoAd(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowPopUpNoLivesWatchVideo();
	}

	// Token: 0x0600457D RID: 17789 RVA: 0x0012EEA8 File Offset: 0x0012D0A8
	private void PushNoLevelVideoAd(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.VideoAdLevelNotCompleted);
	}

	// Token: 0x0600457E RID: 17790 RVA: 0x0012EEBC File Offset: 0x0012D0BC
	private void PushTooLivesVideoAd(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.VideoAdLevelMaxHearts);
	}

	// Token: 0x0600457F RID: 17791 RVA: 0x0012EED0 File Offset: 0x0012D0D0
	private void PushNotAvailableVideoAd(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.VideoAdNotAvailable);
	}

	// Token: 0x06004580 RID: 17792 RVA: 0x0012EEE4 File Offset: 0x0012D0E4
	private void PushWelcomeBack(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UIController.Instance.Push(POPUP_TYPE.WELCOME_BACK_PACK, true);
	}

	// Token: 0x06004581 RID: 17793 RVA: 0x0012EEF4 File Offset: 0x0012D0F4
	private void PushVideoAdOfferWall(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UIController.Instance.Push(POPUP_TYPE.VIDEOAD_OFFERWALL, true);
	}

	// Token: 0x06004582 RID: 17794 RVA: 0x0012EF04 File Offset: 0x0012D104
	private void PushDailyBonus(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UIController.Instance.Push(POPUP_TYPE.DAILY_BONUS, true);
	}

	// Token: 0x06004583 RID: 17795 RVA: 0x0012EF14 File Offset: 0x0012D114
	private void CloseTopPopup(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (UIController.IsValid)
		{
			UIController.Instance.Pop(false);
		}
	}

	// Token: 0x040035C8 RID: 13768
	private List<IDebugPanel.DebugButtonInfo> _buttons;
}
