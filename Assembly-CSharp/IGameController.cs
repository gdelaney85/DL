using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x0200091C RID: 2332
public class IGameController : MonoBehaviour
{
	// Token: 0x06004223 RID: 16931 RVA: 0x00120C0C File Offset: 0x0011EE0C
	// Note: this type is marked as 'beforefieldinit'.
	static IGameController()
	{
		IGameController.LevelStartEvent = delegate()
		{
		};
		IGameController.LevelEndEvent = delegate()
		{
		};
	}

	// Token: 0x1400008E RID: 142
	// (add) Token: 0x06004224 RID: 16932 RVA: 0x00120C64 File Offset: 0x0011EE64
	// (remove) Token: 0x06004225 RID: 16933 RVA: 0x00120C7C File Offset: 0x0011EE7C
	public static event IGameController.LevelStartDelegate LevelStartEvent;

	// Token: 0x1400008F RID: 143
	// (add) Token: 0x06004226 RID: 16934 RVA: 0x00120C94 File Offset: 0x0011EE94
	// (remove) Token: 0x06004227 RID: 16935 RVA: 0x00120CAC File Offset: 0x0011EEAC
	public static event IGameController.LevelEndDelegate LevelEndEvent;

	// Token: 0x17000870 RID: 2160
	// (get) Token: 0x06004229 RID: 16937 RVA: 0x00120CD0 File Offset: 0x0011EED0
	// (set) Token: 0x06004228 RID: 16936 RVA: 0x00120CC4 File Offset: 0x0011EEC4
	public int ReviveGems { get; set; }

	// Token: 0x17000871 RID: 2161
	// (get) Token: 0x0600422A RID: 16938 RVA: 0x00120CD8 File Offset: 0x0011EED8
	// (set) Token: 0x0600422B RID: 16939 RVA: 0x00120CE0 File Offset: 0x0011EEE0
	[HideInInspector]
	public bool AudioLoaded { get; private set; }

	// Token: 0x17000872 RID: 2162
	// (get) Token: 0x0600422D RID: 16941 RVA: 0x00120CF8 File Offset: 0x0011EEF8
	// (set) Token: 0x0600422C RID: 16940 RVA: 0x00120CEC File Offset: 0x0011EEEC
	public IRestartController RestartController { get; set; }

	// Token: 0x17000873 RID: 2163
	// (get) Token: 0x0600422F RID: 16943 RVA: 0x00120D0C File Offset: 0x0011EF0C
	// (set) Token: 0x0600422E RID: 16942 RVA: 0x00120D00 File Offset: 0x0011EF00
	public JoystickController JoystickControllerRef
	{
		get
		{
			if (this._joystickController == null)
			{
				this._joystickController = UnityEngine.Object.FindObjectOfType<JoystickController>();
			}
			return this._joystickController;
		}
		set
		{
			this._joystickController = value;
		}
	}

	// Token: 0x17000874 RID: 2164
	// (get) Token: 0x06004231 RID: 16945 RVA: 0x00120D48 File Offset: 0x0011EF48
	// (set) Token: 0x06004230 RID: 16944 RVA: 0x00120D3C File Offset: 0x0011EF3C
	public bool IsAutoFlyEnabled
	{
		get
		{
			return this._isAutoFlyEnabled;
		}
		set
		{
			this._isAutoFlyEnabled = value;
		}
	}

	// Token: 0x17000875 RID: 2165
	// (get) Token: 0x06004232 RID: 16946 RVA: 0x00120D50 File Offset: 0x0011EF50
	public bool IsFlyPressed
	{
		get
		{
			if (GameData.Instance.GetGlobalSettingsByKeyBool("joystick_click_glide", false))
			{
				if (ProxyPadController.Instance.PadControlManager.ButtonJustPressed(IPadControlInputManager.kGameFlyname, true))
				{
					this._isAutoFlyEnabled = !this._isAutoFlyEnabled;
				}
				return this._isAutoFlyEnabled;
			}
			return ProxyPadController.Instance.PadControlManager.ButtonPressed(IPadControlInputManager.kGameFlyname, true) || ProxyPadController.Instance.PadControlManager.ButtonPressed(IPadControlInputManager.kGameJumpname, true);
		}
	}

