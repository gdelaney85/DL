using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020009BE RID: 2494
public class DragonMovementController : MonoBehaviour
{
	// Token: 0x170008BB RID: 2235
	// (get) Token: 0x0600497C RID: 18812 RVA: 0x00145278 File Offset: 0x00143478
	public bool OnAir
	{
		get
		{
			return this._onAir;
		}
	}

	// Token: 0x170008BC RID: 2236
	// (get) Token: 0x0600497D RID: 18813 RVA: 0x00145280 File Offset: 0x00143480
	public bool JumpPressed
	{
		get
		{
			return this._pressJumping;
		}
	}

	// Token: 0x0600497E RID: 18814 RVA: 0x00145288 File Offset: 0x00143488
	public virtual bool IsFlying()
	{
		return false;
	}

	// Token: 0x170008BD RID: 2237
	// (get) Token: 0x0600497F RID: 18815 RVA: 0x0014528C File Offset: 0x0014348C
	private GUIEnergyDragon GUIEnergy
	{
		get
		{
			if (this._guiEnergy == null)
			{
				this._guiEnergy = UnityEngine.Object.FindObjectOfType<GUIEnergyDragon>();
			}
			return this._guiEnergy;
		}
	}

	// Token: 0x170008BE RID: 2238
	// (get) Token: 0x06004980 RID: 18816 RVA: 0x001452BC File Offset: 0x001434BC
	// (set) Token: 0x06004981 RID: 18817 RVA: 0x001452C4 File Offset: 0x001434C4
	public int Energy
	{
		get
		{
			return this._energy;
		}
		protected set
		{
			if (this._dcc.PowerUpDragonController.PowerUpControllerRef.HasInfiniteStamina || IGameController.IGCInstance.IsMicroLevel())
			{
				this._energy = this._maxEnergy;
			}
			else
			{
				this._energy = value;
			}
		}
	}

	// Token: 0x170008BF RID: 2239
	// (get) Token: 0x06004982 RID: 18818 RVA: 0x00145314 File Offset: 0x00143514
	// (set) Token: 0x06004983 RID: 18819 RVA: 0x0014531C File Offset: 0x0014351C
	public int MaxEnergy
	{
		get
		{
			return this._maxEnergy;
		}
		private set
		{
			this._maxEnergy = value;
		}
	}

	// Token: 0x170008C0 RID: 2240
	// (get) Token: 0x06004984 RID: 18820 RVA: 0x00145328 File Offset: 0x00143528
	// (set) Token: 0x06004985 RID: 18821 RVA: 0x00145330 File Offset: 0x00143530
	public int RefillRate
	{
		get
		{
			return this._refillRate;
		}
		private set
		{
			this._refillRate = value;
		}
	}

	// Token: 0x06004986 RID: 18822 RVA: 0x0014533C File Offset: 0x0014353C
	public virtual void Start()
	{
		this._dcc = base.GetComponent<DragonCharacterController>();
		this._charController = base.GetComponent<CharacterController>();
		this._lastGroundedHeight = base.transform.position.y;
		this._onAir = false;
		this._jumpCount = 0;
		this._jumpSpring = false;
		this._magnetList = new List<MagnetBehavior>();
		this._speedModifiers = new List<SpeedModifierVolume>();
		this._repelDirs = new List<Vector3>();
		this._currentElasticityJump = this.kMovementElasticityJump;
		this.AbilityCost = (float)this.GetSpecialSkillData().EnergyCost;
		DragonData dragonById = GameData.Instance.GetDragonById(this._dcc.DragonID);
		float num = dragonById.CalcSpeedForDragon(1);
		if (this._dcc.IsBot)
		{
			if (MultiplayerGameController.instance != null)
			{
				if (MultiplayerGameController.instance.IsNetWorkedGame())
				{
					num = dragonById.CalcSpeedForDragon(NetworkGameInfo.Instance.Levels[this._dcc.playerID]);
				}
				else
				{
					num = dragonById.CalcSpeedForDragon(UserState.Instance.GetDragonLevel(this._dcc.DragonID));
				}
			}
		}
		else
		{
			num = dragonById.CalcSpeedForDragon(UserState.Instance.GetDragonLevel(this._dcc.DragonID));
		}
		this.kMovementFactor = num;
		this.SetEnergyLevelsBasedOnSkill();
		if (IGameController.IGCInstance && IGameController.IGCInstance.DragonChangedEF)
		{
			this.Energy = IGameController.IGCInstance.EnergyBeforeChange;
		}
		this._repulsiveForce = GameData.Instance.GetGlobalSettingsByKeyFloat("repulsive_force", this._repulsiveForce);
		ProxyPadController.Instance.PadControlManager.RegisterEventJustPressed(IPadControlInputManager.kGameJumpname, new Action(this.Jump));
	}

	// Token: 0x06004987 RID: 18823 RVA: 0x001454F8 File Offset: 0x001436F8
	public virtual void Update()
	{
		if (!this._dcc.DragonPhotonView || this._dcc.DragonPhotonView.isMine)
		{
			this._desiredDirection = this._dcc.DragonInputsController.GetMovementVectorByInput() + this._dcc.DragonGamePlayController.DesiredMovementGamePlay;
			if (this._dcc.IsGrounded)
			{
				this._lastTimeOnGround = Time.fixedTime;
				this._lastGroundedHeight = base.transform.position.y;
				this._movementVector.y = Mathf.Max(this._movementVector.y, 0f);
				this.SetDragonRotationX(0f, true);
				this.SetDragonRotationZ(0f, true);
				this._dcc.DragonComboController.CheckBonusCombo();
				this._repelDirs.Clear();
			}
			this.CheckEnergyLevels();
		}
		this.UpdateCharacterAnimation();
	}

