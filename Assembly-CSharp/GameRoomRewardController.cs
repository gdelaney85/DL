using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000917 RID: 2327
public class GameRoomRewardController : IGameController
{
	// Token: 0x1700086C RID: 2156
	// (get) Token: 0x06004204 RID: 16900 RVA: 0x001202FC File Offset: 0x0011E4FC
	public RewardRoomData RewardRoom
	{
		get
		{
			return this._rD;
		}
	}

	// Token: 0x1700086D RID: 2157
	// (get) Token: 0x06004205 RID: 16901 RVA: 0x00120304 File Offset: 0x0011E504
	public int RewardToOpen
	{
		get
		{
			return this._rewardsToOpen;
		}
	}

	// Token: 0x1700086E RID: 2158
	// (get) Token: 0x06004206 RID: 16902 RVA: 0x0012030C File Offset: 0x0011E50C
	public int RewardOpened
	{
		get
		{
			return this._rewardsOpened;
		}
	}

	// Token: 0x1700086F RID: 2159
	// (get) Token: 0x06004207 RID: 16903 RVA: 0x00120314 File Offset: 0x0011E514
	public ResourceData CurrentReward
	{
		get
		{
			return this._rD.GetResourceById(this._rewardsOpened);
		}
	}

	// Token: 0x06004208 RID: 16904 RVA: 0x00120328 File Offset: 0x0011E528
	protected override void Awake()
	{
		base.Awake();
		GameRoomRewardController.instance = this;
		UnityEngine.Object.Instantiate(Resources.Load("DynamicSoundGroupLevel"));
		UnityEngine.Object.Instantiate(Resources.Load("DynamicSoundGroupLevelEnd"));
		UserState.Instance.LevelStart(GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel));
	}

	// Token: 0x06004209 RID: 16905 RVA: 0x00120380 File Offset: 0x0011E580
	private void SpawnPlayer()
	{
		Transform transform = base.transform.FindChild("SpawnPlayer");
		if (transform != null)
		{
			DragonData dragonById = GameData.Instance.GetDragonById(UserState.Instance.CurrentDragonID);
			GameObject gameObject = UnityEngine.Object.Instantiate(ResourcesEx.Load(dragonById.PrefabName)) as GameObject;
			gameObject.transform.position = transform.position;
			gameObject.transform.rotation = transform.rotation;
			gameObject.transform.setPositionInGround();
			base.PlayerControllerProxyRef = new ProxyPlayer(gameObject.GetComponent<DragonCharacterController>());
			this.ProxyPlayers.Add(base.PlayerControllerProxyRef);
		}
	}

	// Token: 0x0600420A RID: 16906 RVA: 0x00120424 File Offset: 0x0011E624
	private IEnumerator OnLevelComplete()
	{
		yield return new WaitForSeconds(2f);
		MasterAudio.PlaySoundAndForget("EpisodeComplete", 1f, null, 0f, null);
		this.GUIMain.AppearRewards();
		yield break;
	}

	// Token: 0x0600420B RID: 16907 RVA: 0x00120440 File Offset: 0x0011E640
	public void BreakBox(Vector3 position)
	{
		ResourceData rD = this._rD.GetResourceById(this._rewardsOpened);
		string gachaPrefab = GameResourcesManager.GetGachaPrefab(rD.TypeResource, rD.Type);
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load(gachaPrefab), position, Quaternion.identity) as GameObject;
		RewardMagnet rewardMagnet = gameObject.AddComponent<RewardMagnet>();
		this._rewardsOpened++;
		this.GUIMain.UpdateNumReward();
		if (this._rewardsOpened == this._rewardsToOpen)
		{
			GameRoomRewardController.instance.GUIMain.HideTitle();
			base.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
		}
		rewardMagnet.CallbackEnd = delegate()
		{
			MasterAudio.PlaySoundAndForget("EFGatchaPrize", 1f, null, 0f, null);
			GameRoomRewardController.instance.GUIMain.InstantiateParticleReward(rD);
			if (this._rewardsOpened == this._rewardsToOpen && !this._levelEnd)
			{
				this._levelEnd = true;
				this.JoystickControllerRef.DeactivateCurrentJoystick(false);
				this.StartCoroutine(this.OnLevelComplete());
			}
		};
	}

	// Token: 0x0600420C RID: 16908 RVA: 0x0012050C File Offset: 0x0011E70C
	protected override void Start()
	{
		UIController.Instance.HideTopBlockScreen();
		base.Start();
		ServiceLocator.Instance.AllowSync(false);
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		if (levelById != null)
		{
			this._rD = GameData.Instance.GetRewardRoomByLevel(levelById.Id);
			if (this._rD != null)
			{
				this._rewardsToOpen = this._rD.LengthResources;
			}
		}
		if (this._rD == null)
		{
			ServiceLocator.Instance.LoadInitScreen(false);
			return;
		}
		GameObject gameObject = GameObject.Find("Room");
		if (gameObject)
		{
			int numChestAvailable = this._rD.NumChestAvailable;
			gameObject.transform.GetChild(numChestAvailable).gameObject.SetActive(true);
			Transform child = gameObject.transform.GetChild(numChestAvailable);
			for (int i = 0; i < child.childCount; i++)
			{
				DynamicBoxRewardRoom componentInChildren = child.GetChild(i).GetComponentInChildren<DynamicBoxRewardRoom>();
				componentInChildren.InitAnimation(i);
			}
		}
		base.JoystickControllerRef = ServiceLocator.Instance.InGameGUIControllersSpawner.SpawnJoystickPrefab();
		ServiceLocator.Instance.InGameGUIControllersSpawner.SpawnGUIPrefab();
		this.SpawnPlayer();
		base.StartCoroutine(this.OnLoadJoystick());
		base.StartCoroutine(this.EnableRewardRoomMusic());
	}

	// Token: 0x0600420D RID: 16909 RVA: 0x00120658 File Offset: 0x0011E858
	private IEnumerator EnableRewardRoomMusic()
	{
		MasterAudio.FadeAllPlaylistsToVolume(0f, 0.5f);
		yield return new WaitForSeconds(0.5f);
		MasterAudio.StopAllPlaylists();
		MasterAudio.StartPlaylist("SecretChamber");
		MasterAudio.FadeAllPlaylistsToVolume(1f, 0.5f);
		yield break;
	}

	// Token: 0x0600420E RID: 16910 RVA: 0x0012066C File Offset: 0x0011E86C
	private IEnumerator OnLoadJoystick()
	{
		yield return new WaitForSeconds(0.5f);
		base.JoystickControllerRef.SetPlayer(base.PlayerControllerProxyRef);
		base.JoystickControllerRef.FireButton.gameObject.SetActive(false);
		base.JoystickControllerRef.FlyButton.gameObject.SetActive(false);
		yield break;
	}

	// Token: 0x0600420F RID: 16911 RVA: 0x00120688 File Offset: 0x0011E888
	protected override void OnDisable()
	{
		base.JoystickControllerRef = null;
		this.GUIMain = null;
		if (ServiceLocator.IsValid)
		{
			ServiceLocator.Instance.InGameGUIControllersSpawner.ReleaseObjects();
		}
		base.OnDisable();
	}

	// Token: 0x06004210 RID: 16912 RVA: 0x001206C4 File Offset: 0x0011E8C4
	private void Update()
	{
		this._timeCounter += Time.deltaTime;
	}

	// Token: 0x06004211 RID: 16913 RVA: 0x001206D8 File Offset: 0x0011E8D8
	public float GetTime()
	{
		return this._timeCounter;
	}

	// Token: 0x0400346C RID: 13420
	private int _rewardsToOpen;

	// Token: 0x0400346D RID: 13421
	private int _rewardsOpened;

	// Token: 0x0400346E RID: 13422
	private RewardRoomData _rD;

	// Token: 0x0400346F RID: 13423
	public static GameRoomRewardController instance;

	// Token: 0x04003470 RID: 13424
	[HideInInspector]
	public GUIMainRewardRoom GUIMain;

	// Token: 0x04003471 RID: 13425
	private bool _levelEnd;

	// Token: 0x04003472 RID: 13426
	private float _timeCounter;
}
