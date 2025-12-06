using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000910 RID: 2320
public class GameModeMicro : IGameMode
{
	// Token: 0x0600417C RID: 16764 RVA: 0x0011DDDC File Offset: 0x0011BFDC
	public void Awake()
	{
		GameData.Instance.GameMode = GAMEMODE.MICRO_SERIES;
		this.Respawns = 1;
	}

	// Token: 0x0600417D RID: 16765 RVA: 0x0011DDF4 File Offset: 0x0011BFF4
	public void Start()
	{
		this._spawnGhost = GameData.Instance.GetGlobalMicroSeriesByKey("ghost_active").AsBool;
		if (this._spawnGhost && UserState.Instance.MicroSeriesPlayed)
		{
			float asFloat = GameData.Instance.GetGlobalMicroSeriesByKey("ghost_time_to_spawm").AsFloat;
			float asFloat2 = GameData.Instance.GetGlobalMicroSeriesByKey("ghost_time_spawn_per_level").AsFloat;
			this._timeSpawnGhsot = asFloat - asFloat2 * (float)UserState.Instance.GetCurrentMicroSerie().LevelsCompleted;
			if (UserState.Instance.IsMicroSerieActive())
			{
				float asFloat3 = GameData.Instance.GetGlobalMicroSeriesByKey("ghost_min_spawn_time").AsFloat;
				if (this._timeSpawnGhsot < asFloat3)
				{
					this._timeSpawnGhsot = asFloat3;
				}
			}
		}
		else
		{
			this._spawnGhost = false;
		}
		if (UserState.Instance.IsMicroSerieActive())
		{
			this._waypointsToGO = UserState.Instance.GetMicroLevelWaypointsNotCleared();
		}
		else
		{
			this._waypointsToGO = new List<int>();
		}
		base.StartCoroutine(this.WaitForLoadAndStart());
	}

	// Token: 0x0600417E RID: 16766 RVA: 0x0011DEF8 File Offset: 0x0011C0F8
	private void OnDisable()
	{
		if (this.GameplayArea)
		{
			this.GameplayArea.gameObject.SetActive(false);
		}
	}

	// Token: 0x0600417F RID: 16767 RVA: 0x0011DF1C File Offset: 0x0011C11C
	private IEnumerator WaitForLoadAndStart()
	{
		while (!GameController.instance || !GameController.instance.ReadyToStart)
		{
			yield return null;
		}
		IGameController.IGCInstance.ForceRespawnWithoutOffset = true;
		GameObject player = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject;
		player.GetComponent<DragonCharacterController>().GetInputController().IgnoreInput = false;
		if (!TutorialManager.Instance.CheckIsLoadTutorials(true, TutorialManager.Tutorials.FAST_TRACK_INGAME, new TutorialManager.CallBackEndTutorial(this.StartLevel)))
		{
			this.StartLevel();
		}
		yield break;
	}

	// Token: 0x06004180 RID: 16768 RVA: 0x0011DF38 File Offset: 0x0011C138
	private void StartLevel()
	{
		if (Camera.main.GetComponent<CameraThirdPerson>() && !Camera.main.GetComponent<CameraThirdPerson>().enabled)
		{
			GameController.instance.LevelStart();
		}
		GameController.instance.AddJoystick();
		if (Camera.main.GetComponent<CameraThirdPerson>() && Camera.main.GetComponent<CameraThirdPerson>().enabled)
		{
			Camera.main.transform.GetComponent<CameraThirdPerson>().setKinematicAround(true, new Action(this.showInterface));
		}
		else
		{
			if (CameraController.Instance)
			{
				CameraHelper.UpdateTriggersCamera(true);
			}
			this.showInterface();
		}
		if (!UserState.Instance.IsMicroSerieActive() || UserState.Instance.GetCurrentMicroSerie().CurrentLevel == 1)
		{
			MasterAudio.StopAllPlaylists();
			MasterAudio.FadeAllPlaylistsToVolume(1f, 0.5f);
			this.PlayLevelMusic();
		}
	}

	// Token: 0x06004181 RID: 16769 RVA: 0x0011E028 File Offset: 0x0011C228
	private void showInterface()
	{
		GameController.instance.ShowGUIScene();
		GameController.instance.LevelStart();
		GameController.instance.GuiMain.HighScoreCoinsUpdate(this.GetTotalCoins());
	}