	// Token: 0x06004988 RID: 18824 RVA: 0x001455F0 File Offset: 0x001437F0
	public SpecialSkillData GetSpecialSkillData()
	{
		if (this._dcc != null)
		{
			return this._dcc.GetSpecialSkillData();
		}
		return null;
	}

	// Token: 0x06004989 RID: 18825 RVA: 0x00145610 File Offset: 0x00143810
	public virtual bool OverrideJump()
	{
		return false;
	}

	// Token: 0x0600498A RID: 18826 RVA: 0x00145614 File Offset: 0x00143814
	public virtual float IncrementAttack()
	{
		return 1f;
	}

	// Token: 0x0600498B RID: 18827 RVA: 0x0014561C File Offset: 0x0014381C
	protected void CheckEnergyLevels()
	{
		if (this.Energy < this.MaxEnergy && this.ShouldRecoverEnergy())
		{
			float num = 1f / (float)this.RefillRate;
			this._refillCounter += Time.deltaTime;
			if (this._refillCounter > num)
			{
				this.Energy++;
				this._refillCounter -= num;
			}
		}
	}

	// Token: 0x0600498C RID: 18828 RVA: 0x00145690 File Offset: 0x00143890
	public virtual void FixedUpdate()
	{
		if (!this._dcc.DragonPhotonView || this._dcc.DragonPhotonView.isMine)
		{
			this.CheckDragonStates();
			this.ApplyInputForcesStandard();
		}
	}

	// Token: 0x0600498D RID: 18829 RVA: 0x001456D4 File Offset: 0x001438D4
	public virtual void LateUpdate()
	{
	}

	// Token: 0x0600498E RID: 18830 RVA: 0x001456D8 File Offset: 0x001438D8
	public virtual bool IsClimbing()
	{
		return false;
	}

	// Token: 0x0600498F RID: 18831 RVA: 0x001456DC File Offset: 0x001438DC
	private void SetEnergyLevelsBasedOnSkill()
	{
		SpecialSkillData specialSkillData = this.GetSpecialSkillData();
		this._maxEnergy = specialSkillData.MaxEnergy;
		this._energy = this.MaxEnergy;
		this._refillRate = specialSkillData.RefillRateSec;
	}

	// Token: 0x06004990 RID: 18832 RVA: 0x00145714 File Offset: 0x00143914
	public virtual bool ShouldRecoverEnergy()
	{
		return true;
	}

	// Token: 0x06004991 RID: 18833 RVA: 0x00145718 File Offset: 0x00143918
	public virtual void TriggerSpecialAbility()
	{
	}

	// Token: 0x06004992 RID: 18834 RVA: 0x0014571C File Offset: 0x0014391C
	protected void ProcessEditorPlayerActionsByInput()
	{
	}

	// Token: 0x06004993 RID: 18835 RVA: 0x00145720 File Offset: 0x00143920
	protected virtual void ApplyInputForcesStandard()
	{
		this._desiredDirection.y = this.GetHeightDesiredDirection(this._desiredDirection.y);
		if (!this._onAir && !this._dcc.DragonCollisionController.GetRecoil())
		{
			if (this._dcc.DragonGamePlayController.ForceJumpApply)
			{
				this._movementVector = this.GetForceInGamePlay();
			}
			else
			{
				this._movementVector = PrototypeHelper.GetVectorForceStandard(this._movementVector, this._desiredDirection, this.kMovementElasticity);
			}
		}
		else if (this._onAir && !this._dcc.DragonCollisionController.GetRecoil())
		{
			if (this._dcc.DragonGamePlayController.ForceJumpApply)
			{
				this._movementVector = this.GetForceInGamePlay();
			}
			else
			{
				this._movementVector = PrototypeHelper.GetVectorForceStandard(this._movementVector, this._desiredDirection, this._currentElasticityJump);
			}
		}
		if (RenderData.FixedStepMult == 0f)
		{
			RenderData.FixedStepMult = 1f;
		}
		if (!this._dcc.IsGrounded)
		{
			this._movementVector.y = this._movementVector.y + ((!this._dcc.DragonGamePlayController.ForceJumpApply) ? -4f : (this._dcc.DragonGamePlayController.gravity * RenderData.FixedStepMult)) * Time.deltaTime;
			if (this._dcc.TutorialNoGravity)
			{
				this._movementVector.y = Mathf.Max(this._movementVector.y, 0f);
			}
		}
		if (!this._freeze)
		{
			this.Move();
		}
	}

	// Token: 0x06004994 RID: 18836 RVA: 0x001458CC File Offset: 0x00143ACC
	public void SetFreeze(bool freeze)
	{
		this._freeze = freeze;
	}

	// Token: 0x06004995 RID: 18837 RVA: 0x001458D8 File Offset: 0x00143AD8
	public void ResetMovement()
	{
		this._lastTimeOnGround = Time.fixedTime;
		this._lastGroundedHeight = base.transform.position.y;
		this._movementVector.y = Mathf.Max(this._movementVector.y, 0f);
		this.SetDragonRotationX(0f, true);
		this.SetDragonRotationZ(0f, true);
	}