	// Token: 0x17000876 RID: 2166
	// (get) Token: 0x06004233 RID: 16947 RVA: 0x00120DD4 File Offset: 0x0011EFD4
	// (set) Token: 0x06004234 RID: 16948 RVA: 0x00120DDC File Offset: 0x0011EFDC
	public static float GameTimeScale { get; private set; }

	// Token: 0x17000877 RID: 2167
	// (get) Token: 0x06004236 RID: 16950 RVA: 0x00120DF0 File Offset: 0x0011EFF0
	// (set) Token: 0x06004235 RID: 16949 RVA: 0x00120DE4 File Offset: 0x0011EFE4
	public ProxyPlayer PlayerControllerProxyRef
	{
		get
		{
			return this._playerControllerProxy;
		}
		set
		{
			this._playerControllerProxy = value;
		}
	}

	// Token: 0x06004237 RID: 16951 RVA: 0x00120DF8 File Offset: 0x0011EFF8
	public static void SetPause(bool isPaused)
	{
		if (isPaused)
		{
			IGameController.GameTimeScale = 0f;
		}
		else
		{
			IGameController.GameTimeScale = 1f;
		}
	}

	// Token: 0x17000878 RID: 2168
	// (get) Token: 0x06004239 RID: 16953 RVA: 0x00120E28 File Offset: 0x0011F028
	// (set) Token: 0x06004238 RID: 16952 RVA: 0x00120E1C File Offset: 0x0011F01C
	public ProxyPlayer PlayerControllerProxyBotRef
	{
		get
		{
			return this._playerControllerProxyBot;
		}
		set
		{
			this._playerControllerProxyBot = value;
		}
	}

	// Token: 0x0600423A RID: 16954 RVA: 0x00120E30 File Offset: 0x0011F030
	public void UseDragon(int id)
	{
		if (!this.usedDragonIDs.ContainsKey(id))
		{
			DragonData dragonById = GameData.Instance.GetDragonById(id);
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(id);
			this.usedDragonIDs.Add(id, new GamePlayDragonData(id, dragonById.Name, dragonOwnedById.Level, (int)(dragonOwnedById.MaxHealth() * this.CurrentLifePercent), dragonOwnedById.SelectedSkin));
			if (dragonOwnedById.SelectedSkin != 0)
			{
				this._skinsUsed++;
			}
		}
	}

	// Token: 0x0600423B RID: 16955 RVA: 0x00120EB4 File Offset: 0x0011F0B4
	public Dictionary<int, GamePlayDragonData> GetUsedDragons()
	{
		return this.usedDragonIDs;
	}

	// Token: 0x0600423C RID: 16956 RVA: 0x00120EBC File Offset: 0x0011F0BC
	public int GetUsedDragonsCount()
	{
		return this.usedDragonIDs.Count;
	}

	// Token: 0x0600423D RID: 16957 RVA: 0x00120ECC File Offset: 0x0011F0CC
	private void LoadAdminPanel()
	{
		AdminController adminController = SharedDataDragon.Instance.adminController;
		if (adminController == null)
		{
			ServiceLocator.Instance.LoadingManager.LoadLevelAdditive("GUIAdminPanel");
		}
	}

	// Token: 0x0600423E RID: 16958 RVA: 0x00120F04 File Offset: 0x0011F104
	protected virtual void Awake()
	{
		if (this is NetworkGameController)
		{
			this.RestartController = base.gameObject.AddComponent<RestartControllerMultiplayer>();
		}
		else if (UserState.Instance.IsMicroSerieActive())
		{
			this.RestartController = base.gameObject.AddComponent<RestartControllerFastTrack>();
		}
		else
		{
			this.RestartController = base.gameObject.AddComponent<RestartControllerSinglePlayer>();
		}
		this.RestartController.Init();
		IGameController.IGCInstance = this;
		IGameController.GameTimeScale = Time.timeScale;
		this.PrepareRenderSettings();
		this._enemies = new List<IEnemy>();
		this._boxes = new List<Box>();
		this._eggs = new List<Egg>();
		this._breakableBlocks = new List<BreakableBlock>();
		this._platformsDisappear = new List<PlatformDisappear>();
		this._switchButtons = new List<SwitchGenericButton>();
		PrototypeHelper.AddPerformanceInfo();
	}

