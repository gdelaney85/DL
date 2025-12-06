using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using HutongGames.PlayMaker;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x0200090F RID: 2319
public class GameController : IGameController
{
	// Token: 0x17000860 RID: 2144
	// (get) Token: 0x06004143 RID: 16707 RVA: 0x0011CD70 File Offset: 0x0011AF70
	// (set) Token: 0x06004144 RID: 16708 RVA: 0x0011CD78 File Offset: 0x0011AF78
	public TutorialType CurrentTutorial { get; set; }

	// Token: 0x17000861 RID: 2145
	// (get) Token: 0x06004145 RID: 16709 RVA: 0x0011CD84 File Offset: 0x0011AF84
	public GUIMain GuiMain
	{
		get
		{
			if (this.GUISceneController != null)
			{
				return this.GUISceneController.GUIScene;
			}
			return null;
		}
	}

	// Token: 0x17000862 RID: 2146
	// (get) Token: 0x06004146 RID: 16710 RVA: 0x0011CDA4 File Offset: 0x0011AFA4
	public GUIManager GuiManager
	{
		get
		{
			if (this.GUISceneController != null)
			{
				return this.GUISceneController.GUIManager;
			}
			return null;
		}
	}

	// Token: 0x17000863 RID: 2147
	// (get) Token: 0x06004147 RID: 16711 RVA: 0x0011CDC4 File Offset: 0x0011AFC4
	public bool ReadyToStart
	{
		get
		{
			return base.JoystickControllerRef != null;
		}
	}

	// Token: 0x17000864 RID: 2148
	// (get) Token: 0x06004149 RID: 16713 RVA: 0x0011CDE0 File Offset: 0x0011AFE0
	// (set) Token: 0x06004148 RID: 16712 RVA: 0x0011CDD4 File Offset: 0x0011AFD4
	public bool IsBossMusic { get; set; }

	// Token: 0x17000865 RID: 2149
	// (get) Token: 0x0600414A RID: 16714 RVA: 0x0011CDE8 File Offset: 0x0011AFE8
	// (set) Token: 0x0600414B RID: 16715 RVA: 0x0011CDF0 File Offset: 0x0011AFF0
	public GamePlayExperienceController GamePlayExperienceController { get; set; }

	// Token: 0x17000866 RID: 2150
	// (get) Token: 0x0600414C RID: 16716 RVA: 0x0011CDFC File Offset: 0x0011AFFC
	// (set) Token: 0x0600414D RID: 16717 RVA: 0x0011CE04 File Offset: 0x0011B004
	public int NumberOfItemsUsed
	{
		get
		{
			return this._numberOfItemsUsed;
		}
		private set
		{
			if (value < this._numberOfItemsUsed)
			{
				return;
			}
		}
	}

	// Token: 0x0600414E RID: 16718 RVA: 0x0011CE14 File Offset: 0x0011B014
	public int GetItemsPickedCount(GameResourcesManager.ResourceType type)
	{
		if (this.collectedItemsGenericCatched.Count > 0)
		{
			List<ItemCollected> list = new List<ItemCollected>();
			if (this.collectedItemsGenericCatched.TryGetValue(type, out list))
			{
				return list.Count;
			}
		}
		return 0;
	}

	// Token: 0x17000867 RID: 2151
	// (get) Token: 0x0600414F RID: 16719 RVA: 0x0011CE54 File Offset: 0x0011B054
	public bool CanUserUseMoreItems
	{
		get
		{
			return this.NumberOfItemsUsed < this.MaxNumberOfItemsPerRun;
		}
	}

