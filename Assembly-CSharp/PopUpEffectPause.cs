using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000D1A RID: 3354
public class PopUpEffectPause : ViewController
{
	// Token: 0x06006372 RID: 25458 RVA: 0x001D1360 File Offset: 0x001CF560
	public static PopUpEffectPause Create()
	{
		GameObject original = Resources.Load("Popups/PopUpPause") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopUpEffectPause component = gameObject.GetComponent<PopUpEffectPause>();
		component.Init();
		return component;
	}

	// Token: 0x06006373 RID: 25459 RVA: 0x001D1394 File Offset: 0x001CF594
	private void OverridePanel()
	{
		this.ContainerSound.gameObject.SetActive(false);
		this.ContainerOpenDragon.gameObject.SetActive(true);
		this.ContainerMusic.gameObject.SetActive(false);
		this.CotainerOpenBoosters.gameObject.SetActive(true);
	}

	// Token: 0x06006374 RID: 25460 RVA: 0x001D13E8 File Offset: 0x001CF5E8
	public void OpenDragon()
	{
		if (GameController.instance != null && GUIMain.Instance != null)
		{
			this.OnClose();
			GUIMain.Instance.OnDragonsButtonClicked();
		}
	}

	// Token: 0x06006375 RID: 25461 RVA: 0x001D1428 File Offset: 0x001CF628
	public void OpenBooster()
	{
		if (GameController.instance != null && GUIMain.Instance != null)
		{
			this.OnClose();
			GUIMain.Instance.bic.OnClick();
		}
	}

