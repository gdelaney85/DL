using System;
using UnityEngine;

// Token: 0x02000A04 RID: 2564
public class LifePlayer : MonoBehaviour
{
	// Token: 0x06004BF5 RID: 19445 RVA: 0x00154C68 File Offset: 0x00152E68
	private void Awake()
	{
		PrefabReferenceComponent componentInChildren = base.GetComponentInChildren<PrefabReferenceComponent>();
		if (componentInChildren != null)
		{
			componentInChildren.PrefabInstantiateEvent += this.OnPrefabLoaded;
		}
		this._dCC = base.GetComponent<DragonCharacterController>();
	}

	// Token: 0x06004BF6 RID: 19446 RVA: 0x00154CA8 File Offset: 0x00152EA8
	private void Start()
	{
		if (this._dCC.IsLocalPlayer)
		{
			if (IGameController.IGCInstance.IsMicroLevel())
			{
				this.Life = ((GameModeMicro)GameController.instance.GameMode).HitsToRespawn;
			}
			else
			{
				DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(this._dCC.DragonID);
				if (dragonOwnedById == null)
				{
					dragonOwnedById = UserState.Instance.GetDragonOwnedById(0);
				}
				this.Life = (int)dragonOwnedById.MaxHealth();
			}
			int hp = (int)Mathf.Max(1f, Mathf.Round((float)this.Life * IGameController.IGCInstance.CurrentLifePercent));
			this.SetHP(hp);
			if (Application.targetFrameRate > 0)
			{
				this._framesInAlpha = (int)((float)this._framesInAlpha * 30f / (float)Application.targetFrameRate);
			}
		}
		else
		{
			this.SetBotHP(this.Life);
		}
		this._previousY = base.transform.position.y;
		this._normalHeartLifeGame = (this.GetHP() != 1);
		this._creatureBlink = base.GetComponent<CreatureBlink>();
		this.LoadRenderers();
	}

	// Token: 0x06004BF7 RID: 19447 RVA: 0x00154DC8 File Offset: 0x00152FC8
	private void OnPrefabLoaded()
	{
		this.LoadRenderers();
	}

	// Token: 0x06004BF8 RID: 19448 RVA: 0x00154DD0 File Offset: 0x00152FD0
	private void LoadRenderers()
	{
		this._renderers = base.GetComponentsInChildren<SkinnedMeshRenderer>();
	}

	// Token: 0x170008CF RID: 2255
	// (get) Token: 0x06004BF9 RID: 19449 RVA: 0x00154DE0 File Offset: 0x00152FE0
	// (set) Token: 0x06004BFA RID: 19450 RVA: 0x00154DE8 File Offset: 0x00152FE8
	public bool Dead
	{
		get
		{
			return this._death;
		}
		set
		{
			this._death = value;
		}
	}

	// Token: 0x06004BFB RID: 19451 RVA: 0x00154DF4 File Offset: 0x00152FF4
	public void ActiveAlphaDamage(float time = 1.5f)
	{
		this._applyAlphaDamage = true;
		this._deltaTimeMaxTimeAlpha = 0f;
		this._frameAlphaCounter = 0;
		this._maxTimeAlpha = time;
	}

	// Token: 0x06004BFC RID: 19452 RVA: 0x00154E24 File Offset: 0x00153024
	private void checkDistance()
	{
		if (this._dCC.IsGrounded)
		{
			if (this._distanceToFloor < this._maxDistanceToFloor)
			{
				this.TakesDamage(1, "ApplyDistanceToFloor");
			}
			this._distanceToFloor = 0f;
		}
		else
		{
			float num = base.transform.position.y - this._previousY;
			if (num < 0f)
			{
				this._distanceToFloor += num;
			}
		}
		this._previousY = base.transform.position.y;
		IGameController.IGCInstance.CurrentLife = this.GetHP();
		IGameController.IGCInstance.CurrentLifePercent = this.GetLifePercent();
	}

	// Token: 0x06004BFD RID: 19453 RVA: 0x00154EDC File Offset: 0x001530DC
	public void setAlphaDamageApply(bool apply)
	{
		this._applyAlphaDamage = apply;
	}

