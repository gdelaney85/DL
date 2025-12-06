using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000920 RID: 2336
public class NetworkGameController : IGameController
{
	// Token: 0x17000881 RID: 2177
	// (get) Token: 0x060042CB RID: 17099 RVA: 0x00123D04 File Offset: 0x00121F04
	public int CurrentPosition
	{
		get
		{
			for (int i = 0; i < this.CurrentRanking.Count; i++)
			{
				if (this.CurrentRanking[i] == base.PlayerControllerProxyRef)
				{
					return i;
				}
			}
			return 0;
		}
	}

	// Token: 0x060042CC RID: 17100 RVA: 0x00123D48 File Offset: 0x00121F48
	protected override void Awake()
	{
		base.Awake();
		NetworkGameController.instance = this;
		base.StartCoroutine(base.WaitAndLoadGameObject(Resources.LoadAsync("DynamicSoundGroupLevel_MP"), "DynamicSoundGroupLevel_MP", this._yieldFramesCount, new Action(base.AudioResourceLoaded)));
		this._timeLeft = (float)GameData.Instance.GetGlobalSettingsByKeyInt("multiplayer_time", 120);
		this._playersFinished = 0;
		this.FinalRanking = new List<int>();
		this.LocalFinalRanking = new List<int>();
		this.CurrentRanking = new List<ProxyPlayer>();
		UserState.Instance.LevelStartMultiplayer(NetworkGameInfo.Instance.BotCount());
	}

	// Token: 0x060042CD RID: 17101 RVA: 0x00123DE4 File Offset: 0x00121FE4
	public void ResetTimer()
	{
		this._timeLeft = 12000f;
	}

	// Token: 0x060042CE RID: 17102 RVA: 0x00123DF4 File Offset: 0x00121FF4
	protected override void Start()
	{
		base.Start();
		base.JoystickControllerRef = ServiceLocator.Instance.InGameGUIControllersSpawner.SpawnJoystickPrefab();
		this.GUISceneController = ServiceLocator.Instance.InGameGUIControllersSpawner.SpawnGUIMultiplayerPrefab();
		DragonCharacterController[] array = UnityEngine.Object.FindObjectsOfType<DragonCharacterController>();
		foreach (DragonCharacterController dragonCharacterController in array)
		{
			dragonCharacterController.GetInputController().IgnoreInput = true;
		}
		PhotonNetwork.OnEventCall = (PhotonNetwork.EventCallback)Delegate.Combine(PhotonNetwork.OnEventCall, new PhotonNetwork.EventCallback(this.OnEventHandler));
		CheckPointId[] collection = UnityEngine.Object.FindObjectsOfType<CheckPointId>();
		this._checkpoints = new List<CheckPointId>(collection);
		this._checkpoints.Sort((CheckPointId cp1, CheckPointId cp2) => cp1.idCheckPoint.CompareTo(cp2.idCheckPoint));
		this.CreateObjectPool();
	}

	// Token: 0x060042CF RID: 17103 RVA: 0x00123EC0 File Offset: 0x001220C0
	private void Update()
	{
		if (!this._mainGUI)
		{
			this._mainGUI = UnityEngine.Object.FindObjectOfType<GUIMainMultiplayer>();
		}
		if (!this.LevelStarted && this._startCooldown)
		{
			float a = this._serverStartTime - (float)PhotonNetwork.time;
			float b = this._localStartTime - Time.realtimeSinceStartup;
			float num = Mathf.Min(a, b);
			if (num <= 0f)
			{
				this.StartRunning();
			}
		}
		if (this.LevelStarted)
		{
			this.RecalculatePlayerPositions();
			if (!this.LevelEnded && this._mainGUI)
			{
				this._mainGUI.SetCurrentPosition(this.CurrentPosition + 1);
			}
			this._timeLeft = Mathf.Max(0f, this._timeLeft - Time.deltaTime);
			if (this._mainGUI)
			{
				this._mainGUI.SetTimeLeft(this._timeLeft);
			}
			if (!this._raceFinished && PhotonNetwork.isMasterClient && this._timeLeft <= 0f)
			{
				PhotonNetwork.RaiseEvent(12, null, true, RaiseEventOptions.Default);
				this.OnEventHandler(12, null, base.PlayerControllerProxyRef.GetDragon().playerID);
				base.StartCoroutine(this.WaitAndPreparePodium(2f));
				this._raceFinished = true;
			}
		}
	}