	// Token: 0x0600423F RID: 16959 RVA: 0x00120FD0 File Offset: 0x0011F1D0
	private void PrepareRenderSettings()
	{
		RenderData.ApplySettings();
		RenderData.SetupCameraCulling(Camera.main);
	}

	// Token: 0x06004240 RID: 16960 RVA: 0x00120FE4 File Offset: 0x0011F1E4
	private IEnumerator StartFpsRequlatorWithDelay(float time)
	{
		yield return new WaitForSeconds(time);
		base.gameObject.AddComponent<FPSRegulator>().Init(0.16f, 20f, 30);
		yield break;
	}

	// Token: 0x06004241 RID: 16961 RVA: 0x00121010 File Offset: 0x0011F210
	protected virtual void Start()
	{
		ProxyPadController.Instance.PadNavigation.DisableFocus();
		ProxyPadController.Instance.PadNavigation.LooseFocus();
		this.InGameUIEffectsCamera = PrototypeHelper.InstantiateResource<Camera>(ResourcesFolderPathHelper.GetFullPath("CameraInGameUIEffects", ResourcesFolderPathHelper.CAMERAS));
		this.InGameUIEffectsCamera.fieldOfView = Camera.main.fieldOfView;
		this.InGameUIEffectsCamera.transform.parent = Camera.main.transform;
		this.InGameUIEffectsCamera.transform.localPosition = Vector3.zero;
		this.InGameUIEffectsCamera.transform.localRotation = Quaternion.identity;
		this.InGameUIEffectsCamera.useOcclusionCulling = false;
		if (this.ComboRewards == null)
		{
			this.ComboRewards = new GameObject("ComboRewards")
			{
				transform = 
				{
					parent = base.gameObject.transform
				}
			}.AddComponent<ComboCoinsReward>();
		}
		this.usedDragonIDs = new Dictionary<int, GamePlayDragonData>();
		this.UseDragon(UserState.Instance.CurrentDragonID);
	}

	// Token: 0x06004242 RID: 16962 RVA: 0x00121114 File Offset: 0x0011F314
	protected IEnumerator WaitAndLoadGameObject(ResourceRequest request, string name, int yieldFramesCount, Action callback)
	{
		while (!request.isDone)
		{
			yield return null;
		}
		for (int i = 0; i < yieldFramesCount; i++)
		{
			yield return null;
		}
		GameObject go = UnityEngine.Object.Instantiate(request.asset) as GameObject;
		go.name = name;
		if (callback != null)
		{
			callback();
		}
		yield break;
	}

	// Token: 0x06004243 RID: 16963 RVA: 0x00121164 File Offset: 0x0011F364
	protected void AudioResourceLoaded()
	{
		this.AudioLoaded = true;
		MasterAudio.PlaySoundAndForget("LVLAmbient", 1f, null, 0f, null);
		if (this._audioLoadedCallback != null)
		{
			this._audioLoadedCallback();
			this._audioLoadedCallback = null;
		}
	}

	// Token: 0x06004244 RID: 16964 RVA: 0x001211B4 File Offset: 0x0011F3B4
	public void RegisterAudioLoaded(Action action)
	{
		this._audioLoadedCallback = (Action)Delegate.Combine(this._audioLoadedCallback, action);
	}

	// Token: 0x06004245 RID: 16965 RVA: 0x001211D0 File Offset: 0x0011F3D0
	public void UnregisterAudioLoaded(Action action)
	{
		this._audioLoadedCallback = (Action)Delegate.Remove(this._audioLoadedCallback, action);
	}

	// Token: 0x06004246 RID: 16966 RVA: 0x001211EC File Offset: 0x0011F3EC
	protected virtual void OnDisable()
	{
		IGameController.IGCInstance = null;
	}