	// Token: 0x06004BFE RID: 19454 RVA: 0x00154EE8 File Offset: 0x001530E8
	private void Update()
	{
		if (this._applyDistanceToFloor && !this._death)
		{
			this.checkDistance();
		}
		if (!this._death)
		{
			if (this._applyAlphaDamage)
			{
				this._deltaTimeMaxTimeAlpha += Time.deltaTime;
				if (this._deltaTimeMaxTimeAlpha >= this._maxTimeAlpha)
				{
					this._applyAlphaDamage = false;
					this._deltaTimeMaxTimeAlpha = 0f;
					this.EnableRenderers(true);
				}
				else
				{
					this._frameAlphaCounter++;
					if (this._frameAlphaCounter > this._framesInAlpha)
					{
						this._frameAlphaCounter -= this._framesInAlpha;
						this.SwitchRenderers();
					}
				}
			}
			if (this.GetHP() == 0 && !this._dCC.IsBot)
			{
				this._death = true;
				this._dCC.GetInputController().GetJoystickController().FireButton.Disable();
				if (!IGameController.IGCInstance.IsMicroLevel())
				{
					GameController.instance.ThrowEventPMaker("Dead");
					GameController.instance.GameMode.GameLose(true);
				}
			}
		}
		else if (this._applyAlphaDamage)
		{
			this.EnableRenderers(true);
			this._applyAlphaDamage = false;
		}
	}

	// Token: 0x06004BFF RID: 19455 RVA: 0x00155028 File Offset: 0x00153228
	private void EnableRenderers(bool enable)
	{
		if (this._renderers == null)
		{
			return;
		}
		for (int i = 0; i < this._renderers.Length; i++)
		{
			if (this._renderers[i] != null)
			{
				this._renderers[i].enabled = enable;
			}
		}
		if (this._creatureBlink)
		{
			this._creatureBlink.SetPaused(!base.enabled);
		}
	}