	// Token: 0x060042D0 RID: 17104 RVA: 0x00124014 File Offset: 0x00122214
	private void OnDestroy()
	{
		PhotonNetwork.OnEventCall = (PhotonNetwork.EventCallback)Delegate.Remove(PhotonNetwork.OnEventCall, new PhotonNetwork.EventCallback(this.OnEventHandler));
	}

	// Token: 0x060042D1 RID: 17105 RVA: 0x00124044 File Offset: 0x00122244
	public void OnEventHandler(byte eventCode, object content, int sender)
	{
		switch (eventCode)
		{
		case 10:
			this.StartGame((float)content);
			break;
		case 11:
			this.OnEnterGoalZone(content);
			break;
		case 12:
			this.StopPlayerAndShowFinish();
			break;
		case 13:
			this.OnUpdateRanking(content, sender);
			break;
		case 14:
			this.OnStartPodium();
			break;
		case 15:
			this.OnPlayerGotGem(content, sender);
			break;
		}
	}

	// Token: 0x060042D2 RID: 17106 RVA: 0x001240C8 File Offset: 0x001222C8
	private void SendRankingMessage(int playerID, int rankingPos)
	{
		int[] array = new int[]
		{
			playerID,
			rankingPos
		};
		PhotonNetwork.RaiseEvent(13, array, true, RaiseEventOptions.Default);
		this.OnEventHandler(13, array, base.PlayerControllerProxyRef.GetDragon().playerID);
	}

	// Token: 0x060042D3 RID: 17107 RVA: 0x0012410C File Offset: 0x0012230C
	private void OnEnterGoalZone(object content)
	{
		int num = (int)content;
		if (!this.LocalFinalRanking.Contains(num))
		{
			this.LocalFinalRanking.Add(num);
			if (PhotonNetwork.isMasterClient && !this.FinalRanking.Contains(num))
			{
				this.FinalRanking.Add(num);
				this.SendRankingMessage(num, this.FinalRanking.Count);
				if (this.FinalRanking.Count.Equals(NetworkGameController.EndPlayersForPodium))
				{
					this.PreparePodium();
				}
			}
			this._playersFinished++;
			switch (this._playersFinished)
			{
			case 1:
				this._timeLeft = Mathf.Min(this._timeLeft, 31f);
				break;
			case 2:
				this._timeLeft = Mathf.Min(this._timeLeft, 16f);
				break;
			case 3:
				this._timeLeft = Mathf.Min(this._timeLeft, 6f);
				break;
			case 4:
				this._timeLeft = 0f;
				break;
			}
		}
	}

	// Token: 0x060042D4 RID: 17108 RVA: 0x0012422C File Offset: 0x0012242C
	private void OnUpdateRanking(object content, int sender)
	{
		int[] array = (int[])content;
		int num = array[0];
		int num2 = array[1];
		NetworkGameInfo.Instance.SetRanking(num, num2);
		if (!this.LocalFinalRanking.Contains(num))
		{
			this.LocalFinalRanking.Add(num);
		}
		if (base.PlayerControllerProxyRef.GetDragon().playerID == num)
		{
			if (!this._finished)
			{
				if (num2 == 1)
				{
					AchievementController.Instance.WinMultiplayerRace();
				}
				this.Finish(num2);
				this._finished = true;
			}
		}
		else if (PhotonNetwork.isMasterClient)
		{
			foreach (ProxyPlayer proxyPlayer in IGameController.IGCInstance.ProxyPlayers)
			{
				if (proxyPlayer.GetDragon().playerID == num && proxyPlayer.GetDragon().IsBot)
				{
					this.FinishBot(num2);
				}
			}
		}
	}