	// Token: 0x06004150 RID: 16720 RVA: 0x0011CE64 File Offset: 0x0011B064
	protected override void Awake()
	{
		base.Awake();
		GameController.instance = this;
		this.GamePlayExperienceController = new GamePlayExperienceController();
		if (this.GameMode == null)
		{
			GameObject gameObject = new GameObject("Missing-GameMode");
			if (GameData.Instance.GameMode == GAMEMODE.MICRO_SERIES)
			{
				this.GameMode = gameObject.AddComponent<GameModeMicro>();
			}
			else
			{
				this.GameMode = gameObject.AddComponent<GameModeNormal>();
			}
			gameObject.transform.parent = base.transform;
		}
		this.SpawnPlayer();
		this.CurrentTutorial = TutorialType.NONE;
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		if (levelById != null && levelById.LevelGameType == LevelData.GameType.MULTIPLAYER_GRINDING)
		{
			base.StartCoroutine(base.WaitAndLoadGameObject(Resources.LoadAsync("DynamicSoundGroupLevel_MP"), "DynamicSoundGroupLevel_MP", this._yieldFramesCount, new Action(base.AudioResourceLoaded)));
		}
		else if (GameObject.Find("DynamicSoundGroupLevel"))
		{
			base.AudioResourceLoaded();
		}
		else
		{
			base.StartCoroutine(base.WaitAndLoadGameObject(Resources.LoadAsync("DynamicSoundGroupLevel"), "DynamicSoundGroupLevel", this._yieldFramesCount, new Action(base.AudioResourceLoaded)));
		}
		if (GameData.Instance.GameMode != GAMEMODE.MICRO_SERIES)
		{
			UserState.Instance.LevelStart(GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel));
			UpdateIdentifiersCollectedItems.UpdateCollectedItems();
		}
	}

	// Token: 0x06004151 RID: 16721 RVA: 0x0011CFCC File Offset: 0x0011B1CC
	protected override void Start()
	{
		base.Start();
		CameraHelper.UpdateTriggersCamera(false);
		this.GameMode.PrepareLevel();
		base.JoystickControllerRef = ServiceLocator.Instance.InGameGUIControllersSpawner.SpawnJoystickPrefab();
		this.GUISceneController = ServiceLocator.Instance.InGameGUIControllersSpawner.SpawnGUIPrefab();
		this.NumberOfItemsUsed = 0;
		if (base.PlayerControllerProxyRef.GetDragon() != null)
		{
			ISpecialProperties component = base.PlayerControllerProxyRef.GetDragon().GetComponent<ISpecialProperties>();
			if (component != null)
			{
				component.SetParticles();
			}
		}
	}

	// Token: 0x06004152 RID: 16722 RVA: 0x0011D05C File Offset: 0x0011B25C
	private void Update()
	{
		if (this.LevelStarted)
		{
			if (this.ApplyTimeCounter)
			{
				this._timeCounter += Time.deltaTime;
			}
			if (this.GuiMain)
			{
				if (this.GameMode.GUI == null)
				{
					this.GameMode.GUI = this.GuiMain;
				}
				else
				{
					this.GameMode.UpdateGUI();
				}
			}
		}
	}

	// Token: 0x06004153 RID: 16723 RVA: 0x0011D0D8 File Offset: 0x0011B2D8
	public bool IsGameMode(IGameMode.GameModeType GameModeType)
	{
		return this.GameMode.GetGameMode() == GameModeType;
	}

	// Token: 0x06004154 RID: 16724 RVA: 0x0011D0E8 File Offset: 0x0011B2E8
	private void SpawnPlayer()
	{
		if (MultiplayerGameController.instance != null)
		{
			SpawnNetworkPlayer[] array = UnityEngine.Object.FindObjectsOfType<SpawnNetworkPlayer>();
			if (array.Length > 0)
			{
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].PlayerIndex == 1)
					{
						DragonData dragonById = GameData.Instance.GetDragonById(UserState.Instance.CurrentDragonID);
						GameObject gameObject = UnityEngine.Object.Instantiate(ResourcesEx.Load(dragonById.PrefabName)) as GameObject;
						gameObject.transform.position = array[i].transform.position;
						gameObject.transform.rotation = array[i].transform.rotation;
						if (IGameController.IGCInstance.Is2DLevel)
						{
							gameObject.transform.localScale = gameObject.transform.localScale * dragonById.Scale2D;
							gameObject.transform.forward = Vector3.right;
						}
						gameObject.transform.setPositionInGround();
						base.PlayerControllerProxyRef = new ProxyPlayer(gameObject.GetComponent<DragonCharacterController>());
						this.ProxyPlayers.Add(base.PlayerControllerProxyRef);
					}
				}
			}
		}
		else
		{
			SpawnPlayer spawnPlayer = UnityEngine.Object.FindObjectOfType<SpawnPlayer>();
			if (spawnPlayer != null)
			{
				DragonData levelDragonData = this.GameMode.GetLevelDragonData();
				int forcedSkin = this.GameMode.GetForcedSkin();
				GameObject gameObject2 = UnityEngine.Object.Instantiate(ResourcesEx.Load(levelDragonData.PrefabName)) as GameObject;
				if (forcedSkin >= 0)
				{
					SkinEffect componentInChildren = gameObject2.GetComponentInChildren<SkinEffect>();
					if (componentInChildren != null)
					{
						componentInChildren.ForceSkinId = forcedSkin;
					}
				}
				gameObject2.transform.position = spawnPlayer.transform.position;
				gameObject2.transform.rotation = spawnPlayer.transform.rotation;
				if (IGameController.IGCInstance.Is2DLevel)
				{
					gameObject2.transform.localScale = gameObject2.transform.localScale * levelDragonData.Scale2D;
					gameObject2.transform.forward = Vector3.right;
				}
				gameObject2.transform.setPositionInGround();
				base.PlayerControllerProxyRef = new ProxyPlayer(gameObject2.GetComponent<DragonCharacterController>());
				this.ProxyPlayers.Add(base.PlayerControllerProxyRef);
				this.SetPlayerToPlayMaker();
			}
		}
	}

	// Token: 0x06004155 RID: 16725 RVA: 0x0011D31C File Offset: 0x0011B51C
	public float GetLevelTimeCounter()
	{
		return this._timeCounter;
	}

	// Token: 0x06004156 RID: 16726 RVA: 0x0011D324 File Offset: 0x0011B524
	public void ResetTimeCounter()
	{
		this._timeCounter = 0f;
	}

	// Token: 0x06004157 RID: 16727 RVA: 0x0011D334 File Offset: 0x0011B534
	public void StartTutorial()
	{
		TutorialController.instance.CreateTutorialScreen();
		UnityEngine.Object.Instantiate(Resources.Load("Popups/ScreenInputTutorial"), Vector3.zero, Quaternion.identity);
	}

	// Token: 0x06004158 RID: 16728 RVA: 0x0011D368 File Offset: 0x0011B568
	public void AddJoystick()
	{
		base.JoystickControllerRef.SetPlayer(base.PlayerControllerProxyRef);
	}

	// Token: 0x06004159 RID: 16729 RVA: 0x0011D37C File Offset: 0x0011B57C
	public bool PlayerUsedItem(ItemData itemData)
	{
		if (!this.CanPlayerUseItems())
		{
			return false;
		}
		PowerUpItem powerUpItem = GameData.Instance.ItemManager.FindPowerUpByTypeAndCategory(itemData.ItemType, itemData.ItemCategory);
		if (powerUpItem != null && powerUpItem.UsePowerUp())
		{
			if (!SharedDataDragon.Instance.EnableTutorialBooster && !SharedDataDragon.Instance.EnableTutorialChest)
			{
				this.NumberOfItemsUsed++;
			}
			this.SpawnPowerUpItem(powerUpItem);
			LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
			if (levelById != null)
			{
				FunnelController funnelController = UnityEngine.Object.FindObjectOfType<FunnelController>();
				int checkpointId = 0;
				if (funnelController)
				{
					checkpointId = funnelController.FunnelCheckpointRaw;
				}
				EventTrackerHelper.BoosterSpending(levelById.Name, (long)levelById.Id, levelById.NodeId, levelById.lvlworld, GameData.Instance.GameModeString, levelById.CampaignId, checkpointId, powerUpItem.Name, powerUpItem.Id, true);
			}
			return true;
		}
		return false;
	}

	// Token: 0x0600415A RID: 16730 RVA: 0x0011D46C File Offset: 0x0011B66C
	public void ResetCoins()
	{
		this._coinCoutner = 0;
	}

	// Token: 0x0600415B RID: 16731 RVA: 0x0011D478 File Offset: 0x0011B678
	public int GetCoins()
	{
		return this._coinCoutner;
	}

	// Token: 0x0600415C RID: 16732 RVA: 0x0011D480 File Offset: 0x0011B680
	public float GetTime()
	{
		return this._timeCounter;
	}

	// Token: 0x0600415D RID: 16733 RVA: 0x0011D488 File Offset: 0x0011B688
	public void ResetLevel()
	{
		ServiceLocator.Instance.LoadingManager.LoadLevelBundle(SceneManager.GetActiveScene().name);
	}

	// Token: 0x0600415E RID: 16734 RVA: 0x0011D4B4 File Offset: 0x0011B6B4
	public void CoinPicked()
	{
		this.AddExperience(GAMEPLAY_ITEM.COIN);
		this._coinCoutner++;
		this.GameMode.CoinPicked();
	}

	// Token: 0x0600415F RID: 16735 RVA: 0x0011D4E4 File Offset: 0x0011B6E4
	public void AddExperience(GAMEPLAY_ITEM item)
	{
		this.GamePlayExperienceController.AddXP(UserState.Instance.CurrentDragonID, item);
	}

	// Token: 0x06004160 RID: 16736 RVA: 0x0011D508 File Offset: 0x0011B708
	public void CoinsPicked(int num)
	{
		this._coinCoutner += num;
	}

	// Token: 0x06004161 RID: 16737 RVA: 0x0011D518 File Offset: 0x0011B718
	public void LevelStart()
	{
		base.StartLevel();
		this.GameMode.GameStarts();
		base.PlayerControllerProxyRef.GetDragon().gameObject.AddComponent<SkillEffect>();
		if (!IGameController.IGCInstance.IsMicroLevel())
		{
			MasterAudio.StopAllPlaylists();
			MasterAudio.FadeAllPlaylistsToVolume(1f, 0.5f);
			this.GameMode.PlayLevelMusic();
		}
	}

	// Token: 0x06004162 RID: 16738 RVA: 0x0011D57C File Offset: 0x0011B77C
	public void ReviveSoundMusic()
	{
		MasterAudio.StopAllPlaylists();
		MasterAudio.FadeAllPlaylistsToVolume(1f, 0.5f);
		if (!this.IsBossMusic)
		{
			this.GameMode.PlayLevelMusic();
		}
		else
		{
			MasterAudio.StartPlaylist("BossPlaylist");
		}
	}

	// Token: 0x06004163 RID: 16739 RVA: 0x0011D5B8 File Offset: 0x0011B7B8
	public void LevelComplete()
	{
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
		if (CameraController.Instance)
		{
			CameraController.Instance.DisableCamera();
		}
		base.LevelEnd(true);
		if (base.PlayerControllerProxyRef != null)
		{
			base.PlayerControllerProxyRef.GetDragon().DragonCollisionController.IsInmune = true;
		}
		this.DisableGUI();
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().SetAnimatorTrigger("LevelUp");
	}

	// Token: 0x06004164 RID: 16740 RVA: 0x0011D640 File Offset: 0x0011B840
	public void ShowEndLevel()
	{
		this.GUISceneController.ShowCompleteLevel();
	}

	// Token: 0x06004165 RID: 16741 RVA: 0x0011D650 File Offset: 0x0011B850
	public void LevelComplete(float secondsToWait)
	{
		base.LevelEnd(true);
		if (base.PlayerControllerProxyRef != null)
		{
			base.PlayerControllerProxyRef.GetDragon().DragonCollisionController.IsInmune = true;
		}
		this.DisableGUI();
		base.StartCoroutine(this.WaitAndShowResults(secondsToWait));
		if (!IGameController.IGCInstance.IsMicroLevel())
		{
			MasterAudio.FadeAllPlaylistsToVolume(0f, 0.5f);
		}
		MasterAudio.PlaySoundAndForget("ANDragonFinish", 1f, null, 0f, null);
	}

	// Token: 0x06004166 RID: 16742 RVA: 0x0011D6D8 File Offset: 0x0011B8D8
	public void LevelFailedWithDead()
	{
		base.LevelEnd(false);
		this.ShowDragonDeathAnimation();
		float globalSettingsByKey = GameData.Instance.GetGlobalSettingsByKey("time_appear_popup_revive", 2f);
		base.StartCoroutine(this.WaitAndShowGUIDeath(globalSettingsByKey));
	}

	// Token: 0x06004167 RID: 16743 RVA: 0x0011D718 File Offset: 0x0011B918
	public void LevelFailedWithoutDead()
	{
		base.LevelEnd(false);
		this.ShowDragonDeathAnimation();
		base.StartCoroutine(this.WaitAndShowGUIDeath(2f));
	}

	// Token: 0x06004168 RID: 16744 RVA: 0x0011D744 File Offset: 0x0011B944
	private void ShowDragonDeathAnimation()
	{
		if (CameraController.Instance && CameraController.Instance.IsCameraScroll())
		{
			CameraController.Instance.StopCameraScroll();
		}
		base.PlayerControllerProxyRef.GetDragon().Dead();
		base.PlayerControllerProxyRef.GetDragon().ResetAnimatorTrigger("Hit");
		base.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
		MasterAudio.PlaySoundAndForget("GPDragonDeath", 1f, null, 0f, null);
	}

	// Token: 0x06004169 RID: 16745 RVA: 0x0011D7D4 File Offset: 0x0011B9D4
	public void DisableGUI()
	{
		base.JoystickControllerRef.HideAllArrows();
		GUITutorial guitutorial = UnityEngine.Object.FindObjectOfType<GUITutorial>();
		if (guitutorial)
		{
			UnityEngine.Object.Destroy(guitutorial.gameObject);
		}
		this.GUISceneController.HideGameGUI();
	}

	// Token: 0x0600416A RID: 16746 RVA: 0x0011D814 File Offset: 0x0011BA14
	public void ShowGUIDialogBoss()
	{
		if (ServiceLocator.IsValid)
		{
			this.GUISceneController.GUIDialogBossScreen = ServiceLocator.Instance.InGameGUIControllersSpawner.SpawnDialogBossPrefab();
		}
	}

	// Token: 0x0600416B RID: 16747 RVA: 0x0011D848 File Offset: 0x0011BA48
	public void HideGUIDialogBoss()
	{
		this.GUISceneController.GUIDialogBossScreen = null;
		if (ServiceLocator.IsValid)
		{
			ServiceLocator.Instance.InGameGUIControllersSpawner.ReleaseDialogBoss();
		}
	}

	// Token: 0x0600416C RID: 16748 RVA: 0x0011D870 File Offset: 0x0011BA70
	public void ShowGUIScene()
	{
		this.GUISceneController.ShowGameGUI();
	}

	// Token: 0x0600416D RID: 16749 RVA: 0x0011D880 File Offset: 0x0011BA80
	public void ForceAttackButton()
	{
		base.JoystickControllerRef.EnableAttackButton();
	}

	// Token: 0x0600416E RID: 16750 RVA: 0x0011D890 File Offset: 0x0011BA90
	public void ContinuePlaying(ProxyPlayer dragon)
	{
		dragon.GetDragon().Dead();
		base.RestartController.Revive(dragon);
		base.ActivateJoystick(true, false);
		dragon.GetDragon().GetInputController().IgnoreInput = false;
		dragon.GetDragon().GetCollisionController().TemporallyInmuneInGUIScene(3f);
		base.StartLevel();
	}

	// Token: 0x0600416F RID: 16751 RVA: 0x0011D8E8 File Offset: 0x0011BAE8
	private void SpawnPowerUpItem(PowerUpItem item)
	{
		DragonCharacterController dragon = base.PlayerControllerProxyRef.GetDragon();
		Vector3 vector = dragon.gameObject.transform.position;
		vector += 3f * dragon.gameObject.transform.up;
		GameObject gameObject = UnityEngine.Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath(item.PrefabName, ResourcesFolderPathHelper.BOOSTERS)), vector, dragon.gameObject.transform.rotation) as GameObject;
		Booster componentInChildren = gameObject.GetComponentInChildren<Booster>();
		if (componentInChildren != null)
		{
			Shadow component = componentInChildren.GetComponent<Shadow>();
			if (component)
			{
				UnityEngine.Object.Destroy(component);
			}
			componentInChildren.PlayerCreatedPowerupWithId(item);
			componentInChildren.SetInLevel(false);
		}
	}

	// Token: 0x06004170 RID: 16752 RVA: 0x0011D9A0 File Offset: 0x0011BBA0
	private IEnumerator hideContainerFireball()
	{
		yield return new WaitForSeconds(0.1f);
		if (!this.containerFireball)
		{
			this.containerFireball = GameObject.FindGameObjectWithTag("ContainerFireball");
		}
		if (this.containerFireball)
		{
			this.containerFireball.SetActive(false);
		}
		yield break;
	}

	// Token: 0x06004171 RID: 16753 RVA: 0x0011D9BC File Offset: 0x0011BBBC
	private IEnumerator restoreValues()
	{
		yield return new WaitForSeconds(0.001f);
		GameObject labelObject = GameObject.FindGameObjectWithTag("LabelFireball");
		if (this.containerFireball && labelObject)
		{
			labelObject.GetComponent<UILabel>().alpha = 1f;
			labelObject.transform.localScale = Vector3.one;
		}
		yield break;
	}

	// Token: 0x06004172 RID: 16754 RVA: 0x0011D9D8 File Offset: 0x0011BBD8
	private IEnumerator WaitAndShowGUIDeath(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		bool useContinue = GameData.Instance.GetGlobalSettingsByKeyBool("use_continues", true);
		if (!useContinue || !this.GameMode.CanContinue)
		{
			this.DisableGUI();
		}
		else
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
		}
		MasterAudio.FadeAllPlaylistsToVolume(0f, 0.5f);
		if (this.GuiMain != null && this.GuiMain.SpriteFadePanel != null)
		{
			this.GuiMain.SpriteFadePanel.alpha = 0f;
		}
		this.GUISceneController.ShowLevelLoose(true);
		yield break;
	}

	// Token: 0x06004173 RID: 16755 RVA: 0x0011DA04 File Offset: 0x0011BC04
	private IEnumerator WaitAndShowResults(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		this.DisableGUI();
		this.GUISceneController.ShowCompleteLevel();
		yield break;
	}

	// Token: 0x06004174 RID: 16756 RVA: 0x0011DA30 File Offset: 0x0011BC30
	public bool CanPlayerUseItems()
	{
		return this.NumberOfItemsUsed < this.MaxNumberOfItemsPerRun;
	}

	// Token: 0x06004175 RID: 16757 RVA: 0x0011DA40 File Offset: 0x0011BC40
	protected override void OnDisable()
	{
		base.JoystickControllerRef = null;
		this.GUISceneController = null;
		if (ServiceLocator.IsValid)
		{
			ServiceLocator.Instance.InGameGUIControllersSpawner.ReleaseObjects();
		}
		base.OnDisable();
		GameController.instance = null;
	}

	// Token: 0x06004176 RID: 16758 RVA: 0x0011DA80 File Offset: 0x0011BC80
	public int GetCurrentItemsPicked(GameResourcesManager.ResourceType type)
	{
		if (this.collectedItemsGenericCatched.ContainsKey(type))
		{
			return this.collectedItemsGenericCatched[type].Count;
		}
		return 0;
	}

	// Token: 0x06004177 RID: 16759 RVA: 0x0011DAB4 File Offset: 0x0011BCB4
	public void ChangeDragon(int id, Vector3 positionSpawn, Quaternion rotation)
	{
		base.StopAllCoroutines();
		this.RestoreIgnoreInput(id, positionSpawn, rotation);
	}

	// Token: 0x06004178 RID: 16760 RVA: 0x0011DAC8 File Offset: 0x0011BCC8
	private void SetPlayerToPlayMaker()
	{
		FsmGameObject fsmGameObject = FsmVariables.GlobalVariables.GetFsmGameObject("Player");
		if (fsmGameObject != null)
		{
			fsmGameObject.Value = base.PlayerControllerProxyRef.GetDragon().gameObject;
		}
		this._throwEventPlayMaker = base.GetComponent<ThrowEventPlayMaker>();
	}

	// Token: 0x06004179 RID: 16761 RVA: 0x0011DB10 File Offset: 0x0011BD10
	public void ThrowEventPMaker(string name)
	{
		if (this._throwEventPlayMaker)
		{
			this._throwEventPlayMaker.ThrowEventPMaker(name);
		}
	}

	// Token: 0x0600417A RID: 16762 RVA: 0x0011DB30 File Offset: 0x0011BD30
	private void RestoreIgnoreInput(int id, Vector3 positionSpawn, Quaternion rotation)
	{
		this.DragonChangedEF = true;
		this.EnergyBeforeChange = base.PlayerControllerProxyRef.GetDragon().DragonMovementController.Energy;
		base.RestartController.LastSafePosition = base.PlayerControllerProxyRef.GetDragon().DragonSafePositionController.GetSafePosition();
		base.RestartController.LastSafeRotation = base.PlayerControllerProxyRef.GetDragon().DragonSafePositionController.GetSafeRotation();
		GameObject gameObject = UnityEngine.Object.Instantiate(ResourcesEx.Load(GameData.Instance.GetDragonById(id).PrefabName), base.PlayerControllerProxyRef.GetDragon().transform.position, base.PlayerControllerProxyRef.GetDragon().transform.rotation) as GameObject;
		base.PlayerControllerProxyRef.GetDragon().gameObject.tag = "Untagged";
		GameObject gameObject2 = base.PlayerControllerProxyRef.GetDragon().gameObject;
		ProxyPadController.Instance.PadControlManager.UnRegisterEventJustPressed(IPadControlInputManager.kGameJumpname, new Action(base.PlayerControllerProxyRef.GetDragon().DragonMovementController.Jump));
		ProxyPadController.Instance.PadControlManager.UnRegisterEventJustPressed(IPadControlInputManager.kGameAttackname, new Action(base.PlayerControllerProxyRef.GetDragon().PowerUpDragonController.Attack));
		bool flag = gameObject.GetComponent<DragonCharacterController>().PowerUpDragonController.ChangeDragon(gameObject2.GetComponent<DragonCharacterController>().PowerUpDragonController);
		UnityEngine.Object.DestroyImmediate(gameObject2);
		DragonCharacterController component = gameObject.GetComponent<DragonCharacterController>();
		base.PlayerControllerProxyRef.ChangeDragon(component);
		base.PlayerControllerProxyRef.GetDragon().gameObject.AddComponent<SkillEffect>();
		this.ProxyPlayers[0] = base.PlayerControllerProxyRef;
		this.SetPlayerToPlayMaker();
		this.GameMode.CreateObjectPool();
		GUIMain.Instance.LifeDragon.Reload();
		UserState.Instance.ChangeDragon(id, false);
		if (!TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL))
		{
			UIController.Instance.HideTopBlockScreen();
		}
		else
		{
			gameObject.GetComponent<DragonCharacterController>().GetInputController().IgnoreInput = true;
			gameObject.GetComponent<DragonCharacterController>().GetInputController()._ignoreMovement = true;
		}
		gameObject.GetComponent<DragonCharacterController>().GetCollisionController().TemporallyInmuneInGUIScene(1f);
		MasterAudio.PlaySoundAndForget("EFChangeDragon", 1f, null, 0f, null);
		this.AddJoystick();
		if (base.JoystickControllerRef != null)
		{
			base.JoystickControllerRef.ForceActivateCurrentJoystick();
			if (flag)
			{
				base.JoystickControllerRef.EnableAttackButton();
			}
		}
	}

	// Token: 0x04003416 RID: 13334
	public const float GravityForce = -4f;

	// Token: 0x04003417 RID: 13335
	public static GameController instance;

	// Token: 0x04003418 RID: 13336
	[HideInInspector]
	public int MaxNumberOfItemsPerRun = 3;

	// Token: 0x04003419 RID: 13337
	public IGameMode GameMode;

	// Token: 0x0400341A RID: 13338
	[HideInInspector]
	public bool autoHelp = true;

	// Token: 0x0400341B RID: 13339
	[HideInInspector]
	public bool CoinMagnetEnabled = true;

	// Token: 0x0400341C RID: 13340
	[HideInInspector]
	public bool ApplyTimeCounter = true;

	// Token: 0x0400341D RID: 13341
	[HideInInspector]
	public GUIGameSceneController GUISceneController;

	// Token: 0x0400341E RID: 13342
	[HideInInspector]
	public Dictionary<int, List<int>> collectedItemsCatched = new Dictionary<int, List<int>>();

	// Token: 0x0400341F RID: 13343
	[HideInInspector]
	public Dictionary<GameResourcesManager.ResourceType, List<ItemCollected>> collectedItemsGenericCatched = new Dictionary<GameResourcesManager.ResourceType, List<ItemCollected>>();

	// Token: 0x04003420 RID: 13344
	[HideInInspector]
	public Dictionary<int, int> collectedBrick = new Dictionary<int, int>();

	// Token: 0x04003421 RID: 13345
	private int _coinCoutner;

	// Token: 0x04003422 RID: 13346
	[HideInInspector]
	public int _enemyKilledCounter;

	// Token: 0x04003423 RID: 13347
	[HideInInspector]
	public int _enemyDamageAmount;

	// Token: 0x04003424 RID: 13348
	[HideInInspector]
	public int _itemPickedCounter;

	// Token: 0x04003425 RID: 13349
	[HideInInspector]
	public int _itemPickedPotionHpCounter;

	// Token: 0x04003426 RID: 13350
	[HideInInspector]
	public int _piecesLostCounter;

	// Token: 0x04003427 RID: 13351
	[HideInInspector]
	public int _lifePickedCounter;

	// Token: 0x04003428 RID: 13352
	[HideInInspector]
	public GameObject containerFireball;

	// Token: 0x04003429 RID: 13353
	private float _timeCounter;

	// Token: 0x0400342A RID: 13354
	private ThrowEventPlayMaker _throwEventPlayMaker;

	// Token: 0x0400342B RID: 13355
	private int _numberOfItemsUsed;
}
