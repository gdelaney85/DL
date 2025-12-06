using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200094B RID: 2379
public class DebugMainPanel : IDebugPanel
{
	// Token: 0x060044EF RID: 17647 RVA: 0x0012D0A8 File Offset: 0x0012B2A8
	public DebugMainPanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x060044F0 RID: 17648 RVA: 0x0012D0B4 File Offset: 0x0012B2B4
	public override void Start()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Info", Color.white, new IDebugPanel.Function(this.ShowInfo), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Show COPPA/GDPR Popup", Color.white, new IDebugPanel.Function(this.ShowCoppaPopup), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("TEST FOR UNITY QA", Color.white, new IDebugPanel.Function(this.UnlockForUnityQA), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Log", Color.white, new IDebugPanel.Function(this.ShowLog), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("BackEnd", Color.white, new IDebugPanel.Function(this.ShowOnline), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("LEVEL DESIGN", Color.white, new IDebugPanel.Function(this.ShowLevelDesign), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Resources", Color.white, new IDebugPanel.Function(this.ShowResources), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Cheats", Color.white, new IDebugPanel.Function(this.ShowCheats), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Unity", Color.white, new IDebugPanel.Function(this.ShowUnity), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("GFX Toolbox", Color.white, new IDebugPanel.Function(this.ShowGFXToolbox), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Device Stats", Color.white, new IDebugPanel.Function(this.ShowStats), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Take SnapShot memory", Color.white, new IDebugPanel.Function(this.TakeSnapShot), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Performance Info", Color.white, new IDebugPanel.Function(this.ShowPerformace), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Localization", Color.white, new IDebugPanel.Function(this.ShowLocalization), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Develop Tests", Color.white, new IDebugPanel.Function(this.ShowDevelop), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Dragons", Color.white, new IDebugPanel.Function(this.ShowDragonPanel), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Enemies", Color.white, new IDebugPanel.Function(this.ShowEnemyPanel), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Joystick", Color.white, new IDebugPanel.Function(this.ShowJoystick), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Multiplayer Cheats", Color.white, new IDebugPanel.Function(this.ShowMPCheats), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Tournament", Color.white, new IDebugPanel.Function(this.ShowTournament), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Facebook", Color.white, new IDebugPanel.Function(this.ShowFacebook), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Video Ads", Color.white, new IDebugPanel.Function(this.ShowVideoAds), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Achievements", Color.white, new IDebugPanel.Function(this.ShowAchievements), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Reset Rate Popup", Color.white, new IDebugPanel.Function(this.ResetRatePopup), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Show Having Fun Popup", Color.white, new IDebugPanel.Function(this.ShowHavingFunPopup), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Show Recommend Facebook", Color.white, new IDebugPanel.Function(this.ShowRecommendFacebookPopup), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Reset Recommend Facebook", Color.white, new IDebugPanel.Function(this.ResetRecommendFacebook), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Prog-Invite: inbox invite", Color.white, new IDebugPanel.Function(this.ProgressiveInviteAddFriendRequest), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Prog-Invite: claim node", Color.white, new IDebugPanel.Function(this.ProgressiveInviteIncrementClaimed), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Hide FPS Counter", Color.white, new IDebugPanel.Function(this.HideFPSCounter), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Hide Admin Panel", Color.white, new IDebugPanel.Function(this.HideAdminPanel), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Close Admin Panel", Color.white, new IDebugPanel.Function(this.DisableAdminPanel), 0));
		this._infoPanel = new DebugInfoPanel(this._rootPanel, this);
		this._infoPanel.Start();
		this._versionLegacyPanel = new DebugVersionLegacyPanel(this._rootPanel, this);
		this._versionLegacyPanel.Start();
		this._statsPanel = new DebugStatsPanel(this._rootPanel, this);
		this._statsPanel.Start();
		this._snapShotPanel = new DebugSnapShotPanel(this._rootPanel, this);
		this._snapShotPanel.Start();
		this._logPanel = new DebugLogPanel(this._rootPanel, this);
		this._logPanel.Start();
		this._onlinePanel = new DebugOnlinePanel(this._rootPanel, this);
		this._onlinePanel.Start();
		this._levelDesignPanel = new DebugLevelDesignPanel(this._rootPanel, this);
		this._levelDesignPanel.Start();
		this._tournamentPanel = new DebugTournamentPanel(this._rootPanel, this);
		this._tournamentPanel.Start();
		this._facebookPanel = new DebugFacebookPanel(this._rootPanel, this);
		this._facebookPanel.Start();
		this._enemyPanel = new DebugEnemyPanel(this._rootPanel, this);
		this._enemyPanel.Start();
		this._cheatPanel = new DebugCheatPanel(this._rootPanel, this);
		this._cheatPanel.Start();
		this._resourcesPanel = new DebugResourcesPanel(this._rootPanel, this);
		this._resourcesPanel.Start();
		this._debugDragonPanel = new DebugDragonPanel(this._rootPanel, this);
		this._debugDragonPanel.Start();
		this._joystickPanel = new DebugJoystickPanel(this._rootPanel, this);
		this._joystickPanel.Start();
		this._developPanel = new DebugDevelopPanel(this._rootPanel, this);
		this._developPanel.Start();
		this._unityPanel = new DebugUnityPanel(this._rootPanel, this);
		this._unityPanel.Start();
		this._gfxPanel = new DebugGFXPanel(this._rootPanel, this);
		this._gfxPanel.Start();
		this._performancePanel = new DebugPerformancePanel(this._rootPanel, this);
		this._performancePanel.Start();
		this._mpCheatPanel = new DebugMultiplayerCheatPanel(this._rootPanel, this);
		this._mpCheatPanel.Start();
		this._localizePanel = new DebugLocalizePanel(this._rootPanel, this);
		this._localizePanel.Start();
		this._videoAdsPanel = new DebugVideoAdsPanel(this._rootPanel, this);
		this._videoAdsPanel.Start();
		this._achievementsPanel = new DebugAchievementsPanel(this._rootPanel, this);
		this._achievementsPanel.Start();
	}

	// Token: 0x060044F1 RID: 17649 RVA: 0x0012D82C File Offset: 0x0012BA2C
	public override void OnDestroy()
	{
		if (this._statsPanel != null)
		{
			this._statsPanel.OnDestroy();
		}
		if (this._logPanel != null)
		{
			this._logPanel.OnDestroy();
		}
		if (this._snapShotPanel != null)
		{
			this._snapShotPanel.OnDestroy();
		}
	}

	// Token: 0x060044F2 RID: 17650 RVA: 0x0012D87C File Offset: 0x0012BA7C
	public override void OnEnable()
	{
	}

	// Token: 0x060044F3 RID: 17651 RVA: 0x0012D880 File Offset: 0x0012BA80
	public override void OnDisable()
	{
		if (this._snapShotPanel != null)
		{
			this._snapShotPanel.OnDisable();
		}
	}

	// Token: 0x060044F4 RID: 17652 RVA: 0x0012D898 File Offset: 0x0012BA98
	public override void Update()
	{
	}

	// Token: 0x060044F5 RID: 17653 RVA: 0x0012D89C File Offset: 0x0012BA9C
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, null, null, 200, 40);
	}

	// Token: 0x060044F6 RID: 17654 RVA: 0x0012D8B4 File Offset: 0x0012BAB4
	private void UnlockForUnityQA(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminGiveCoins();
		UserState.Instance.AdminGiveGems();
		if (UIController.Instance)
		{
			UIController.Instance.HideTopBlockScreen();
		}
		UserState.Instance.EndTutorial(GameData.Instance.GetTutorialConfigData(TutorialManager.Tutorials.FIRST_SESSION).IdRootTutorial);
		UserState.Instance.EndTutorial(GameData.Instance.GetTutorialConfigData(TutorialManager.Tutorials.FAST_TRACK).IdRootTutorial);
		UserState.Instance.EndTutorial(GameData.Instance.GetTutorialConfigData(TutorialManager.Tutorials.UNLOCK_PREMIUM_EPISODE).IdRootTutorial);
		TutorialManager.Instance.FinishTutorial();
		ServiceLocator.Instance.AllowSync(true);
		UserState.Instance.ForceCompleteLevel(GAMEMODE.EPISODE, "episode_6", 110, true);
		UIController.Instance.HideTopBlockScreen();
		UserState.Instance.SaveState(true);
		ServiceLocator.Instance.LoadInitScreen(false);
	}

	// Token: 0x060044F7 RID: 17655 RVA: 0x0012D988 File Offset: 0x0012BB88
	private void ShowInfo(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._infoPanel);
	}

	// Token: 0x060044F8 RID: 17656 RVA: 0x0012D99C File Offset: 0x0012BB9C
	private void ShowVersionLegacy(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._versionLegacyPanel);
	}

	// Token: 0x060044F9 RID: 17657 RVA: 0x0012D9B0 File Offset: 0x0012BBB0
	private void ShowStats(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._statsPanel);
	}

	// Token: 0x060044FA RID: 17658 RVA: 0x0012D9C4 File Offset: 0x0012BBC4
	private void ResetRatePopup(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.DebugResetRatePopup();
	}

	// Token: 0x060044FB RID: 17659 RVA: 0x0012D9D0 File Offset: 0x0012BBD0
	private void ShowHavingFunPopup(IDebugPanel.DebugButtonInfo info)
	{
		PopupRateController popupRateController = (PopupRateController)UIController.Instance.Push(POPUP_TYPE.RATE_POPUP, true);
		popupRateController.SetMode(PopupRateController.Mode.HavingFun);
	}

	// Token: 0x060044FC RID: 17660 RVA: 0x0012D9F8 File Offset: 0x0012BBF8
	private void ShowCoppaPopup(IDebugPanel.DebugButtonInfo info)
	{
		PopupCoppaController popupCoppaController = (PopupCoppaController)UIController.Instance.Push(POPUP_TYPE.COPPA_POPUP, true);
		popupCoppaController.setSkippable(false);
	}

	// Token: 0x060044FD RID: 17661 RVA: 0x0012DA20 File Offset: 0x0012BC20
	private void ShowRecommendFacebookPopup(IDebugPanel.DebugButtonInfo info)
	{
		UserState.Instance.ShowFacebookGift(PopupFacebookGiftController.Mode.Recommendation);
	}

	// Token: 0x060044FE RID: 17662 RVA: 0x0012DA30 File Offset: 0x0012BC30
	private void ResetRecommendFacebook(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.LastTimeRecommendedFacebookConnect = 0;
		UserState.Instance.GivenFacebookGift = false;
	}

	// Token: 0x060044FF RID: 17663 RVA: 0x0012DA48 File Offset: 0x0012BC48
	private void ProgressiveInviteAddFriendRequest(IDebugPanel.DebugButtonInfo buttonInfo)
	{
	}

	// Token: 0x06004500 RID: 17664 RVA: 0x0012DA4C File Offset: 0x0012BC4C
	private void ProgressiveInviteIncrementClaimed(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		GameData.Instance.ProgressiveInviteManager.ClaimFriend();
		CommandHelper.ProgressiveInviteIncrementClaimed();
	}

	// Token: 0x06004501 RID: 17665 RVA: 0x0012DA64 File Offset: 0x0012BC64
	private void TakeSnapShot(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._snapShotPanel);
	}

	// Token: 0x06004502 RID: 17666 RVA: 0x0012DA78 File Offset: 0x0012BC78
	private void ShowMPCheats(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._mpCheatPanel);
	}

	// Token: 0x06004503 RID: 17667 RVA: 0x0012DA8C File Offset: 0x0012BC8C
	private void ShowLog(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._logPanel);
	}

	// Token: 0x06004504 RID: 17668 RVA: 0x0012DAA0 File Offset: 0x0012BCA0
	private void ShowOnline(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._onlinePanel);
	}

	// Token: 0x06004505 RID: 17669 RVA: 0x0012DAB4 File Offset: 0x0012BCB4
	private void ShowLevelDesign(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._levelDesignPanel);
	}

	// Token: 0x06004506 RID: 17670 RVA: 0x0012DAC8 File Offset: 0x0012BCC8
	private void ShowTournament(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._tournamentPanel);
	}

	// Token: 0x06004507 RID: 17671 RVA: 0x0012DADC File Offset: 0x0012BCDC
	private void ShowEnemyPanel(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._enemyPanel);
	}

	// Token: 0x06004508 RID: 17672 RVA: 0x0012DAF0 File Offset: 0x0012BCF0
	private void ShowFacebook(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._facebookPanel);
	}

	// Token: 0x06004509 RID: 17673 RVA: 0x0012DB04 File Offset: 0x0012BD04
	private void ShowCheats(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._cheatPanel);
	}

	// Token: 0x0600450A RID: 17674 RVA: 0x0012DB18 File Offset: 0x0012BD18
	private void ShowJoystick(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._joystickPanel);
	}

	// Token: 0x0600450B RID: 17675 RVA: 0x0012DB2C File Offset: 0x0012BD2C
	private void ShowDevelop(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._developPanel);
	}

	// Token: 0x0600450C RID: 17676 RVA: 0x0012DB40 File Offset: 0x0012BD40
	private void ShowDragonPanel(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._debugDragonPanel);
	}

	// Token: 0x0600450D RID: 17677 RVA: 0x0012DB54 File Offset: 0x0012BD54
	private void ShowUnity(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._unityPanel);
	}

	// Token: 0x0600450E RID: 17678 RVA: 0x0012DB68 File Offset: 0x0012BD68
	private void ShowGFXToolbox(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._gfxPanel);
	}

	// Token: 0x0600450F RID: 17679 RVA: 0x0012DB7C File Offset: 0x0012BD7C
	private void ShowLocalization(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._localizePanel);
	}

	// Token: 0x06004510 RID: 17680 RVA: 0x0012DB90 File Offset: 0x0012BD90
	private void ShowPerformace(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._performancePanel);
	}

	// Token: 0x06004511 RID: 17681 RVA: 0x0012DBA4 File Offset: 0x0012BDA4
	private void ShowResources(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._resourcesPanel);
	}

	// Token: 0x06004512 RID: 17682 RVA: 0x0012DBB8 File Offset: 0x0012BDB8
	private void ShowVideoAds(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._videoAdsPanel);
	}

	// Token: 0x06004513 RID: 17683 RVA: 0x0012DBCC File Offset: 0x0012BDCC
	private void HideFPSCounter(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		PrototypeHelper.RemovePerformanceInfo();
	}

	// Token: 0x06004514 RID: 17684 RVA: 0x0012DBD4 File Offset: 0x0012BDD4
	private void HideAdminPanel(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		GameObject gameObject = GameObject.Find("AdminPanel");
		if (gameObject)
		{
			gameObject.SetActive(false);
		}
	}

	// Token: 0x06004515 RID: 17685 RVA: 0x0012DC00 File Offset: 0x0012BE00
	private void DisableAdminPanel(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.AdminButtonPressed();
	}

	// Token: 0x06004516 RID: 17686 RVA: 0x0012DC10 File Offset: 0x0012BE10
	private void ShowAchievements(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._achievementsPanel);
	}

	// Token: 0x06004517 RID: 17687 RVA: 0x0012DC24 File Offset: 0x0012BE24
	public void OnLevelWasLoaded()
	{
		this._gfxPanel.OnLevelWasLoaded();
	}

	// Token: 0x040035AA RID: 13738
	private List<IDebugPanel.DebugButtonInfo> _buttons;

	// Token: 0x040035AB RID: 13739
	private DebugVersionLegacyPanel _versionLegacyPanel;

	// Token: 0x040035AC RID: 13740
	private DebugInfoPanel _infoPanel;

	// Token: 0x040035AD RID: 13741
	private DebugStatsPanel _statsPanel;

	// Token: 0x040035AE RID: 13742
	private DebugSnapShotPanel _snapShotPanel;

	// Token: 0x040035AF RID: 13743
	private DebugLogPanel _logPanel;

	// Token: 0x040035B0 RID: 13744
	private DebugOnlinePanel _onlinePanel;

	// Token: 0x040035B1 RID: 13745
	private DebugLevelDesignPanel _levelDesignPanel;

	// Token: 0x040035B2 RID: 13746
	private DebugTournamentPanel _tournamentPanel;

	// Token: 0x040035B3 RID: 13747
	private DebugFacebookPanel _facebookPanel;

	// Token: 0x040035B4 RID: 13748
	private DebugResourcesPanel _resourcesPanel;

	// Token: 0x040035B5 RID: 13749
	private DebugCheatPanel _cheatPanel;

	// Token: 0x040035B6 RID: 13750
	private DebugDragonPanel _debugDragonPanel;

	// Token: 0x040035B7 RID: 13751
	private DebugJoystickPanel _joystickPanel;

	// Token: 0x040035B8 RID: 13752
	private DebugDevelopPanel _developPanel;

	// Token: 0x040035B9 RID: 13753
	private DebugUnityPanel _unityPanel;

	// Token: 0x040035BA RID: 13754
	private DebugGFXPanel _gfxPanel;

	// Token: 0x040035BB RID: 13755
	private DebugPerformancePanel _performancePanel;

	// Token: 0x040035BC RID: 13756
	private DebugEnemyPanel _enemyPanel;

	// Token: 0x040035BD RID: 13757
	private DebugMultiplayerCheatPanel _mpCheatPanel;

	// Token: 0x040035BE RID: 13758
	private DebugLocalizePanel _localizePanel;

	// Token: 0x040035BF RID: 13759
	private DebugVideoAdsPanel _videoAdsPanel;

	// Token: 0x040035C0 RID: 13760
	private DebugAchievementsPanel _achievementsPanel;
}
