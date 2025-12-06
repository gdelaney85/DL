using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020009C5 RID: 2501
public class DragonMovementControllerWallClimb : DragonMovementController
{
	// Token: 0x170008C2 RID: 2242
	// (get) Token: 0x06004A13 RID: 18963 RVA: 0x00149344 File Offset: 0x00147544
	public float ClimbingCounter
	{
		get
		{
			return this._climbingCounter;
		}
	}

	// Token: 0x170008C3 RID: 2243
	// (get) Token: 0x06004A14 RID: 18964 RVA: 0x0014934C File Offset: 0x0014754C
	public bool Climbing
	{
		get
		{
			return this._climbing;
		}
	}

	// Token: 0x06004A15 RID: 18965 RVA: 0x00149354 File Offset: 0x00147554
	public override void Start()
	{
		base.Start();
		this.kClimbCostSec = (float)base.GetSpecialSkillData().EnergyCost;
		this._dustParticles = (UnityEngine.Object.Instantiate(Resources.Load("PFX_Climb_Smoke"), base.transform.position + base.transform.up * 0.25f, base.transform.rotation) as GameObject).GetComponent<ParticleSystem>();
		this._dustParticles.transform.parent = base.transform;
		this._dustParticles.emissionRate = 0f;
	}

	// Token: 0x06004A16 RID: 18966 RVA: 0x001493F0 File Offset: 0x001475F0
	public override void Update()
	{
		if (!this._dcc.DragonPhotonView || this._dcc.DragonPhotonView.isMine)
		{
			this._desiredDirection = this._dcc.DragonInputsController.GetMovementVectorByInput() + this._dcc.DragonGamePlayController.DesiredMovementGamePlay;
			if (!this._climbing && this._dcc.IsGrounded)
			{
				this._climbingCounter = 0f;
				this._lastTimeOnGround = Time.fixedTime;
				this._lastGroundedHeight = base.transform.position.y;
				this._movementVector.y = Mathf.Max(this._movementVector.y, 0f);
				base.SetDragonRotationX(0f, true);
				base.SetDragonRotationZ(0f, true);
				this._dcc.DragonComboController.CheckBonusCombo();
			}
		}
		if (this._climbing)
		{
			this._climbingCounter += Time.deltaTime;
			this._costCounter += Time.deltaTime;
			float num = 1f / this.kClimbCostSec;
			if (this._costCounter > num)
			{
				if (base.Energy > 0)
				{
					base.Energy--;
				}
				this._costCounter -= num;
			}
			if (this._stepCounter > this.kStepDistance / 2f)
			{
				this._stepCounter -= this.kStepDistance / 2f;
				MasterAudio.PlaySoundAndForget("GPFootStep", 1f, null, 0f, null);
			}
		}
		this.UpdateCharacterAnimation();
		base.CheckEnergyLevels();
	}

	// Token: 0x06004A17 RID: 18967 RVA: 0x001495B0 File Offset: 0x001477B0
	public override bool IsClimbing()
	{
		return this._climbing;
	}

	// Token: 0x06004A18 RID: 18968 RVA: 0x001495B8 File Offset: 0x001477B8
	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	// Token: 0x06004A19 RID: 18969 RVA: 0x001495C0 File Offset: 0x001477C0
	public override bool ShouldRecoverEnergy()
	{
		return !this._climbing;
	}

	// Token: 0x06004A1A RID: 18970 RVA: 0x001495CC File Offset: 0x001477CC
	public override void Jump()
	{
		if (this._dcc.TutorialClimb != null && this._dcc.TutorialClimb.BlockJump)
		{
			return;
		}
		if (this._climbing)
		{
			this.StopClimbing(true, true);
			this._jumpCount = 1;
		}
		base.Jump();
	}

	// Token: 0x06004A1B RID: 18971 RVA: 0x00149628 File Offset: 0x00147828
	public override void JumpInstant(float intensity)
	{
		if (this._dcc.TutorialClimb != null && this._dcc.TutorialClimb.BlockJump)
		{
			return;
		}
		if (this._climbing)
		{
			this.StopClimbing(true, true);
			this._jumpCount = 1;
		}
		base.JumpInstant(intensity);
	}