	// Token: 0x060042D5 RID: 17109 RVA: 0x00124340 File Offset: 0x00122540
	private void FinishBot(int rankingPos)
	{
		if (rankingPos.Equals(1))
		{
			MultiplayerRewardData mpreward = GameData.Instance.GetMPReward(rankingPos);
			bool flag = UnityEngine.Random.Range(0f, 1f) < mpreward.GemsRatio;
			NetworkGameInfo.Instance.WinnerReceivedGem = flag;
			PhotonNetwork.RaiseEvent(15, (!flag) ? 0 : 1, true, RaiseEventOptions.Default);
		}
	}

	// Token: 0x060042D6 RID: 17110 RVA: 0x001243AC File Offset: 0x001225AC
	private void OnStartPodium()
	{
		PhotonNetwork.SendOutgoingCommands();
		PhotonNetwork.Disconnect();
		ServiceLocator.Instance.LoadingManager.LoadLevelAsyncBundle("MultiplayerPodium", true);
	}

	// Token: 0x060042D7 RID: 17111 RVA: 0x001243D8 File Offset: 0x001225D8
	public bool HasPlayerFinished(ProxyPlayer player)
	{
		return this.FinalRanking.Contains(player.GetDragon().playerID);
	}

	// Token: 0x060042D8 RID: 17112 RVA: 0x001243F0 File Offset: 0x001225F0
	public void SetPlayerCheckpoint(int playerId, int checkpointId)
	{
		this._playerCheckpoints[playerId] = checkpointId;
	}

	// Token: 0x060042D9 RID: 17113 RVA: 0x001243FC File Offset: 0x001225FC
	private bool FirstInCheckpoints(ProxyPlayer d1, ProxyPlayer d2)
	{
		if (this._playerCheckpoints[d1.GetDragon().playerID] > this._playerCheckpoints[d2.GetDragon().playerID])
		{
			return true;
		}
		if (this._playerCheckpoints[d1.GetDragon().playerID] != this._playerCheckpoints[d2.GetDragon().playerID])
		{
			return false;
		}
		CheckPointId checkPointId = this._checkpoints[this._playerCheckpoints[d1.GetDragon().playerID]];
		Vector3 vector = checkPointId.transform.InverseTransformPoint(d1.GetDragon().transform.position);
		Vector3 vector2 = checkPointId.transform.InverseTransformPoint(d2.GetDragon().transform.position);
		if (Mathf.Abs(vector.z - vector2.z) < 0.01f)
		{
			return d1.GetDragon().playerID < d2.GetDragon().playerID;
		}
		return vector.z > vector2.z;
	}

	// Token: 0x060042DA RID: 17114 RVA: 0x001244FC File Offset: 0x001226FC
	private void RecalculatePlayerPositions()
	{
		this.CurrentRanking.Clear();
		foreach (ProxyPlayer proxyPlayer in this.ProxyPlayers)
		{
			if (proxyPlayer != null && proxyPlayer.GetDragon() != null)
			{
				for (int i = 0; i <= this.CurrentRanking.Count; i++)
				{
					if (i == this.CurrentRanking.Count)
					{
						this.CurrentRanking.Add(proxyPlayer);
						break;
					}
					if (this.FirstInCheckpoints(proxyPlayer, this.CurrentRanking[i]))
					{
						this.CurrentRanking.Insert(i, proxyPlayer);
						break;
					}
				}
			}
		}
		foreach (ProxyPlayer proxyPlayer2 in this.ProxyPlayers)
		{
			if (proxyPlayer2 == null || proxyPlayer2.GetDragon() == null)
			{
				this.CurrentRanking.Add(proxyPlayer2);
			}
		}
	}

	// Token: 0x060042DB RID: 17115 RVA: 0x00124658 File Offset: 0x00122858
	protected override void OnDisable()
	{
		base.JoystickControllerRef = null;
		this.GUISceneController = null;
		if (ServiceLocator.IsValid)
		{
			ServiceLocator.Instance.InGameGUIControllersSpawner.ReleaseObjects();
		}
		base.OnDisable();
		NetworkGameController.instance = null;
	}

