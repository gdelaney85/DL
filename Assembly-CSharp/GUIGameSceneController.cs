using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A78 RID: 2680
public class GUIGameSceneController : MonoBehaviour
{
	// Token: 0x06004EA9 RID: 20137 RVA: 0x001638DC File Offset: 0x00161ADC
	private void EnableShadowPlayer(bool enabled)
	{
		if (IGameController.IGCInstance != null)
		{
			List<ProxyPlayer> proxyPlayers = IGameController.IGCInstance.ProxyPlayers;
			for (int i = 0; i < proxyPlayers.Count; i++)
			{
				if (proxyPlayers[i] != null && !(proxyPlayers[i].GetDragon() == null))
				{
					if (enabled)
					{
						proxyPlayers[i].GetDragon().EnableShadow();
					}
					else
					{
						proxyPlayers[i].GetDragon().DisableShadow();
					}
				}
			}
		}
	}

	// Token: 0x06004EAA RID: 20138 RVA: 0x00163970 File Offset: 0x00161B70
	private void Start()
	{
		this.ResetGUI();
	}

	// Token: 0x06004EAB RID: 20139 RVA: 0x00163978 File Offset: 0x00161B78
	public void ResetGUI()
	{
		if (GameData.Instance.GameMode != GAMEMODE.MICRO_SERIES)
		{
			this.HideGameGUI();
		}
		if (GameRoomRewardController.instance != null)
		{
			this.ShowGUIRewardRoom();
		}
		else
		{
			bool asBool = GameData.Instance.GetGlobalByKey("use_share_feature", "0").AsBool;
			if (asBool && ScreenShotController.IsValid)
			{
				base.StartCoroutine(this.CoroutineFirstScreenShot());
			}
			if (GameData.Instance.GameMode != GAMEMODE.MICRO_SERIES)
			{
				this.ShowGoals(true);
			}
		}
	}

	// Token: 0x06004EAC RID: 20140 RVA: 0x00163A08 File Offset: 0x00161C08
	private IEnumerator CoroutineFirstScreenShot()
	{
		yield return 0;
		this.EnableShadowPlayer(false);
		ScreenShotController.Instance.MakeFirstScreenShot();
		this.EnableShadowPlayer(true);
		yield break;
	}

	// Token: 0x06004EAD RID: 20141 RVA: 0x00163A24 File Offset: 0x00161C24
	private void OnDestroy()
	{
		this.GUIManager = null;
		this.GUIGoals = null;
		this.GUILoose = null;
		this.GUIDialogBossScreen = null;
		this.GUISceneRewardRoom = null;
		this.GUIScene = null;
	}

	// Token: 0x06004EAE RID: 20142 RVA: 0x00163A5C File Offset: 0x00161C5C
	private void OnDisable()
	{
		this.ReleaseLevelFailScreen();
		this.ReleaseRewardRoom();
	}

	// Token: 0x06004EAF RID: 20143 RVA: 0x00163A6C File Offset: 0x00161C6C
	public void ResetPanels()
	{
		this.GUIManager.Reset();
		this.GUIScene.Reset();
	}

	// Token: 0x06004EB0 RID: 20144 RVA: 0x00163A84 File Offset: 0x00161C84
	private void ShowGUIRewardRoom()
	{
		this.GUIManager.gameObject.SetActive(false);
		this.GUIScene.gameObject.SetActive(false);
		if (ServiceLocator.IsValid)
		{
			this.GUISceneRewardRoom = ServiceLocator.Instance.InGameGUIControllersSpawner.SpawnRewardRoomPrefab();
		}
		else
		{
			Debug.LogWarning("Could not load the RewardRoom Controller. ServiceLocator is not valid!");
		}
	}

	// Token: 0x06004EB1 RID: 20145 RVA: 0x00163AE4 File Offset: 0x00161CE4
	public void ShowGoals(bool show)
	{
		this.GUIGoals.gameObject.SetActive(show);
	}