	// Token: 0x06004A1C RID: 18972 RVA: 0x00149684 File Offset: 0x00147884
	protected override void ApplyInputForcesStandard()
	{
		if (this._climbing && !this._dcc.DragonCollisionController.GetRecoil())
		{
			if (this._holding)
			{
				this._currentElasticityJump = this.kMovementElasticity;
				this._movementVector = base.GetForceInGamePlay();
				this._movementVector.y = 0f;
				Vector3 vector = this._movementVector * ((!this._dcc.DragonGamePlayController.ForceJumpApply) ? this.kMovementFactor : (this._dcc.DragonGamePlayController.velocityDragon * RenderData.FixedStepMult)) * Time.deltaTime;
				if (this._dcc.PowerUpDragonController && !this._dcc.DragonGamePlayController.ForceJumpApply)
				{
					vector = this._dcc.PowerUpDragonController.ApplyModifiersItems(vector);
				}
				vector.x *= this._dcc.DragonInputsController.GetMovementIn2D().x;
				vector.z *= this._dcc.DragonInputsController.GetMovementIn2D().z;
				vector *= base.GetSpeedModifierFactor();
				vector = Quaternion.AngleAxis(-90f, base.transform.right) * vector;
				if (this._dcc.DragonInputsController.Is2DLevel())
				{
					float y = this._dcc.DragonInputsController.GetProcessJoystick2DLevels().y;
					if (y < 0f)
					{
						vector.y = Mathf.Min(vector.y, y);
					}
					else
					{
						vector.y = Mathf.Max(vector.y, y);
					}
				}
				if (base.Energy > 0 && (float)base.Energy < this.kClimbCostSec)
				{
					vector = Vector3.Lerp(Vector3.zero, vector, (float)base.Energy / this.kClimbCostSec);
				}
				else if (base.Energy <= 0 && this._holding)
				{
					this._holdTime += Time.deltaTime;
					if (this._holdTime < 0.5f)
					{
						vector = Vector3.zero;
						base.NoEnergyEffect();
					}
					else
					{
						this._holding = false;
						base.NoEnergyEffect();
					}
				}
				vector *= 0.7f;
				this._charController.Move(vector);
				this._stepCounter += vector.magnitude;
			}
			else
			{
				this._charController.Move(Vector3.down * Time.deltaTime * 4f);
			}
		}
		else
		{
			if (this._wallJump)
			{
				this._wallJumpTime += Time.deltaTime;
				if (this._wallJumpTime < 0.5f && this._directionDragon)
				{
					this._desiredDirection = Vector3.Lerp(this._wallNormal, this._desiredDirection, this._wallJumpTime / 0.5f);
					this._desiredDirection.y = 0f;
					this._desiredDirection.Normalize();
				}
				else
				{
					this._wallJump = false;
				}
			}
			base.ApplyInputForcesStandard();
		}
	}

	// Token: 0x06004A1D RID: 18973 RVA: 0x001499C0 File Offset: 0x00147BC0
	protected override void ApplyExternalForces()
	{
		if (!this._climbing)
		{
			base.ApplyExternalForces();
		}
	}