	// Token: 0x06004996 RID: 18838 RVA: 0x00145944 File Offset: 0x00143B44
	protected void Move()
	{
		Vector3 vector = this._movementVector * this.HorizontalSpeed() * Time.deltaTime;
		vector.y = this._movementVector.y * this.VerticalSpeed() * Time.deltaTime;
		if (this._dcc.PowerUpDragonController && !this._dcc.DragonGamePlayController.ForceJumpApply)
		{
			vector = this._dcc.PowerUpDragonController.ApplyModifiersItems(vector);
		}
		if (this.MagnetDisablesJoystick)
		{
			float globalSettingsByKey = GameData.Instance.GetGlobalSettingsByKey("joystick_disable_coef", 1f);
			float num = Mathf.Lerp(1f, globalSettingsByKey, this.GetMagnetCoeficient());
			vector.x *= num;
			vector.z *= num;
		}
		vector.x *= this._dcc.DragonInputsController.GetMovementIn2D().x;
		if (this.Apply2DMovementInDepth)
		{
			vector.z *= this._dcc.DragonInputsController.GetMovementIn2D().z;
		}
		this._charController.Move(vector * this.GetSpeedModifierFactor() + Vector3.up * 1E-05f);
		if (IGameController.IGCInstance != null && this._dcc == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon() && this._dcc.IsGrounded)
		{
			this._stepCounter += vector.magnitude;
			if (this._stepCounter > this.kStepDistance)
			{
				this._stepCounter -= this.kStepDistance;
				MasterAudio.PlaySoundAndForget("GPFootStep", 1f, null, 0f, null);
			}
		}
		this.ApplyExternalForces();
		this.ApplyPhysicForces();
	}

	// Token: 0x06004997 RID: 18839 RVA: 0x00145B40 File Offset: 0x00143D40
	public void MoveDragonToPosition(Vector3 pos)
	{
		Vector3 motion = pos - base.transform.position;
		this._charController.Move(motion);
	}

	// Token: 0x06004998 RID: 18840 RVA: 0x00145B6C File Offset: 0x00143D6C
	protected float HorizontalSpeed()
	{
		return (!this._dcc.DragonGamePlayController.ForceJumpApply) ? this.kMovementFactor : (this._dcc.DragonGamePlayController.velocityDragon * RenderData.FixedStepMult);
	}

	// Token: 0x06004999 RID: 18841 RVA: 0x00145BB0 File Offset: 0x00143DB0
	protected float VerticalSpeed()
	{
		return (!this._dcc.DragonGamePlayController.ForceJumpApply) ? this.kMovementFactorY : (this._dcc.DragonGamePlayController.velocityDragon * RenderData.FixedStepMult);
	}

	// Token: 0x0600499A RID: 18842 RVA: 0x00145BF4 File Offset: 0x00143DF4
	protected float GetHeightDesiredDirection(float height)
	{
		float result = height;
		if (!this._dcc.DragonGamePlayController.ForceJumpApply || this._dcc.DragonGamePlayController.typeEffectGamePlay == DragonGamePlayController.TypeEffectGamePlay.Spring)
		{
			result = this._movementVector.y;
		}
		if (!this._dcc.DragonInputsController.IgnoreJump && this._dcc.DragonGamePlayController.ForceJumpApply && this._dcc.DragonGamePlayController.typeEffectGamePlay == DragonGamePlayController.TypeEffectGamePlay.Cannon)
		{
			this._desiredDirection += this._dcc.DragonInputsController.GetMovementVectorByInput();
		}
		return result;
	}

	// Token: 0x0600499B RID: 18843 RVA: 0x00145C9C File Offset: 0x00143E9C
	public virtual void Jump()
	{
		if (GameController.instance != null && !GameController.instance.LevelStarted)
		{
			return;
		}
		base.StartCoroutine(this.resetJumpPressed());
		if (this._dcc.DragonGamePlayController.ForceJumpApply)
		{
			this._dcc.DragonGamePlayController.ForceJumpApply = false;
			this._currentElasticityJump = this.kMovementElasticityJump;
			this._movementVector.x = (this._movementVector.y = 0f);
		}
		if (!this._dcc.DragonCollisionController.GetRecoil() && !this._dcc.DragonInputsController.IgnoreInput && !this._dcc.DragonInputsController.IgnoreJump)
		{
			if (this._jumpCount == 0 && (this._dcc.IsGrounded || Time.fixedTime - this._lastTimeOnGround < this.kBonusTimeOnAirToJump))
			{
				if (TutorialController.instance && TutorialController.instance.IsTutorialJumpOrDoubleEnabled())
				{
					this._movementVector.y = this.kJumpSpeedMax;
					TutorialController.instance.TutorialEventComplete();
					if (TutorialController.instance.IsTutorialDoubleJumpExtendedEnabled())
					{
						TutorialController.instance.OnDissapearScreen();
					}
				}
				else
				{
					this._movementVector.y = this.kJumpSpeedMin;
					this._jumpSpring = true;
					base.StartCoroutine(this.DisableJumpSpring());
				}
				this._currentElasticityJump = this.kMovementElasticityJump;
				this._dcc.SetAnimatorTrigger("Jump");
				this._jumpCount = 1;
				if (IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon() == this._dcc)
				{
					MasterAudio.PlaySoundAndForget("GPJump", 1f, null, 0f, null);
					MasterAudio.PlaySoundAndForget("GPDragonVoice", 1f, null, 0f, null);
				}
				if (this._dcc.TutorialFly)
				{
					this._dcc.TutorialFly.DragonJumps();
				}
				if (this._dcc.TutorialClimb)
				{
					this._dcc.TutorialClimb.DragonJumps();
				}
				if (this._dcc.TutorialDoubleJump)
				{
					this._dcc.TutorialDoubleJump.DragonJumps();
				}
			}
			else if ((this._jumpCount < 2 || (this._jumpCount < 3 && this._dcc.DragonGamePlayController.ApplyThirdJump)) && PhysicsHelper.IsCollisionTrapGround(base.transform))
			{
				if (TutorialController.instance && TutorialController.instance.IsTutorialDoubleJumpOrDoubleJumpExtended())
				{
					this._movementVector.y = (this._dcc.DragonGamePlayController.ForceJumpApply ? (this._movementVector.y + this.kJumpSpeedMax) : this.kJumpSpeedMax);
					TutorialController.instance.TutorialEventComplete();
				}
				else
				{
					this._movementVector.y = (this._dcc.DragonGamePlayController.ForceJumpApply ? (this._movementVector.y + this.kJumpSpeedMax) : this.kJumpSpeedMax);
				}
				this._dcc.SetTriggerAnimationNetwork(NetworkDragon.TypeTriggerAnimation.DoubleJump);
				this._dcc.SetAnimatorTrigger("DoubleJump");
				if (this._jumpCount == 2 && this._dcc.DragonGamePlayController.ApplyThirdJump)
				{
					this._jumpCount = 3;
				}
				else
				{
					this._jumpCount = 2;
				}
				if (IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon() == this._dcc)
				{
					MasterAudio.PlaySoundAndForget("GPDoubleJump", 1f, null, 0f, null);
					MasterAudio.PlaySoundAndForget("GPDragonVoice", 1f, null, 0f, null);
				}
				if (this._dcc.TutorialDoubleJump)
				{
					this._dcc.TutorialDoubleJump.DragonJumps();
				}
			}
		}
	}

