using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000A07 RID: 2567
[RequireComponent(typeof(ISpecialProperties))]
public class PowerUpsDragonController : MonoBehaviour
{
	// Token: 0x170008D1 RID: 2257
	// (get) Token: 0x06004C15 RID: 19477 RVA: 0x00155794 File Offset: 0x00153994
	public bool IsInvincible
	{
		get
		{
			return this._powerUpController.IsInvulnerable;
		}
	}

	// Token: 0x170008D2 RID: 2258
	// (get) Token: 0x06004C16 RID: 19478 RVA: 0x001557A4 File Offset: 0x001539A4
	public ISpecialProperties SpecialProperties
	{
		get
		{
			return this._specialProperties;
		}
	}

	// Token: 0x170008D3 RID: 2259
	// (get) Token: 0x06004C17 RID: 19479 RVA: 0x001557AC File Offset: 0x001539AC
	// (set) Token: 0x06004C18 RID: 19480 RVA: 0x001557B4 File Offset: 0x001539B4
	public bool IsShielded { get; set; }

	// Token: 0x170008D4 RID: 2260
	// (get) Token: 0x06004C19 RID: 19481 RVA: 0x001557C0 File Offset: 0x001539C0
	public PowerUpController PowerUpControllerRef
	{
		get
		{
			return this._powerUpController;
		}
	}

	// Token: 0x06004C1A RID: 19482 RVA: 0x001557C8 File Offset: 0x001539C8
	private void Awake()
	{
		this._dragonCharacterController = base.GetComponent<DragonCharacterController>();
	}

	// Token: 0x06004C1B RID: 19483 RVA: 0x001557D8 File Offset: 0x001539D8
	public void LoadMaterial()
	{
		bool flag = this._materialPlayer != null && this._invulnerabilitymat != null && this._invulnerabilitymat.mainTexture != null;
		if (this._textureFailed || flag)
		{
			return;
		}
		this._materialPlayer = null;
		this._materialPlayer = base.transform.GetMaterial();
		this._invulnerabilitymat = (UnityEngine.Object.Instantiate(Resources.Load("invulnerability_mat")) as Material);
		string propertyName = "_DF";
		if (this._materialPlayer != null && this._invulnerabilitymat != null)
		{
			if (base.GetComponent<SkinEffect>().LoadDefaultShader && this._materialPlayer.mainTexture != null)
			{
				this._invulnerabilitymat.mainTexture = this._materialPlayer.mainTexture;
			}
			else if (this._materialPlayer.HasProperty(propertyName))
			{
				try
				{
					this._invulnerabilitymat.mainTexture = this._materialPlayer.GetTexture(propertyName);
				}
				catch
				{
					this._textureFailed = true;
				}
			}
			else
			{
				this._textureFailed = true;
			}
		}
		if (this._reloadDragon && !this._textureFailed)
		{
			this.CheckPowerUpEnabled();
		}
	}

