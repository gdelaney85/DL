using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000912 RID: 2322
public class GameModeNormal : IGameMode
{
	// Token: 0x060041BF RID: 16831 RVA: 0x0011F3AC File Offset: 0x0011D5AC
	public override void PrepareLevel()
	{
		base.PrepareLevel();
		if (this._lD != null && base.IsTimedGame())
		{
			GameController.instance.ApplyTimeCounter = false;
			this._state = GameModeNormal.State.None;
		}
		base.CanContinue = true;
		this.SpawnEndLevelItem();
	}

	// Token: 0x060041C0 RID: 16832 RVA: 0x0011F3EC File Offset: 0x0011D5EC
	public override void GameStarts()
	{
		base.GameStarts();
		if (this._lD != null && base.IsTimedGame())
		{
			this._time = 0f;
			this._state = GameModeNormal.State.WaitStart;
		}
	}

	// Token: 0x060041C1 RID: 16833 RVA: 0x0011F428 File Offset: 0x0011D628
	private void WaitStart()
	{
		this._time += Time.deltaTime;
		if (this._time > 0f)
		{
			this._time = 0f;
			this._state = GameModeNormal.State.MoveTimerFirstTime;
		}
	}

	// Token: 0x060041C2 RID: 16834 RVA: 0x0011F46C File Offset: 0x0011D66C
	private void MoveTimerFirstTime()
	{
		if (this._lD != null)
		{
			this.GUI.LevelTimer.SetKey("tid_time_format11", false, new string[]
			{
				this._lD.TimeLimit.ToString()
			});
		}
		this.GUI.LevelTimer.transform.position = this.GUI.ContainerTimerInitial.transform.position;
		this.GUI.LevelTimer.transform.localScale *= 3.5f;
		this._state = GameModeNormal.State.ShowTimer;
	}

	// Token: 0x060041C3 RID: 16835 RVA: 0x0011F50C File Offset: 0x0011D70C
	private void ShowTimer()
	{
		this.GUI.LevelTimer.gameObject.SetActive(true);
		base.StartCoroutine(DLTweenHelper.ChangeAlphaFromTo(this.GUI.LevelTimer, 0.3f, 0f, 1f, null));
		this._time = 0f;
		this._state = GameModeNormal.State.WaitTimer;
	}

	// Token: 0x060041C4 RID: 16836 RVA: 0x0011F568 File Offset: 0x0011D768
	private void WaitTimer()
	{
		this._time += Time.deltaTime;
		if (this._time > 0.5f)
		{
			iTween.MoveTo(this.GUI.LevelTimer.gameObject, iTween.Hash(new object[]
			{
				"position",
				this.GUI.ContainerTimerFinal.transform.position,
				"easetype",
				iTween.EaseType.easeInOutQuart,
				"time",
				0.3f
			}));
			base.StartCoroutine(DLTweenHelper.ChangeScaleTo(this.GUI.LevelTimer, 0.3f, Vector3.one, null));
			this._time = 0f;
			this._state = GameModeNormal.State.GoToFinalPosition;
		}
	}

	// Token: 0x060041C5 RID: 16837 RVA: 0x0011F638 File Offset: 0x0011D838
	private void GoToFinalPosition()
	{
		this._time += Time.deltaTime;
		if (this._time > 0.3f)
		{
			this._time = 0f;
			this._state = GameModeNormal.State.DoCountDown;
			GameController.instance.ApplyTimeCounter = true;
		}
	}

	// Token: 0x060041C6 RID: 16838 RVA: 0x0011F684 File Offset: 0x0011D884
	public override void UpdateGUI()
	{
		if (this._lD != null && base.IsTimedGame())
		{
			this.UpdateTimerAnimationState();
		}
		this.GUI.SetCoins(GameController.instance.GetCoins());
	}

	// Token: 0x060041C7 RID: 16839 RVA: 0x0011F6C4 File Offset: 0x0011D8C4
	private void UpdateTimerAnimationState()
	{
		switch (this._state)
		{
		case GameModeNormal.State.WaitStart:
			this.WaitStart();
			break;
		case GameModeNormal.State.MoveTimerFirstTime:
			this.MoveTimerFirstTime();
			break;
		case GameModeNormal.State.ShowTimer:
			this.ShowTimer();
			break;
		case GameModeNormal.State.WaitTimer:
			this.WaitTimer();
			break;
		case GameModeNormal.State.GoToFinalPosition:
			this.GoToFinalPosition();
			break;
		case GameModeNormal.State.DoCountDown:
			this.UpdateTimer();
			break;
		}
	}

	// Token: 0x060041C8 RID: 16840 RVA: 0x0011F748 File Offset: 0x0011D948
	private void UpdateTimer()
	{
		this.UpdateRemainingTime();
		if (this._remainingSeconds > 0)
		{
			if (this._previousTime != this._remainingSeconds)
			{
				this._previousTime = this._remainingSeconds;
				this.GUI.SetTime(this._remainingSeconds, "tid_time_format11", this._lD.TimeLimitAlert);
			}
		}
		else
		{
			this.GameLose(false);
		}
	}

	// Token: 0x060041C9 RID: 16841 RVA: 0x0011F7B4 File Offset: 0x0011D9B4
	private void UpdateRemainingTime()
	{
		if (this._lD != null && base.IsTimedGame())
		{
			this._remainingSeconds = this._lD.TimeLimit - (int)GameController.instance.GetLevelTimeCounter();
		}
	}

	// Token: 0x060041CA RID: 16842 RVA: 0x0011F7F4 File Offset: 0x0011D9F4
	public override IGameMode.GameModeType GetGameMode()
	{
		return IGameMode.GameModeType.NORMAL;
	}

