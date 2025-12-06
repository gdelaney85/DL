using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020009C3 RID: 2499
public class DragonMovementControllerGlide : DragonMovementController
{
	// Token: 0x170008C1 RID: 2241
	// (get) Token: 0x060049F1 RID: 18929 RVA: 0x00148440 File Offset: 0x00146640
	public float FlyingCounter
	{
		get
		{
			return this._flyingCounter;
		}
	}

	// Token: 0x060049F2 RID: 18930 RVA: 0x00148448 File Offset: 0x00146648
	public override bool IsFlying()
	{
		return this._flying;
	}

	// Token: 0x060049F3 RID: 18931 RVA: 0x00148450 File Offset: 0x00146650
	public override void Start()
	{
		base.Start();
		this.kGlideCostSec = (float)base.GetSpecialSkillData().EnergyCost;
		this._flying = false;
	}

	// Token: 0x060049F4 RID: 18932 RVA: 0x0014847C File Offset: 0x0014667C
	public override void Update()
	{
		base.Update();
		if (this._dcc.IsGrounded)
		{
			this._dcc.DistanceAcumGlideNoDying = 0f;
		}
		if (this._flying)
		{
			this._flyingCounter += Time.deltaTime;
			this._distanceAcumGlide += Time.deltaTime * this.kMovementFactor;
			this._dcc.DistanceAcumGlideNoDying += Time.deltaTime * this.kMovementFactor;
			this._costCounter += Time.deltaTime;
			float num = 1f / this.kGlideCostSec;
			if (this._costCounter > num)
			{
				base.Energy--;
				this._costCounter -= num;
			}
		}
		else if (!this._onAir)
		{
			this._flyingCounter = 0f;
		}
	}

	// Token: 0x060049F5 RID: 18933 RVA: 0x00148568 File Offset: 0x00146768
	public override void LateUpdate()
	{
		this._dcc.SetAnimatorBool("Fly", this._flying);
	}

	// Token: 0x060049F6 RID: 18934 RVA: 0x00148580 File Offset: 0x00146780
	public override void Jump()
	{
		this._flying = false;
		base.Jump();
	}

	// Token: 0x060049F7 RID: 18935 RVA: 0x00148590 File Offset: 0x00146790
	public override void JumpInstant(float intensity)
	{
		this._flying = false;
		base.JumpInstant(intensity);
	}

	// Token: 0x060049F8 RID: 18936 RVA: 0x001485A0 File Offset: 0x001467A0
	protected override void ApplyInputForcesStandard()
	{
		if (this._flying && !this._dcc.DragonCollisionController.GetRecoil())
		{
			this._desiredDirection.x = this._desiredDirection.x * (7f / this.kMovementFactor);
			this._desiredDirection.z = this._desiredDirection.z * (7f / this.kMovementFactor);
			this._movementVector = Vector3.Lerp(this._movementVector, this._desiredDirection, this.kMovementElasticityFly);
			this._movementVector.y = this.kFlyYSpeedY;
			if (!this._freeze)
			{
				base.Move();
			}
		}
		else
		{
			base.ApplyInputForcesStandard();
		}
	}

	// Token: 0x060049F9 RID: 18937 RVA: 0x00148654 File Offset: 0x00146854
	protected override void ApplyExternalForces()
	{
		if (!this._flying)
		{
			base.ApplyExternalForces();
		}
	}

	// Token: 0x060049FA RID: 18938 RVA: 0x00148668 File Offset: 0x00146868
	public override bool ShouldRecoverEnergy()
	{
		return !this._flying;
	}

	// Token: 0x060049FB RID: 18939 RVA: 0x00148674 File Offset: 0x00146874
	protected override void CheckDragonStates()
	{
		base.CheckDragonStates();
		if (this._flying && (!this._onAir || base.Energy <= 0))
		{
			this.ResetGlide();
			if (base.Energy <= 0)
			{
				base.NoEnergyEffect();
			}
		}
		if (!this._dcc.IsBot && this._repelDirs.Count == 0)
		{
			if (this._dcc.DragonInputsController.FlyButtonPressed(true))
			{
				if (this._dcc.DragonGamePlayController.ForceJumpApply)
				{
					this._dcc.DragonGamePlayController.ForceJumpApply = false;
					this._currentElasticityJump = this.kMovementElasticityJump;
					this._movementVector.x = (this._movementVector.y = 0f);
				}
				if (!this._flying && this._onAir && this._movementVector.y <= 0f)
				{
					if ((float)base.Energy >= this.kGlideCostSec)
					{
						this._flying = true;
						this._costCounter = 0f;
						MasterAudio.PlaySoundAndForget("GPFly", 1f, null, 0f, null);
					}
					else
					{
						base.NoEnergyEffect();
					}
				}
			}
			bool flag;
			if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
			{
				flag = ((!IGameController.IGCInstance.IsAutoFlyEnabled && GameData.Instance.GetGlobalSettingsByKeyBool("joystick_click_glide", false)) || (!GameData.Instance.GetGlobalSettingsByKeyBool("joystick_click_glide", false) && !IGameController.IGCInstance.IsFlyPressed));
				flag = (flag && !this._dcc.DragonInputsController.FlyButtonPressed(false) && !this._dcc.DragonInputsController.JumpButtonPressed() && this._flying);
			}
			else
			{
				flag = (!this._dcc.DragonInputsController.FlyButtonPressed(true) && !this._dcc.DragonInputsController.JumpButtonPressed() && this._flying);
			}
			if (flag)
			{
				this.ResetGlide();
				this._dcc.DragonGamePlayController.PauseParticleDust();
			}
		}
		else if (this._dcc.IsBot && this._flyingScheduled && !this._doubleJumpScheduled && !this._dcc.IsGrounded && base.GetYSpeed() < 0f && (float)base.Energy >= this.kGlideCostSec)
		{
			this._flying = true;
			this._flyingScheduled = false;
			this._costCounter = 0f;
		}
	}