	// Token: 0x06004C1C RID: 19484 RVA: 0x00155948 File Offset: 0x00153B48
	private void Start()
	{
		if (!this._dragonCharacterController.IsBot)
		{
			this._joystickController = UnityEngine.Object.FindObjectOfType<JoystickController>();
			this.EnableParticleSpeed();
			this._specialProperties = base.GetComponent<ISpecialProperties>();
		}
		this._reloadDragon = (this._powerUpController != null);
		if (!this._reloadDragon)
		{
			this._powerUpController = new PowerUpController();
		}
		ProxyPadController.Instance.PadControlManager.RegisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.GYRO, new Action(this.Attack));
		ProxyPadController.Instance.PadControlManager.RegisterEventJustPressed(IPadControlInputManager.kGameAttackname, new Action(this.Attack));
	}

	// Token: 0x06004C1D RID: 19485 RVA: 0x001559E8 File Offset: 0x00153BE8
	public bool ChangeDragon(PowerUpsDragonController powerUpsDragonController)
	{
		this._powerUpController = powerUpsDragonController.PowerUpControllerRef;
		this._powerUpController.UpdateDragonOwned(this._dragonCharacterController);
		this.IsShielded = powerUpsDragonController.IsShielded;
		this._shieldPowerUp = powerUpsDragonController.GetShield();
		return powerUpsDragonController.PowerUpControllerRef.CurrentActivePowerup != null && powerUpsDragonController.PowerUpControllerRef.CurrentActivePowerup.RemainingUses > 0f;
	}

	// Token: 0x06004C1E RID: 19486 RVA: 0x00155A54 File Offset: 0x00153C54
	public PowerUpItem GetShield()
	{
		return this._shieldPowerUp;
	}

	// Token: 0x06004C1F RID: 19487 RVA: 0x00155A5C File Offset: 0x00153C5C
	private void CheckPowerUpEnabled()
	{
		if (this._powerUpController.HasActivePowerupEnabled || this._powerUpController.HasPassivePowerupEnabled)
		{
			if (this._powerUpController.IsInvulnerable)
			{
				this.EnableParticlePowerUp(this._powerUpController.CurrentPassivePowerup);
			}
			else if (this._powerUpController.HasTurbo)
			{
				this.ApplyParticleTurbo();
			}
			if (GameController.instance && this._powerUpController.HasActivePowerupEnabled)
			{
				int numUses = this._powerUpController.CurrentActivePowerup.GetNumUses();
				this._powerUpController.CurrentActivePowerup.Init();
				this._powerUpController.CurrentActivePowerup.ForceNumUses(numUses);
			}
		}
		if (this.IsShielded)
		{
			this.EnableShieldPowerUp(this._shieldPowerUp, true);
		}
	}

	// Token: 0x06004C20 RID: 19488 RVA: 0x00155B30 File Offset: 0x00153D30
	private void Update()
	{
		if (this._dragonCharacterController && !this._dragonCharacterController.GetLifePlayer().Dead && (!this._dragonCharacterController.DragonPhotonView || this._dragonCharacterController.DragonPhotonView.isMine) && (this._powerUpController.HasActivePowerupEnabled || this._powerUpController.HasPassivePowerupEnabled))
		{
			this._powerUpController.Update(Time.deltaTime);
			if (!this._powerUpController.IsInvulnerable && this._powerUpExist == PowerUpType.INVULNERABLE)
			{
				base.transform.changeMaterial(this._materialPlayer);
				this.DisableParticlePowerUp(false);
				this._powerUpExist = PowerUpType.NONE;
				GameController.instance.GameMode.PlayLevelMusic();
			}
			else if (!this._powerUpController.HasTurbo && this._powerUpExist == PowerUpType.TURBO)
			{
				this._powerUpExist = PowerUpType.NONE;
				this.ApplyParticleNormalSpeed();
			}
			else if (!this._powerUpController.HasInfiniteStamina && this._powerUpExist == PowerUpType.STAMINA)
			{
				this._powerUpExist = PowerUpType.NONE;
				this._staminaParticle.GetComponent<ParticleSystem>().enableEmission = false;
			}
			else if (!this._powerUpController.HasExtraJump && this._powerUpExist == PowerUpType.EXTRA_JUMP)
			{
				this._powerUpExist = PowerUpType.NONE;
				this._dragonCharacterController.DragonGamePlayController.EnableThirdJump(false);
			}
			if (GameController.instance && GameController.instance.CurrentTutorial == TutorialType.ATTACK && this._powerUpController.HasActivePowerupEnabled)
			{
				this._powerUpController.CurrentActivePowerup.ReloadBaseTime();
			}
			if (MultiplayerGameController.instance == null && GameController.instance != null && this._joystickController != null && !this._powerUpController.HasActivePowerupEnabled)
			{
				this._joystickController.DisableAttackButton();
			}
		}
	}

	// Token: 0x06004C21 RID: 19489 RVA: 0x00155D34 File Offset: 0x00153F34
	public void SetJoystick(JoystickController js)
	{
		this._joystickController = js;
	}

	// Token: 0x06004C22 RID: 19490 RVA: 0x00155D40 File Offset: 0x00153F40
	public void PickedUpPowerUpWithId(PowerUpItem powerup, bool level)
	{
		this._powerUpController.PickedUpPowerUp(this._dragonCharacterController, powerup, level);
		this.ProcessPickedUpPowerUp(powerup, level);
		GameObject gameObject = ResourcesEx.Load<GameObject>("ItemPickedParticle").Instantiate<GameObject>();
		gameObject.transform.parent = base.transform;
		gameObject.transform.localPosition = base.transform.up;
		int num = 0;
		PowerUpType itemType = powerup.ItemType;
		switch (itemType)
		{
		case PowerUpType.SHIELD:
			this.EnableShieldPowerUp(powerup, false);
			num = -1;
			break;
		case PowerUpType.TURBO:
			this.ApplyParticleTurbo();
			num = 1;
			break;
		case PowerUpType.INVULNERABLE:
			this.EnableParticlePowerUp(powerup);
			num = 1;
			break;
		case PowerUpType.EXTRA_JUMP:
			this.ApplyExtraJumpPowerUp();
			num = -1;
			break;
		default:
			if (itemType == PowerUpType.STAMINA)
			{
				this.ApplyParticleStamina();
				this._dragonCharacterController.DragonMovementController.SetEnergyToMax();
				num = 1;
			}
			break;
		}
		if (num != -1 && MultiplayerGameController.instance == null && this._dragonCharacterController == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon())
		{
			GameController.instance.GuiMain.InfoBooster[num].alpha = 1f;
			GameController.instance.GuiMain.InfoBooster[num].gameObject.SetActive(true);
			GameController.instance.GuiMain.InfoBooster[num].SetKey(this.getNameId(powerup), false);
		}
	}

	// Token: 0x06004C23 RID: 19491 RVA: 0x00155EAC File Offset: 0x001540AC
	public void ProcessPickedUpPowerUp(PowerUpItem powerUp, bool isLevel)
	{
		if (!isLevel)
		{
			return;
		}
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		if (levelById != null)
		{
			FunnelController funnelController = UnityEngine.Object.FindObjectOfType<FunnelController>();
			int checkpointId = 0;
			if (funnelController)
			{
				checkpointId = funnelController.FunnelCheckpointRaw;
			}
			EventTrackerHelper.BoosterUsed(levelById.Name, (long)levelById.Id, levelById.NodeId, levelById.lvlworld, GameData.Instance.GameModeString, levelById.CampaignId, checkpointId, powerUp.Name, powerUp.Id, true);
		}
	}

	// Token: 0x06004C24 RID: 19492 RVA: 0x00155F34 File Offset: 0x00154134
	private string getNameId(PowerUpItem powerUp)
	{
		string result = string.Empty;
		switch (powerUp.Id)
		{
		case 0:
			result = "Attack_info";
			break;
		case 1:
			result = "Special_attack_info";
			break;
		case 2:
			result = "Shield_info";
			break;
		case 3:
			result = "Turbo_info";
			break;
		case 5:
			result = "Invulnerable_info";
			break;
		case 9:
			result = "Stamina_info";
			break;
		}
		return result;
	}

	// Token: 0x06004C25 RID: 19493 RVA: 0x00155FC4 File Offset: 0x001541C4
	private void EnableParticleSpeed()
	{
		this.DestroyPreviousParticle(0f);
		this.EnableParticleMaxVelocity();
	}

	// Token: 0x06004C26 RID: 19494 RVA: 0x00155FD8 File Offset: 0x001541D8
	private void EnableParticleMaxVelocity()
	{
		if (IGameController.IGCInstance)
		{
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(base.transform.GetComponent<DragonCharacterController>());
			this._speedParticle = (UnityEngine.Object.Instantiate(ResourcesEx.Load("Particle_Max_Velocity")) as GameObject);
			this._speedParticle.GetComponent<ParticleSpeedDragon>().Dragon = proxyPlayer;
			this._speedParticle.transform.parent = base.transform;
			this._speedParticle.transform.localScale = Vector3.one * (1f / base.transform.localScale.x);
			this._speedParticle.transform.localPosition = Vector3.up * 0.5f;
			this._speedParticle.transform.localRotation = Quaternion.identity;
			this._speedParticle.transform.Rotate(Vector3.up * 180f);
		}
	}

	// Token: 0x06004C27 RID: 19495 RVA: 0x001560D4 File Offset: 0x001542D4
	private void EnableParticlePowerUp(PowerUpItem powerUpItem)
	{
		if (this._powerUpExist == PowerUpType.INVULNERABLE || this._powerUpExist == PowerUpType.TURBO || this._powerUpExist == PowerUpType.EXTRA_JUMP || this._powerUpExist == PowerUpType.STAMINA)
		{
			if (powerUpItem.ItemType != PowerUpType.SHIELD)
			{
				this.DestroyPreviousParticle(0f);
				this.ApplyParticleNormalSpeed();
			}
			Material x = base.GetComponentInChildren<SkinnedMeshRenderer>().sharedMaterial;
			if (x != this._materialPlayer)
			{
				x = this._materialPlayer;
			}
		}
		if (powerUpItem.ItemType != PowerUpType.SHIELD)
		{
			string pathToResource = powerUpItem.PrefabName.Split(new char[]
			{
				'_'
			})[1];
			this._prefabParticlePowerUp = ResourcesEx.Load<GameObject>(pathToResource).Instantiate<GameObject>();
			this._prefabParticlePowerUp.transform.parent = base.transform;
			this._prefabParticlePowerUp.transform.localPosition = Vector3.zero;
			this._prefabParticlePowerUp.transform.localScale = Vector3.one;
			this._prefabParticlePowerUp.transform.localRotation = Quaternion.identity;
			if (powerUpItem.ItemType == PowerUpType.INVULNERABLE)
			{
				if ((this._invulnerabilitymat == null || this._invulnerabilitymat.mainTexture == null) && !this._textureFailed)
				{
					this.LoadMaterial();
				}
				base.transform.changeMaterial(this._invulnerabilitymat);
				MasterAudio.StopAllPlaylists();
				MasterAudio.StartPlaylist("StarPowerUp");
			}
			this._powerUpExist = powerUpItem.ItemType;
		}
		else
		{
			string pathToResource2 = powerUpItem.PrefabName.Split(new char[]
			{
				'_'
			})[1];
			this._prefabParticleShield = ResourcesEx.Load<GameObject>(pathToResource2).Instantiate<GameObject>();
			this._prefabParticleShield.transform.parent = base.transform;
			this._prefabParticleShield.transform.localPosition = Vector3.zero + Vector3.up * 0.35f;
			this._prefabParticleShield.transform.localScale = Vector3.one * (1f / base.transform.localScale.x);
			this._prefabParticleShield.transform.localRotation = Quaternion.identity;
			this._shieldPowerUp = powerUpItem;
		}
	}

	// Token: 0x06004C28 RID: 19496 RVA: 0x0015630C File Offset: 0x0015450C
	private void EnableShieldPowerUp(PowerUpItem powerUpItem, bool forceShield = false)
	{
		if (!this.IsShielded || forceShield)
		{
			this.EnableParticlePowerUp(powerUpItem);
		}
		this.IsShielded = true;
	}

	// Token: 0x06004C29 RID: 19497 RVA: 0x00156330 File Offset: 0x00154530
	private void ApplyExtraJumpPowerUp()
	{
		this._powerUpExist = PowerUpType.EXTRA_JUMP;
		this._dragonCharacterController.DragonGamePlayController.EnableThirdJump(true);
	}

	// Token: 0x06004C2A RID: 19498 RVA: 0x0015634C File Offset: 0x0015454C
	public void DisableShieldPowerUp()
	{
		MasterAudio.PlaySound3DAtVector3AndForget("MPBoosterShieldOff", base.transform.position, 1f, null, 0f, null);
		this.IsShielded = false;
		this._shieldPowerUp = null;
		this.DisableParticlePowerUp(true);
	}

	// Token: 0x06004C2B RID: 19499 RVA: 0x00156398 File Offset: 0x00154598
	public void DisablePassivePowerUp(bool restartSound = true)
	{
		bool flag = this._powerUpController.DisablePassivePowerUp();
		if (flag)
		{
			base.transform.changeMaterial(this._materialPlayer);
			this.DisableParticlePowerUp(false);
			this._powerUpExist = PowerUpType.NONE;
			if (restartSound)
			{
				MasterAudio.StopAllPlaylists();
				GameController.instance.GameMode.PlayLevelMusic();
			}
			GUIMain.Instance.SetPassivePowerupUIEnabled(false);
		}
	}

	// Token: 0x06004C2C RID: 19500 RVA: 0x001563FC File Offset: 0x001545FC
	public void DisableActivePowerUp()
	{
		this._powerUpController.DisableActivePowerUp();
		this._joystickController.DisableAttackButton();
		GameController.instance.GuiMain.InfoBooster[0].gameObject.SetActive(false);
		GameController.instance.GuiMain.InfoBooster[0].alpha = 0f;
	}

	// Token: 0x06004C2D RID: 19501 RVA: 0x00156458 File Offset: 0x00154658
	public void ImpactShieldPowerUp()
	{
		this._impactsShield++;
		if ((float)this._impactsShield >= this._shieldPowerUp.Duration)
		{
			this.DisableShieldPowerUp();
			this._impactsShield = 0;
		}
	}

	// Token: 0x06004C2E RID: 19502 RVA: 0x00156498 File Offset: 0x00154698
	public bool HasPowerUpAttack()
	{
		return this._powerUpController.CurrentActivePowerup != null;
	}

	// Token: 0x06004C2F RID: 19503 RVA: 0x001564AC File Offset: 0x001546AC
	public bool HasShield()
	{
		bool result = false;
		if (this.IsShielded)
		{
			this.DisableShieldPowerUp();
			result = true;
		}
		return result;
	}

	// Token: 0x06004C30 RID: 19504 RVA: 0x001564D0 File Offset: 0x001546D0
	public void RemoveShieldAfter(float seconds)
	{
		this._shieldId++;
		this._prefabParticleShield.GetComponent<ShieldVisualController>().Init(seconds);
		base.StartCoroutine(this.CRRemoveShieldAfter(seconds, this._shieldId));
	}

	// Token: 0x06004C31 RID: 19505 RVA: 0x00156510 File Offset: 0x00154710
	private IEnumerator CRRemoveShieldAfter(float seconds, int shieldId)
	{
		yield return new WaitForSeconds(seconds);
		if (this.IsShielded && shieldId == this._shieldId)
		{
			this.DisableShieldPowerUp();
		}
		yield break;
	}

	// Token: 0x06004C32 RID: 19506 RVA: 0x00156548 File Offset: 0x00154748
	public Vector3 ApplyModifiersItems(Vector3 finalMove)
	{
		Vector3 result = finalMove;
		if (this._powerUpController != null)
		{
			result.x *= this._powerUpController.SpeedModifier;
			result.z *= this._powerUpController.SpeedModifier;
			if (result.y > 0f)
			{
				result.y *= this._powerUpController.JumpModifier;
			}
		}
		return result;
	}

	// Token: 0x06004C33 RID: 19507 RVA: 0x001565C0 File Offset: 0x001547C0
	public void DisableParticlePowerUp(bool isShield)
	{
		if (isShield)
		{
			if (this._prefabParticleShield)
			{
				UnityEngine.Object.Destroy(this._prefabParticleShield);
			}
		}
		else if (this._prefabParticlePowerUp)
		{
			this._prefabParticlePowerUp.GetComponent<ParticleSystem>().Stop();
			this.DestroyPreviousParticle(0.5f);
		}
	}

	// Token: 0x06004C34 RID: 19508 RVA: 0x00156620 File Offset: 0x00154820
	public void Attack()
	{
		if (MultiplayerGameController.instance != null && IGameController.IGCInstance != null)
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().UseNetworkPowerUp();
			return;
		}
		if (!this._powerUpController.UseActivePowerup())
		{
			return;
		}
		PowerUpType itemType = this._powerUpController.CurrentActivePowerup.ItemType;
		if (itemType != PowerUpType.ATTACK)
		{
			if (itemType != PowerUpType.SPECIAL_ATTACK)
			{
				Debug.LogError("Not current active power up");
			}
			else
			{
				this._specialProperties.PerformAttackFireball();
			}
		}
		else
		{
			this._specialProperties.PerformSpecialAttack();
		}
		TutorialAttackController tutorialAttackController = UnityEngine.Object.FindObjectOfType<TutorialAttackController>();
		if (tutorialAttackController)
		{
			tutorialAttackController.DragonAttacks();
		}
	}

	// Token: 0x06004C35 RID: 19509 RVA: 0x001566DC File Offset: 0x001548DC
	private void DestroyPreviousParticle(float delay = 0f)
	{
		if (this._speedParticle)
		{
			GameObject speedParticle = this._speedParticle;
			GameObject prefabParticlePowerUp = this._prefabParticlePowerUp;
			this._speedParticle = null;
			this._prefabParticlePowerUp = null;
			UnityEngine.Object.Destroy(speedParticle);
			UnityEngine.Object.Destroy(prefabParticlePowerUp, delay);
		}
		if (this._staminaParticle)
		{
			GameObject staminaParticle = this._staminaParticle;
			GameObject prefabParticlePowerUp2 = this._prefabParticlePowerUp;
			this._staminaParticle = null;
			this._prefabParticlePowerUp = null;
			UnityEngine.Object.Destroy(staminaParticle);
			UnityEngine.Object.Destroy(prefabParticlePowerUp2, delay);
		}
	}

	// Token: 0x06004C36 RID: 19510 RVA: 0x0015675C File Offset: 0x0015495C
	public void ApplyParticleTurbo()
	{
		if (this._powerUpExist == PowerUpType.INVULNERABLE)
		{
			base.transform.changeMaterial(this._materialPlayer);
		}
		this.DestroyPreviousParticle(0f);
		this.ApplyParticleNormalSpeed();
		this._powerUpExist = PowerUpType.TURBO;
		this.EnableParticleTurbo();
	}

	// Token: 0x06004C37 RID: 19511 RVA: 0x001567A4 File Offset: 0x001549A4
	private void ApplyParticleStamina()
	{
		if (this._powerUpExist == PowerUpType.INVULNERABLE)
		{
			base.transform.changeMaterial(this._materialPlayer);
		}
		this.DestroyPreviousParticle(0f);
		this.ApplyParticleNormalSpeed();
		this._powerUpExist = PowerUpType.STAMINA;
		this.EnableParticleStamina();
	}

	// Token: 0x06004C38 RID: 19512 RVA: 0x001567F0 File Offset: 0x001549F0
	private void EnableParticleTurbo()
	{
		this._speedParticle = (UnityEngine.Object.Instantiate(Resources.Load("Particle_Turbo")) as GameObject);
		ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(base.transform.GetComponent<DragonCharacterController>());
		this._speedParticle.GetComponent<ParticleTurbo>().Dragon = proxyPlayer;
		this._speedParticle.transform.parent = base.transform;
		this._speedParticle.transform.localScale = Vector3.one * (1f / base.transform.localScale.x);
		this._speedParticle.transform.localPosition = Vector3.up * 0.5f;
		this._speedParticle.transform.localRotation = Quaternion.identity;
		this._speedParticle.transform.Rotate(Vector3.up * 180f);
	}

	// Token: 0x06004C39 RID: 19513 RVA: 0x001568DC File Offset: 0x00154ADC
	private void EnableParticleStamina()
	{
		if (this._staminaParticle)
		{
			UnityEngine.Object.Destroy(this._staminaParticle);
		}
		this._staminaParticle = (UnityEngine.Object.Instantiate(Resources.Load("PFX_StaminaUp_01")) as GameObject);
		this._staminaParticle.transform.parent = base.transform;
		this._staminaParticle.transform.localScale = Vector3.one * (1f / base.transform.localScale.x);
		this._staminaParticle.transform.localPosition = Vector3.up * 0.5f;
		this._staminaParticle.transform.rotation = Quaternion.LookRotation(Vector3.up);
	}

	// Token: 0x06004C3A RID: 19514 RVA: 0x001569A0 File Offset: 0x00154BA0
	public void ApplyParticleNormalSpeed()
	{
		this.EnableParticleSpeed();
	}

	// Token: 0x06004C3B RID: 19515 RVA: 0x001569A8 File Offset: 0x00154BA8
	public void ForceMaxVelocityParticle()
	{
		this.EnableParticleSpeed();
		this._speedParticle.GetComponent<ParticleSpeedDragon>().ForceMaxVelocity = true;
	}

	// Token: 0x06004C3C RID: 19516 RVA: 0x001569C4 File Offset: 0x00154BC4
	public void DisableForceMaxVelocityParticle()
	{
		if (this._speedParticle)
		{
			this._speedParticle.GetComponent<ParticleSpeedDragon>().ForceMaxVelocity = false;
		}
	}

	// Token: 0x06004C3D RID: 19517 RVA: 0x001569E8 File Offset: 0x00154BE8
	public void SlowMovementParticle(bool isActive)
	{
		if (isActive)
		{
			if (this._particleSlow == null)
			{
				this._particleSlow = ResourcesEx.Load<GameObject>("ParticleSlowMovement").Instantiate<GameObject>();
				this._particleSlow.transform.parent = base.transform;
				this._particleSlow.transform.localPosition = Vector3.zero + Vector3.up * 0.35f;
				this._particleSlow.transform.localScale = Vector3.one * (1f / base.transform.localScale.x);
				this._particleSlow.transform.localRotation = Quaternion.identity;
			}
			else
			{
				this._particleSlow.SetActive(true);
			}
		}
		else if (this._particleSlow != null)
		{
			this._particleSlow.SetActive(false);
		}
	}

	// Token: 0x04003BB2 RID: 15282
	private DragonCharacterController _dragonCharacterController;

	// Token: 0x04003BB3 RID: 15283
	private PowerUpController _powerUpController;

	// Token: 0x04003BB4 RID: 15284
	private PowerUpType _powerUpExist = PowerUpType.NONE;

	// Token: 0x04003BB5 RID: 15285
	private ISpecialProperties _specialProperties;

	// Token: 0x04003BB6 RID: 15286
	private GameObject _speedParticle;

	// Token: 0x04003BB7 RID: 15287
	private GameObject _staminaParticle;

	// Token: 0x04003BB8 RID: 15288
	private GameObject _prefabParticlePowerUp;

	// Token: 0x04003BB9 RID: 15289
	private GameObject _prefabParticleShield;

	// Token: 0x04003BBA RID: 15290
	private GameObject _particleSlow;

	// Token: 0x04003BBB RID: 15291
	private PowerUpItem _shieldPowerUp;

	// Token: 0x04003BBC RID: 15292
	private int _impactsShield;

	// Token: 0x04003BBD RID: 15293
	private JoystickController _joystickController;

	// Token: 0x04003BBE RID: 15294
	private Material _materialPlayer;

	// Token: 0x04003BBF RID: 15295
	private Material _invulnerabilitymat;

	// Token: 0x04003BC0 RID: 15296
	private bool _reloadDragon;

	// Token: 0x04003BC1 RID: 15297
	private bool _textureFailed;

	// Token: 0x04003BC2 RID: 15298
	private int _shieldId;
}
