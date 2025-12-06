using System;
using UnityEngine;

// Token: 0x02000D14 RID: 3348
public class PopUpEffectInformation : ViewController
{
	// Token: 0x06006314 RID: 25364 RVA: 0x001CF1F8 File Offset: 0x001CD3F8
	public static PopUpEffectInformation Create()
	{
		GameObject original = Resources.Load("Popups/PopupInformation") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopUpEffectInformation component = gameObject.GetComponent<PopUpEffectInformation>();
		component.Init();
		return component;
	}

	// Token: 0x06006315 RID: 25365 RVA: 0x001CF22C File Offset: 0x001CD42C
	public override bool CanBeClosed()
	{
		return this.closeButton.activeSelf;
	}

	// Token: 0x06006316 RID: 25366 RVA: 0x001CF23C File Offset: 0x001CD43C
	public void SetInformation(PopUpEffectInformation.TypeInformation info)
	{
		GameObject gameObject = this.containerInformation;
		UILabel uilabel = this.information;
		this._typeInformation = info;
		PopUpEffectInformation.TypeInformation typeInformation = this._typeInformation;
		if (typeInformation == PopUpEffectInformation.TypeInformation.NoConnection)
		{
			gameObject = this.containerInformationLittle;
			uilabel = this.informationLittle;
		}
		gameObject.SetActive(true);
		switch (this._typeInformation)
		{
		case PopUpEffectInformation.TypeInformation.NoConnection:
			this.textTitle.SetKey("NoConnectionTitle", false);
			uilabel.SetKey("NoConnection", false);
			this.closeButton.SetActive(false);
			this.retryButton.SetActive(true);
			break;
		case PopUpEffectInformation.TypeInformation.NoConnectionToServer:
			Time.timeScale = 0f;
			this.textTitle.SetKey("tid_popup_sync_error_title", false);
			uilabel.SetKey("CannotConnectToServer", false);
			break;
		case PopUpEffectInformation.TypeInformation.NoConnectionClockChange:
			Time.timeScale = 0f;
			this.textTitle.SetKey("tid_popup_sync_error_clock_change_title", false);
			uilabel.SetKey("tid_popup_sync_error_clock_change_desc", false);
			break;
		case PopUpEffectInformation.TypeInformation.NoConnectionMultiplayer:
		case PopUpEffectInformation.TypeInformation.DisconnectFromLobby:
			UIController.Instance.HideSpin();
			this.textTitle.SetKey("tid_popupinformation_help", false);
			uilabel.SetKey("NoConnectionMultiplayer", false);
			break;
		case PopUpEffectInformation.TypeInformation.MultiplayerInfo:
			this.textTitle.SetKey("tid_popupinformation_help", false);
			uilabel.SetKey("tid_popupinformation_multiplayer_info", false);
			break;
		case PopUpEffectInformation.TypeInformation.MessageCenterNews:
			this.textTitle.SetKey(InboxMessageCenter.Instance.NewsMessage.element.newsSubjectExt, false);
			uilabel.SetKey(InboxMessageCenter.Instance.NewsMessage.element.newsBodyExt, false);
			break;
		case PopUpEffectInformation.TypeInformation.MultiplayerRoomIsFull:
			this.textTitle.SetKey("tid_information_title_room_is_full", false);
			uilabel.SetKey("tid_information_description_room_is_full", false);
			break;
		case PopUpEffectInformation.TypeInformation.MultiplayerMasterHasDisconnected:
			this.textTitle.SetKey("tid_information_title_master_has_disconnected", false);
			uilabel.SetKey("tid_information_description_master_has_disconnected", false);
			break;
		case PopUpEffectInformation.TypeInformation.TournamentFinished:
			this.textTitle.SetKey("tid_information_title_tournament_finished", false);
			uilabel.SetKey("tid_information_description_tournament_finished", false);
			break;
		case PopUpEffectInformation.TypeInformation.ServerMaitenance:
			this.textTitle.SetKey("tid_information_title_server_maitenance", false);
			uilabel.SetKey("tid_information_description_server_maitenance", false);
			this.closeButton.SetActive(false);
			break;
		case PopUpEffectInformation.TypeInformation.CustomerSupportFailed:
			this.textTitle.SetKey("tid_info_cannot_open_faq_title", false);
			uilabel.SetKey("tid_info_cannot_open_faq_description", false);
			break;
		case PopUpEffectInformation.TypeInformation.ShopFailed:
			this.textTitle.SetKey("tid_information_title_shop_fail", false);
			uilabel.SetKey("tid_information_description_shop_fail", false);
			break;
		case PopUpEffectInformation.TypeInformation.NotEnoughDiskSpace:
			this.textTitle.SetKey("tid_information_title_space_device", false);
			uilabel.SetKey("tid_information_description_space_device", false);
			break;
		case PopUpEffectInformation.TypeInformation.NoConnectionVideoAd:
			this.textTitle.SetKey("tid_information_title_error_video_ad", false);
			uilabel.SetKey("tid_information_description_error_video_ad", false);
			break;
		case PopUpEffectInformation.TypeInformation.RankingCampaign:
			this.textTitle.SetKey("tid_information_title_ranking_campaign", false);
			uilabel.SetKey("tid_information_description_ranking_campaign", false);
			break;
		case PopUpEffectInformation.TypeInformation.DeactivateRanking:
			this.textTitle.SetKey("tid_popup_info_deactivate_title", false);
			uilabel.SetKey("tid_popup_info_deactivate_ranking_desc", false);
			break;
		case PopUpEffectInformation.TypeInformation.DeactivateMultiplayer:
			this.textTitle.SetKey("tid_popup_info_deactivate_title", false);
			uilabel.SetKey("tid_popup_info_deactivate_mp_desc", false);
			break;
		case PopUpEffectInformation.TypeInformation.VideoAdShopInfo:
			this.textTitle.SetKey("tid_popup_info_video_ad_shop_title", false);
			uilabel.SetKey("tid_popup_info_video_ad_shop_desc", false);
			break;
		case PopUpEffectInformation.TypeInformation.VideoAdLevelMaxHearts:
			this.textTitle.SetKey("tid_info_message_videoad_all_hearts_title", false);
			uilabel.SetKey("tid_info_message_videoad_all_hearts_desc", false);
			break;
		case PopUpEffectInformation.TypeInformation.VideoAdLevelNotCompleted:
			this.textTitle.SetKey("tid_info_message_videoad_nolevel_title", false);
			uilabel.SetKey("tid_info_message_videoad_nolevel_desc", false);
			break;
		case PopUpEffectInformation.TypeInformation.VideoAdNotAvailable:
			this.textTitle.SetKey("tid_info_message_videoad_notavailable_title", false);
			uilabel.SetKey("tid_info_message_videoad_notavailable_desc", false);
			break;
		case PopUpEffectInformation.TypeInformation.InAppDebugFail:
			this.textTitle.SetText("IN APP PURCHASE ERROR", false);
			uilabel.SetText("This is a popup just for DEBUG builds.\nThe in app purchase could not be completed due to Backend verification. It's a known problem that can happen when buying with Sandbox accounts. You can choose either to continue (with the inapp failing) closing the app or press Retry, which will complete without the backend verification.", false);
			break;
		case PopUpEffectInformation.TypeInformation.OfferWall:
			this.textTitle.SetKey("tid_popupinfo_offerwall_title", false);
			uilabel.SetKey("tid_popupinfo_offerwall_desc", false);
			break;
		default:
			this.textTitle.SetKey("UnlockedShopTitle", false);
			uilabel.SetKey("UnlockedShop", false);
			break;
		}
	}