	// Token: 0x060049FC RID: 18940 RVA: 0x0014892C File Offset: 0x00146B2C
	protected override void UpdateCharacterAnimation()
	{
		if (!this._flying)
		{
			base.UpdateCharacterAnimation();
		}
		else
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
				num = Mathf.Lerp(eulerAngles.y, PrototypeHelper.GetDesiredYRotation(movementVector, eulerAngles), this.kMovementElasticityJump / 5f * PrototypeHelper.GetDeltaTimeToLerp());
				base.transform.rotation = Quaternion.Euler(eulerAngles.x, num, eulerAngles.z);
			}
			if (!this._dcc.DragonPhotonView || this._dcc.DragonPhotonView.isMine)
			{
				float value = movementVector.magnitude * this.kMovementFactor;
				this._dcc.SetAnimatorFloat("DeltaOrientation", num - eulerAngles.y);
				this._dcc.SetAnimatorFloat("Speed", value);
				this._dcc.SetAnimatorFloat("SpeedVertical", this._movementVector.y * this.kMovementFactor);
				this._dcc.SetAnimationSpeed(1f);
			}
		}
	}

	// Token: 0x060049FD RID: 18941 RVA: 0x00148AFC File Offset: 0x00146CFC
	public override bool HitEnemy(IEnemy enemy)
	{
		base.HitEnemy(enemy);
		this._flying = false;
		MasterAudio.StopAllOfSound("GPFly");
		base.ResetJumpCounterAir();
		return false;
	}

	// Token: 0x060049FE RID: 18942 RVA: 0x00148B2C File Offset: 0x00146D2C
	public override Vector3 GetAnimatorSpeedParams()
	{
		Vector2 vector = new Vector2(this._movementVector.x, this._movementVector.z);
		float z = 1f;
		if (!this._onAir && !this._flying)
		{
			z = Mathf.Lerp(1f, 1.5f, (this._movementVector.magnitude - 0.5f) * 2f);
		}
		return new Vector3(vector.magnitude * this.kMovementFactor, this._movementVector.y * this.kMovementFactor, z);
	}

	// Token: 0x060049FF RID: 18943 RVA: 0x00148BC0 File Offset: 0x00146DC0
	public override void ResetSpecialAbilities()
	{
		this._dcc.SetAnimatorBool("Fly", false);
		MasterAudio.StopAllOfSound("GPFly");
		this._flying = false;
	}

	// Token: 0x06004A00 RID: 18944 RVA: 0x00148BF0 File Offset: 0x00146DF0
	public void ResetFlyingCount()
	{
		this._flying = false;
		base.ResetJumpCounterAir();
		base.SetYSpeed(1f);
	}

	// Token: 0x06004A01 RID: 18945 RVA: 0x00148C0C File Offset: 0x00146E0C
	private void ResetGlide()
	{
		IGameController.IGCInstance.IsAutoFlyEnabled = false;
		this._dcc.GlideAcumNoDying = (int)Mathf.Max((float)this._dcc.GlideAcumNoDying, this._dcc.DistanceAcumGlideNoDying);
		this._distanceAcumGlide = 0f;
		this._dcc.DistanceAcumGlideNoDying = 0f;
		this._flying = false;
		MasterAudio.StopAllOfSound("GPFly");
	}

	// Token: 0x040039C1 RID: 14785
	private float kGlideCostSec = 8f;

	// Token: 0x040039C2 RID: 14786
	private float _costCounter;

	// Token: 0x040039C3 RID: 14787
	protected bool _flying;

	// Token: 0x040039C4 RID: 14788
	protected float _flyingCounter;

	// Token: 0x040039C5 RID: 14789
	protected float _distanceAcumGlide;

	// Token: 0x040039C6 RID: 14790
	protected readonly float kFlyYSpeedY = -0.6f;
}