	// Token: 0x060042DC RID: 17116 RVA: 0x00124698 File Offset: 0x00122898
	public void PrepareStartGame()
	{
		float num = (float)PhotonNetwork.time + 4f;
		PhotonNetwork.RaiseEvent(10, num, true, RaiseEventOptions.Default);
		this.StartGame(num);
	}

	// Token: 0x060042DD RID: 17117 RVA: 0x001246D0 File Offset: 0x001228D0
	public void StartGame(float serverTime)
	{
		if (!this.gameStarted)
		{
			this.gameStarted = true;
			if (this.GUISceneController != null)
			{
				this.GUISceneController.ShowGameGUI();
			}
			if (GUIMultiplayerMessages.instance != null)
			{
				GUIMultiplayerMessages.instance.ShowMultiplayerStartCountDown(serverTime, 4f);
			}
			DragonCharacterController[] array = UnityEngine.Object.FindObjectsOfType<DragonCharacterController>();
			foreach (DragonCharacterController dragonCharacterController in array)
			{
				if (dragonCharacterController != null)
				{
					if (dragonCharacterController.GetInputController() != null)
					{
						dragonCharacterController.GetInputController().IgnoreInput = true;
					}
					if (base.GetProxyPlayer(dragonCharacterController) == null)
					{
						this.ProxyPlayers.Add(new ProxyPlayer(dragonCharacterController));
					}
				}
			}
			if (base.JoystickControllerRef != null)
			{
				base.JoystickControllerRef.SetPlayer(base.PlayerControllerProxyRef);
			}
			this._serverStartTime = serverTime;
			this._localStartTime = Time.realtimeSinceStartup + 4f;
			this._startCooldown = true;
			this.ResetMasterConfig();
		}
	}

	// Token: 0x060042DE RID: 17118 RVA: 0x001247DC File Offset: 0x001229DC
	private void StartRunning()
	{
		base.StartLevel();
		base.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
		for (int i = 0; i < this.ProxyPlayers.Count; i++)
		{
			ProxyPlayer proxyPlayer = this.ProxyPlayers[i];
			if (proxyPlayer.IsValidDragon())
			{
				DragonCharacterController dragon = proxyPlayer.GetDragon();
				dragon.DragonInputsController.IgnoreInput = false;
				if (dragon.DragonPhotonView.isMine)
				{
					dragon.gameObject.AddComponent<SkillEffectNetwork>();
				}
			}
		}
		MasterAudio.StopAllPlaylists();
		MasterAudio.FadeAllPlaylistsToVolume(1f, 0.25f);
		MasterAudio.StartPlaylist("MultiPlayer");
	}

	// Token: 0x060042DF RID: 17119 RVA: 0x0012488C File Offset: 0x00122A8C
	public int GetCurrentRankPosition(ProxyPlayer dragon)
	{
		return this.CurrentRanking.IndexOf(dragon) + 1;
	}

	// Token: 0x060042E0 RID: 17120 RVA: 0x0012489C File Offset: 0x00122A9C
	public void SetLocalPlayer(DragonCharacterController player)
	{
		base.PlayerControllerProxyRef = new ProxyPlayer(player);
		this.ProxyPlayers.Add(base.PlayerControllerProxyRef);
		player.GetInputController().IgnoreInput = true;
		CameraThirdPerson component = Camera.main.GetComponent<CameraThirdPerson>();
		component.Init();
		component.setKinematic(true);
		component.setKinematicAround(true, null);
	}

	// Token: 0x060042E1 RID: 17121 RVA: 0x001248F4 File Offset: 0x00122AF4
	public void PlayerReachesGoalZone(ProxyPlayer dragon)
	{
		dragon.GetDragon().GetInputController().IgnoreInput = true;
		if (dragon == base.PlayerControllerProxyRef)
		{
			PhotonNetwork.RaiseEvent(11, dragon.GetDragon().playerID, true, RaiseEventOptions.Default);
			this.OnEventHandler(11, dragon.GetDragon().playerID, dragon.GetDragon().playerID);
			MasterAudio.PlaySoundAndForget("GPBigCoinPicked", 1f, null, 0f, null);
		}
		else if (PhotonNetwork.isMasterClient && dragon.GetDragon().IsBot)
		{
			PhotonNetwork.RaiseEvent(11, dragon.GetDragon().playerID, true, RaiseEventOptions.Default);
			this.OnEventHandler(11, dragon.GetDragon().playerID, dragon.GetDragon().playerID);
		}
	}