	// Token: 0x06006317 RID: 25367 RVA: 0x001CF690 File Offset: 0x001CD890
	public void SetButtonCallback(Action callback)
	{
		this.retryButton.SetActive(true);
		this._buttonCallback = callback;
	}

	// Token: 0x06006318 RID: 25368 RVA: 0x001CF6A8 File Offset: 0x001CD8A8
	public void SetCloseCallback(Action callback)
	{
		this._closeCallback = callback;
	}

	// Token: 0x06006319 RID: 25369 RVA: 0x001CF6B4 File Offset: 0x001CD8B4
	public override void OnClose()
	{
		if (this._closeCallback != null)
		{
			this._closeCallback();
		}
		ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
		base.OnClose();
	}

	// Token: 0x0600631A RID: 25370 RVA: 0x001CF6EC File Offset: 0x001CD8EC
	public override void Close()
	{
		this.EventLaterShowPopUpInformation(this._typeInformation);
		base.Close();
	}

	// Token: 0x0600631B RID: 25371 RVA: 0x001CF700 File Offset: 0x001CD900
	public void EventLaterShowPopUpInformation(PopUpEffectInformation.TypeInformation typeInformationLocal)
	{
		switch (typeInformationLocal)
		{
		case PopUpEffectInformation.TypeInformation.NoConnectionToServer:
			Time.timeScale = 1f;
			ExternalPlatformPopupManager.Instance.CommandErrorConnection(false);
			break;
		case PopUpEffectInformation.TypeInformation.NoConnectionClockChange:
			Time.timeScale = 1f;
			ExternalPlatformPopupManager.Instance.CommandErrorConnection(false);
			break;
		case PopUpEffectInformation.TypeInformation.NoConnectionMultiplayer:
			ServiceLocator.Instance.LoadInitScreen(false);
			break;
		case PopUpEffectInformation.TypeInformation.DisconnectFromLobby:
			GameData.Instance.GameMode = GAMEMODE.NONE;
			ServiceLocator.Instance.LoadInitScreen(false);
			break;
		case PopUpEffectInformation.TypeInformation.MultiplayerRoomIsFull:
			ServiceLocator.Instance.LoadInitScreen(false);
			break;
		case PopUpEffectInformation.TypeInformation.MultiplayerMasterHasDisconnected:
			ServiceLocator.Instance.LoadInitScreen(false);
			break;
		case PopUpEffectInformation.TypeInformation.ServerMaitenance:
			ServiceLocator.Instance.RestartApp();
			break;
		}
	}