	// Token: 0x060041CB RID: 16843 RVA: 0x0011F7F8 File Offset: 0x0011D9F8
	public override void GameLose(bool diePlayer)
	{
		if (base.IsTimedGame())
		{
			GUIMain.Instance.ShowLevelTimer(false);
			base.CanContinue = (base.CanContinue && diePlayer);
			this._state = GameModeNormal.State.None;
		}
		base.GameLose(diePlayer);
	}

	// Token: 0x060041CC RID: 16844 RVA: 0x0011F838 File Offset: 0x0011DA38
	public override void Continue()
	{
		if (this._lD != null && base.IsTimedGame())
		{
			this.GUI.ResetTimeCounter();
			GameController.instance.ResetTimeCounter();
			this.ContinueLevelMusic(this._remainingSeconds <= this._lD.TimeLimitAlert);
			this._state = GameModeNormal.State.DoCountDown;
		}
		base.Continue();
	}

	// Token: 0x060041CD RID: 16845 RVA: 0x0011F89C File Offset: 0x0011DA9C
	public override void ContinueLevelMusic(bool needToRestartMusic = false)
	{
		if (needToRestartMusic)
		{
			this.PlayLevelMusic();
		}
		else
		{
			MasterAudio.FadeAllPlaylistsToVolume(1f, 0.5f);
		}
	}

	// Token: 0x060041CE RID: 16846 RVA: 0x0011F8CC File Offset: 0x0011DACC
	public override string GetTextLoseGUI()
	{
		if (base.IsTimedGame() && !base.DeadByLife)
		{
			return "tid_lose_level_by_time_message";
		}
		return "tid_grinding_fail_node_message";
	}

	// Token: 0x060041CF RID: 16847 RVA: 0x0011F8F0 File Offset: 0x0011DAF0
	public override void PlayLoseMusic()
	{
		if (base.IsTimedGame() && !base.DeadByLife)
		{
			MasterAudio.PlaySoundAndForget("LVLCountDownLoose", 1f, null, 0f, null);
		}
		else
		{
			MasterAudio.PlaySoundAndForget("LVLFailure", 1f, null, 0f, null);
		}
	}

	// Token: 0x060041D0 RID: 16848 RVA: 0x0011F954 File Offset: 0x0011DB54
	public override void PlayLevelMusic()
	{
		if (this._lD != null)
		{
			this.UpdateRemainingTime();
			if (base.IsTimedGame() && this._remainingSeconds <= this._lD.TimeLimitAlert)
			{
				if (!GameController.instance.PlayerControllerProxyRef.GetDragon().PowerUpDragonController.IsInvincible)
				{
					base.StartCoroutine(DLMasterAudioHelper.ChangePlaylistTo("SinglePlayerHurryUp", 0.5f, 0.5f, 1f));
				}
			}
			else if (!string.IsNullOrEmpty(this._lD.MusicTrack))
			{
				base.StartCoroutine(DLMasterAudioHelper.ChangePlaylistTo(this._lD.MusicTrack, 0.5f, 0.5f, 1f));
			}
		}
	}

	// Token: 0x060041D1 RID: 16849 RVA: 0x0011FA14 File Offset: 0x0011DC14
	private void SpawnEndLevelItem()
	{
		GameObject gameObject = GameObject.Find("SpawnEndLevel");
		if (gameObject)
		{
			Vector3 vector = gameObject.transform.position;
			Quaternion rotation = gameObject.transform.rotation;
			bool flag = this._lD != null && this._lD.LevelGameType == LevelData.GameType.BOSS;
			int num = -1;
			if (GameData.Instance.GetCurrentCampaign() != null)
			{
				num = GameData.Instance.GetCurrentCampaign().DragonUnlocked;
			}
			if (flag && num != -1 && !UserState.Instance.IsDragonOwned(num))
			{
				vector = PhysicsHelper.GetGroundCollision(vector);
				GameObject gameObject2 = UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("CageDragon", ResourcesFolderPathHelper.GAME_MODES)), vector, rotation) as GameObject;
				gameObject2.GetComponent<BlockedDragon>().setIdDragonUnlocked(num);
			}
			else
			{
				UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("FinalCoin", ResourcesFolderPathHelper.COINS)), vector + Vector3.up * 1.75f, rotation);
			}
		}
	}

	// Token: 0x04003445 RID: 13381
	private const float kTimeWaitAtStart = 0f;

	// Token: 0x04003446 RID: 13382
	private const float kTimeToFadeLevelTimer = 0.3f;

	// Token: 0x04003447 RID: 13383
	private const float kTimeToWaitLevelTimer = 0.5f;

	// Token: 0x04003448 RID: 13384
	private const float kTimeToMoveLevelTimer = 0.3f;

	// Token: 0x04003449 RID: 13385
	private GameModeNormal.State _state;

	// Token: 0x0400344A RID: 13386
	private float _time;

	// Token: 0x0400344B RID: 13387
	private int _previousTime;

	// Token: 0x02000913 RID: 2323
	private enum State
	{
		// Token: 0x0400344D RID: 13389
		None,
		// Token: 0x0400344E RID: 13390
		WaitStart,
		// Token: 0x0400344F RID: 13391
		MoveTimerFirstTime,
		// Token: 0x04003450 RID: 13392
		ShowTimer,
		// Token: 0x04003451 RID: 13393
		WaitTimer,
		// Token: 0x04003452 RID: 13394
		GoToFinalPosition,
		// Token: 0x04003453 RID: 13395
		DoCountDown
	}
}
