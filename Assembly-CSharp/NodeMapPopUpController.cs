using System;
using System.Collections;
using SocialPoint.Login;
using UnityEngine;

// Token: 0x02000C34 RID: 3124
public class NodeMapPopUpController : MonoBehaviour
{
	// Token: 0x17000B24 RID: 2852
	// (get) Token: 0x06005DD0 RID: 24016 RVA: 0x001AE594 File Offset: 0x001AC794
	// (set) Token: 0x06005DD1 RID: 24017 RVA: 0x001AE59C File Offset: 0x001AC79C
	public bool PopUpClicked
	{
		get
		{
			return this._popUpClicked;
		}
		set
		{
			this._popUpClicked = value;
		}
	}

	// Token: 0x06005DD2 RID: 24018 RVA: 0x001AE5A8 File Offset: 0x001AC7A8
	private void Awake()
	{
		NodeMapPopUpController[] array = UnityEngine.Object.FindObjectsOfType<NodeMapPopUpController>();
		if (array.Length == 1)
		{
			SharedDataDragon.Instance.nodeMapPopUpController = this;
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}
		else
		{
			Debug.LogError("NodeMapPopUpController instance already exists");
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06005DD3 RID: 24019 RVA: 0x001AE5F4 File Offset: 0x001AC7F4
	public void ShowPopUpPlayAfterEvent(int levelId)
	{
		if (!this.ExitButton)
		{
			if (UserState.Instance.HasNoLives && !GameData.Instance.IsInfiniteLivesEnabled())
			{
				this.ShowPopUpNoLives(null);
			}
			else
			{
				this.ShowPopUpPlay(levelId);
			}
		}
		this.ExitButton = false;
		this.OpenPlay(levelId);
	}

	// Token: 0x06005DD4 RID: 24020 RVA: 0x001AE64C File Offset: 0x001AC84C
	public void OpenPlay(int levelId)
	{
		if (!UIController.Instance.ViewControllerExists(POPUP_TYPE.PLAY))
		{
			if (GameData.Instance.UseDefeatBossFeature())
			{
				if (!UIController.Instance.ViewControllerExists(POPUP_TYPE.DEFEAT_BOSS))
				{
					CampaignPhaseUserState currentCampaign = UserState.Instance.GetCurrentCampaign();
					if (!currentCampaign.BossUnlocked)
					{
						LevelUserState levelUserStateById = UserState.Instance.GetLevelUserStateById(GameData.Instance.GameMode, levelId);
						if (NodeMapHelper.IsBossNode(GAMEMODE.EPISODE, levelId) && !levelUserStateById.IsComplete)
						{
							PopUpEffectDefeatBoss popUpEffectDefeatBoss = (PopUpEffectDefeatBoss)UIController.Instance.Push(POPUP_TYPE.DEFEAT_BOSS, true);
							popUpEffectDefeatBoss.Initialize(levelId);
							return;
						}
					}
				}
				else
				{
					UIController.Instance.PopUntil(POPUP_TYPE.BASE);
				}
			}
			if (UserState.Instance.HasNoLives && !GameData.Instance.IsInfiniteLivesEnabled())
			{
				this.ShowPopUpNoLives(null);
			}
			else
			{
				this.ShowPopUpPlay(levelId);
			}
		}
	}

	// Token: 0x06005DD5 RID: 24021 RVA: 0x001AE728 File Offset: 0x001AC928
	public bool CheckWalkDragonInNodeMap()
	{
		return false;
	}

	// Token: 0x06005DD6 RID: 24022 RVA: 0x001AE738 File Offset: 0x001AC938
	public void ShowRatePopup()
	{
		PopupRateController popupRateController = (PopupRateController)UIController.Instance.Push(POPUP_TYPE.RATE_POPUP, true);
		popupRateController.SetMode(PopupRateController.Mode.HavingFun);
	}

	// Token: 0x06005DD7 RID: 24023 RVA: 0x001AE760 File Offset: 0x001AC960
	public void ShowUpgradeLevelPopup()
	{
		PopupForceUpgrade popupForceUpgrade = (PopupForceUpgrade)UIController.Instance.Push(POPUP_TYPE.FORCE_UPGRADE, true);
		if (popupForceUpgrade != null)
		{
			popupForceUpgrade.SetUpgradeLevel();
		}
	}

	// Token: 0x06005DD8 RID: 24024 RVA: 0x001AE794 File Offset: 0x001AC994
	public void ShowUpgradePopup()
	{
		PopupForceUpgrade popupForceUpgrade = (PopupForceUpgrade)UIController.Instance.Push(POPUP_TYPE.FORCE_UPGRADE, true);
		if (popupForceUpgrade != null)
		{
			popupForceUpgrade.SetUpgrade(false, HttpConnectionManager.Instance.UserId.ToString(), null);
		}
	}

	// Token: 0x06005DD9 RID: 24025 RVA: 0x001AE7DC File Offset: 0x001AC9DC
	public void ShowInbox()
	{
		PopUpEffectInboxMessageCenter popUpEffectInboxMessageCenter = (PopUpEffectInboxMessageCenter)UIController.Instance.Push(POPUP_TYPE.INBOX_MESSAGE_CENTER, true);
		PopUpEffectInboxMessageCenter popUpEffectInboxMessageCenter2 = popUpEffectInboxMessageCenter;
		popUpEffectInboxMessageCenter2.CloseResultCallback = (Action<PopUpEffectInboxMessageCenter.CloseResult>)Delegate.Combine(popUpEffectInboxMessageCenter2.CloseResultCallback, new Action<PopUpEffectInboxMessageCenter.CloseResult>(this.OnClosedInboxPopup));
	}

	// Token: 0x06005DDA RID: 24026 RVA: 0x001AE820 File Offset: 0x001ACA20
	private void OnClosedInboxPopup(PopUpEffectInboxMessageCenter.CloseResult r)
	{
		if (r == PopUpEffectInboxMessageCenter.CloseResult.LobbyProgressiveInvite)
		{
			NodemapScenesController.GoBackAndClaimProgressiveInvite();
		}
	}

	// Token: 0x06005DDB RID: 24027 RVA: 0x001AE830 File Offset: 0x001ACA30
	public void ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation typeLocalInformation)
	{
		PopUpEffectInformation popUpEffectInformation = UIController.Instance.Push(POPUP_TYPE.INFORMATION, true) as PopUpEffectInformation;
		popUpEffectInformation.SetInformation(typeLocalInformation);
	}

	// Token: 0x06005DDC RID: 24028 RVA: 0x001AE858 File Offset: 0x001ACA58
	private bool IsFirstLevel()
	{
		return UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial", "0").Value) == 1;
	}

	// Token: 0x06005DDD RID: 24029 RVA: 0x001AE88C File Offset: 0x001ACA8C
	public void ShowExternalPlatormPopup(LinkConfirmType type)
	{
		if (GameController.instance != null && !this.IsFirstLevel() && !UIController.Instance.ViewControllerExists(POPUP_TYPE.PAUSE) && GameController.instance.LevelStarted)
		{
			GameController.instance.GuiMain.PauseGameWithPopup(true, true, POPUP_TYPE.PAUSE);
		}
		if (NetworkGameController.instance != null && !NetworkGameController.instance.GUISceneController.GUIScene.pausePopup.activeSelf)
		{
			NetworkGameController.instance.GUISceneController.GUIScene.Pause();
		}
		this.ShowPlatformServicePopup(type);
	}

	// Token: 0x06005DDE RID: 24030 RVA: 0x001AE930 File Offset: 0x001ACB30
	public void ShowPlatformServicePopup(LinkConfirmType type)
	{
		PopUpEffectGameCenter popUpEffectGameCenter = UIController.Instance.Push(POPUP_TYPE.EXTERNAL_PLATFORM, true) as PopUpEffectGameCenter;
		if (popUpEffectGameCenter != null)
		{
			switch (type)
			{
			case LinkConfirmType.LinkedToLoose:
				popUpEffectGameCenter.SetExternalPlatformMessage("tid_google_play_linked_to_loose", true);
				break;
			case LinkConfirmType.LinkedToLinked:
				popUpEffectGameCenter.SetExternalPlatformMessage("tid_popup_google_play_load_link_account", true);
				break;
			case LinkConfirmType.LooseToLinked:
				popUpEffectGameCenter.SetExternalPlatformMessage("tid_popup_google_play_load_link_account", true);
				break;
			}
		}
	}

	// Token: 0x06005DDF RID: 24031 RVA: 0x001AE9AC File Offset: 0x001ACBAC
	public void ShowPopupExternalPlatformAlreadyLinkedAccount()
	{
		UIController.Instance.Push(POPUP_TYPE.EXTERNAL_PLATFORM_ALREADY_LINKED, true);
	}

	// Token: 0x06005DE0 RID: 24032 RVA: 0x001AE9BC File Offset: 0x001ACBBC
	public void ShowPopUpNoLives(Action BackButtonAction = null)
	{
		PopUpEffectNoLives popUpEffectNoLives = (PopUpEffectNoLives)UIController.Instance.Push(POPUP_TYPE.NO_LIVES, true);
		if (BackButtonAction != null)
		{
			popUpEffectNoLives.BackButtonAction = BackButtonAction;
		}
	}

	// Token: 0x06005DE1 RID: 24033 RVA: 0x001AE9EC File Offset: 0x001ACBEC
	public PopupEffectNoLivesWatchVideoAd ShowPopUpNoLivesWatchVideo()
	{
		return (PopupEffectNoLivesWatchVideoAd)UIController.Instance.Push(POPUP_TYPE.NO_LIVES_WATCH_VIDEO, true);
	}

	// Token: 0x06005DE2 RID: 24034 RVA: 0x001AEA00 File Offset: 0x001ACC00
	public void ShopPopUpMoreLives()
	{
		UIController.Instance.Push(POPUP_TYPE.POPUP_MORE_LIVES, true);
	}

	// Token: 0x06005DE3 RID: 24035 RVA: 0x001AEA10 File Offset: 0x001ACC10
	public void ShowPopUpPlay(int levelId)
	{
		if (PrototypeHelper.IsPopUpPlayReady(levelId))
		{
			UIController.Instance.Push(POPUP_TYPE.PLAY, true);
		}
	}

	// Token: 0x06005DE4 RID: 24036 RVA: 0x001AEA2C File Offset: 0x001ACC2C
	public void ShowPopUpNotEnoughItems(OfferData.TransactionType triggeredBy, int resourcesNeeded)
	{
		PopUpEffectNotEnoughItems popUpEffectNotEnoughItems = (PopUpEffectNotEnoughItems)UIController.Instance.Push(POPUP_TYPE.NOT_ENOUGH, true);
		popUpEffectNotEnoughItems.Trigger = triggeredBy;
		popUpEffectNotEnoughItems.ResourcesMissing = resourcesNeeded - UserState.Instance.Gems;
	}

	// Token: 0x06005DE5 RID: 24037 RVA: 0x001AEA64 File Offset: 0x001ACC64
	public void clickNoMoreLives(Action BackButtonAction = null)
	{
		if (!this._popUpClicked)
		{
			this._popUpClicked = true;
			base.StartCoroutine(this.clickOpenNoMoreLives(BackButtonAction));
		}
	}

	// Token: 0x06005DE6 RID: 24038 RVA: 0x001AEA94 File Offset: 0x001ACC94
	public void ClickMoreLives()
	{
		if (!this._popUpClicked)
		{
			this._popUpClicked = true;
			base.StartCoroutine(this.ClickOpenMoreLives());
		}
	}

	// Token: 0x06005DE7 RID: 24039 RVA: 0x001AEAB8 File Offset: 0x001ACCB8
	public void clickNotEnoughItems(OfferData.TransactionType triggeredBy, int resourcesNeeded)
	{
		if (!this._popUpClicked)
		{
			this._popUpClicked = true;
			base.StartCoroutine(this.clickOpenNotEnoughItems(triggeredBy, resourcesNeeded));
		}
	}

	// Token: 0x06005DE8 RID: 24040 RVA: 0x001AEADC File Offset: 0x001ACCDC
	private IEnumerator clickOpenNotEnoughItems(OfferData.TransactionType triggeredBy, int resourcesNeeded)
	{
		if (SharedDataDragon.Instance.nodeMapController != null)
		{
			SharedDataDragon.Instance.nodeMapController.nodeClicked = null;
		}
		this.ShowPopUpNotEnoughItems(triggeredBy, resourcesNeeded);
		yield return new WaitForSeconds(0.5f);
		this._popUpClicked = false;
		yield break;
	}

	// Token: 0x06005DE9 RID: 24041 RVA: 0x001AEB14 File Offset: 0x001ACD14
	private IEnumerator clickOpenNoMoreLives(Action BackButtonAction = null)
	{
		if (SharedDataDragon.Instance.nodeMapController != null)
		{
			SharedDataDragon.Instance.nodeMapController.nodeClicked = null;
		}
		this.ShowPopUpNoLives(BackButtonAction);
		yield return new WaitForSeconds(0.5f);
		this._popUpClicked = false;
		yield break;
	}

	// Token: 0x06005DEA RID: 24042 RVA: 0x001AEB40 File Offset: 0x001ACD40
	private IEnumerator ClickOpenMoreLives()
	{
		if (SharedDataDragon.Instance.nodeMapController != null)
		{
			SharedDataDragon.Instance.nodeMapController.nodeClicked = null;
		}
		this.ShopPopUpMoreLives();
		yield return new WaitForSeconds(0.5f);
		this._popUpClicked = false;
		yield break;
	}

	// Token: 0x06005DEB RID: 24043 RVA: 0x001AEB5C File Offset: 0x001ACD5C
	public void clickInbox()
	{
		if (!this._popUpClicked)
		{
			this._popUpClicked = true;
			base.StartCoroutine(this.clickOpenInbox());
		}
	}

	// Token: 0x06005DEC RID: 24044 RVA: 0x001AEB80 File Offset: 0x001ACD80
	public void clickLoadNodeLevel(int levelId)
	{
		if (!this._popUpClicked)
		{
			this._popUpClicked = true;
			this.OpenPlay(levelId);
			base.StartCoroutine(this.DisablePopUpClicked());
		}
	}

	// Token: 0x06005DED RID: 24045 RVA: 0x001AEBB4 File Offset: 0x001ACDB4
	private IEnumerator DisablePopUpClicked()
	{
		yield return new WaitForSeconds(0.5f);
		this._popUpClicked = false;
		yield break;
	}

	// Token: 0x06005DEE RID: 24046 RVA: 0x001AEBD0 File Offset: 0x001ACDD0
	private IEnumerator clickOpenInbox()
	{
		yield return new WaitForSeconds(0.2f);
		SharedDataDragon.Instance.nodeMapPopUpController.ShowInbox();
		this._popUpClicked = false;
		yield break;
	}

	// Token: 0x06005DEF RID: 24047 RVA: 0x001AEBEC File Offset: 0x001ACDEC
	public void EnableTouchesNoPopup(bool enabled, GameObject parent, bool forceDisable = true)
	{
		PrototypeHelper.UpdateCollidersVisibility(enabled, parent, forceDisable);
	}

	// Token: 0x04004E5D RID: 20061
	public bool ExitButton;

	// Token: 0x04004E5E RID: 20062
	public Camera CameraTutorial;

	// Token: 0x04004E5F RID: 20063
	public NodeMapPopUpController.PopupOpen notEnoughType;

	// Token: 0x04004E60 RID: 20064
	public bool FirstTimeEnter = true;

	// Token: 0x04004E61 RID: 20065
	private bool _popUpClicked;

	// Token: 0x02000C35 RID: 3125
	public enum PopupOpen
	{
		// Token: 0x04004E63 RID: 20067
		ANY,
		// Token: 0x04004E64 RID: 20068
		PLAY,
		// Token: 0x04004E65 RID: 20069
		GATE,
		// Token: 0x04004E66 RID: 20070
		SHOP,
		// Token: 0x04004E67 RID: 20071
		SHOP_GOLD,
		// Token: 0x04004E68 RID: 20072
		SHOP_GEMS,
		// Token: 0x04004E69 RID: 20073
		NOT_ENOUGHT_COINS,
		// Token: 0x04004E6A RID: 20074
		NOT_ENOUGHT_GEMS,
		// Token: 0x04004E6B RID: 20075
		NOT_ENOUGHT_LIVES,
		// Token: 0x04004E6C RID: 20076
		NOT_ENOUGHT_ENERGY,
		// Token: 0x04004E6D RID: 20077
		NOT_ENOUGHT_BLUE_CRYSTALS,
		// Token: 0x04004E6E RID: 20078
		NOT_ENOUGHT_RED_CRYSTALS,
		// Token: 0x04004E6F RID: 20079
		STORAGE,
		// Token: 0x04004E70 RID: 20080
		DRAGON_BOOK,
		// Token: 0x04004E71 RID: 20081
		DRAGON_SELECT,
		// Token: 0x04004E72 RID: 20082
		DRAGON_UPGRADE,
		// Token: 0x04004E73 RID: 20083
		DRAGON_UPGRADE_SKIN,
		// Token: 0x04004E74 RID: 20084
		MULTIPLAYER_LOBBY
	}
}
