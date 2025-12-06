using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

// Token: 0x02000915 RID: 2325
public class IGameMode : MonoBehaviour
{
	// Token: 0x17000869 RID: 2153
	// (get) Token: 0x060041E0 RID: 16864 RVA: 0x0011FF5C File Offset: 0x0011E15C
	// (set) Token: 0x060041E1 RID: 16865 RVA: 0x0011FF64 File Offset: 0x0011E164
	public bool CanContinue
	{
		get
		{
			return this._canContinue;
		}
		set
		{
			this._canContinue = value;
		}
	}

	// Token: 0x1700086A RID: 2154
	// (get) Token: 0x060041E2 RID: 16866 RVA: 0x0011FF70 File Offset: 0x0011E170
	// (set) Token: 0x060041E3 RID: 16867 RVA: 0x0011FF78 File Offset: 0x0011E178
	public bool Youlose
	{
		get
		{
			return this._youLose;
		}
		set
		{
			this._youLose = value;
		}
	}

	// Token: 0x1700086B RID: 2155
	// (get) Token: 0x060041E4 RID: 16868 RVA: 0x0011FF84 File Offset: 0x0011E184
	[HideInInspector]
	public bool DeadByLife
	{
		get
		{
			return IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetLifePlayer().Dead;
		}
	}

	// Token: 0x060041E5 RID: 16869 RVA: 0x0011FFAC File Offset: 0x0011E1AC
	public LevelData GetLevelData()
	{
		return this._lD;
	}

	// Token: 0x060041E6 RID: 16870 RVA: 0x0011FFB4 File Offset: 0x0011E1B4
	public bool DeadByTime()
	{
		return this._isTimedGame && this._remainingSeconds <= 0;
	}

	// Token: 0x060041E7 RID: 16871 RVA: 0x0011FFD0 File Offset: 0x0011E1D0
	public bool IsTimedGame()
	{
		bool flag = false;
		if (this.GUI != null)
		{
			flag = this.GUI.BossActivated;
		}
		return this._isTimedGame && !UserState.Instance.FirstSession && !flag;
	}

	// Token: 0x060041E8 RID: 16872 RVA: 0x00120020 File Offset: 0x0011E220
	public virtual void PrepareLevel()
	{
		this._lD = GameData.Instance.GetAnyLevelById(UserState.Instance.CurrentLevel);
		this._isTimedGame = GameData.Instance.GetGlobalSettingsByKeyBool("campaign_timed_nodes_enable", false);
		this.CreateObjectPool();
	}