	// Token: 0x0600499C RID: 18844 RVA: 0x001460BC File Offset: 0x001442BC
	public virtual void JumpInstant(float intensity)
	{
		if (!this._dcc.DragonCollisionController.GetRecoil() && !this._dcc.DragonInputsController.IgnoreInput)
		{
			if (this._jumpCount == 0 && (this._dcc.IsGrounded || Time.fixedTime - this._lastTimeOnGround < this.kBonusTimeOnAirToJump))
			{
				this._movementVector.y = intensity;
				this._currentElasticityJump = this.kMovementElasticityJump;
				this._dcc.SetAnimatorTrigger("Jump");
				this._dcc.SetTriggerAnimationNetwork(NetworkDragon.TypeTriggerAnimation.Jump);
				this._jumpCount = 1;
				if (IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon() == this._dcc)
				{
					MasterAudio.PlaySoundAndForget("GPJump", 1f, null, 0f, null);
					MasterAudio.PlaySoundAndForget("GPDragonVoice", 1f, null, 0f, null);
				}
			}
			else if (this._jumpCount < 2)
			{
				this._movementVector.y = intensity;
				this._jumpCount = 2;
				this._dcc.SetAnimatorTrigger("DoubleJump");
				this._dcc.SetTriggerAnimationNetwork(NetworkDragon.TypeTriggerAnimation.DoubleJump);
				if (IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon() == this._dcc)
				{
					MasterAudio.PlaySoundAndForget("GPDoubleJump", 1f, null, 0f, null);
					MasterAudio.PlaySoundAndForget("GPDragonVoice", 1f, null, 0f, null);
				}
			}
			else if (this._jumpCount < 3 && this._dcc.DragonGamePlayController.ApplyThirdJump)
			{
				this._movementVector.y = intensity;
				this._jumpCount = 3;
				this._dcc.SetAnimatorTrigger("DoubleJump");
				this._dcc.SetTriggerAnimationNetwork(NetworkDragon.TypeTriggerAnimation.DoubleJump);
				if (IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon() == this._dcc)
				{
					MasterAudio.PlaySoundAndForget("GPDoubleJump", 1f, null, 0f, null);
					MasterAudio.PlaySoundAndForget("GPDragonVoice", 1f, null, 0f, null);
				}
			}
		}
	}

	// Token: 0x0600499D RID: 18845 RVA: 0x00146308 File Offset: 0x00144508
	protected virtual void ApplyExternalForces()
	{
		Vector3 vector = Vector3.zero;
		float num = float.MaxValue;
		foreach (MagnetBehavior magnetBehavior in this._magnetList)
		{
			if (!(magnetBehavior == null))
			{
				float magnitude = this._movementVector.magnitude;
				if (magnetBehavior.EffectGround && this._dcc.IsGrounded && magnitude > 0f)
				{
					Vector3 b = new Vector3(magnetBehavior.transform.position.x - base.transform.position.x, 0f, magnetBehavior.transform.position.z - base.transform.position.z);
					float magnitude2 = b.magnitude;
					float t = 1f - magnitude2 / magnetBehavior.MagnetRadius;
					Vector3 vector2 = Vector3.Lerp(Vector3.zero, b, t) * magnitude * Time.deltaTime * 7f;
					this._charController.Move(vector2);
					Camera.main.transform.position = Camera.main.transform.position + vector2;
				}
				if (!this._dcc.IsGrounded && ((magnetBehavior.EffectAirDown && this.GetYSpeed() < this.kMagnetSpeedThreshold) || (magnetBehavior.EffectAirUp && this.GetYSpeed() > this.kMagnetSpeedThreshold)))
				{
					float num2 = Vector3.SqrMagnitude(base.transform.position - magnetBehavior.transform.position);
					if (num2 < num)
					{
						Vector3 vector3 = new Vector3(magnetBehavior.transform.position.x - base.transform.position.x, 0f, magnetBehavior.transform.position.z - base.transform.position.z);
						float magnitude3 = vector3.magnitude;
						float t2 = 1f - magnitude3 / magnetBehavior.MagnetRadius;
						vector = Vector3.Lerp(Vector3.zero, vector3, t2) * Time.deltaTime * magnetBehavior.MagnetForce;
						if (vector.sqrMagnitude > vector3.sqrMagnitude)
						{
							vector = vector3;
						}
						num = num2;
					}
				}
			}
		}
		if (vector != Vector3.zero)
		{
			this._charController.Move(vector);
		}
		Vector3 vector4 = Vector3.zero;
		for (int i = 0; i < this._repelDirs.Count; i++)
		{
			this._repelDirs[i] = this._repelDirs[i] * (1f - Time.deltaTime * 2.5f);
			vector4 += this._repelDirs[i];
			if (this._repelDirs[i].magnitude < 0.1f)
			{
				this._repelDirs.RemoveAt(i);
				i--;
			}
		}
		if (vector4 != Vector3.zero)
		{
			this._charController.Move(vector4 * Time.deltaTime);
		}
	}