	// Token: 0x06004247 RID: 16967 RVA: 0x001211F4 File Offset: 0x0011F3F4
	public void ActivateJoystick(bool activate, bool onlyJoystick = false)
	{
		if (activate)
		{
			this.JoystickControllerRef.ActivateCurrentJoystick(onlyJoystick);
		}
		else
		{
			this.JoystickControllerRef.DeactivateCurrentJoystick(onlyJoystick);
		}
	}

	// Token: 0x06004248 RID: 16968 RVA: 0x00121224 File Offset: 0x0011F424
	public void PlaySoundCoin()
	{
		MasterAudio.PlaySoundAndForget("GPCoinPicked", 1f, null, 0f, null);
	}

	// Token: 0x06004249 RID: 16969 RVA: 0x00121250 File Offset: 0x0011F450
	public ProxyPlayer GetProxyPlayer(DragonCharacterController dragon)
	{
		for (int i = 0; i < this.ProxyPlayers.Count; i++)
		{
			if (this.ProxyPlayers[i].GetDragon() == dragon)
			{
				return this.ProxyPlayers[i];
			}
		}
		return null;
	}

	// Token: 0x0600424A RID: 16970 RVA: 0x001212A4 File Offset: 0x0011F4A4
	public List<IEnemy> GetEnemies()
	{
		return new List<IEnemy>(this._enemies);
	}

	// Token: 0x0600424B RID: 16971 RVA: 0x001212B4 File Offset: 0x0011F4B4
	public List<Box> GetBoxes()
	{
		return new List<Box>(this._boxes);
	}

	// Token: 0x0600424C RID: 16972 RVA: 0x001212C4 File Offset: 0x0011F4C4
	public List<Egg> GetEggs()
	{
		return new List<Egg>(this._eggs);
	}

	// Token: 0x0600424D RID: 16973 RVA: 0x001212D4 File Offset: 0x0011F4D4
	public List<BreakableBlock> GetBreakableBlocks()
	{
		return new List<BreakableBlock>(this._breakableBlocks);
	}

	// Token: 0x0600424E RID: 16974 RVA: 0x001212E4 File Offset: 0x0011F4E4
	public void AddSwitchButton(SwitchGenericButton switchButton)
	{
		if (!this._switchButtons.Contains(switchButton))
		{
			this._switchButtons.Add(switchButton);
		}
	}

	// Token: 0x0600424F RID: 16975 RVA: 0x00121304 File Offset: 0x0011F504
	public void RemoveSwitchButton(SwitchGenericButton switchButton)
	{
		if (this._switchButtons.Contains(switchButton))
		{
			this._switchButtons.Remove(switchButton);
		}
	}

	// Token: 0x06004250 RID: 16976 RVA: 0x00121324 File Offset: 0x0011F524
	public void CheckEnemyInSwitchButton(GameObject enemy)
	{
		for (int i = 0; i < this._switchButtons.Count; i++)
		{
			this._switchButtons[i].CheckEnemyInButton(enemy);
		}
	}

	// Token: 0x06004251 RID: 16977 RVA: 0x00121360 File Offset: 0x0011F560
	public void AddEnemy(IEnemy enemy)
	{
		if (!this._enemies.Contains(enemy))
		{
			this._enemies.Add(enemy);
		}
	}

	// Token: 0x06004252 RID: 16978 RVA: 0x00121380 File Offset: 0x0011F580
	public void RemoveEnemy(IEnemy enemy)
	{
		if (this._enemies.Contains(enemy))
		{
			this.CheckEnemyInSwitchButton(enemy.gameObject);
			this._enemies.Remove(enemy);
		}
	}

	// Token: 0x06004253 RID: 16979 RVA: 0x001213B8 File Offset: 0x0011F5B8
	public List<PlatformDisappear> GetPlatformsDisappear()
	{
		return new List<PlatformDisappear>(this._platformsDisappear);
	}

	// Token: 0x06004254 RID: 16980 RVA: 0x001213C8 File Offset: 0x0011F5C8
	public void AddPlatform(PlatformDisappear platform)
	{
		if (!this._platformsDisappear.Contains(platform))
		{
			this._platformsDisappear.Add(platform);
		}
	}