	// Token: 0x06004EB2 RID: 20146 RVA: 0x00163AF8 File Offset: 0x00161CF8
	public void HideGameGUI()
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.LockBackButton();
		}
		if (GameController.instance != null)
		{
			GameController.instance.ActivateJoystick(false, false);
		}
		this.GUIScene.gameObject.SetActive(false);
	}

	// Token: 0x06004EB3 RID: 20147 RVA: 0x00163B4C File Offset: 0x00161D4C
	public void ShowGameGUI()
	{
		GUIMain.Instance.LifeDragon.Reset();
		this.GUIGoals.gameObject.SetActive(false);
		this.GUIManager.gameObject.SetActive(true);
		this.GUIScene.gameObject.SetActive(true);
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(new Action(this.GUIScene.Pause), true);
		}
	}

	// Token: 0x06004EB4 RID: 20148 RVA: 0x00163BC8 File Offset: 0x00161DC8
	public void ShowCompleteLevel()
	{
		EndLevelInfo.Instance.LevelCompleted = true;
		EndLevelInfo.Instance.Init(GameController.instance);
		ServiceLocator.Instance.LoadingManager.LoadLevelAsync("EndLevelScene");
	}

	// Token: 0x06004EB5 RID: 20149 RVA: 0x00163C04 File Offset: 0x00161E04
	public void ShowLevelLoose(bool show)
	{
		EndLevelInfo.Instance.Init(GameController.instance);
		bool globalSettingsByKeyBool = GameData.Instance.GetGlobalSettingsByKeyBool("use_continues", true);
		bool flag = globalSettingsByKeyBool && GameController.instance.GameMode.CanContinue;
		if (!flag)
		{
			this.GUIScene.gameObject.SetActive(!show);
		}
		this.PrepareAndShowLoseScreen(flag);
	}

	// Token: 0x06004EB6 RID: 20150 RVA: 0x00163C6C File Offset: 0x00161E6C
	private void PrepareAndShowLoseScreen(bool canShowRevive)
	{
		if (canShowRevive)
		{
			this.ShowPopUpRevive();
		}
		else
		{
			this.ShowFailScreen();
		}
	}

	// Token: 0x06004EB7 RID: 20151 RVA: 0x00163C88 File Offset: 0x00161E88
	private void ShowPopUpRevive()
	{
		PopupRevive popupRevive = UIController.Instance.Push(POPUP_TYPE.POPUP_REVIVE, false) as PopupRevive;
		popupRevive.SetCallbacks(new Action(this.ShowFailScreen), new Action(this.ContinueReviveButton));
		UIController.Instance.EnableBlockScreen(true, false);
	}

	// Token: 0x06004EB8 RID: 20152 RVA: 0x00163CD4 File Offset: 0x00161ED4
	private void ShowFailScreen()
	{
		this.GUILoose = ServiceLocator.Instance.InGameGUIControllersSpawner.SpawnFailScreenPrefab();
	}

	// Token: 0x06004EB9 RID: 20153 RVA: 0x00163CEC File Offset: 0x00161EEC
	private void ReleaseLevelFailScreen()
	{
		if (this.GUILoose != null)
		{
			this.GUILoose = null;
			if (ServiceLocator.IsValid && ServiceLocator.Instance.InGameGUIControllersSpawner != null)
			{
				ServiceLocator.Instance.InGameGUIControllersSpawner.ReleaseFailScreen();
			}
		}
	}

	// Token: 0x06004EBA RID: 20154 RVA: 0x00163D40 File Offset: 0x00161F40
	private void ReleaseRewardRoom()
	{
		if (this.GUISceneRewardRoom != null)
		{
			this.GUISceneRewardRoom = null;
			if (ServiceLocator.IsValid && ServiceLocator.Instance.InGameGUIControllersSpawner != null)
			{
				ServiceLocator.Instance.InGameGUIControllersSpawner.ReleaseRewardRoom();
			}
		}
	}

	// Token: 0x06004EBB RID: 20155 RVA: 0x00163D94 File Offset: 0x00161F94
	private void ContinueReviveButton()
	{
		if (this != null)
		{
			base.StartCoroutine(this.ContinueToRestartPoint());
		}
	}

	// Token: 0x06004EBC RID: 20156 RVA: 0x00163DB0 File Offset: 0x00161FB0
	private IEnumerator ContinueToRestartPoint()
	{
		yield return new WaitForSeconds(0.5f);
		GameController.instance.GameMode.Continue();
		ProxyPlayer playerProxy = IGameController.IGCInstance.PlayerControllerProxyRef;
		DragonCharacterController dragon = playerProxy.GetDragon();
		dragon.GetLifePlayer().Restart();
		GameController.instance.ShowGUIScene();
		IGameController.IGCInstance.JoystickControllerRef.ForceActivateCurrentJoystick();
		if (IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().PowerUpDragonController.HasPowerUpAttack())
		{
			GameController.instance.ForceAttackButton();
		}
		GameController.instance.GuiMain.ShowLevelTimer(true);
		GameController.instance.ContinuePlaying(playerProxy);
		GameController.instance.ReviveSoundMusic();
		yield break;
	}

	// Token: 0x04003E44 RID: 15940
	public Transform UIRoot;

	// Token: 0x04003E45 RID: 15941
	public GUIManager GUIManager;

	// Token: 0x04003E46 RID: 15942
	public GUIGoals GUIGoals;

	// Token: 0x04003E47 RID: 15943
	public GUIMain GUIScene;

	// Token: 0x04003E48 RID: 15944
	[HideInInspector]
	public GUILevelFailController GUILoose;

	// Token: 0x04003E49 RID: 15945
	[HideInInspector]
	public GUIMainRewardRoom GUISceneRewardRoom;

	// Token: 0x04003E4A RID: 15946
	[HideInInspector]
	public GUIDialogBoss GUIDialogBossScreen;
}