	// Token: 0x06004182 RID: 16770 RVA: 0x0011E060 File Offset: 0x0011C260
	public void Update()
	{
		if (IGameController.IGCInstance != null && IGameController.IGCInstance.JoystickControllerRef != null && IGameController.IGCInstance.JoystickControllerRef.FlyButton != null)
		{
			bool activeSelf = IGameController.IGCInstance.JoystickControllerRef.FlyButton.gameObject.activeSelf;
			if (!activeSelf && !IGameController.IGCInstance.LevelEnded)
			{
				IGameController.IGCInstance.JoystickControllerRef.FlyButton.gameObject.SetActive(true);
			}
			else if (activeSelf && IGameController.IGCInstance.LevelEnded)
			{
				IGameController.IGCInstance.JoystickControllerRef.FlyButton.gameObject.SetActive(false);
			}
		}
		if (this._spawnGhost && IGameController.IGCInstance.LevelStarted && !IGameController.IGCInstance.LevelEnded && this._egmc == null)
		{
			this._timeCoutnerStart += Time.deltaTime;
			if (this._timeCoutnerStart > this._timeSpawnGhsot)
			{
				this.DestroyGhost();
				Transform transform = GameObject.Find("SpawnPlayer").transform;
				if (transform != null)
				{
					this._egmc = ((GameObject)UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("Enemy_Ghost_Flyer", ResourcesFolderPathHelper.ENEMY)), transform.position + Vector3.up * 5f, transform.rotation)).GetComponent<EnemyGhostMicroChallenge>();
				}
			}
		}
		if (MicroSeriesUserState.AdminAutomaticDebug && IGameController.IGCInstance != null && IGameController.IGCInstance.LevelStarted && UnityEngine.Object.FindObjectOfType<FinalCoin>() != null)
		{
			GameObject gameObject = UnityEngine.Object.FindObjectOfType<FinalCoin>().gameObject;
			DragonCharacterController dragon = GameController.instance.PlayerControllerProxyRef.GetDragon();
			if (Vector3.Distance(gameObject.transform.position, dragon.transform.position) > 5f)
			{
				dragon.transform.position = gameObject.transform.position + Vector3.up;
			}
		}
	}

	// Token: 0x06004183 RID: 16771 RVA: 0x0011E28C File Offset: 0x0011C48C
	public override void PrepareLevel()
	{
		base.PrepareLevel();
		this.RemoveItemsInGameplay();
		this._respawnsLeft = this.Respawns;
		base.StartCoroutine(this.CreateGameplay());
	}

	// Token: 0x06004184 RID: 16772 RVA: 0x0011E2C0 File Offset: 0x0011C4C0
	public override void CoinPicked()
	{
		int totalCoins = this.GetTotalCoins();
		if (!GameController.instance.LevelEnded && UserState.Instance.IsMicroSerieActive() && this._waypointsToGO.Count > 0 && totalCoins >= this._waypointsToGO[0])
		{
			UserState.Instance.GetCurrentMicroSerie().WaypointCleared(this._waypointsToGO[0]);
			this.SpawnReward(this._waypointsToGO[0]);
			this._waypointsToGO.RemoveAt(0);
		}
		GameController.instance.GuiMain.HighScoreCoinsUpdate(totalCoins);
	}

	// Token: 0x06004185 RID: 16773 RVA: 0x0011E360 File Offset: 0x0011C560
	public override int GetTotalCoins()
	{
		int num = UserState.Instance.MicroSeriesMaxCoinsPerSession;
		if (UserState.Instance.IsMicroSerieActive())
		{
			num += UserState.Instance.GetCurrentMicroSerie().CoinsCollected;
		}
		return num + GameController.instance.GetCoins();
	}

	// Token: 0x06004186 RID: 16774 RVA: 0x0011E3A8 File Offset: 0x0011C5A8
	private void SpawnReward(int wayPoint)
	{
		MicroRewardData microWayPointByWayPoint = GameData.Instance.GetMicroWayPointByWayPoint(wayPoint);
		if (microWayPointByWayPoint != null && GameController.instance != null && GameController.instance.GuiManager != null)
		{
			DLPrefabHelper.InstantiatePanelFeedRewardExtended(GameController.instance.GuiManager.containerAppearCollectedGem.gameObject, microWayPointByWayPoint.Reward, 3f);
		}
	}

	// Token: 0x06004187 RID: 16775 RVA: 0x0011E410 File Offset: 0x0011C610
	private void RemoveItemsInGameplay()
	{
		PrototypeHelper.FindAndRemoveRecursive<LevelResourceSpawnPoint>(this.GameplayArea.transform);
	}

	// Token: 0x06004188 RID: 16776 RVA: 0x0011E424 File Offset: 0x0011C624
	private IEnumerator CreateGameplay()
	{
		yield return new WaitForEndOfFrame();
		GUIMicroChallenge.Instance.DestroyGamePlayElements();
		if (IGameController.IGCInstance != null)
		{
			List<ProxyPlayer> players = IGameController.IGCInstance.ProxyPlayers;
			for (int i = 0; i < players.Count; i++)
			{
				DragonCharacterController dragonCharacterController = players[i].GetDragon();
				if (dragonCharacterController)
				{
					SafePositionDragon safePositionDragon = dragonCharacterController.DragonSafePositionController;
					if (safePositionDragon != null)
					{
						safePositionDragon.ClearUnsafeZones();
					}
				}
			}
		}
		GUIMicroChallenge.Instance.InstantiateEndLevelItem();
		GUIMicroChallenge.Instance.InstantiateCurrentGamePlayArea(this.GameplayArea);
		yield break;
	}

	// Token: 0x06004189 RID: 16777 RVA: 0x0011E440 File Offset: 0x0011C640
	public override void UpdateGUI()
	{
		if (IGameController.IGCInstance == null)
		{
			return;
		}
		if (UserState.Instance.IsMicroSerieActive())
		{
			MicroSeriesUserState currentMicroSerie = UserState.Instance.GetCurrentMicroSerie();
			if (currentMicroSerie != null)
			{
				this.GUI.SetMicroChallengeScore(this.GetTotalCoins());
			}
			if (!this._guiPortraitUpdated && this._currentDragon != null)
			{
				this.GUI.UpdateDragonSkin(GameData.Instance.GetDragonSkinByDragonIdAndSkinId(this._currentDragon.Id, this._skinId));
			}
		}
		else
		{
			this.GUI.SetMicroChallengeScore(GameController.instance.GetCoins());
		}
		this.GUI.SetCoins(GameController.instance.GetCoins());
	}

	// Token: 0x0600418A RID: 16778 RVA: 0x0011E4FC File Offset: 0x0011C6FC
	public override IGameMode.GameModeType GetGameMode()
	{
		return IGameMode.GameModeType.MICROLEVEL;
	}

	// Token: 0x0600418B RID: 16779 RVA: 0x0011E500 File Offset: 0x0011C700
	public void ResetLevel()
	{
		base.StartCoroutine(this.CreateGameplay());
		ProxyPlayer playerControllerProxyRef = IGameController.IGCInstance.PlayerControllerProxyRef;
		playerControllerProxyRef.GetDragon().GetLifePlayer().Restart();
		IGameController.IGCInstance.RestartController.Revive(playerControllerProxyRef);
		IGameController.IGCInstance.JoystickControllerRef.ForceActivateCurrentJoystick();
		playerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
		this.Continue();
	}

	// Token: 0x0600418C RID: 16780 RVA: 0x0011E56C File Offset: 0x0011C76C
	public void DragonHasDied()
	{
		this._respawnsLeft--;
		this.UpdateGUI();
	}

	// Token: 0x0600418D RID: 16781 RVA: 0x0011E584 File Offset: 0x0011C784
	public bool HasRespawnsLeft()
	{
		return this._respawnsLeft > 0;
	}

	// Token: 0x0600418E RID: 16782 RVA: 0x0011E590 File Offset: 0x0011C790
	public void SetDeathSource(string deathSource)
	{
		this._deathSource = deathSource;
	}

	// Token: 0x0600418F RID: 16783 RVA: 0x0011E59C File Offset: 0x0011C79C
	public override void GameLose()
	{
		this.Lose();
		if (this.UseContinues())
		{
			this.ShowPopUpRevive();
		}
		else
		{
			this.ShowElementsLooseScreen();
		}
	}

	// Token: 0x06004190 RID: 16784 RVA: 0x0011E5CC File Offset: 0x0011C7CC
	private void Lose()
	{
		IGameController.IGCInstance.LevelEnd(false);
		IGameController.IGCInstance.LevelEnded = true;
		GameController.instance.PlayerControllerProxyRef.GetDragon().DragonMovementController.DisablePad();
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().Dead();
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetCollisionController().InfiniteInmune(true);
		this.DestroyGhost();
		MasterAudio.PlaySoundAndForget("GPDragonDeath", 1f, null, 0f, null);
		this.SetJoystickEnabled(false);
	}

	// Token: 0x06004191 RID: 16785 RVA: 0x0011E67C File Offset: 0x0011C87C
	private void DestroyGhost()
	{
		this._timeCoutnerStart = 0f;
		if (this._egmc != null)
		{
			UnityEngine.Object.Destroy(this._egmc.gameObject);
			this._egmc = null;
		}
	}

	// Token: 0x06004192 RID: 16786 RVA: 0x0011E6B4 File Offset: 0x0011C8B4
	public void Exit()
	{
		this.Lose();
		this.ShowElementsLooseScreen();
	}

	// Token: 0x06004193 RID: 16787 RVA: 0x0011E6C4 File Offset: 0x0011C8C4
	private bool UseContinues()
	{
		return GameData.Instance.GetGlobalByKey("use_continues", "0").AsBool && UserState.Instance.GetCurrentMicroSerie().LevelsCompleted >= (int)GameData.Instance.GetGlobalSettingsByKey("need_levels_completed_to_appear_revive_fast_track", 1f);
	}

	// Token: 0x06004194 RID: 16788 RVA: 0x0011E71C File Offset: 0x0011C91C
	public override void Continue()
	{
		if (GUIManager.instance)
		{
			GUIManager.instance.ForceDisableInfoMessage();
		}
		this.DestroyGhost();
		IGameController.IGCInstance.LevelEnded = false;
		IGameController.IGCInstance.StartLevel();
		base.Continue();
	}

	// Token: 0x06004195 RID: 16789 RVA: 0x0011E764 File Offset: 0x0011C964
	private void ShowPopUpRevive()
	{
		base.StartCoroutine(this.OnShowPopupRevive());
	}

	// Token: 0x06004196 RID: 16790 RVA: 0x0011E774 File Offset: 0x0011C974
	private IEnumerator OnShowPopupRevive()
	{
		yield return new WaitForSeconds(1f);
		PopupRevive pER = UIController.Instance.Push(POPUP_TYPE.POPUP_REVIVE, false) as PopupRevive;
		pER.SetCallbacks(new Action(this.EnableElementsAfterPopUpRevive), new Action(this.ContinueButton));
		UIController.Instance.EnableBlockScreen(true, false);
		yield break;
	}

	// Token: 0x06004197 RID: 16791 RVA: 0x0011E790 File Offset: 0x0011C990
	private void EnableElementsAfterPopUpRevive()
	{
		this.ShowElementsLooseScreen();
	}

	// Token: 0x06004198 RID: 16792 RVA: 0x0011E798 File Offset: 0x0011C998
	private void ContinueButton()
	{
		this.ResetLevel();
	}

	// Token: 0x06004199 RID: 16793 RVA: 0x0011E7A0 File Offset: 0x0011C9A0
	public void ShowElementsLooseScreen()
	{
		if (UserState.Instance.IsMicroSerieActive())
		{
			UserState.Instance.GetCurrentMicroSerie().SetDeathSource(this._deathSource);
			UserState.Instance.GetCurrentMicroSerie().LifeLost(GameController.instance.GetCoins());
			GameController.instance.ResetCoins();
			base.StartCoroutine(this.WaitAndShowMicroChallengeScene());
		}
		else
		{
			ServiceLocator.Instance.LoadInitScreen(true);
		}
	}

	// Token: 0x0600419A RID: 16794 RVA: 0x0011E814 File Offset: 0x0011CA14
	public override void GameLose(bool diePlayer)
	{
		this.GameLose();
	}

	// Token: 0x0600419B RID: 16795 RVA: 0x0011E81C File Offset: 0x0011CA1C
	public override void GameWins(float time)
	{
		IGameController.IGCInstance.LevelEnd(true);
		IGameController.IGCInstance.LevelEnded = true;
		DragonCharacterController dragon = GameController.instance.PlayerControllerProxyRef.GetDragon();
		dragon.PowerUpDragonController.DisableActivePowerUp();
		dragon.PowerUpDragonController.DisablePassivePowerUp(true);
		dragon.DragonMovementController.DisablePad();
		dragon.GetComponent<ISpecialProperties>().ReleaseAttack();
		this.SetJoystickEnabled(false);
		if (UserState.Instance.IsMicroSerieActive())
		{
			UserState.Instance.GetCurrentMicroSerie().LevelCompleted(GameController.instance.GetCoins());
			GameController.instance.ResetCoins();
			base.StartCoroutine(this.WaitAndShowMicroChallengeScene());
		}
		else
		{
			ServiceLocator.Instance.LoadInitScreen(true);
		}
	}

	// Token: 0x0600419C RID: 16796 RVA: 0x0011E8D4 File Offset: 0x0011CAD4
	private void SetJoystickEnabled(bool enabled)
	{
		if (IGameController.IGCInstance.JoystickControllerRef != null)
		{
			IGameController.IGCInstance.ActivateJoystick(enabled, false);
		}
	}

	// Token: 0x0600419D RID: 16797 RVA: 0x0011E8F8 File Offset: 0x0011CAF8
	public override DragonData GetLevelDragonData()
	{
		if (this._currentDragon == null)
		{
			this.InitDragonData();
		}
		return this._currentDragon;
	}

	// Token: 0x0600419E RID: 16798 RVA: 0x0011E914 File Offset: 0x0011CB14
	private void InitDragonData()
	{
		if (UserState.Instance.IsMicroSerieActive())
		{
			int id = UserState.Instance.GetCurrentMicroSerie().GetCurrentDragonData().Id;
			int skinID = UserState.Instance.GetCurrentMicroSerie().GetCurrentSkinData().SkinID;
			DragonPrefabReferenceHelper.SetupDragonAndSkin(ref id, ref skinID);
			this._currentDragon = GameData.Instance.GetDragonById(id);
			this._skinId = skinID;
		}
		else
		{
			this._currentDragon = GameData.Instance.GetDragonById(UserState.Instance.CurrentDragonID);
		}
	}

	// Token: 0x0600419F RID: 16799 RVA: 0x0011E99C File Offset: 0x0011CB9C
	public override int GetForcedSkin()
	{
		return this._skinId;
	}

	// Token: 0x060041A0 RID: 16800 RVA: 0x0011E9A4 File Offset: 0x0011CBA4
	private IEnumerator WaitAndShowMicroChallengeScene()
	{
		yield return new WaitForSeconds(1f);
		GUIMicroChallenge.Instance.Transition();
		yield break;
	}

	// Token: 0x0400342F RID: 13359
	[HideInInspector]
	public int HitsToRespawn = 1;

	// Token: 0x04003430 RID: 13360
	[HideInInspector]
	public int Respawns = 1;

	// Token: 0x04003431 RID: 13361
	public GameObject GameplayArea;

	// Token: 0x04003432 RID: 13362
	private int _respawnsLeft;

	// Token: 0x04003433 RID: 13363
	private bool _spawnGhost;

	// Token: 0x04003434 RID: 13364
	private float _timeSpawnGhsot = 5f;

	// Token: 0x04003435 RID: 13365
	private float _timeCoutnerStart;

	// Token: 0x04003436 RID: 13366
	private DragonData _currentDragon;

	// Token: 0x04003437 RID: 13367
	private int _skinId = -1;

	// Token: 0x04003438 RID: 13368
	private bool _guiPortraitUpdated;

	// Token: 0x04003439 RID: 13369
	private List<int> _waypointsToGO;

	// Token: 0x0400343A RID: 13370
	private string _deathSource;

	// Token: 0x0400343B RID: 13371
	private EnemyGhostMicroChallenge _egmc;
}