	// Token: 0x0600499E RID: 18846 RVA: 0x0014669C File Offset: 0x0014489C
	protected virtual void ApplyPhysicForces()
	{
		if (this._physicForces.Count > 0)
		{
			Vector3 a = Vector3.zero;
			for (int i = 0; i < this._physicForces.Count; i++)
			{
				PhysicForce physicForce = this._physicForces[i];
				if (this._dcc.IsGrounded)
				{
					float num = Mathf.Min(physicForce.GroundDrag * Time.deltaTime, 1f);
					PhysicForce physicForce2 = physicForce;
					physicForce2.Force.x = physicForce2.Force.x - physicForce.Force.x * num;
					PhysicForce physicForce3 = physicForce;
					physicForce3.Force.z = physicForce3.Force.z - physicForce.Force.z * num;
				}
				else
				{
					float num2 = Mathf.Min(physicForce.AirDrag * Time.deltaTime, 1f);
					PhysicForce physicForce4 = physicForce;
					physicForce4.Force.x = physicForce4.Force.x - physicForce.Force.x * num2;
					PhysicForce physicForce5 = physicForce;
					physicForce5.Force.z = physicForce5.Force.z - physicForce.Force.z * num2;
				}
				physicForce.Force.y = 0f;
				a += physicForce.Force;
			}
			this._charController.Move(a * this.HorizontalSpeed() * Time.deltaTime);
			for (int j = 0; j < this._physicForces.Count; j++)
			{
				PhysicForce physicForce6 = this._physicForces[j];
				if (physicForce6.Force.sqrMagnitude < 0.5f)
				{
					this._physicForces.RemoveAt(j);
					j--;
				}
			}
		}
	}

	// Token: 0x0600499F RID: 18847 RVA: 0x00146844 File Offset: 0x00144A44
	private float GetMagnetCoeficient()
	{
		float result = 0f;
		float num = 1000f;
		foreach (MagnetBehavior magnetBehavior in this._magnetList)
		{
			if (magnetBehavior && !this._dcc.IsGrounded && ((magnetBehavior.EffectAirDown && this.GetYSpeed() < this.kMagnetSpeedThreshold) || (magnetBehavior.EffectAirUp && this.GetYSpeed() > this.kMagnetSpeedThreshold) || magnetBehavior.DisableJoystickAlways))
			{
				float num2 = Vector3.SqrMagnitude(base.transform.position - magnetBehavior.transform.position);
				if (num2 < num)
				{
					Vector3 vector = new Vector3(magnetBehavior.transform.position.x - base.transform.position.x, 0f, magnetBehavior.transform.position.z - base.transform.position.z);
					float magnitude = vector.magnitude;
					float num3 = 1f - magnitude / magnetBehavior.MagnetRadius;
					result = num3;
					num = num2;
				}
			}
		}
		return result;
	}

	// Token: 0x060049A0 RID: 18848 RVA: 0x001469B8 File Offset: 0x00144BB8
	public virtual void DisablePad()
	{
		base.StopCoroutine(this.resetJumpPressed());
		ProxyPadController.Instance.PadControlManager.UnRegisterEventJustPressed(IPadControlInputManager.kGameJumpname, new Action(this.Jump));
		ProxyPadController.Instance.PadControlManager.UnRegisterEventJustPressed(IPadControlInputManager.kGameFlyname, new Action(this.TriggerSpecialAbility));
		ProxyPadController.Instance.PadControlManager.UnRegisterEventJustPressed(IPadControlInputManager.kGameAttackname, new Action(this._dcc.PowerUpDragonController.Attack));
	}

	// Token: 0x060049A1 RID: 18849 RVA: 0x00146A40 File Offset: 0x00144C40
	protected virtual void CheckDragonStates()
	{
		if (!this._onAir && !this._dcc.IsGrounded)
		{
			this._onAir = true;
			this._dcc.ChangeAnimationGrounded(false);
		}
		if (this._onAir && this._dcc.IsGrounded && this._movementVector.y <= 0f)
		{
			this._onAir = false;
			this._jumpCount = 0;
			this._dcc.ChangeAnimationGrounded(true);
		}
		if (!this._dcc.IsBot && this._dcc.DragonInputsController.JumpButtonPressed() && this._jumpSpring)
		{
			this._movementVector.y = this._movementVector.y + Time.deltaTime / this.kLapseJumpTime * (this.kJumpSpeedMax - this.kJumpSpeedMin);
		}
	}