	// Token: 0x060042E2 RID: 17122 RVA: 0x001249E0 File Offset: 0x00122BE0
	private void Finish(int rankingPos)
	{
		NetworkGameInfo.Instance.RankingPos = rankingPos;
		GameObject gameObject = GameObject.Find("GoalZoneParticles");
		if (gameObject != null)
		{
			ParticleEmitter component = gameObject.GetComponent<ParticleEmitter>();
			if (component != null)
			{
				component.emit = false;
			}
		}
		GUIMultiplayerMessages.instance.SetSOSMessageActive(false);
		this.LevelEnded = true;
		EventController.instance.LevelComplete(base.PlayerControllerProxyRef);
		GUIMultiplayerMessages.instance.ShowMutiplayerFinish();
		this._mainGUI.SetCurrentPosition(rankingPos);
		base.ActivateJoystick(false, false);
		bool flag = UserState.Instance.LevelCompleteMultiplayer(true, false, false, rankingPos, NetworkGameInfo.Instance.BotCount(), this._hitCount);
		if (rankingPos.Equals(1))
		{
			NetworkGameInfo.Instance.WinnerReceivedGem = flag;
			PhotonNetwork.RaiseEvent(15, (!flag) ? 0 : 1, true, RaiseEventOptions.Default);
		}
		MasterAudio.FadeAllPlaylistsToVolume(0.25f, 1f);
	}

	// Token: 0x060042E3 RID: 17123 RVA: 0x00124AD0 File Offset: 0x00122CD0
	private void OnPlayerGotGem(object content, int sender)
	{
		NetworkGameInfo.Instance.WinnerReceivedGem = ((int)content == 1);
	}

	// Token: 0x060042E4 RID: 17124 RVA: 0x00124AE8 File Offset: 0x00122CE8
	public void SlowPlayer(ProxyPlayer target, float time)
	{
		if (this != null)
		{
			base.StartCoroutine(this.SlowPlayerWithElapsed(target, time));
		}
	}

	// Token: 0x060042E5 RID: 17125 RVA: 0x00124B08 File Offset: 0x00122D08
	private void StopPlayerAndShowFinish()
	{
		this._raceFinished = true;
		if (!this.HasPlayerFinished(IGameController.IGCInstance.PlayerControllerProxyRef))
		{
			GUIMultiplayerMessages.instance.ShowMutiplayerFinish();
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonInputsController.IgnoreInput = true;
		}
		if (PhotonNetwork.isMasterClient)
		{
			foreach (ProxyPlayer proxyPlayer in IGameController.IGCInstance.ProxyPlayers)
			{
				if (proxyPlayer.GetDragon().IsBot)
				{
					proxyPlayer.GetDragon().DragonInputsController.IgnoreInput = true;
				}
			}
		}
	}

	// Token: 0x060042E6 RID: 17126 RVA: 0x00124BD8 File Offset: 0x00122DD8
	private void SetPlayerSlow(ProxyPlayer target, bool value)
	{
		if (target == null || target.GetDragon() == null)
		{
			return;
		}
		if (target.GetDragon().DragonPhotonView.isMine)
		{
			target.GetDragon().DragonInputsController.SlowMovement(value);
		}
		target.GetDragon().PowerUpDragonController.SlowMovementParticle(value);
	}

	// Token: 0x060042E7 RID: 17127 RVA: 0x00124C34 File Offset: 0x00122E34
	private IEnumerator SlowPlayerWithElapsed(ProxyPlayer target, float time)
	{
		if (target != null && !target.GetDragon().PowerUpDragonController.IsInvincible)
		{
			if (!target.GetDragon().PowerUpDragonController.IsShielded)
			{
				this.SetPlayerSlow(target, true);
				yield return new WaitForSeconds(time);
				this.SetPlayerSlow(target, false);
			}
			else
			{
				target.GetDragon().PowerUpDragonController.DisableShieldPowerUp();
			}
		}
		yield break;
	}