	// Token: 0x0600631C RID: 25372 RVA: 0x001CF7D8 File Offset: 0x001CD9D8
	public void RetryConnection()
	{
		if (this._typeInformation == PopUpEffectInformation.TypeInformation.NoConnection && !HttpConnectionManager.Instance.IsLoggedIn)
		{
			HttpConnectionManager.Instance.Login();
		}
		else if (this._buttonCallback != null)
		{
			this._buttonCallback();
			base.OnClose();
		}
	}

	// Token: 0x040054A0 RID: 21664
	public GameObject containerInformationLittle;

	// Token: 0x040054A1 RID: 21665
	public GameObject containerInformation;

	// Token: 0x040054A2 RID: 21666
	public UILabel informationLittle;

	// Token: 0x040054A3 RID: 21667
	public UILabel information;

	// Token: 0x040054A4 RID: 21668
	public UILabel textTitle;

	// Token: 0x040054A5 RID: 21669
	public GameObject closeButton;

	// Token: 0x040054A6 RID: 21670
	public GameObject retryButton;

	// Token: 0x040054A7 RID: 21671
	private PopUpEffectInformation.TypeInformation _typeInformation;

	// Token: 0x040054A8 RID: 21672
	private Action _buttonCallback;

	// Token: 0x040054A9 RID: 21673
	private Action _closeCallback;

	// Token: 0x02000D15 RID: 3349
	public enum TypeInformation
	{
		// Token: 0x040054AB RID: 21675
		None,
		// Token: 0x040054AC RID: 21676
		NoConnection,
		// Token: 0x040054AD RID: 21677
		NoConnectionToServer,
		// Token: 0x040054AE RID: 21678
		NoConnectionClockChange,
		// Token: 0x040054AF RID: 21679
		NoConnectionMultiplayer,
		// Token: 0x040054B0 RID: 21680
		DisconnectFromLobby,
		// Token: 0x040054B1 RID: 21681
		MultiplayerInfo,
		// Token: 0x040054B2 RID: 21682
		MessageCenterNews,
		// Token: 0x040054B3 RID: 21683
		MultiplayerRoomIsFull,
		// Token: 0x040054B4 RID: 21684
		MultiplayerMasterHasDisconnected,
		// Token: 0x040054B5 RID: 21685
		TournamentFinished,
		// Token: 0x040054B6 RID: 21686
		ServerMaitenance,
		// Token: 0x040054B7 RID: 21687
		CustomerSupportFailed,
		// Token: 0x040054B8 RID: 21688
		ShopFailed,
		// Token: 0x040054B9 RID: 21689
		NotEnoughDiskSpace,
		// Token: 0x040054BA RID: 21690
		NoConnectionVideoAd,
		// Token: 0x040054BB RID: 21691
		RankingCampaign,
		// Token: 0x040054BC RID: 21692
		DeactivateRanking,
		// Token: 0x040054BD RID: 21693
		DeactivateMultiplayer,
		// Token: 0x040054BE RID: 21694
		VideoAdShopInfo,
		// Token: 0x040054BF RID: 21695
		VideoAdLevelMaxHearts,
		// Token: 0x040054C0 RID: 21696
		VideoAdLevelNotCompleted,
		// Token: 0x040054C1 RID: 21697
		VideoAdNotAvailable,
		// Token: 0x040054C2 RID: 21698
		InAppDebugFail,
		// Token: 0x040054C3 RID: 21699
		OfferWall
	}
}