	// Token: 0x060049A2 RID: 18850 RVA: 0x00146B24 File Offset: 0x00144D24
	protected virtual void UpdateCharacterAnimation()
	{
		Vector3 eulerAngles = base.transform.rotation.eulerAngles;
		Vector2 movementVector = new Vector2(this._movementVector.x, this._movementVector.z);
		float num = 0f;
		if (this._dcc.DragonInputsController.Is2DLevel() && Mathf.Abs(this._dcc.DragonInputsController.GetUserDirectionalInput().x) > 0f)
		{
			base.transform.rotation = Quaternion.Euler(Vector3.up * 90f * Mathf.Sign(this._dcc.DragonInputsController.GetUserDirectionalInput().x));
		}
		else if (!this._dcc.DragonInputsController.Is2DLevel())
		{
			if (this._onAir)
			{
				num = Mathf.Lerp(eulerAngles.y, PrototypeHelper.GetDesiredYRotation(movementVector, eulerAngles), this.kMovementElasticityJump / 5f * PrototypeHelper.GetDeltaTimeToLerp());
				base.transform.rotation = Quaternion.Euler(eulerAngles.x, num, eulerAngles.z);
			}
			else
			{
				num = Mathf.Lerp(eulerAngles.y, PrototypeHelper.GetDesiredYRotation(movementVector, eulerAngles), this.kRotationSmooth * movementVector.magnitude * PrototypeHelper.GetDeltaTimeToLerp());
				base.transform.rotation = Quaternion.Euler(eulerAngles.x, num, eulerAngles.z);
			}
		}
		if (!this._dcc.DragonPhotonView || this._dcc.DragonPhotonView.isMine)
		{
			this._dcc.SetAnimatorFloat("DeltaOrientation", num - eulerAngles.y);
			float value = movementVector.magnitude * this.kMovementFactor;
			this._dcc.SetAnimatorFloat("Speed", value);
			this._dcc.SetAnimatorFloat("SpeedVertical", this._movementVector.y * this.kMovementFactor);
			if (!this._onAir)
			{
				this._dcc.SetAnimationSpeed(Mathf.Lerp(1f, 1.5f, (this._movementVector.magnitude - 0.5f) * 2f));
			}
			else
			{
				this._dcc.SetAnimationSpeed(1f);
			}
		}
	}

	// Token: 0x060049A3 RID: 18851 RVA: 0x00146D74 File Offset: 0x00144F74
	protected void SetDragonRotationX(float angle, bool inmediate = false)
	{
		Vector3 eulerAngles = base.transform.rotation.eulerAngles;
		if (eulerAngles.x == angle)
		{
			return;
		}
		if (eulerAngles.x > 180f)
		{
			eulerAngles.x -= 360f;
		}
		float d = angle - eulerAngles.x;
		if (inmediate && !this._dcc.DragonInputsController.Is2DLevel())
		{
			base.transform.Rotate(Vector3.right * d);
		}
		else if (!this._dcc.DragonInputsController.Is2DLevel())
		{
			base.transform.Rotate(Vector3.right * d * this.kRotateDragonElasticity);
		}
	}

	// Token: 0x060049A4 RID: 18852 RVA: 0x00146E40 File Offset: 0x00145040
	protected void SetDragonRotationZ(float angle, bool inmediate = false)
	{
		Vector3 eulerAngles = base.transform.rotation.eulerAngles;
		if (eulerAngles.z == angle)
		{
			return;
		}
		if (eulerAngles.z > 180f)
		{
			eulerAngles.z -= 360f;
		}
		float d = angle - eulerAngles.z;
		if (inmediate && !this._dcc.DragonInputsController.Is2DLevel())
		{
			base.transform.Rotate(Vector3.forward * d);
		}
		else if (!this._dcc.DragonInputsController.Is2DLevel())
		{
			base.transform.Rotate(Vector3.forward * d * this.kRotateDragonElasticity);
		}
	}

	// Token: 0x060049A5 RID: 18853 RVA: 0x00146F0C File Offset: 0x0014510C
	public void ChangeElasticityJump(float elasticity)
	{
		this._currentElasticityJump = elasticity;
	}

	// Token: 0x060049A6 RID: 18854 RVA: 0x00146F18 File Offset: 0x00145118
	public Vector3 GetExpectedPositionInTime(float time)
	{
		return base.transform.position + this._movementVector * time;
	}

	// Token: 0x060049A7 RID: 18855 RVA: 0x00146F38 File Offset: 0x00145138
	public Vector3 GetLastGroundedHeight()
	{
		return Vector3.up * this._lastGroundedHeight;
	}

	// Token: 0x060049A8 RID: 18856 RVA: 0x00146F4C File Offset: 0x0014514C
	private IEnumerator resetJumpPressed()
	{
		this._pressJumping = true;
		yield return new WaitForSeconds(0.5f);
		this._pressJumping = false;
		yield break;
	}

	// Token: 0x060049A9 RID: 18857 RVA: 0x00146F68 File Offset: 0x00145168
	public virtual Vector3 GetAnimatorSpeedParams()
	{
		Vector2 vector = new Vector2(this._movementVector.x, this._movementVector.z);
		float z = 1f;
		if (!this._onAir)
		{
			z = Mathf.Lerp(1f, 1.5f, (this._movementVector.magnitude - 0.5f) * 2f);
		}
		return new Vector3(vector.magnitude * this.kMovementFactor, this._movementVector.y * this.kMovementFactor, z);
	}

	// Token: 0x060049AA RID: 18858 RVA: 0x00146FF0 File Offset: 0x001451F0
	public virtual bool HitEnemy(IEnemy enemy)
	{
		if (enemy.ShouldJumpAfterHit())
		{
			this.ResetJumpCounterAir();
			this.SetYSpeed(1f);
		}
		return false;
	}

	// Token: 0x060049AB RID: 18859 RVA: 0x00147010 File Offset: 0x00145210
	public void JumpOverride(float speedY)
	{
		this.ResetJumpCounterAir();
		this.SetYSpeed(speedY);
	}

	// Token: 0x060049AC RID: 18860 RVA: 0x00147020 File Offset: 0x00145220
	public virtual bool HitByEnemy(IEnemy enemy)
	{
		return false;
	}