	// Token: 0x060042E8 RID: 17128 RVA: 0x00124C6C File Offset: 0x00122E6C
	private void PrepareFinalRanking()
	{
		int a = this.FinalRanking.Count + 1;
		foreach (ProxyPlayer proxyPlayer in this.ProxyPlayers)
		{
			if (!this.FinalRanking.Contains(proxyPlayer.GetDragon().playerID))
			{
				this.SendRankingMessage(proxyPlayer.GetDragon().playerID, Mathf.Max(a, this.GetCurrentRankPosition(proxyPlayer)));
			}
		}
	}

	// Token: 0x060042E9 RID: 17129 RVA: 0x00124D14 File Offset: 0x00122F14
	private void PreparePodium()
	{
		this.PrepareFinalRanking();
		PhotonNetwork.RaiseEvent(14, null, true, RaiseEventOptions.Default);
		base.StartCoroutine(this.WaitAndStartPodium(0.5f));
	}

	// Token: 0x060042EA RID: 17130 RVA: 0x00124D40 File Offset: 0x00122F40
	private IEnumerator WaitAndStartPodium(float time)
	{
		yield return new WaitForSeconds(time);
		this.OnStartPodium();
		yield break;
	}

	// Token: 0x060042EB RID: 17131 RVA: 0x00124D6C File Offset: 0x00122F6C
	private IEnumerator WaitAndPreparePodium(float time)
	{
		yield return new WaitForSeconds(time);
		this.PreparePodium();
		yield break;
	}