	// Token: 0x060041E9 RID: 16873 RVA: 0x00120064 File Offset: 0x0011E264
	public virtual void CreateObjectPool()
	{
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.FIREBALL_SHOT).CreatePool(ParticleManager.LowPoolSize);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.FIREBALL).CreatePool(ParticleManager.LowPoolSize);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.FIREBALL_EXPLOSION).CreatePool(ParticleManager.LowPoolSize);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.BURNING_ENEMIES).CreatePool(ParticleManager.LowPoolSize);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.BOOSTERTAKEN).CreatePool(ParticleManager.LowPoolSize);
	}

	// Token: 0x060041EA RID: 16874 RVA: 0x001200E0 File Offset: 0x0011E2E0
	public virtual void UpdateGUI()
	{
	}

	// Token: 0x060041EB RID: 16875 RVA: 0x001200E4 File Offset: 0x0011E2E4
	public virtual void GameStarts()
	{
		this._youLose = false;
	}

	// Token: 0x060041EC RID: 16876 RVA: 0x001200F0 File Offset: 0x0011E2F0
	public virtual void GameWins(float time)
	{
		GameController.instance.LevelComplete(time);
	}

	// Token: 0x060041ED RID: 16877 RVA: 0x00120100 File Offset: 0x0011E300
	public virtual string GetTextEndGUI()
	{
		return "WellDone";
	}

	// Token: 0x060041EE RID: 16878 RVA: 0x00120108 File Offset: 0x0011E308
	public virtual string GetTextLoseGUI()
	{
		return "tid_grinding_fail_node_message";
	}

	// Token: 0x060041EF RID: 16879 RVA: 0x00120110 File Offset: 0x0011E310
	public virtual string GetSpriteLoose()
	{
		return "dl_oops_dragon";
	}

	// Token: 0x060041F0 RID: 16880 RVA: 0x00120118 File Offset: 0x0011E318
	public virtual int GetItemsCollected()
	{
		return 0;
	}

	// Token: 0x060041F1 RID: 16881 RVA: 0x0012011C File Offset: 0x0011E31C
	public virtual void GameLose()
	{
		this.GameLose(true);
	}

	// Token: 0x060041F2 RID: 16882 RVA: 0x00120128 File Offset: 0x0011E328
	public virtual void CoinPicked()
	{
	}

	// Token: 0x060041F3 RID: 16883 RVA: 0x0012012C File Offset: 0x0011E32C
	public virtual int GetTotalCoins()
	{
		return 0;
	}

	// Token: 0x060041F4 RID: 16884 RVA: 0x00120130 File Offset: 0x0011E330
	public virtual void GameLose(bool diePlayer)
	{
		if (!this._youLose)
		{
			this._youLose = true;
			if (diePlayer)
			{
				GameController.instance.LevelFailedWithDead();
			}
			else
			{
				GameController.instance.PlayerControllerProxyRef.GetDragon().PowerUpDragonController.DisableActivePowerUp();
				GameController.instance.PlayerControllerProxyRef.GetDragon().PowerUpDragonController.DisablePassivePowerUp(false);
				GameController.instance.LevelFailedWithoutDead();
			}
		}
	}

	// Token: 0x060041F5 RID: 16885 RVA: 0x001201A4 File Offset: 0x0011E3A4
	public virtual IGameMode.GameModeType GetGameMode()
	{
		return IGameMode.GameModeType.NORMAL;
	}

	// Token: 0x060041F6 RID: 16886 RVA: 0x001201A8 File Offset: 0x0011E3A8
	public virtual void Continue()
	{
		this._youLose = false;
	}

	// Token: 0x060041F7 RID: 16887 RVA: 0x001201B4 File Offset: 0x0011E3B4
	public virtual void LevelItemCollected(GameObject GO)
	{
	}

	// Token: 0x060041F8 RID: 16888 RVA: 0x001201B8 File Offset: 0x0011E3B8
	public virtual void HideElementsToGUI(bool hideFlags)
	{
		for (int i = 0; i < this._objectsCollectedMovingToGUI.Count; i++)
		{
			if (this._objectsCollectedMovingToGUI[i] != null)
			{
				this._objectsCollectedMovingToGUI[i].SetActive(!hideFlags);
			}
		}
	}

	// Token: 0x060041F9 RID: 16889 RVA: 0x00120210 File Offset: 0x0011E410
	public virtual void SetElementToGUI(GameObject GO)
	{
		this._objectsCollectedMovingToGUI.Add(GO);
	}

	// Token: 0x060041FA RID: 16890 RVA: 0x00120220 File Offset: 0x0011E420
	public virtual void RemoveElementToGUI(GameObject GO)
	{
		this._objectsCollectedMovingToGUI.Remove(GO);
	}

	// Token: 0x060041FB RID: 16891 RVA: 0x00120230 File Offset: 0x0011E430
	public virtual DragonData GetLevelDragonData()
	{
		int num = 0;
		int id = (!OverrideDragonHelper.NeedOverrideDragon(UserState.Instance.CurrentLevel, ref num)) ? UserState.Instance.CurrentDragonID : num;
		return GameData.Instance.GetDragonById(id);
	}

	// Token: 0x060041FC RID: 16892 RVA: 0x00120274 File Offset: 0x0011E474
	public virtual int GetForcedSkin()
	{
		return -1;
	}

	// Token: 0x060041FD RID: 16893 RVA: 0x00120278 File Offset: 0x0011E478
	public virtual void PlayLoseMusic()
	{
		MasterAudio.PlaySoundAndForget("LVLFailure", 1f, null, 0f, null);
	}

	// Token: 0x060041FE RID: 16894 RVA: 0x001202A4 File Offset: 0x0011E4A4
	public virtual void PlayLevelMusic()
	{
		if (this._lD != null && !string.IsNullOrEmpty(this._lD.MusicTrack))
		{
			MasterAudio.StartPlaylist(this._lD.MusicTrack);
		}
	}

	// Token: 0x060041FF RID: 16895 RVA: 0x001202E4 File Offset: 0x0011E4E4
	public virtual void ContinueLevelMusic(bool needToRestartMusic = false)
	{
	}

	// Token: 0x06004200 RID: 16896 RVA: 0x001202E8 File Offset: 0x0011E4E8
	public virtual bool GotAllItems()
	{
		return false;
	}

	// Token: 0x06004201 RID: 16897 RVA: 0x001202EC File Offset: 0x0011E4EC
	public virtual void LevelItemCollected(GameObject GO, float time)
	{
	}

	// Token: 0x0400345B RID: 13403
	[HideInInspector]
	public GUIMain GUI;

	// Token: 0x0400345C RID: 13404
	[HideInInspector]
	private bool _canContinue = true;

	// Token: 0x0400345D RID: 13405
	[HideInInspector]
	private bool _youLose;

	// Token: 0x0400345E RID: 13406
	protected bool _isTimedGame;

	// Token: 0x0400345F RID: 13407
	protected int _remainingSeconds;

	// Token: 0x04003460 RID: 13408
	protected LevelData _lD;

	// Token: 0x04003461 RID: 13409
	protected List<GameObject> _objectsCollectedMovingToGUI = new List<GameObject>();

	// Token: 0x04003462 RID: 13410
	protected ParticleManager _particleManager;

	// Token: 0x02000916 RID: 2326
	public enum GameModeType
	{
		// Token: 0x04003464 RID: 13412
		NONE = -1,
		// Token: 0x04003465 RID: 13413
		NORMAL,
		// Token: 0x04003466 RID: 13414
		BONUS,
		// Token: 0x04003467 RID: 13415
		TIME_ATTACK,
		// Token: 0x04003468 RID: 13416
		RACE,
		// Token: 0x04003469 RID: 13417
		COLLECT,
		// Token: 0x0400346A RID: 13418
		MULTIPLAYER_LIKE_RACE,
		// Token: 0x0400346B RID: 13419
		MICROLEVEL
	}
}