	// Token: 0x060049AD RID: 18861 RVA: 0x00147024 File Offset: 0x00145224
	public Vector3 GetMovementVector()
	{
		return this._movementVector;
	}

	// Token: 0x060049AE RID: 18862 RVA: 0x0014702C File Offset: 0x0014522C
	public float GetMovementSpeed()
	{
		return this.kMovementFactor;
	}

	// Token: 0x060049AF RID: 18863 RVA: 0x00147034 File Offset: 0x00145234
	public float GetYSpeed()
	{
		return this._movementVector.y;
	}

	// Token: 0x060049B0 RID: 18864 RVA: 0x00147044 File Offset: 0x00145244
	public void SetYSpeed(float speed)
	{
		this._movementVector.y = this.kJumpSpeedMax * speed;
	}

	// Token: 0x060049B1 RID: 18865 RVA: 0x0014705C File Offset: 0x0014525C
	public void AddMagnet(MagnetBehavior magnet)
	{
		this._magnetList.Add(magnet);
	}

	// Token: 0x060049B2 RID: 18866 RVA: 0x0014706C File Offset: 0x0014526C
	public void RemovesMagnets()
	{
		this._magnetList.Clear();
	}

	// Token: 0x060049B3 RID: 18867 RVA: 0x0014707C File Offset: 0x0014527C
	public void RemoveMagnet(MagnetBehavior magnet)
	{
		if (this._magnetList.Contains(magnet))
		{
			this._magnetList.Remove(magnet);
		}
	}

	// Token: 0x060049B4 RID: 18868 RVA: 0x0014709C File Offset: 0x0014529C
	public void AddPhysicForce(PhysicForce pf)
	{
		if (!this._physicForces.Contains(pf))
		{
			this._physicForces.Add(pf);
			this._movementVector.y = pf.Force.y;
		}
	}

	// Token: 0x060049B5 RID: 18869 RVA: 0x001470D4 File Offset: 0x001452D4
	public void ClearPhysicsForce()
	{
		this._physicForces.Clear();
	}

	// Token: 0x060049B6 RID: 18870 RVA: 0x001470E4 File Offset: 0x001452E4
	public void AddSpeedModifier(SpeedModifierVolume smv)
	{
		this._speedModifiers.Add(smv);
	}

	// Token: 0x060049B7 RID: 18871 RVA: 0x001470F4 File Offset: 0x001452F4
	public void RemoveSpeedModifier(SpeedModifierVolume smv)
	{
		if (this._speedModifiers.Contains(smv))
		{
			this._speedModifiers.Remove(smv);
		}
	}

	// Token: 0x060049B8 RID: 18872 RVA: 0x00147114 File Offset: 0x00145314
	public void AddRepelDirection(Vector3 repelDir)
	{
		this._repelDirs.Add(repelDir);
	}

	// Token: 0x060049B9 RID: 18873 RVA: 0x00147124 File Offset: 0x00145324
	protected float GetSpeedModifierFactor()
	{
		List<int> list = new List<int>();
		float num = 1f;
		foreach (SpeedModifierVolume speedModifierVolume in this._speedModifiers)
		{
			if (!list.Contains(speedModifierVolume.ModifierId))
			{
				num *= speedModifierVolume.SpeedFactor;
				list.Add(speedModifierVolume.ModifierId);
			}
		}
		return num;
	}

	// Token: 0x060049BA RID: 18874 RVA: 0x001471B8 File Offset: 0x001453B8
	private IEnumerator DisableJumpSpring()
	{
		yield return new WaitForSeconds(this.kLapseJumpTime);
		this._jumpSpring = false;
		yield break;
	}

	// Token: 0x060049BB RID: 18875 RVA: 0x001471D4 File Offset: 0x001453D4
	public int GetJumpCount()
	{
		return this._jumpCount;
	}

	// Token: 0x060049BC RID: 18876 RVA: 0x001471DC File Offset: 0x001453DC
	public virtual void ResetSpecialAbilities()
	{
	}

	// Token: 0x060049BD RID: 18877 RVA: 0x001471E0 File Offset: 0x001453E0
	public void ResetMovementVector()
	{
		this._movementVector = Vector3.zero;
	}

	// Token: 0x060049BE RID: 18878 RVA: 0x001471F0 File Offset: 0x001453F0
	protected Vector3 GetForceInGamePlay()
	{
		return PrototypeHelper.GetVectorForceStandard(this._movementVector, this._desiredDirection, this._currentElasticityJump);
	}

	// Token: 0x060049BF RID: 18879 RVA: 0x0014720C File Offset: 0x0014540C
	public void ResetJumpCounterAir()
	{
		this._jumpCount = 1;
	}

	// Token: 0x060049C0 RID: 18880 RVA: 0x00147218 File Offset: 0x00145418
	public void ForceMaxJumpCount()
	{
		this._jumpCount = 2;
	}

	// Token: 0x060049C1 RID: 18881 RVA: 0x00147224 File Offset: 0x00145424
	public Vector3 ImpactForce(Vector3 force)
	{
		this._movementVector = force;
		return this._movementVector;
	}

	// Token: 0x060049C2 RID: 18882 RVA: 0x00147234 File Offset: 0x00145434
	public Vector3 OverrideImpactForce(Vector3 force)
	{
		this._movementVector = force;
		return this._movementVector;
	}

	// Token: 0x060049C3 RID: 18883 RVA: 0x00147244 File Offset: 0x00145444
	public void ImpactForceHeight(float height, bool IsDownHeight)
	{
		if (IsDownHeight)
		{
			this._movementVector.y = Mathf.Min(height, this._movementVector.y);
		}
		else
		{
			this._movementVector.y = height;
		}
	}