	// Token: 0x06004C00 RID: 19456 RVA: 0x001550A0 File Offset: 0x001532A0
	private void SwitchRenderers()
	{
		if (this._renderers == null || this._renderers.Length <= 0)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < this._renderers.Length; i++)
		{
			if (this._renderers[i] != null)
			{
				flag = this._renderers[i].enabled;
				break;
			}
		}
		for (int j = 0; j < this._renderers.Length; j++)
		{
			if (this._renderers[j] != null)
			{
				this._renderers[j].enabled = !flag;
			}
		}
		if (this._creatureBlink)
		{
			this._creatureBlink.SetPaused(flag);
		}
	}

	// Token: 0x06004C01 RID: 19457 RVA: 0x00155164 File Offset: 0x00153364
	public bool HeartGained(int lives)
	{
		if (this.GetHP() >= this.Life)
		{
			return false;
		}
		this.SetHP(Mathf.Min(this.Life, this.GetHP() + lives));
		return true;
	}

	// Token: 0x06004C02 RID: 19458 RVA: 0x001551A0 File Offset: 0x001533A0
	public int GetHP()
	{
		return this._hp;
	}

	// Token: 0x170008D0 RID: 2256
	// (get) Token: 0x06004C03 RID: 19459 RVA: 0x001551A8 File Offset: 0x001533A8
	public bool IsDamaged
	{
		get
		{
			return this.GetHP() < this.Life;
		}
	}

	// Token: 0x06004C04 RID: 19460 RVA: 0x001551B8 File Offset: 0x001533B8
	public bool AddHeart(int lives)
	{
		return this.HeartGained(lives);
	}

	// Token: 0x06004C05 RID: 19461 RVA: 0x001551C4 File Offset: 0x001533C4
	public void TakesDamage(int damage, string source)
	{
		if (GameController.instance && !TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.RECOMMENDED_LIFE))
		{
			bool flag = GameController.instance.GameMode.GetGameMode() == IGameMode.GameModeType.RACE;
			bool flag2 = GameController.instance.GameMode.GetGameMode() == IGameMode.GameModeType.MULTIPLAYER_LIKE_RACE;
			bool flag3 = IGameController.IGCInstance.IsMicroLevel();
			if (this.GetHP() > 0 && !flag && !flag2)
			{
				if (this._normalHeartLifeGame && !flag3)
				{
					LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
					int a = 0;
					if (levelById != null && levelById.Inmortal)
					{
						a = 1;
					}
					this.SetHP(Mathf.Max(a, this.GetHP() - damage));
				}
				else if (flag3)
				{
					this.SetHP(this.GetHP() - 1);
				}
				this.ActiveAlphaDamage(1.5f);
			}
			this.ProcessDamage(damage, source);
		}
	}

	// Token: 0x06004C06 RID: 19462 RVA: 0x001552B8 File Offset: 0x001534B8
	private void ProcessDamage(int damage, string source)
	{
		if (GameController.instance == null)
		{
			return;
		}
		GameController.instance._piecesLostCounter += damage;
		GameController.instance.AddDamageTaken(this._dCC.DragonID, this.GetHP(), damage);
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		if (levelById == null)
		{
			return;
		}
		int checkpoint = 0;
		FunnelController funnelController = UnityEngine.Object.FindObjectOfType<FunnelController>();
		if (funnelController)
		{
			checkpoint = funnelController.FunnelsCompleted;
		}
		LevelUserState levelUserState = null;
		if (!IGameController.IGCInstance.IsMicroLevel())
		{
			levelUserState = UserState.Instance.GetLevelUserStateById(levelById.Id);
		}
		bool isReward = GameData.Instance.IsRewardRoom(levelById.Id);
		bool isKeysRequired = levelById.IsKeysRequired;
		bool isFirstUnlocked = levelUserState == null || !levelUserState.IsComplete;
		bool isExtra = !levelById.IsNormalNode;
		int usedDragonsCount = GameController.instance.GetUsedDragonsCount();
		int skinsUsed = GameController.instance._skinsUsed;
		int num = (int)GameData.Instance.GetGlobalSettingsByKey("scale_cube", 5f);
		Vector3 position = this._dCC.transform.position;
		Vector3 position2 = new Vector3((float)((int)position.x), (float)((int)position.y), (float)((int)position.z));
		int num2 = (int)position2.x / num;
		int num3 = (int)position2.y / num;
		int num4 = (int)position2.z / num;
		if (position.x < 0f)
		{
			num2--;
		}
		if (position.y < 0f)
		{
			num3--;
		}
		if (position.z < 0f)
		{
			num4--;
		}
		string coordCompacts = string.Concat(new string[]
		{
			"S",
			num.ToString(),
			"X",
			num2.ToString(),
			"Y",
			num3.ToString(),
			"Z",
			num4.ToString(),
			"F"
		});
		EventTrackerHelper.LostHeartPiece(levelById.Name, (long)levelById.Id, levelById.NodeId, levelById.lvlworld, GameData.Instance.GameModeString, levelById.CampaignId, isReward, isKeysRequired, isFirstUnlocked, isExtra, usedDragonsCount, skinsUsed, checkpoint, source, damage, this._dCC.DragonID, this.GetHP(), coordCompacts, position2, this.GetHP() <= 0);
	}

	// Token: 0x06004C07 RID: 19463 RVA: 0x00155524 File Offset: 0x00153724
	public void SetHP(int hp)
	{
		this._hp = hp;
		IGameController.IGCInstance.CurrentLife = hp;
		IGameController.IGCInstance.CurrentLifePercent = this.GetLifePercent();
	}

	// Token: 0x06004C08 RID: 19464 RVA: 0x00155554 File Offset: 0x00153754
	public void SetBotHP(int hp)
	{
		this._hp = hp;
	}

	// Token: 0x06004C09 RID: 19465 RVA: 0x00155560 File Offset: 0x00153760
	public void Restart()
	{
		this.SetHP(this.Life);
		this.Dead = false;
	}

	// Token: 0x06004C0A RID: 19466 RVA: 0x00155578 File Offset: 0x00153778
	public float GetLifePercent()
	{
		return (float)this.GetHP() / (float)this.Life;
	}

	// Token: 0x04003B9B RID: 15259
	public int Life = 50;

	// Token: 0x04003B9C RID: 15260
	private int _hp;

	// Token: 0x04003B9D RID: 15261
	private float _maxTimeAlpha;

	// Token: 0x04003B9E RID: 15262
	private float _maxDistanceToFloor = 100f;

	// Token: 0x04003B9F RID: 15263
	private float _distanceToFloor;

	// Token: 0x04003BA0 RID: 15264
	private float _previousY;

	// Token: 0x04003BA1 RID: 15265
	private float _deltaTimeMaxTimeAlpha;

	// Token: 0x04003BA2 RID: 15266
	private bool _death;

	// Token: 0x04003BA3 RID: 15267
	private bool _applyDistanceToFloor;

	// Token: 0x04003BA4 RID: 15268
	private bool _applyAlphaDamage;

	// Token: 0x04003BA5 RID: 15269
	private int _frameAlphaCounter;

	// Token: 0x04003BA6 RID: 15270
	private DragonCharacterController _dCC;

	// Token: 0x04003BA7 RID: 15271
	private CreatureBlink _creatureBlink;

	// Token: 0x04003BA8 RID: 15272
	private bool _normalHeartLifeGame = true;

	// Token: 0x04003BA9 RID: 15273
	private SkinnedMeshRenderer[] _renderers;

	// Token: 0x04003BAA RID: 15274
	private int _framesInAlpha = 6;
}