	// Token: 0x06004A1E RID: 18974 RVA: 0x001499D4 File Offset: 0x00147BD4
	protected override void CheckDragonStates()
	{
		base.CheckDragonStates();
		if (!this._climbing)
		{
			this._noClimbTime += Time.deltaTime;
		}
		if (!this._climbing && !this._wallJump)
		{
			bool flag = this._dcc.DragonInputsController.FlyButtonPressed(true) || ProxyPadController.Instance.PadControlManager.GamePadIsConnected();
			if (flag && this._noClimbTime > 0.5f)
			{
				int num = 0;
				while (num < 4 && !this._climbing)
				{
					RaycastHit raycastHit;
					if (Physics.Raycast(base.transform.position + Vector3.up * 0.5f, Quaternion.Euler(0f, 90f * (float)num, 0f) * Vector3.forward, out raycastHit, 0.75f, PhysicsHelper.GetDefaultGroundCollision()) && Mathf.Abs(raycastHit.normal.y) < 0.01f && !raycastHit.collider.isTrigger)
					{
						this.SetClimbing(raycastHit.point, raycastHit.normal);
					}
					num++;
				}
			}
		}
		else if (this._climbing)
		{
			RaycastHit raycastHit2;
			if (!this._dcc.DragonInputsController.FlyButtonPressed(true) && !ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
			{
				this.StopClimbing(false, true);
				this.StopClimbingJump(false, 0.1f);
			}
			else if (!this._dcc.IsGrounded)
			{
				this.StopClimbing(false, false);
				this.StopClimbingJump(true, this.kJumpSpeedMin);
			}
			else if (!this._holding && Physics.Raycast(base.transform.position + base.transform.up * 0.5f, Vector3.down, out raycastHit2, 0.75f, PhysicsHelper.GetDefaultGroundCollision()) && !raycastHit2.collider.isTrigger)
			{
				this.StopClimbing(false, true);
			}
		}
		if (this._climbing)
		{
			this._dustParticles.emissionRate = Mathf.Lerp(0f, 10f, this._desiredDirection.magnitude * 2f);
		}
		else
		{
			this._dustParticles.emissionRate = 0f;
		}
	}

	// Token: 0x06004A1F RID: 18975 RVA: 0x00149C44 File Offset: 0x00147E44
	private void SetClimbing(Vector3 position, Vector3 wallNormal)
	{
		if (!this._climbing)
		{
			this._wallNormal = wallNormal.normalized;
			this._climbing = true;
			this._holding = true;
			this._holdTime = 0f;
			base.transform.LookAt(base.transform.position - wallNormal);
			base.transform.Rotate(-90f, 0f, 0f);
			base.transform.position = position;
			this._costCounter = 0f;
			this._dcc.SetAnimatorBool("Climb", true);
			this._dcc.DisableShadow();
		}
	}

	// Token: 0x06004A20 RID: 18976 RVA: 0x00149CEC File Offset: 0x00147EEC
	private void StopClimbing(bool directionDragon, bool lookBackwards)
	{
		if (this._climbing)
		{
			this._wallJump = true;
			this._wallJumpTime = 0f;
			this._directionDragon = directionDragon;
			this._climbing = false;
			this._holding = false;
			this._noClimbTime = 0f;
			this._dcc.SetAnimatorBool("Climb", false);
			this._dcc.SetAnimationSpeed(1f);
			this._dcc.EnableShadow();
			if (lookBackwards)
			{
				base.transform.LookAt(base.transform.position + this._wallNormal);
			}
			else
			{
				if (this._dcc.TutorialClimb != null)
				{
					this._dcc.TutorialClimb.DragonClimb();
				}
				base.transform.LookAt(base.transform.position - this._wallNormal);
			}
		}
	}

	// Token: 0x06004A21 RID: 18977 RVA: 0x00149DD8 File Offset: 0x00147FD8
	private void StopClimbingJump(bool doubleJump, float intensity)
	{
		this._jumpCount = ((!doubleJump) ? 0 : 1);
		base.JumpInstant(intensity);
		this._dcc.RefreshGrounded();
		this._dcc.ResetAnimatorTrigger("Jump");
	}

	// Token: 0x06004A22 RID: 18978 RVA: 0x00149E10 File Offset: 0x00148010
	protected override void UpdateCharacterAnimation()
	{
		if (!this._climbing)
		{
			base.UpdateCharacterAnimation();
		}
		else if (!this._dcc.DragonPhotonView || this._dcc.DragonPhotonView.isMine)
		{
			if (this._holding && (float)base.Energy < this.kClimbCostSec)
			{
				this._dcc.SetAnimationSpeed(5f);
			}
			else if (base.Energy <= 0)
			{
				this._dcc.SetAnimationSpeed(0f);
			}
			else
			{
				this._dcc.SetAnimationSpeed(this._desiredDirection.magnitude * 5f * 0.7f);
			}
			this._dcc.SetAnimatorFloat("SpeedVertical", 0f);
		}
	}

	// Token: 0x06004A23 RID: 18979 RVA: 0x00149EE8 File Offset: 0x001480E8
	public override bool HitEnemy(IEnemy enemy)
	{
		base.HitEnemy(enemy);
		this.StopClimbing(false, true);
		base.ResetJumpCounterAir();
		return false;
	}

	// Token: 0x06004A24 RID: 18980 RVA: 0x00149F04 File Offset: 0x00148104
	public override void ResetSpecialAbilities()
	{
		this.StopClimbing(false, true);
	}

	// Token: 0x040039D0 RID: 14800
	private const float kWallHoldTime = 0.5f;

	// Token: 0x040039D1 RID: 14801
	private const float kWallClimbMultiplierSpeed = 0.7f;

	// Token: 0x040039D2 RID: 14802
	private const float kFallSpeed = 4f;

	// Token: 0x040039D3 RID: 14803
	private const float kWallJumpBlockTIme = 0.5f;

	// Token: 0x040039D4 RID: 14804
	private float kClimbCostSec = 10f;

	// Token: 0x040039D5 RID: 14805
	private float _costCounter;

	// Token: 0x040039D6 RID: 14806
	private Vector3 _wallNormal;

	// Token: 0x040039D7 RID: 14807
	private bool _climbing;

	// Token: 0x040039D8 RID: 14808
	private bool _holding;

	// Token: 0x040039D9 RID: 14809
	private float _holdTime;

	// Token: 0x040039DA RID: 14810
	private bool _wallJump;

	// Token: 0x040039DB RID: 14811
	private float _wallJumpTime;

	// Token: 0x040039DC RID: 14812
	private float _climbingCounter;

	// Token: 0x040039DD RID: 14813
	private bool _directionDragon;

	// Token: 0x040039DE RID: 14814
	private float _noClimbTime;

	// Token: 0x040039DF RID: 14815
	private ParticleSystem _dustParticles;
}