	// Token: 0x060049C4 RID: 18884 RVA: 0x0014727C File Offset: 0x0014547C
	public void ResetForceHeight(float height)
	{
		this._movementVector.y = Mathf.Max(height, this._movementVector.y);
	}

	// Token: 0x060049C5 RID: 18885 RVA: 0x0014729C File Offset: 0x0014549C
	public float GetEnergyPercent()
	{
		return Mathf.Clamp01(((float)this.Energy + this._refillCounter * (float)this._refillRate) / (float)this.MaxEnergy);
	}

	// Token: 0x060049C6 RID: 18886 RVA: 0x001472C4 File Offset: 0x001454C4
	public void SetEnergyToMax()
	{
		this.Energy = this.MaxEnergy;
	}

	// Token: 0x060049C7 RID: 18887 RVA: 0x001472D4 File Offset: 0x001454D4
	protected void NoEnergyEffect()
	{
		if (this.GUIEnergy != null)
		{
			this.GUIEnergy.ScaleEffect();
		}
	}

	// Token: 0x060049C8 RID: 18888 RVA: 0x001472F4 File Offset: 0x001454F4
	private void OnControllerColliderHit(ControllerColliderHit hit)
	{
		if (hit.gameObject != null && LayerMask.LayerToName(hit.gameObject.layer).Contains("CharacterControllerHit"))
		{
			Vector3 a = base.transform.position - hit.point;
			a.y = 0f;
			a = a.normalized;
			this.AddRepelDirection(a * this._repulsiveForce);
		}
	}

	// Token: 0x0400397F RID: 14719
	public static bool AdminEndlessEnergy;

	// Token: 0x04003980 RID: 14720
	protected DragonCharacterController _dcc;

	// Token: 0x04003981 RID: 14721
	protected CharacterController _charController;

	// Token: 0x04003982 RID: 14722
	protected Animator _animator;

	// Token: 0x04003983 RID: 14723
	protected readonly float kRotationSmooth = 0.3f;

	// Token: 0x04003984 RID: 14724
	protected readonly float kIdleMaxTime;

	// Token: 0x04003985 RID: 14725
	protected readonly float kMovementElasticity = 1f;

	// Token: 0x04003986 RID: 14726
	protected readonly float kMovementElasticityJump = 0.1f;

	// Token: 0x04003987 RID: 14727
	protected readonly float kMovementElasticityFly = 0.5f;

	// Token: 0x04003988 RID: 14728
	protected readonly float kLapseJumpTime = 0.2f;

	// Token: 0x04003989 RID: 14729
	protected readonly float kMovementFactorY = 7f;

	// Token: 0x0400398A RID: 14730
	protected readonly float kBonusTimeOnAirToJump = 0.15f;

	// Token: 0x0400398B RID: 14731
	protected readonly float kRotateDragonElasticity = 0.05f;

	// Token: 0x0400398C RID: 14732
	protected readonly float kStepDistance = 1f;

	// Token: 0x0400398D RID: 14733
	protected readonly float kMagnetSpeedThreshold;

	// Token: 0x0400398E RID: 14734
	public float kJumpSpeedMax = 1.75f;

	// Token: 0x0400398F RID: 14735
	public float kJumpSpeedMin = 1.3f;

	// Token: 0x04003990 RID: 14736
	public float kJumpSpeedInstant = 1.75f;

	// Token: 0x04003991 RID: 14737
	public bool Apply2DMovementInDepth = true;

	// Token: 0x04003992 RID: 14738
	protected float kMovementFactor = 7f;

	// Token: 0x04003993 RID: 14739
	protected float _currentElasticityJump;

	// Token: 0x04003994 RID: 14740
	protected float _stepCounter;

	// Token: 0x04003995 RID: 14741
	protected bool _freeze;

	// Token: 0x04003996 RID: 14742
	public bool MagnetDisablesJoystick = true;

	// Token: 0x04003997 RID: 14743
	protected List<MagnetBehavior> _magnetList;

	// Token: 0x04003998 RID: 14744
	protected List<SpeedModifierVolume> _speedModifiers;

	// Token: 0x04003999 RID: 14745
	protected List<Vector3> _repelDirs;

	// Token: 0x0400399A RID: 14746
	protected Vector3 _movementVector;

	// Token: 0x0400399B RID: 14747
	protected Vector3 _desiredDirection;

	// Token: 0x0400399C RID: 14748
	protected float _lastGroundedHeight;

	// Token: 0x0400399D RID: 14749
	protected int _jumpCount;

	// Token: 0x0400399E RID: 14750
	protected bool _onAir;

	// Token: 0x0400399F RID: 14751
	protected bool _jumpSpring;

	// Token: 0x040039A0 RID: 14752
	protected bool _pressJumping;

	// Token: 0x040039A1 RID: 14753
	protected float _lastTimeOnGround;

	// Token: 0x040039A2 RID: 14754
	protected bool _doubleJumpScheduled;

	// Token: 0x040039A3 RID: 14755
	protected bool _flyingScheduled;

	// Token: 0x040039A4 RID: 14756
	private float _repulsiveForce = 10f;

	// Token: 0x040039A5 RID: 14757
	private List<PhysicForce> _physicForces = new List<PhysicForce>();

	// Token: 0x040039A6 RID: 14758
	private GUIEnergyDragon _guiEnergy;

	// Token: 0x040039A7 RID: 14759
	private int _energy;

	// Token: 0x040039A8 RID: 14760
	private int _maxEnergy;

	// Token: 0x040039A9 RID: 14761
	private int _refillRate;

	// Token: 0x040039AA RID: 14762
	private float _refillCounter;

	// Token: 0x040039AB RID: 14763
	public float AbilityCost;
}