	// Token: 0x06006376 RID: 25462 RVA: 0x001D1460 File Offset: 0x001CF660
	public override void Init()
	{
		if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			this.OverridePanel();
		}
		base.Init();
		Time.timeScale = 0f;
		this._currentLevel = UserState.Instance.CurrentLevel;
		if (UserState.Instance.HasNoLives && !GameData.Instance.IsInfiniteLivesEnabled())
		{
			this.buttonRestart.SetActive(false);
		}
		LevelData levelById = GameData.Instance.GetLevelById(this._currentLevel);
		if (levelById != null)
		{
			if (GameData.Instance.GameMode == GAMEMODE.MICRO_SERIES)
			{
				this.labelLevel.SetKey("tid_initScreen_title_MICRO_SERIES", false);
				this.collectablesObj.SetActive(false);
				this.buttonRestart.SetActive(false);
				return;
			}
			if (levelById.IsNormalNode)
			{
				this.labelLevel.SetKey("tid_nodeinfo_level__title", false, new string[]
				{
					levelById.lvlworld.ToString(),
					levelById.NodeId.ToString(),
					levelById.Name
				});
			}
			else
			{
				this.labelLevel.SetKey("tid_nodeinfo_level_type__extra", false, new string[]
				{
					levelById.Name
				});
			}
		}
		this.ShowRequiredCollectableItemsForLevel();
	}

	// Token: 0x06006377 RID: 25463 RVA: 0x001D159C File Offset: 0x001CF79C
	public void onclickPlay()
	{
		if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			this.OnclickPlayConfirmation();
		}
		else
		{
			this.OnLoadPopUpConfirmation();
		}
	}

	// Token: 0x06006378 RID: 25464 RVA: 0x001D15D0 File Offset: 0x001CF7D0
	public void OnclickPlayConfirmation()
	{
		if (!this._tapButton)
		{
			IGameController.IGCInstance.LevelEnd(false);
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonMovementController.DisablePad();
			DLTrackerHelper.StageCompletedDragons(GameController.instance.GetUsedDragons());
			UserState.Instance.LevelComplete(0, false, false, true, false, (int)GameController.instance.GetTime(), GameController.instance.GetUsedDragonsCount(), GameController.instance._skinsUsed, GameController.instance._enemyKilledCounter, GameController.instance._enemyDamageAmount, GameController.instance._itemPickedCounter, GameController.instance._itemPickedPotionHpCounter, GameController.instance._piecesLostCounter, GameController.instance.CurrentLife, 0, null, (!(MultiplayerGameController.instance == null)) ? MultiplayerGameController.instance.MultiplayerRace.GetFinalRanking(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().playerID) : 0, false);
			Time.timeScale = 1f;
			UserState.Instance.LifeLost("Campaign");
			TransitionScreenController.GoToScene(SceneManager.GetActiveScene().name, true);
			this._tapButton = true;
		}
	}

	// Token: 0x06006379 RID: 25465 RVA: 0x001D16F8 File Offset: 0x001CF8F8
	public override void OnClose()
	{
		GameController.instance.GuiMain.PauseGameWithPopup(false, true, POPUP_TYPE.BASE);
		ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
		base.OnClose();
	}

	// Token: 0x0600637A RID: 25466 RVA: 0x001D172C File Offset: 0x001CF92C
	public void onExit()
	{
		if (!UserState.Instance.IsMicroSerieActive())
		{
			IGameController.IGCInstance.LevelEnd(false);
			DLTrackerHelper.StageCompletedDragons(GameController.instance.GetUsedDragons());
			UserState.Instance.LevelComplete(0, false, true, false, false, (int)GameController.instance.GetTime(), GameController.instance.GetUsedDragonsCount(), GameController.instance._skinsUsed, GameController.instance._enemyKilledCounter, GameController.instance._enemyDamageAmount, GameController.instance._itemPickedCounter, GameController.instance._itemPickedPotionHpCounter, GameController.instance._piecesLostCounter, GameController.instance.CurrentLife, 0, null, (!(MultiplayerGameController.instance == null)) ? MultiplayerGameController.instance.MultiplayerRace.GetFinalRanking(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().playerID) : 0, false);
			Time.timeScale = 1f;
			TransitionScreenController.GoToInitScreen(false, true);
			GameController.instance.GuiMain.PauseGameWithPopup(false, true, POPUP_TYPE.BASE);
		}
		else
		{
			GameModeMicro gameModeMicro = (GameModeMicro)GameController.instance.GameMode;
			gameModeMicro.SetDeathSource("ExitButton");
			gameModeMicro.Exit();
			this.OnClose();
			if (GameController.instance.JoystickControllerRef)
			{
				GameController.instance.JoystickControllerRef.DeactivateCurrentJoystick(false);
			}
			UIController.Instance.ShowBlockScreen(false);
		}
	}

	// Token: 0x0600637B RID: 25467 RVA: 0x001D1888 File Offset: 0x001CFA88
	private void OnLoadPopUpConfirmation()
	{
		Time.timeScale = 1f;
		UIController.Instance.Push(POPUP_TYPE.RESTART_CONFIRMATION, true);
	}

	// Token: 0x0600637C RID: 25468 RVA: 0x001D18A4 File Offset: 0x001CFAA4
	private void SetInfoToObj(GameObject obj, int maxItems, int amountItems)
	{
		obj.GetComponentInChildren<UILabel>().enabled = (maxItems > 0);
		obj.GetComponentInChildren<UILabel>().SetKey("tid_powerup_remaining_uses", false, new string[]
		{
			amountItems.ToString(),
			maxItems.ToString()
		});
	}

	// Token: 0x0600637D RID: 25469 RVA: 0x001D18EC File Offset: 0x001CFAEC
	private void ShowRequiredCollectableItemsForLevel()
	{
		int allSpawnResourcesInLevelByTypeAndLevelId = GameData.Instance.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.GEMS, this._currentLevel);
		int allSpawnResourcesInLevelByTypeAndLevelId2 = GameData.Instance.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.RED_CRYSTAL, this._currentLevel);
		int allSpawnResourcesInLevelByTypeAndLevelId3 = GameData.Instance.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.KEY, this._currentLevel);
		if (allSpawnResourcesInLevelByTypeAndLevelId > 0)
		{
			this.SetInfoToObj(this.GemsPicked, allSpawnResourcesInLevelByTypeAndLevelId, UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.GEMS, this._currentLevel) + GameController.instance.GetCurrentItemsPicked(GameResourcesManager.ResourceType.GEMS));
		}
		else
		{
			NGUITools.Destroy(this.GemsPicked);
		}
		if (allSpawnResourcesInLevelByTypeAndLevelId2 > 0)
		{
			this.SetInfoToObj(this.RedCrystalsPicked, allSpawnResourcesInLevelByTypeAndLevelId2, UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.RED_CRYSTAL, this._currentLevel) + GameController.instance.GetCurrentItemsPicked(GameResourcesManager.ResourceType.RED_CRYSTAL));
		}
		else
		{
			NGUITools.Destroy(this.RedCrystalsPicked);
		}
		if (allSpawnResourcesInLevelByTypeAndLevelId3 > 0)
		{
			this.SetInfoToObj(this.KeysPicked, allSpawnResourcesInLevelByTypeAndLevelId3, UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.KEY, this._currentLevel) + GameController.instance.GetCurrentItemsPicked(GameResourcesManager.ResourceType.KEY));
		}
		else
		{
			NGUITools.Destroy(this.KeysPicked);
		}
		this.GridCollectableItems.Reposition();
		this.collectablesObj.SetActive(allSpawnResourcesInLevelByTypeAndLevelId2 > 0 || allSpawnResourcesInLevelByTypeAndLevelId3 > 0);
	}

	// Token: 0x040054FD RID: 21757
	public UILabel labelLevel;

	// Token: 0x040054FE RID: 21758
	public UILabel labelPlay;

	// Token: 0x040054FF RID: 21759
	public GameObject collectablesObj;

	// Token: 0x04005500 RID: 21760
	public GameObject buttonRestart;

	// Token: 0x04005501 RID: 21761
	public GameObject GemsPicked;

	// Token: 0x04005502 RID: 21762
	public GameObject RedCrystalsPicked;

	// Token: 0x04005503 RID: 21763
	public GameObject KeysPicked;

	// Token: 0x04005504 RID: 21764
	public GameObject ContainerOpenDragon;

	// Token: 0x04005505 RID: 21765
	public GameObject ContainerSound;

	// Token: 0x04005506 RID: 21766
	public GameObject CotainerOpenBoosters;

	// Token: 0x04005507 RID: 21767
	public GameObject ContainerMusic;

	// Token: 0x04005508 RID: 21768
	public UIGrid GridCollectableItems;

	// Token: 0x04005509 RID: 21769
	private int _currentLevel;

	// Token: 0x0400550A RID: 21770
	private bool _tapButton;
}