	// Token: 0x06004255 RID: 16981 RVA: 0x001213E8 File Offset: 0x0011F5E8
	public void RemovePlatform(PlatformDisappear platform)
	{
		if (this._platformsDisappear.Contains(platform))
		{
			this._platformsDisappear.Remove(platform);
		}
	}

	// Token: 0x06004256 RID: 16982 RVA: 0x00121408 File Offset: 0x0011F608
	public void AddBox(Box box)
	{
		if (!this._boxes.Contains(box))
		{
			this._boxes.Add(box);
		}
	}

	// Token: 0x06004257 RID: 16983 RVA: 0x00121428 File Offset: 0x0011F628
	public void RemoveBox(Box box)
	{
		if (this._boxes.Contains(box))
		{
			this._boxes.Remove(box);
		}
	}

	// Token: 0x06004258 RID: 16984 RVA: 0x00121448 File Offset: 0x0011F648
	public void AddEgg(Egg egg)
	{
		if (!this._eggs.Contains(egg))
		{
			this._eggs.Add(egg);
		}
	}

	// Token: 0x06004259 RID: 16985 RVA: 0x00121468 File Offset: 0x0011F668
	public void RemoveEgg(Egg egg)
	{
		if (this._eggs.Contains(egg))
		{
			this._eggs.Remove(egg);
		}
	}

	// Token: 0x0600425A RID: 16986 RVA: 0x00121488 File Offset: 0x0011F688
	public void AddBreakableBlock(BreakableBlock bb)
	{
		if (!this._breakableBlocks.Contains(bb))
		{
			this._breakableBlocks.Add(bb);
		}
	}

	// Token: 0x0600425B RID: 16987 RVA: 0x001214A8 File Offset: 0x0011F6A8
	public void RemoveBreakableBlock(BreakableBlock bb)
	{
		if (this._breakableBlocks.Contains(bb))
		{
			this._breakableBlocks.Remove(bb);
		}
	}

	// Token: 0x0600425C RID: 16988 RVA: 0x001214C8 File Offset: 0x0011F6C8
	public void AddDamageTaken(int dragonId, int hp, int damage)
	{
		if (this.usedDragonIDs.ContainsKey(dragonId))
		{
			this.usedDragonIDs[dragonId].UpdateDamageTaken(hp, damage);
		}
	}

	// Token: 0x0600425D RID: 16989 RVA: 0x001214FC File Offset: 0x0011F6FC
	public void AddDamageDealt(int dragonId, int damage)
	{
		if (this.usedDragonIDs.ContainsKey(dragonId))
		{
			this.usedDragonIDs[dragonId].UpdateDamageDealt(damage);
		}
	}

	// Token: 0x0600425E RID: 16990 RVA: 0x00121524 File Offset: 0x0011F724
	public void EnemyKilled(int dragonId, EnemyType enemyType)
	{
		if (this.usedDragonIDs.ContainsKey(dragonId))
		{
			this.usedDragonIDs[dragonId].EnemyKilled(enemyType);
		}
	}

	// Token: 0x0600425F RID: 16991 RVA: 0x0012154C File Offset: 0x0011F74C
	public bool IsMicroLevel()
	{
		return GameController.instance != null && GameController.instance.GameMode.GetGameMode() == IGameMode.GameModeType.MICROLEVEL;
	}

	// Token: 0x06004260 RID: 16992 RVA: 0x00121574 File Offset: 0x0011F774
	public void StartLevel()
	{
		this.LevelStarted = true;
		if (GameData.Instance.GetGlobalBackendByKey("quality_stats_track_performance", "0").AsBool)
		{
			PerformanceTracker component = base.GetComponent<PerformanceTracker>();
			if (component == null)
			{
				base.gameObject.AddComponent<PerformanceTracker>();
			}
		}
		if (IGameController.LevelStartEvent != null)
		{
			IGameController.LevelStartEvent();
		}
	}

