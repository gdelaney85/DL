using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000911 RID: 2321
public class GameModeMultiplayerLikeRace : IGameMode
{
	// Token: 0x060041A2 RID: 16802 RVA: 0x0011E9C0 File Offset: 0x0011CBC0
	public override void PrepareLevel()
	{
		base.PrepareLevel();
		this.InitValues();
		base.CanContinue = false;
		this.SpawnBot();
	}

	// Token: 0x060041A3 RID: 16803 RVA: 0x0011E9DC File Offset: 0x0011CBDC
	public override void CreateObjectPool()
	{
		base.CreateObjectPool();
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.NETWORK);
	}

	// Token: 0x060041A4 RID: 16804 RVA: 0x0011E9F0 File Offset: 0x0011CBF0
	private void InitValues()
	{
		this._timeLeft = 120f;
		this.CurrentRanking = new List<ProxyPlayer>();
		this.FinalRanking = new List<int>();
		this._playerCheckpoints = new int[4];
		CheckPointId[] collection = UnityEngine.Object.FindObjectsOfType<CheckPointId>();
		this._checkpoints = new List<CheckPointId>(collection);
		this._checkpoints.Sort((CheckPointId cp1, CheckPointId cp2) => cp1.idCheckPoint.CompareTo(cp2.idCheckPoint));
	}

	// Token: 0x060041A5 RID: 16805 RVA: 0x0011EA64 File Offset: 0x0011CC64
	public void PlayerReachesGoalZone(ProxyPlayer dragon)
	{
		if (!this.FinalRanking.Contains(dragon.GetDragon().playerID))
		{
			this.FinalRanking.Add(dragon.GetDragon().playerID);
		}
		dragon.GetDragon().GetInputController().IgnoreInput = true;
		if (dragon == IGameController.IGCInstance.PlayerControllerProxyRef)
		{
			this._playerArrived = true;
			this._timeLeft = 0f;
			MasterAudio.PlaySoundAndForget("GPBigCoinPicked", 1f, null, 0f, null);
		}
	}

	// Token: 0x060041A6 RID: 16806 RVA: 0x0011EAF4 File Offset: 0x0011CCF4
	public int GetCurrentRankPosition(ProxyPlayer dragon)
	{
		return this.CurrentRanking.IndexOf(dragon) + 1;
	}

	// Token: 0x060041A7 RID: 16807 RVA: 0x0011EB04 File Offset: 0x0011CD04
	public void Hit(string hitSource)
	{
		this._hitCount++;
		if (UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID) == null)
		{
			return;
		}
	}

	// Token: 0x060041A8 RID: 16808 RVA: 0x0011EB3C File Offset: 0x0011CD3C
	public void SlowPlayer(ProxyPlayer target, float time)
	{
		if (this != null)
		{
			base.StartCoroutine(this.SlowPlayerWithElapsed(target, time));
		}
	}

	// Token: 0x060041A9 RID: 16809 RVA: 0x0011EB5C File Offset: 0x0011CD5C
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

	// Token: 0x060041AA RID: 16810 RVA: 0x0011EBB8 File Offset: 0x0011CDB8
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

	// Token: 0x060041AB RID: 16811 RVA: 0x0011EC20 File Offset: 0x0011CE20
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

	// Token: 0x060041AC RID: 16812 RVA: 0x0011EC90 File Offset: 0x0011CE90
	public bool HasPlayerFinished(ProxyPlayer player)
	{
		return this.FinalRanking.Contains(player.GetDragon().playerID);
	}

	// Token: 0x060041AD RID: 16813 RVA: 0x0011ECA8 File Offset: 0x0011CEA8
	public int GetFinalRanking(int playerId)
	{
		int num = this.FinalRanking.IndexOf(playerId);
		if (num != -1)
		{
			return this.FinalRanking.IndexOf(playerId) + 1;
		}
		return int.MaxValue;
	}

	// Token: 0x060041AE RID: 16814 RVA: 0x0011ECE0 File Offset: 0x0011CEE0
	private int GetCurrentPosition()
	{
		for (int i = 0; i < this.CurrentRanking.Count; i++)
		{
			if (this.CurrentRanking[i] == IGameController.IGCInstance.PlayerControllerProxyRef)
			{
				return i + 1;
			}
		}
		return 1;
	}

	// Token: 0x060041AF RID: 16815 RVA: 0x0011ED2C File Offset: 0x0011CF2C
	private void CheckTime()
	{
		this._timeLeft = Mathf.Max(0f, this._timeLeft - Time.deltaTime);
	}

	// Token: 0x060041B0 RID: 16816 RVA: 0x0011ED4C File Offset: 0x0011CF4C
	private void FinishGame()
	{
		GameController.instance.LevelEnded = true;
		GameController.instance.PlayerControllerProxyRef.GetDragon().DragonMovementController.DisablePad();
		GameObject gameObject = GameObject.Find("GoalZoneParticles");
		if (gameObject != null)
		{
			ParticleEmitter component = gameObject.GetComponent<ParticleEmitter>();
			if (component != null)
			{
				component.emit = false;
			}
		}
		if (3 >= this.GetFinalRanking(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().playerID))
		{
			EventController.instance.LevelComplete(IGameController.IGCInstance.PlayerControllerProxyRef);
			this.GameWins(1f);
		}
		else
		{
			this.GameLose(false);
		}
		MasterAudio.FadeAllPlaylistsToVolume(0.25f, 1f);
	}

	// Token: 0x060041B1 RID: 16817 RVA: 0x0011EE08 File Offset: 0x0011D008
	private void CheckCurrentPosition()
	{
		this.CurrentRanking.Clear();
		foreach (ProxyPlayer proxyPlayer in IGameController.IGCInstance.ProxyPlayers)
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
					if (this.CheckCheckpoints(proxyPlayer, this.CurrentRanking[i]))
					{
						this.CurrentRanking.Insert(i, proxyPlayer);
						break;
					}
				}
			}
		}
	}

	// Token: 0x060041B2 RID: 16818 RVA: 0x0011EEF8 File Offset: 0x0011D0F8
	private bool CheckCheckpoints(ProxyPlayer d1, ProxyPlayer d2)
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

	// Token: 0x060041B3 RID: 16819 RVA: 0x0011EFF8 File Offset: 0x0011D1F8
	private void SortSpawnPoints(SpawnNetworkPlayer[] spawnBotPoint)
	{
		bool flag = true;
		int num = 1;
		while (num <= spawnBotPoint.Length - 1 && flag)
		{
			flag = false;
			for (int i = 0; i < spawnBotPoint.Length - 1; i++)
			{
				if (spawnBotPoint[i + 1].PlayerIndex < spawnBotPoint[i].PlayerIndex)
				{
					SpawnNetworkPlayer spawnNetworkPlayer = spawnBotPoint[i];
					spawnBotPoint[i] = spawnBotPoint[i + 1];
					spawnBotPoint[i + 1] = spawnNetworkPlayer;
					flag = true;
				}
			}
			num++;
		}
	}

	// Token: 0x060041B4 RID: 16820 RVA: 0x0011F068 File Offset: 0x0011D268
	private void SpawnBot()
	{
		SpawnNetworkPlayer[] array = UnityEngine.Object.FindObjectsOfType<SpawnNetworkPlayer>();
		if (array.Length > 0)
		{
			this.SortSpawnPoints(array);
			for (int i = 1; i < array.Length; i++)
			{
				this.SetupDragon(array[i]);
				DragonData dragonById = GameData.Instance.GetDragonById(array[i].DragonPrefabId);
				GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load(dragonById.PrefabName)) as GameObject;
				DragonCharacterController component = gameObject.GetComponent<DragonCharacterController>();
				if (component != null)
				{
					gameObject.transform.position = array[i].transform.position;
					gameObject.transform.rotation = array[i].transform.rotation;
					component.IsBot = true;
					component.DragonInputsController.IgnoreInput = true;
					component.playerID = i;
					BotData randomBotSinglePlayerData = GameData.Instance.GetRandomBotSinglePlayerData();
					if (randomBotSinglePlayerData != null)
					{
						component.BotData = randomBotSinglePlayerData;
						component.SetMinBoosterTime((float)randomBotSinglePlayerData.MinBoosterTime);
						component.SetMaxBoosterTime((float)randomBotSinglePlayerData.MaxBoosterTime);
					}
					GameController.instance.ProxyPlayers.Add(new ProxyPlayer(component));
					SkinEffect component2 = gameObject.GetComponent<SkinEffect>();
					component2.ApplySkin(array[i].DragonPrefabId, array[i].SkinId, 1);
					gameObject.tag = "PlayerBot";
				}
			}
		}
	}

	// Token: 0x060041B5 RID: 16821 RVA: 0x0011F1B0 File Offset: 0x0011D3B0
	private void SetupDragon(SpawnBotInfo spawnBotInfo)
	{
		DragonPrefabReferenceHelper.SetupDragonAndSkin(ref spawnBotInfo.DragonPrefabId, ref spawnBotInfo.SkinId);
	}

	// Token: 0x060041B6 RID: 16822 RVA: 0x0011F1C4 File Offset: 0x0011D3C4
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

	// Token: 0x060041B7 RID: 16823 RVA: 0x0011F1FC File Offset: 0x0011D3FC
	private void SetPlayerSlow(ProxyPlayer target, bool value)
	{
		if (target == null || target.GetDragon() == null)
		{
			return;
		}
		target.GetDragon().DragonInputsController.SlowMovement(value);
		target.GetDragon().PowerUpDragonController.SlowMovementParticle(value);
	}

	// Token: 0x060041B8 RID: 16824 RVA: 0x0011F244 File Offset: 0x0011D444
	public override void UpdateGUI()
	{
		if (GameController.instance.LevelStarted)
		{
			if (!this._playerArrived)
			{
				this.CheckCurrentPosition();
			}
			if (!GameController.instance.LevelEnded)
			{
				if (!this._playerArrived)
				{
					this.GUI.SetMultiplayerCurrentPosition(this.GetCurrentPosition());
				}
				this.GUI.SetCoins(GameController.instance.GetCoins());
				this.CheckTime();
				this.GUI.SetTimeLeft(this._timeLeft);
				if (!this._finished && this._timeLeft <= 0f)
				{
					this._finished = true;
					this.FinishGame();
				}
			}
		}
	}

	// Token: 0x060041B9 RID: 16825 RVA: 0x0011F2F0 File Offset: 0x0011D4F0
	public override void GameLose(bool diePlayer)
	{
		if (diePlayer)
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetLifePlayer().Dead = true;
		}
		for (int i = 0; i < IGameController.IGCInstance.ProxyPlayers.Count; i++)
		{
			IGameController.IGCInstance.ProxyPlayers[i].GetDragon().DragonInputsController.IgnoreInput = true;
		}
		base.GameLose(diePlayer);
	}

	// Token: 0x060041BA RID: 16826 RVA: 0x0011F364 File Offset: 0x0011D564
	public override IGameMode.GameModeType GetGameMode()
	{
		return IGameMode.GameModeType.MULTIPLAYER_LIKE_RACE;
	}

	// Token: 0x060041BB RID: 16827 RVA: 0x0011F368 File Offset: 0x0011D568
	public void SetPlayerCheckpoint(int playerId, int checkpointId)
	{
		this._playerCheckpoints[playerId] = checkpointId;
	}

	// Token: 0x060041BC RID: 16828 RVA: 0x0011F374 File Offset: 0x0011D574
	public override void PlayLevelMusic()
	{
		MasterAudio.StopAllPlaylists();
		MasterAudio.FadeAllPlaylistsToVolume(1f, 0.25f);
		base.PlayLevelMusic();
	}

	// Token: 0x0400343C RID: 13372
	public List<ProxyPlayer> CurrentRanking;

	// Token: 0x0400343D RID: 13373
	private List<CheckPointId> _checkpoints;

	// Token: 0x0400343E RID: 13374
	private int[] _playerCheckpoints;

	// Token: 0x0400343F RID: 13375
	private int _hitCount;

	// Token: 0x04003440 RID: 13376
	private List<int> FinalRanking;

	// Token: 0x04003441 RID: 13377
	private float _timeLeft;

	// Token: 0x04003442 RID: 13378
	private bool _finished;

	// Token: 0x04003443 RID: 13379
	private bool _playerArrived;
}
