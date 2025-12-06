using System;
using UnityEngine;

// Token: 0x020009C6 RID: 2502
public class DragonMovementControllerWallJump : DragonMovementController
{
	// Token: 0x06004A26 RID: 18982 RVA: 0x00149F20 File Offset: 0x00148120
	public override void Start()
	{
		base.Start();
		this.kWallJumpCost = base.GetSpecialSkillData().EnergyCost;
	}

	// Token: 0x06004A27 RID: 18983 RVA: 0x00149F3C File Offset: 0x0014813C
	public override void Update()
	{
		if (!this._dcc.DragonPhotonView || this._dcc.DragonPhotonView.isMine)
		{
			this._desiredDirection = this._dcc.DragonInputsController.GetMovementVectorByInput() + this._dcc.DragonGamePlayController.DesiredMovementGamePlay;
			if (!this._holding && this._dcc.IsGrounded)
			{
				this._lastTimeOnGround = Time.fixedTime;
				this._lastGroundedHeight = base.transform.position.y;
				this._movementVector.y = Mathf.Max(this._movementVector.y, 0f);
				base.SetDragonRotationX(0f, true);
				base.SetDragonRotationZ(0f, true);
				this._dcc.DragonComboController.CheckBonusCombo();
			}
		}
		this.UpdateCharacterAnimation();
		base.CheckEnergyLevels();
	}

	// Token: 0x06004A28 RID: 18984 RVA: 0x0014A034 File Offset: 0x00148234
	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	// Token: 0x06004A29 RID: 18985 RVA: 0x0014A03C File Offset: 0x0014823C
	public override void Jump()
	{
		if (this._holding && base.Energy >= this.kWallJumpCost)
		{
			this._jumpCount = 0;
			this.StopHolding(true, true);
			this.StopClimbingJump(false, 2.2f);
		}
		else if (this._holding && base.Energy < this.kWallJumpCost)
		{
			base.NoEnergyEffect();
		}
		else
		{
			base.Jump();
		}
	}

	// Token: 0x06004A2A RID: 18986 RVA: 0x0014A0B4 File Offset: 0x001482B4
	public override bool IsClimbing()
	{
		return this._holding;
	}

	// Token: 0x06004A2B RID: 18987 RVA: 0x0014A0BC File Offset: 0x001482BC
	public override void JumpInstant(float intensity)
	{
		if (this._holding && base.Energy >= this.kWallJumpCost)
		{
			this._jumpCount = 0;
			this.StopHolding(true, true);
			this.StopClimbingJump(false, 2.2f);
		}
		else if (this._holding && base.Energy < this.kWallJumpCost)
		{
			base.NoEnergyEffect();
		}
		else
		{
			base.JumpInstant(intensity);
		}
	}

	// Token: 0x06004A2C RID: 18988 RVA: 0x0014A134 File Offset: 0x00148334
	protected override void ApplyInputForcesStandard()
	{
		if (this._holding && !this._dcc.DragonCollisionController.GetRecoil())
		{
			this._charController.Move(Vector3.zero);
		}
		else
		{
			if (this._wallJump)
			{
				this._wallJumpTime += Time.deltaTime;
				if (this._wallJumpTime < 1f)
				{
					this._desiredDirection = Vector3.Lerp(this._wallNormal * 1.5f, this._desiredDirection, this._wallJumpTime / 1f);
					this._desiredDirection.y = 0f;
				}
				else
				{
					this._wallJump = false;
				}
			}
			base.ApplyInputForcesStandard();
		}
	}

	// Token: 0x06004A2D RID: 18989 RVA: 0x0014A1F4 File Offset: 0x001483F4
	protected override void ApplyExternalForces()
	{
		if (!this._holding)
		{
			base.ApplyExternalForces();
		}
	}