	// Token: 0x06004261 RID: 16993 RVA: 0x001215DC File Offset: 0x0011F7DC
	public void LevelEnd(bool succeed)
	{
		this.LevelStarted = false;
		if (GameData.Instance.HeartSpentOnFail && succeed && GameData.Instance.GameMode != GAMEMODE.MICRO_SERIES)
		{
			ResourceData resource = new ResourceData(GameResourcesManager.ResourceType.LIVES, 1, 0, 0);
			UserState.Instance.AddResource(resource, "Stage_win", EventTrackerHelper.GetStageSessionUID(), true, false);
		}
		PerformanceTracker component = base.GetComponent<PerformanceTracker>();
		if (component != null)
		{
			component.SendReport();
		}
		if (IGameController.LevelEndEvent != null)
		{
			IGameController.LevelEndEvent();
		}
	}

	// Token: 0x0400348E RID: 13454
	public const string IngameUILayer = "UI";

	// Token: 0x0400348F RID: 13455
	public const string IngameUIEffectsLayer = "InGameUIEffects";

	// Token: 0x04003490 RID: 13456
	public const int DefaultLifeValue = 2147483647;

	// Token: 0x04003491 RID: 13457
	public const int DefaultEnergyValue = 2147483647;

	// Token: 0x04003492 RID: 13458
	public static IGameController IGCInstance = null;

	// Token: 0x04003493 RID: 13459
	public bool Is2DLevel;

	// Token: 0x04003494 RID: 13460
	public bool ForceRespawnWithoutOffset;

	// Token: 0x04003495 RID: 13461
	[HideInInspector]
	public int CurrentLife = int.MaxValue;

	// Token: 0x04003496 RID: 13462
	[HideInInspector]
	public float CurrentLifePercent = 1f;

	// Token: 0x04003497 RID: 13463
	[HideInInspector]
	public bool DragonChangedEF;

	// Token: 0x04003498 RID: 13464
	[HideInInspector]
	public int EnergyBeforeChange = int.MaxValue;

	// Token: 0x04003499 RID: 13465
	protected Action _audioLoadedCallback;

	// Token: 0x0400349A RID: 13466
	[HideInInspector]
	public bool CameraFree;

	// Token: 0x0400349B RID: 13467
	[HideInInspector]
	public bool LevelStarted;

	// Token: 0x0400349C RID: 13468
	[HideInInspector]
	public bool LevelEnded;

	// Token: 0x0400349D RID: 13469
	[HideInInspector]
	public ComboCoinsReward ComboRewards;

	// Token: 0x0400349E RID: 13470
	[HideInInspector]
	public Camera InGameUIEffectsCamera;

	// Token: 0x0400349F RID: 13471
	private JoystickController _joystickController;

	// Token: 0x040034A0 RID: 13472
	private bool _isAutoFlyEnabled;

	// Token: 0x040034A1 RID: 13473
	private ProxyPlayer _playerControllerProxyBot;

	// Token: 0x040034A2 RID: 13474
	private ProxyPlayer _playerControllerProxy;

	// Token: 0x040034A3 RID: 13475
	public List<ProxyPlayer> ProxyPlayers = new List<ProxyPlayer>();

	// Token: 0x040034A4 RID: 13476
	private List<IEnemy> _enemies;

	// Token: 0x040034A5 RID: 13477
	private List<Box> _boxes;

	// Token: 0x040034A6 RID: 13478
	private List<Egg> _eggs;

	// Token: 0x040034A7 RID: 13479
	private List<BreakableBlock> _breakableBlocks;

	// Token: 0x040034A8 RID: 13480
	private List<PlatformDisappear> _platformsDisappear;

	// Token: 0x040034A9 RID: 13481
	private List<SwitchGenericButton> _switchButtons;

	// Token: 0x040034AA RID: 13482
	public IEnemy CurrentBoss;

	// Token: 0x040034AB RID: 13483
	private Dictionary<int, GamePlayDragonData> usedDragonIDs = new Dictionary<int, GamePlayDragonData>();

	// Token: 0x040034AC RID: 13484
	[HideInInspector]
	public int _skinsUsed;

	// Token: 0x040034AD RID: 13485
	protected int _yieldFramesCount = 2;

	// Token: 0x02000E73 RID: 3699
	// (Invoke) Token: 0x06006F8A RID: 28554
	public delegate void LevelStartDelegate();

	// Token: 0x02000E74 RID: 3700
	// (Invoke) Token: 0x06006F8E RID: 28558
	public delegate void LevelEndDelegate();
}