	// Token: 0x060042EC RID: 17132 RVA: 0x00124D98 File Offset: 0x00122F98
	public void Hit(string hitSource)
	{
		this._hitCount++;
		DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID);
		if (dragonOwnedById == null)
		{
			return;
		}
		EventTrackerHelper.MultiplayerHit(false, dragonOwnedById.Id, dragonOwnedById.DragonDataRef.Name, dragonOwnedById.Level, dragonOwnedById.SelectedSkin, string.Empty, string.Empty, string.Empty, hitSource);
	}

	// Token: 0x060042ED RID: 17133 RVA: 0x00124E04 File Offset: 0x00123004
	public void RecheckRanking()
	{
		if (PhotonNetwork.isMasterClient)
		{
			for (int i = 0; i < this.LocalFinalRanking.Count; i++)
			{
				int num = this.LocalFinalRanking[i];
				if (!this.FinalRanking.Contains(num))
				{
					this.FinalRanking.Add(num);
					this.SendRankingMessage(num, this.FinalRanking.Count);
				}
			}
		}
	}

	// Token: 0x060042EE RID: 17134 RVA: 0x00124E74 File Offset: 0x00123074
	public void ResetMasterConfig()
	{
		if (PhotonNetwork.isMasterClient)
		{
			this.RecheckRanking();
			if (NetworkGameInfo.Instance.IsAnyBot())
			{
				foreach (ProxyPlayer proxyPlayer in this.ProxyPlayers)
				{
					if (proxyPlayer != null && proxyPlayer.IsValidDragon() && NetworkGameInfo.Instance.IsBot(proxyPlayer.GetDragon().playerID + 1))
					{
						proxyPlayer.GetDragon().IsBot = true;
						proxyPlayer.GetDragon().GetComponent<DragonMovementControllerBot>().ResumePathFromPos = true;
					}
				}
			}
		}
	}

	// Token: 0x060042EF RID: 17135 RVA: 0x00124F3C File Offset: 0x0012313C
	private void CreateObjectPool()
	{
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.NETWORK);
	}

	// Token: 0x060042F0 RID: 17136 RVA: 0x00124F4C File Offset: 0x0012314C
	public ProxyPlayer GetMissileTarget(ProxyPlayer user)
	{
		ProxyPlayer result = null;
		for (int i = 0; i < this.CurrentRanking.Count; i++)
		{
			ProxyPlayer proxyPlayer = this.CurrentRanking[i];
			if (proxyPlayer != user && proxyPlayer != null && proxyPlayer.IsValidDragon() && !this.HasPlayerFinished(proxyPlayer))
			{
				result = proxyPlayer;
				break;
			}
		}
		return result;
	}

	// Token: 0x060042F1 RID: 17137 RVA: 0x00124FB0 File Offset: 0x001231B0
	public List<ProxyPlayer> GetStormTargets(ProxyPlayer user)
	{
		List<ProxyPlayer> list = new List<ProxyPlayer>();
		for (int i = 0; i < this.CurrentRanking.Count; i++)
		{
			ProxyPlayer proxyPlayer = this.CurrentRanking[i];
			if (proxyPlayer != user && proxyPlayer != null && proxyPlayer.IsValidDragon() && !this.HasPlayerFinished(proxyPlayer))
			{
				list.Add(proxyPlayer);
			}
		}
		return list;
	}

	// Token: 0x060042F2 RID: 17138 RVA: 0x00125018 File Offset: 0x00123218
	public ProxyPlayer GetNextPlayerOrNull(ProxyPlayer user)
	{
		ProxyPlayer result = null;
		for (int i = this.CurrentRanking.Count - 1; i >= 0; i--)
		{
			if (this.CurrentRanking[i] == user && i != 0)
			{
				result = this.CurrentRanking[i - 1];
				break;
			}
		}
		return result;
	}

	// Token: 0x060042F3 RID: 17139 RVA: 0x00125074 File Offset: 0x00123274
	public ProxyPlayer GetTeleportTarget(ProxyPlayer user)
	{
		ProxyPlayer user2 = user;
		ProxyPlayer proxyPlayer = null;
		bool flag = false;
		while (!flag)
		{
			proxyPlayer = this.GetNextPlayerOrNull(user2);
			if (proxyPlayer == null)
			{
				flag = true;
			}
			else if (proxyPlayer.GetDragon().GetInputController().IgnoreInput)
			{
				user2 = proxyPlayer;
			}
			else
			{
				flag = true;
			}
		}
		if (proxyPlayer != null && proxyPlayer != user && !this.HasPlayerFinished(proxyPlayer))
		{
			return proxyPlayer;
		}
		return null;
	}

	// Token: 0x040034F9 RID: 13561
	private const float CooldownTimeOffset = 4f;

	// Token: 0x040034FA RID: 13562
	public static NetworkGameController instance;

	// Token: 0x040034FB RID: 13563
	[HideInInspector]
	public GUIMultiplayerSceneController GUISceneController;

	// Token: 0x040034FC RID: 13564
	private GUIMainMultiplayer _mainGUI;

	// Token: 0x040034FD RID: 13565
	private bool _startCooldown;

	// Token: 0x040034FE RID: 13566
	private float _serverStartTime;

	// Token: 0x040034FF RID: 13567
	private float _localStartTime;

	// Token: 0x04003500 RID: 13568
	private float _timeLeft;

	// Token: 0x04003501 RID: 13569
	private int _playersFinished;

	// Token: 0x04003502 RID: 13570
	public bool gameStarted;

	// Token: 0x04003503 RID: 13571
	private bool _raceFinished;

	// Token: 0x04003504 RID: 13572
	private bool _finished;

	// Token: 0x04003505 RID: 13573
	private List<CheckPointId> _checkpoints;

	// Token: 0x04003506 RID: 13574
	private int[] _playerCheckpoints = new int[4];

	// Token: 0x04003507 RID: 13575
	private int _hitCount;

	// Token: 0x04003508 RID: 13576
	[HideInInspector]
	public List<ProxyPlayer> CurrentRanking;

	// Token: 0x04003509 RID: 13577
	[HideInInspector]
	public List<int> FinalRanking;

	// Token: 0x0400350A RID: 13578
	[HideInInspector]
	public List<int> LocalFinalRanking;

	// Token: 0x0400350B RID: 13579
	public static readonly int EndPlayersForPodium = 4;

	// Token: 0x0400350C RID: 13580
	public static readonly float WaitTimeForPodium = 5f;
}