	// Token: 0x06004A2E RID: 18990 RVA: 0x0014A208 File Offset: 0x00148408
	protected override void CheckDragonStates()
	{
		base.CheckDragonStates();
		if (!this._holding && !this._wallJump)
		{
			RaycastHit raycastHit;
			if (this._movementVector.y < 0f && Physics.Raycast(base.transform.position + Vector3.up * 0.5f, base.transform.forward, out raycastHit, 0.75f, PhysicsHelper.GetDefaultGroundCollision()) && Mathf.Abs(raycastHit.normal.y) < 0.01f)
			{
				this.SetHolding(raycastHit.point, raycastHit.normal);
			}
		}
		else if (this._holding)
		{
			this._holdTime += Time.deltaTime;
			if (this._holdTime > 1f)
			{
				this.StopHolding(false, false);
				this.StopClimbingJump(false, 0.1f);
			}
		}
	}

	// Token: 0x06004A2F RID: 18991 RVA: 0x0014A300 File Offset: 0x00148500
	private void SetHolding(Vector3 position, Vector3 wallNormal)
	{
		if (!this._holding)
		{
			this._wallNormal = wallNormal.normalized;
			this._holding = true;
			this._holdTime = 0f;
			base.transform.LookAt(base.transform.position - wallNormal);
			base.transform.Rotate(-90f, 0f, 0f);
			base.transform.position = position + this._wallNormal * 0.15f;
			this._movementVector = Vector3.zero;
			this._dcc.DisableShadow();
		}
	}

	// Token: 0x06004A30 RID: 18992 RVA: 0x0014A3A4 File Offset: 0x001485A4
	private void StopHolding(bool directionDragon, bool jumping)
	{
		if (this._holding)
		{
			if (jumping)
			{
				this._wallJump = true;
				this._wallJumpTime = 0f;
				base.Energy -= this.kWallJumpCost;
			}
			else
			{
				this._movementVector.y = 0f;
			}
			this._holding = false;
			base.transform.LookAt(base.transform.position + this._wallNormal);
			this._dcc.EnableShadow();
		}
	}

	// Token: 0x06004A31 RID: 18993 RVA: 0x0014A430 File Offset: 0x00148630
	private void StopClimbingJump(bool doubleJump, float intensity)
	{
		base.JumpInstant(intensity);
		this._jumpCount = ((!doubleJump) ? 1 : 2);
	}

	// Token: 0x06004A32 RID: 18994 RVA: 0x0014A44C File Offset: 0x0014864C
	protected override void UpdateCharacterAnimation()
	{
		if (!this._holding)
		{
			base.UpdateCharacterAnimation();
		}
		else if (!this._dcc.DragonPhotonView || this._dcc.DragonPhotonView.isMine)
		{
			this._dcc.SetAnimatorFloat("Speed", 0f);
			this._dcc.SetAnimatorFloat("SpeedVertical", 0f);
			this._dcc.SetAnimationSpeed(1f);
		}
	}

	// Token: 0x06004A33 RID: 18995 RVA: 0x0014A4D4 File Offset: 0x001486D4
	public override bool HitEnemy(IEnemy enemy)
	{
		base.HitEnemy(enemy);
		this.StopHolding(false, false);
		base.ResetJumpCounterAir();
		return false;
	}

	// Token: 0x06004A34 RID: 18996 RVA: 0x0014A4F0 File Offset: 0x001486F0
	public override void ResetSpecialAbilities()
	{
		this.StopHolding(false, false);
	}

	// Token: 0x040039E0 RID: 14816
	private const float kWallHoldTime = 1f;

	// Token: 0x040039E1 RID: 14817
	private const float kWallJumpSpeed = 2.2f;

	// Token: 0x040039E2 RID: 14818
	private const float kWallJumpBlockTIme = 1f;

	// Token: 0x040039E3 RID: 14819
	private int kWallJumpCost = 25;

	// Token: 0x040039E4 RID: 14820
	private Vector3 _wallNormal;

	// Token: 0x040039E5 RID: 14821
	private bool _holding;

	// Token: 0x040039E6 RID: 14822
	private float _holdTime;

	// Token: 0x040039E7 RID: 14823
	private bool _wallJump;

	// Token: 0x040039E8 RID: 14824
	private float _wallJumpTime;
}
